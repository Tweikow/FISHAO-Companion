"""Summarize private capture cohorts with conservative sampled visual endpoints.

Near-background opacity is an estimate, never a renderer/API acknowledgement that
the game accepts a new cast. Missing backgrounds/endpoints remain unknown.
"""
import base64, json, math, statistics, sys
from pathlib import Path

def stat(values):
    values=sorted(v for v in values if v is not None)
    if not values:return None
    def p(q):
        at=(len(values)-1)*q;a=math.floor(at);b=math.ceil(at)
        return round(values[a]+(values[b]-values[a])*(at-a),3)
    return {'N':len(values),'Mean':round(statistics.mean(values),3),'P50':p(.5),'P95':p(.95),'P99':p(.99)}

def anchors(row):
    value=row.get('Anchors')
    return base64.b64decode(value) if isinstance(value,str) else bytes(value or [])

def appearance(frames,at,command):
    rows=[r for r in frames if at-450<=r['AtMs']<=max(at+1500,(command or at)+1200) and len(anchors(r))==90]
    if not rows:return {'Unknown':'No anchor observations'}
    early=[r for r in rows if r['AtMs']<at-250]
    opaque=[r for r in rows if at<=r['AtMs']<=at+200 and r.get('LegacyPresent',r['Present'])]
    if not early or not opaque:return {'Unknown':'Missing preappearance background or opaque reference'}
    def cream_score(row):
        p=anchors(row)
        return sum(p[i+2]+p[i+1]-p[i] for i in range(0,len(p),3))
    background=anchors(early[-1]);reference=anchors(max(opaque,key=cream_score));points=[]
    for i in range(0,90,3):
        b,g,r=reference[i:i+3];delta=tuple(reference[i+k]-background[i+k] for k in range(3))
        if r>=185 and g>=165 and b>=80 and 0<=r-g<=65 and g-b>=15 and sum(v*v for v in delta)>=1600:points.append((i,delta))
    if len(points)<8:return {'Unknown':'Insufficient stable contrasting border anchors','AnchorPoints':len(points)}
    timeline=[]
    for row in rows:
        p=anchors(row);estimates=[];residual=[]
        for i,delta in points:
            alpha=sum((p[i+k]-background[i+k])*delta[k] for k in range(3))/sum(v*v for v in delta)
            estimates.append(alpha);residual.extend((p[i+k]-background[i+k]-alpha*delta[k])**2 for k in range(3))
        timeline.append((row['AtMs'],statistics.median(estimates),math.sqrt(statistics.mean(residual))))
    def first_pair(predicate,start=-math.inf):
        for a,b in zip(timeline,timeline[1:]):
            if a[0]>=start and predicate(a) and predicate(b):return a[0]
        return None
    visible=first_pair(lambda p:p[1]>=.04 and p[2]<20)
    full=first_pair(lambda p:p[1]>=.98 and p[2]<20,start=at-100)
    reaction=first_pair(lambda p:p[1]<.94 and p[2]<20,start=max(full or at,command or at)+20)
    gone=first_pair(lambda p:p[1]<=.025 and p[2]<15,start=reaction or at+200)
    return {'AnchorPoints':len(points),'FirstVisibleFitMs':visible,'OpaqueFitMs':full,'ReactionFitMs':reaction,'NearBackgroundFitMs':gone,
        'AppearanceBeforeDetectionMs':None if visible is None else at-visible,
        'VisibleFitMs':None if visible is None or gone is None else gone-visible,
        'InputToReactionFitMs':None if command is None or reaction is None else reaction-command,
        'ReactionToNearBackgroundFitMs':None if reaction is None or gone is None else gone-reaction,
        'InputToNearBackgroundFitMs':None if command is None or gone is None else gone-command}

result={};datasets=[]
for path in sys.argv[1:]:
    data=json.loads(Path(path).read_text(encoding='utf-8-sig'))
    if data.get('Method')=='matrix':
        for i,cohort in enumerate(data.get('Cohorts',[]),1):
            part=dict(data);part.update(cohort)
            part['Events']=[e for e in data['Events'] if cohort['StartMs']-450<=e.get('AtMs',-1)<=cohort['EndMs']+1000]
            part['CohortStartMs']=cohort['StartMs'];part['CohortEndMs']=cohort['EndMs'];part['Recorded']=cohort['Recorded']
            datasets.append((f'{Path(path).name}:{i}-{cohort["Policy"]}-{cohort["Method"]}',part))
    else:datasets.append((Path(path).name,data))
for name,data in datasets:
    events=data.get('Events',[])
    frames=[e for e in events if e.get('Kind')=='Frame'];acquired=[e for e in events if e.get('Kind')=='Acquired'];records=[e for e in events if e.get('Kind')=='Recorded'];inputs=[e for e in events if e.get('Kind')=='NativeInput']
    if 'CohortStartMs' in data:acquired=[e for e in acquired if data['CohortStartMs']<=e['AtMs']<=data['CohortEndMs']]
    admitted_ids={e['Id'] for e in acquired}
    records=[e for e in records if e.get('Id') in admitted_ids]
    rows=[]
    for catch in acquired:
        identity=catch['Id'];closed=next((e for e in events if e.get('Kind')=='CloseSent' and e.get('Id')==identity),None)
        record=next((e for e in records if e.get('Id')==identity),None)
        following=next((e['AtMs'] for e in acquired if e['AtMs']>catch['AtMs']),math.inf)
        native=[e for e in inputs if catch['AtMs']<=e['AtMs']<following and (e.get('Id') in [None,identity])]
        up=next((e['AtMs'] for e in native if 'Up' in e['Phase']),None)
        visual=appearance(frames,catch['AtMs'],up)
        manual=any(e.get('Id') is None for e in native)
        rows.append({'Id':identity,'Recorded':record is not None,'ClosedByMonitor':closed is not None,'InputObserved':bool(native),'ManualGestureObserved':manual,'AutomaticAndManualInput':manual and closed is not None,
            'AcquisitionToCommandMs':None if closed is None else closed['DelayMs'],
            'SecuredToInputMs':None if closed is None or up is None or 'SecuredAtMs' not in closed else up-closed['SecuredAtMs'],
            'AcquiredToSecuredMs':None if closed is None or 'SecuredAtMs' not in closed else closed['SecuredAtMs']-catch['AtMs'],**visual})
    fields=['AcquisitionToCommandMs','SecuredToInputMs','AcquiredToSecuredMs','AppearanceBeforeDetectionMs','VisibleFitMs','InputToReactionFitMs','ReactionToNearBackgroundFitMs','InputToNearBackgroundFitMs']
    out={k:data.get(k) for k in ['Success','Policy','Method','Seconds','Recorded','Pending','AutoQteKept','QteIssue','CpuMs','PeakWorkingSetBytes']}
    out['Admitted']=len(acquired);out['DuplicateRecordedIds']=len(records)-len({e['Id'] for e in records});out['VisualUnknown']=sum('Unknown' in r or r.get('NearBackgroundFitMs') is None for r in rows)
    out['Metrics']={f:stat([r.get(f) for r in rows]) for f in fields};out['Observations']=rows
    out['CaptureMs']=stat([e['CaptureMs'] for e in frames]);out['ReadinessMs']=stat([e['DetectionMs'] for e in frames]);out['OcrMs']=stat([e.get('OcrMs') for e in records]);out['RecordMs']=stat([e.get('RecordMs') for e in records]);out['Supplements']=sum(e.get('Kind')=='SupplementUsed' for e in events)
    if acquired and all(r['Recorded'] for r in rows):out['ZeroObservedLoss95UpperBound']=round(1-.05**(1/len(acquired)),6)
    result[name]=out
print(json.dumps(result,ensure_ascii=False,indent=2))
