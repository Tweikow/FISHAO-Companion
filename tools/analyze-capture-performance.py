"""Summarize private diagnostic reports; never exports pixels or fish names."""
import json, math, statistics, sys
from pathlib import Path

def stats(values):
    values=sorted(v for v in values if v is not None)
    if not values:return None
    def percentile(p):
        at=(len(values)-1)*p;lo=math.floor(at);hi=math.ceil(at)
        return round(values[lo]+(values[hi]-values[lo])*(at-lo),3)
    return dict(N=len(values),Mean=round(statistics.mean(values),3),P50=percentile(.5),P95=percentile(.95),P99=percentile(.99))

reports={}
for arg in sys.argv[1:]:
    data=json.loads(Path(arg).read_text(encoding='utf-8-sig'))
    out={k:data[k] for k in ['Success','OfflineReplay','NativeGdiFixture','Seconds','Recorded','CpuMs','PeakWorkingSetBytes','Pending'] if k in data}
    samples=data.get('Samples',[])
    out['Metrics']={key:stats([s.get(key) for s in samples]) for key in sorted({k for s in samples for k,v in s.items() if k.endswith('Ms')})}
    events=data.get('Events',[])
    frames=[e for e in events if e.get('Kind')=='Frame']
    acquired=[e for e in events if e.get('Kind')=='Acquired']
    out['Acquired']=len(acquired)
    if frames:
        out['CaptureMs']=stats([e['CaptureMs'] for e in frames]);out['DetectionMs']=stats([e['DetectionMs'] for e in frames])
        out['FrameIntervalMs']=stats([b['AtMs']-a['AtMs'] for a,b in zip(frames,frames[1:])])
    if events:
        closed=[e for e in events if e.get('Kind')=='CloseSent'];recorded=[e for e in events if e.get('Kind')=='Recorded']
        out['CloseSent']=len(closed);out['Disappeared']=len([e for e in events if e.get('Kind')=='Disappeared'])
        out['DetectionToEscapeMs']=stats([e['DelayMs'] for e in closed])
        out['RecognitionAndValidationMs']=stats([e['OcrAndValidationMs'] for e in recorded])
        out['RecordMs']=stats([e['RecordMs'] for e in recorded]);out['TotalMs']=stats([e['TotalMs'] for e in recorded])
        for key in ['PreprocessMs','OcrMs','ValidationMs']:
            out[key]=stats([e.get(key) for e in recorded])
        ids=[e['Id'] for e in recorded];out['DuplicateRecordedIds']=len(ids)-len(set(ids))
        out['Retained']=len([e for e in acquired if e['Retained']])
        first_absences=[]
        for i,event in enumerate(events):
            if event.get('Kind')!='Acquired' or not event.get('Retained'):continue
            negative=next((x for x in events[i+1:] if x.get('Kind')=='Frame' and not x['Present']),None)
            if negative:first_absences.append(negative['AtMs']-event['AtMs'])
        # This is sampled visual evidence, not the physical onset/offset of the popup.
        out['DetectionToFirstVisualAbsenceMs']=stats(first_absences)
    reports[Path(arg).name]=out
print(json.dumps(reports,indent=2,ensure_ascii=False))
