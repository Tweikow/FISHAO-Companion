"""Build PRIVATE structured OCR replays from local diagnostic reports (not image or transaction replays).
Usage: python tools/build-sale-replay-corpus.py <project root> <private output.json>
Never add its output to source control or a release package.
"""
import hashlib
import json
import re
import sys
from pathlib import Path

root, output = map(Path, sys.argv[1:])
seed = json.loads((root / 'assets/seed.json').read_text(encoding='utf-8-sig'))
fish = seed.get('Fish', seed.get('fish'))
cases, seen = [], set()
files = sorted(set((root / 'TestResults').glob('*sale*.json')) | set((root / 'TestResults').glob('*sales*.json')))
for path in files:
    try:
        data = json.loads(path.read_text(encoding='utf-8-sig'))
    except (ValueError, OSError):
        continue
    if not isinstance(data, dict):
        continue
    for image in data.get('Images', []):
        passes = {p['Pass']: p['Words'] for p in image.get('Passes', [])}
        if not passes.get('Raw'):
            continue
        key = lambda text: re.sub('[^a-z0-9]', '', text.lower())
        header = next((line for words in [passes['Raw'], passes.get('Gold', [])] for line in words
                       if key(' '.join(w['Text'] for w in line)).startswith('johnsbidsfortoday')), None)
        if not header:
            continue
        expected = image.get('Screen', {})
        if path.name == 'sale151-baseline.json':
            f = next(f for f in fish if f['Name'] == 'Longhorn Cowfish')
            expected = dict(Kind='Success', Rows=[], SuccessFishId=f['Id'], SuccessVariant='Normal')
        if expected.get('Kind') not in ['Success', 'List', 'Quantity']:
            continue
        buttons = [dict(Box=r['Sell'], UnitPrice=r.get('UnitPrice')) for r in expected.get('Rows', [])]
        lines = [l for l in passes['Raw'] if not key(' '.join(w['Text'] for w in l)).startswith('johnsbidsfortoday')] + [header]
        signature = hashlib.sha256(json.dumps([lines, buttons], sort_keys=True).encode()).hexdigest()
        if signature in seen:
            continue
        seen.add(signature)
        cases.append(dict(Name=path.name + '/' + image.get('File', ''), Lines=lines, Buttons=buttons, Expected=expected))
output.write_text(json.dumps(dict(Fish=fish, Cases=cases), ensure_ascii=False, indent=2), encoding='utf-8')
print(f'{len(cases)} distinct structured OCR cases; no newly observed real sales')
