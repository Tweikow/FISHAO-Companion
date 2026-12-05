"""Exercise the proposed schema on an isolated copy, never on a personal database."""
import argparse
import json
import shutil
import sqlite3
from pathlib import Path

p = argparse.ArgumentParser()
p.add_argument('--snapshot', type=Path, required=True)
p.add_argument('--output', type=Path, required=True)
a = p.parse_args()
out = a.output.resolve()
out.mkdir(parents=True, exist_ok=False)
dbpath = out / 'proposal-test.db'
shutil.copy2(a.snapshot, dbpath)
db = sqlite3.connect(dbpath)
db.execute('pragma foreign_keys=on')
ddl = Path(__file__).resolve().parents[1] / 'docs/sql/PHASE1_PROPOSED.sql'
db.executescript('BEGIN IMMEDIATE;\n' + ddl.read_text(encoding='utf-8') + '\nCOMMIT;')
checks = []


def reject(name, sql):
    db.execute('SAVEPOINT probe')
    try:
        db.execute(sql)
    except sqlite3.IntegrityError:
        checks.append(name)
    else:
        raise AssertionError('Expected rejection: ' + name)
    finally:
        db.execute('ROLLBACK TO probe')
        db.execute('RELEASE probe')


fish = db.execute('select Id from Fish limit 1').fetchone()[0]
now = '2026-12-05T00:00:00.0000000Z'
db.execute('insert into EvidenceSources values(?,?,?,?,?)', ('e', 'Manual', now, 'isolated-test', '{}'))
for key, kind in [('sync', 'Sync'), ('sale', 'Sale'), ('undo', 'Compensation'), ('expense', 'Expense')]:
    db.execute('insert into BusinessEvents(Id,IdempotencyKey,Kind,EffectiveUtc,RecordedUtc,EvidenceId) values(?,?,?,?,?,?)', (key, key, kind, now, now, 'e'))
db.execute('insert into StockMovements values(?,?,?,?,?,NULL)', ('m', 'sync', fish, 'Normal', -2))
db.execute('insert into StockMovements values(?,?,?,?,?,?)', ('u', 'undo', fish, 'Normal', 2, 'm'))
checks.append('exact_compensation_accepted')
reject('event_replay', f"insert into BusinessEvents(Id,IdempotencyKey,Kind,EffectiveUtc,RecordedUtc,EvidenceId) values('duplicate','sync','Sync','{now}','{now}','e')")
reject('unknown_fish', "insert into StockMovements values('missing','sale','nonexistent','Normal',-1,NULL)")
reject('unknown_variant', f"insert into StockMovements values('variant','sale','{fish}','Unknown',-1,NULL)")
reject('zero_movement', f"insert into StockMovements values('zero','sale','{fish}','Normal',0,NULL)")
reject('wrong_compensation', f"insert into StockMovements values('wrong','sale','{fish}','Normal',3,'u')")
reject('second_compensation', f"insert into StockMovements values('twice','expense','{fish}','Normal',2,'m')")
reject('immutable_movement_update', "update StockMovements set Delta=4 where Id='u'")
reject('immutable_movement_delete', "delete from StockMovements where Id='u'")
reject('immutable_event', "update BusinessEvents set Kind='Income' where Id='sync'")
reject('no_sync_revenue', "insert into FinancialTransactions values('fake','sync','0','FB','In','Sale',5,'Known',NULL)")
reject('unknown_is_not_zero', "insert into FinancialTransactions values('unknown','sale','0','FB','In','Sale',0,'Unknown',NULL)")
reject('negative_amount', "insert into FinancialTransactions values('negative','sale','0','FB','In','Sale',-5,'Known',NULL)")
reject('unsupported_currency', "insert into FinancialTransactions values('currency','sale','0','EUR','In','Sale',5,'Known',NULL)")
db.execute("insert into FinancialTransactions values('unknown','sale','0','FB','In','Sale',NULL,'Unknown',NULL)")
checks.append('unknown_amount_nullable')
db.execute("insert into FinancialTransactions values('fc','expense','0','FC','Out','Energy',2,'Known',NULL)")
checks.append('fc_separate_from_fb')
reject('finance_replay', "insert into FinancialTransactions values('dup','expense','0','FC','Out','Energy',2,'Known',NULL)")
reject('finance_immutable', "delete from FinancialTransactions where Id='fc'")
reject('no_implicit_retention', "insert into BackupRetentionPolicy(ProfileKey,Enabled) values('p',1)")
reject('unverified_backup_not_valid', f"insert into BackupArtifacts values('b','test.db','p','{now}','test','1.0.51',1,1,'{'0'*64}','Valid',NULL,1,'[]')")
db.execute('insert into BackupArtifacts values(?,?,?,?,?,?,?,?,?,?,?,?,?)', ('b','test.db','p',now,'test','1.0.51',1,1,'0'*64,'Valid',now,1,'[]'))
epoch=db.execute('select Epoch from InventoryRevision').fetchone()[0]
db.execute('insert into SyncOperations values(?,?,?,?,?,?,?,?,?)', ('o','sync',now,'Complete',2,'Draft',0,epoch,'b'))
db.execute('insert into SyncPages values(?,?,?,?,?)', ('o',1,now,1,'e'))
db.execute("update SyncOperations set Status='Validated' where Id='o'")
reject('missing_page', "update SyncOperations set Status='Applied' where Id='o'")
db.execute('insert into SyncPages values(?,?,?,?,?)', ('o',2,now,1,'e'))
db.execute("update InventoryRevision set Revision=1")
reject('stale_revision', "update SyncOperations set Status='Applied' where Id='o'")
db.execute("update SyncOperations set BasisRevision=1 where Id='o'")
db.execute("update SyncOperations set BasisEpoch='stale-profile' where Id='o'")
reject('stale_profile_epoch', "update SyncOperations set Status='Applied' where Id='o'")
db.execute("update SyncOperations set BasisEpoch=? where Id='o'",(epoch,))
db.execute("update SyncOperations set Status='Applied' where Id='o'")
checks.append('complete_fresh_sync_accepted')
reject('applied_insert_bypass', f"insert into SyncOperations values('bypass',NULL,'{now}','Complete',1,'Applied',0,'{epoch}','b')")
assert db.execute('pragma integrity_check').fetchall() == [('ok',)]
assert db.execute('pragma foreign_key_check').fetchall() == []
assert db.execute('select max(Version) from DatabaseMigrations').fetchone()[0] == 1
db.commit()
# DDL rollback demonstrated in another fresh copy with a failure in the same transaction.
rollback = out / 'rollback-test.db'
shutil.copy2(a.snapshot, rollback)
with sqlite3.connect(rollback) as other:
    try:
        other.executescript('BEGIN IMMEDIATE;\n' + ddl.read_text(encoding='utf-8') + '\nSELECT * FROM DeliberatelyMissingTable; COMMIT;')
    except sqlite3.OperationalError:
        other.rollback()
    assert other.execute("select count(*) from sqlite_master where name='BusinessEvents'").fetchone()[0] == 0
checks.append('ddl_failure_rolls_back')
(out / 'results.json').write_text(json.dumps({'success': True, 'isolated_copy_only': True, 'checks': checks, 'count': len(checks)}, indent=2), encoding='utf-8')
print(json.dumps({'success': True, 'count': len(checks)}))
