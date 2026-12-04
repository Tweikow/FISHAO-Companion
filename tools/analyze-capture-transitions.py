"""Private FCP sequence analysis. No input, profile mutation, or image export.

Opacity is a fit against the observed background/template, not a game-state API.
Only rates recorded without saturation can establish native frame uniqueness.
"""
import collections, json, math, statistics, struct, sys, zlib
from pathlib import Path

def stats(values):
    values=sorted(values)
    if not values:return None
    def p(q):
        at=(len(values)-1)*q;a=math.floor(at);b=math.ceil(at)
        return round(values[a]+(values[b]-values[a])*(at-a),3)
    return dict(N=len(values),Mean=round(statistics.mean(values),3),P50=p(.5),P95=p(.95),P99=p(.99))

def load(path):
    blob=zlib.decompress(path.read_bytes(),-15);at=0
    def string():
        nonlocal at
        size=shift=0
        while True:
            byte=blob[at];at+=1;size|=(byte&127)<<shift;shift+=7
            if byte<128:break
        value=blob[at:at+size];at+=size;return value
    if string()!=b'FISHAO-CAPTURE-1':raise ValueError('Unknown format')
    at+=8;string();count=struct.unpack_from('<i',blob,at)[0];at+=4
    if count!=1:raise ValueError('Study frame must have one image')
    w,h=struct.unpack_from('<ii',blob,at);at+=32;length=struct.unpack_from('<i',blob,at)[0];at+=4
    if length!=w*h*4:raise ValueError('Invalid pixels')
    return w,h,blob[at:at+length]

study=json.loads(Path(sys.argv[1]).read_text(encoding='utf-8-sig'));samples=study['Samples']
out={'Source':sys.argv[1],'Rates':{},'Events':[]}
for rate in sorted({s['Rate'] for s in samples}):
    rows=[s for s in samples if s['Rate']==rate];seconds=(rows[-1]['AcquiredMs']-rows[0]['AcquiredMs'])/1000 if len(rows)>1 else 0
    out['Rates'][rate]={'ActualHz':round((len(rows)-1)/seconds,3) if seconds else 0,
        'DistinctImages':sum(not s['Duplicate'] for s in rows),'DuplicateFraction':round(statistics.mean(s['Duplicate'] for s in rows),4),
        'Dropped':sum(s['Dropped'] for s in rows),'CaptureMs':stats([s['CaptureMs'] for s in rows]),
        'IntervalsMs':stats([b['AcquiredMs']-a['AcquiredMs'] for a,b in zip(rows,rows[1:])])}

if len(sys.argv)>2:
    analyzed=json.loads(Path(sys.argv[2]).read_text(encoding='utf-8-sig'));root=Path(study['Root'])
    for onset in analyzed['Events']:
        rows=[r for r in analyzed['Rows'] if onset-500<=r['AtMs']<=onset+850]
        good=[r for r in rows if r['quality']['TextAvailable'] and r['AtMs']<onset+250]
        if not good:continue
        reference=max(good,key=lambda r:r['quality']['GoldPixels']);background=min(rows,key=lambda r:r['AtMs'])
        w,h,ref=load(root/(reference['Id']+'.fcp'));bw,bh,bg=load(root/(background['Id']+'.fcp'))
        if (w,h)!=(bw,bh):continue
        layout=reference['quality']['Layout'];cx,cy,scale=layout['CenterX'],layout['CenterY'],layout['Scale'];points=[]
        # Grid of observed cream pixels on the static panel. Moving fish/water are excluded.
        for y in range(max(0,int(cy-235*scale)),min(h,int(cy+230*scale)),8):
            for x in range(max(0,int(cx-325*scale)),min(w,int(cx+325*scale)),8):
                i=(y*w+x)*4;b,g,r=ref[i:i+3]
                if r<200 or g<180 or b<95 or not 0<=r-g<=65 or g-b<15:continue
                delta=tuple(ref[i+k]-bg[i+k] for k in range(3))
                if sum(d*d for d in delta)>=2500:points.append((i,delta))
        timeline=[]
        for row in rows:
            fw,fh,pixels=load(root/(row['Id']+'.fcp'))
            if (fw,fh)!=(w,h) or not points:continue
            estimates=[];residuals=[]
            for i,delta in points:
                alpha=sum((pixels[i+k]-bg[i+k])*delta[k] for k in range(3))/sum(v*v for v in delta)
                estimates.append(alpha)
                residuals.extend((pixels[i+k]-bg[i+k]-alpha*delta[k])**2 for k in range(3))
            alpha=statistics.median(estimates);residual=math.sqrt(statistics.mean(residuals))
            timeline.append({'AtMs':row['AtMs'],'OpacityFit':round(alpha,4),'FitResidual':round(residual,3),
                'StrictText':row['quality']['TextAvailable'],'FixedText':row.get('fixedRegion',{}).get('TextAvailable'),
                'Recognized':(row.get('reading') or {}).get('Catch') is not None})
        positive=[p for p in timeline if p['OpacityFit']>=.04]
        first=positive[0]['AtMs'] if positive else None
        after=[p for p in timeline if p['AtMs']>reference['AtMs'] and p['OpacityFit']<=.025]
        gone=after[0]['AtMs'] if after else None
        recognized=next((p['AtMs'] for p in timeline if p['Recognized']),None)
        out['Events'].append({'LegacyDetectionMs':onset,'FirstVisibleFitMs':first,'FirstRecognizedMs':recognized,
            'FirstNearBackgroundFitMs':gone,'VisibleFitDurationMs':None if first is None or gone is None else gone-first,
            'PreDetectionVisibleMs':None if first is None else onset-first,'AnchorPixels':len(points),'Timeline':timeline})
print(json.dumps(out,indent=2,ensure_ascii=False))
