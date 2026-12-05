"""Rebuild public odds from cached fish wiki HTML; no game client or private data."""
import datetime,json,pathlib,re
root=pathlib.Path(__file__).resolve().parents[1]
target=root/'assets/farm-plans.json'
data=json.loads(target.read_text(encoding='utf-8-sig'))
wiki=json.loads((root/'.tools/wiki-public-data.json').read_text(encoding='utf-8-sig'))
seed=json.loads((root/'assets/seed.json').read_text(encoding='utf-8-sig'))
areas={a['Name'].lower():a for a in seed['Areas']}
locations={l['id']:areas[l['name'].lower()] for l in wiki['locations'] if l['name'].lower() in areas}
spots={c['SpotId'].split('/',1)[1]:(c['AreaId'],c['SpotId'],c['SpotName']) for c in data['Chances'] if '/' in c['SpotId']}
rules=[];chances=[];special=[]
for fish in wiki['fish']:
    id=str(int(fish['id']));source='https://www.fishao.net/wiki/fish/'+id
    path=root/'.tools/farm-public'/(id+'.html')
    text=path.read_text(encoding='utf-8-sig')
    match=re.search(r'odds:\[(.*?)\]',text)
    if not match:raise ValueError('Missing odds '+id)
    rules.append(dict(FishId=id,HoursUtc=fish['times'],SeasonsUtc=fish['dates'],Source=source))
    if fish.get('collections') or fish.get('fruitCombos'):special.append(id)
    for row in re.findall(r'\{([^{}]*)\}',match.group(1)):
        loc=re.search(r'\bloc:(\d+)',row);bait=re.search(r'\bbait:"([^"]+)"',row);chance=re.search(r'\bchance:([.0-9eE+-]+)',row)
        if not (loc and bait and chance):raise ValueError('Invalid odds '+id)
        area=locations[int(loc.group(1))];prob=float(chance.group(1))
        if not 0<prob<=1:raise ValueError('Invalid probability '+id)
        places=[spots[p] for p in fish['places'] if p in spots and spots[p][0]==area['Id']]
        if any(p not in spots for p in fish['places']):raise ValueError('Unmapped place '+id+' '+str(fish['places']))
        if not places:places=[(area['Id'],area['Id'],area['Name'])]
        for area_id,spot_id,spot_name in places:
            chances.append(dict(FishId=id,AreaId=area_id,SpotId=spot_id,SpotName=spot_name,Category=bait.group(1),Probability=prob,Source=source))
data.update(ObservedUtc=datetime.datetime.now(datetime.timezone.utc).isoformat(),Fish=rules,Chances=chances,SpecialUnlockFish=special)
target.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps(dict(species=len(rules),chances=len(chances),special=len(special))))
