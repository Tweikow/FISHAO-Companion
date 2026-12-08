import json,sqlite3,hashlib,os
from pathlib import Path
base=Path.cwd(); profile=Path('C:/Users/remyd/AppData/Local/FishaoCompanion'); out=base/'TestResults/phase6'
def digest(p): return hashlib.file_digest(p.open('rb'),'sha256').hexdigest()
def read(p):
 c=sqlite3.connect(p.resolve().as_uri()+'?mode=ro&immutable=1',uri=True)
 try:
  return {'schema':c.execute('select max(Version) from DatabaseMigrations').fetchone()[0],'integrity':list(c.execute('pragma integrity_check')),'foreignKeys':list(c.execute('pragma foreign_key_check')),'tables':c.execute("select count(*) from sqlite_master where type='table' and name not like 'sqlite_%'").fetchone()[0]}
 finally:c.close()
rows=[]
for m in json.loads((base/'.tools/phase0-personal-snapshot/existing-backup-copies.json').read_text(encoding='utf-8-sig')):
 p=base/'.tools/phase0-personal-snapshot/existing-backups'/m['name']; h=digest(p) if p.exists() else None
 rows.append({'name':m['name'],'exists':p.exists(),'hashMatches':h==m['sha256'],**(read(p) if p.exists() else {})})
(out/'protected-copies.json').write_text(json.dumps({'count':len(rows),'success':len(rows)==42 and all(r['hashMatches'] and r['integrity']==[('ok',)] and not r['foreignKeys'] for r in rows),'copies':rows},indent=2),encoding='utf-8')
p=profile/'companion.db'; wal=Path(str(p)+'-wal'); r={'readOnly':True,'profile':str(profile),'databaseSha256':digest(p),'walPresent':wal.exists(),'database':read(p) if not wal.exists() else 'Not read with immutable mode: live WAL','settingsVersion':'No single settings version; versioned keys'}
if not wal.exists():
 c=sqlite3.connect(p.as_uri()+'?mode=ro&immutable=1',uri=True)
 r['settingsKeys']=[x[0] for x in c.execute('select Key from Settings order by Key')];r['counts']={t:c.execute('select count(*) from '+t).fetchone()[0] for t in ['Catches','Sales','Sessions','Settings','Prices']};c.close()
r['backups']=[{'name':b.name,'sha256':digest(b),**read(b)} for b in sorted((profile/'backups').glob('*.db'))]
r['profileDirectories']=[str(x) for x in profile.parent.glob('*Fishao*') if x.is_dir()]
(out/'personal-readonly.json').write_text(json.dumps(r,indent=2),encoding='utf-8');print(json.dumps({'protectedCopies':len(rows),'protectedUnchanged':all(x['hashMatches'] for x in rows),'personalSchema':r['database'],'personalBackupCount':len(r['backups']),'personalCounts':r.get('counts')}))
