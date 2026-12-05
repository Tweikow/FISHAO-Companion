"""Read-only source audit; all output and SQLite backup writes stay under --output.

No Store constructor, migration, restoration, cleanup or game input is invoked.
Reports are private and must stay in an ignored directory.
"""
import argparse
import hashlib
import json
import shutil
import sqlite3
import time
from pathlib import Path


def ro(path):
    return sqlite3.connect(path.resolve().as_uri() + '?mode=ro', uri=True)


def verify(path):
    with ro(path) as db:
        return {
            'integrity': [r[0] for r in db.execute('pragma integrity_check')],
            'foreign_keys': list(db.execute('pragma foreign_key_check')),
            'schema_version': db.execute('select max(Version) from DatabaseMigrations').fetchone()[0],
        }


def digest(path):
    with path.open('rb') as f:
        return hashlib.file_digest(f, 'sha256').hexdigest()


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--profile', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    src, out = args.profile.resolve(), args.output.resolve()
    if out == src or src in out.parents:
        raise ValueError('Output must be outside the source profile')
    out.mkdir(parents=True, exist_ok=False)
    t = time.perf_counter()
    with ro(src / 'companion.db') as source, sqlite3.connect(out / 'companion.db') as target:
        source.backup(target)
    elapsed = (time.perf_counter() - t) * 1000
    result = {'source_read_only': True, 'backup_ms': elapsed,
              'backup_bytes': (out / 'companion.db').stat().st_size,
              'backup_sha256': digest(out / 'companion.db'),
              'verification': verify(out / 'companion.db')}
    with ro(out / 'companion.db') as db:
        schema = list(db.execute("select type,name,sql from sqlite_master where name not like 'sqlite_%' order by type,name"))
        result['schema'] = schema
        tables = [r[1] for r in schema if r[0] == 'table']
        result['counts'] = {name: db.execute('select count(*) from "' + name.replace('"', '""') + '"').fetchone()[0] for name in tables}
        result['settings_count'] = db.execute('select count(*) from Settings').fetchone()[0]
        result['settings_sha256'] = hashlib.sha256(json.dumps(list(db.execute('select Key,Json from Settings order by Key'))).encode()).hexdigest()
        result['journal_mode'] = db.execute('pragma journal_mode').fetchone()[0]
        samples = []
        for _ in range(25):
            t = time.perf_counter()
            db.execute('select Json from Catches where Held=1').fetchall()
            samples.append((time.perf_counter() - t) * 1000)
        result['sqlite_held_query_ms'] = samples
    backups = []
    for path in sorted((src / 'backups').glob('*.db')):
        t = time.perf_counter()
        row = {'name': path.name, 'bytes': path.stat().st_size, 'sha256': digest(path)}
        try:
            row.update(verify(path))
        except Exception as error:
            row['error'] = str(error)
        row['verify_ms'] = (time.perf_counter() - t) * 1000
        backups.append(row)
    result['existing_backups'] = backups
    # Files outside SQLite are copied separately; no global atomicity is claimed.
    private = []
    for folder in ('capture-pending', 'sale-review', 'rejected-panels'):
        for path in sorted((src / folder).rglob('*')):
            if not path.is_file() or path.is_symlink():
                continue
            relative = path.relative_to(src)
            target = out / relative
            target.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(path, target)
            equal = digest(path) == digest(target)
            private.append({'file': str(relative), 'bytes': target.stat().st_size, 'hash_equal': equal})
    result['private_file_copies'] = private
    result['external_files_atomic_with_database'] = False
    (out / 'audit.json').write_text(json.dumps(result, indent=2), encoding='utf-8')
    print(json.dumps({k: result[k] for k in ('backup_ms', 'backup_bytes', 'verification', 'counts', 'settings_count')}))
    print(json.dumps({'existing_backups': len(backups), 'all_integrity_ok': all(b.get('integrity') == ['ok'] and b.get('foreign_keys') == [] for b in backups), 'private_files': len(private)}))


if __name__ == '__main__':
    main()
