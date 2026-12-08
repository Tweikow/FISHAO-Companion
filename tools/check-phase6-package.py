"""Verify/extract the explicit portable payload; never read the personal profile."""
import hashlib
import json
import sys
import zipfile
from pathlib import Path

release, archive, target, report = map(Path, sys.argv[1:])
assets = {'seed.json', 'farm-odds.json', 'farm-plans.json', 'fish-images.json', 'guides.json'}
docs = {'README.md', 'USER_GUIDE.md', 'CHANGELOG.md', 'SPECIFICATION.md', 'DATA_SAFETY.md',
        'CAPTURE_QTE.md', 'QTE_RELIABILITY.md', 'CAPTURE_PERFORMANCE.md', 'CAPTURE_READINESS.md',
        'INVENTORY_MARKET.md', 'MARKET_ERGONOMICS.md', 'MARKET_INVENTORY_FARM.md', 'MANUAL_SALES.md',
        'FISHDEX.md', 'FARM_LEVEL.md', 'SALES_QTE_STABILITY.md', 'PHASE4.md', 'PHASE5.md',
        'GUIDE_SOURCES.md', 'PHASE6.md', 'COMPATIBILITY_V1_V2.md', 'import-example.json',
        'ESCAPED_RECOGNITION.md', 'ESCAPED_CONSOLIDATION.md'}
def sha(path):
    with path.open('rb') as stream:
        return hashlib.file_digest(stream, 'sha256').hexdigest()
with zipfile.ZipFile(archive) as z:
    assert z.testzip() is None
    entries = [p for p in z.namelist() if not p.endswith('/')]
    assert len(entries) == len(set(entries))
    for raw in entries:
        p = Path(raw.replace('\\', '/'))
        assert not p.is_absolute() and '..' not in p.parts
        assert (str(p) == 'FishaoCompanion.exe' or len(p.parts) == 2 and
                (p.parts[0] == 'assets' and p.name in assets or
                 p.parts[0] == 'docs' and p.name in docs or
                 p.parts[0] == 'licenses' and p.suffix.lower() in {'.txt', '.md', '.nuspec', '.html', '.htm', ''})), raw
        assert p.suffix.lower() not in {'.db', '.fcp', '.png', '.log', '.pdb', '.key', '.pfx', '.pem'}
    assert not target.exists(), 'Choose a fresh extraction directory'
    z.extractall(target)
    hashes = []
    for raw in entries:
        path = raw.replace('\\', '/')
        expected, actual = sha(release / path), sha(target / path)
        assert expected == actual, path
        hashes.append({'File': path, 'Sha256': actual})
    library = json.loads((target / 'assets/guides.json').read_text(encoding='utf-8-sig'))
    assert len(library['Articles']) == 25 and len(library['Categories']) == 10
report.write_text(json.dumps({'Success': True, 'Entries': len(entries), 'ExactAllowlist': True,
                            'NoPrivatePayload': True, 'AllFilesHashMatched': True, 'Hashes': hashes,
                            'ZipSha256': sha(archive), 'ExecutableSha256': sha(target / 'FishaoCompanion.exe')}, indent=2), encoding='utf-8')
print('ZIP allowlist, all hashes, extraction and 25 guides / 10 categories passed.')
