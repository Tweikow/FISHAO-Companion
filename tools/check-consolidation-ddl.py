"""Additional isolated SQL prototypes. This does not integrate a journal in Store."""
import argparse
import hashlib
import json
import sqlite3
import subprocess
import sys
import threading
from pathlib import Path

p=argparse.ArgumentParser()
p.add_argument('--snapshot',type=Path,required=True)
p.add_argument('--output',type=Path,required=True)
a=p.parse_args()
subprocess.run([sys.executable,str(Path(__file__).with_name('check-phase0-ddl.py')),'--snapshot',str(a.snapshot),'--output',str(a.output)],check=True)
path=a.output/'proposal-test.db'
db=sqlite3.connect(path);db.execute('pragma foreign_keys=on')
tables=[r[0] for r in db.execute("select name from sqlite_master where type='table'") if r[0] in ('Fish','Areas','Gear','Prices','PriceCorrections','Sessions','Catches','Attempts','Sales','Settings','Alerts','Notifications','SyncLogs','DatabaseMigrations')]
def historical_hash():
    return {t:hashlib.sha256(json.dumps(db.execute('select * from '+t+' order by rowid').fetchall()).encode()).hexdigest() for t in tables}
before=historical_hash();checks=[]
def reject(name,sql):
    db.execute('savepoint test')
    try:db.execute(sql)
    except sqlite3.IntegrityError:checks.append(name)
    else:raise AssertionError(name)
    finally:db.execute('rollback to test');db.execute('release test')

fish=db.execute('select Id from Fish limit 1').fetchone()[0]
sessions=[r[0] for r in db.execute('select Id from Sessions limit 2')]
reject('sale_cannot_add_stock',f"insert into StockMovements values('bad-sale','sale','{fish}','Normal',1,NULL)")
reject('expense_cannot_change_stock',f"insert into StockMovements values('bad-expense','expense','{fish}','Normal',-1,NULL)")
reject('compensation_requires_original',f"insert into StockMovements values('bad-comp','undo','{fish}','Normal',1,NULL)")
reject('invalid_sync_transition',"update SyncOperations set Status='Draft' where Id='o'")
reject('unknown_cannot_be_allocated',f"insert into FinancialAllocations values('unknown','{sessions[0]}',0)")
db.execute('insert into FinancialAllocations values(?,?,?)',('fc',sessions[0],1))
db.execute('insert into FinancialAllocations values(?,?,?)',('fc',sessions[1],1))
reject('allocation_update_cannot_exceed_amount',"update FinancialAllocations set Amount=2 where TransactionId='fc'")
db.commit()

# Five legacy per-unit rows and one future lot must produce one income.
db.execute('savepoint finance_fixture')
now='2026-12-05T00:00:00.0000000Z'
for i in range(5):
    cid=f'ledger-c{i}';sid=f'ledger-s{i}'
    catch={'Id':cid,'SessionId':sessions[0],'FishId':fish,'Variant':'Normal','Held':False,'Utc':now,'Cost':0,'Area':'Unknown','Bait':'Unknown','Origin':'Manual'}
    sale={'Id':sid,'CatchId':cid,'Revenue':10,'RevenueKnown':True,'Utc':now,'Kind':'Fixture','ObservationId':'lot-five'}
    db.execute('insert into Catches values(?,?,?,?,?)',(cid,sessions[0],fish,0,json.dumps(catch)))
    db.execute('insert into Sales values(?,?,?)',(sid,cid,json.dumps(sale)))
db.execute('insert into BusinessEvents(Id,IdempotencyKey,Kind,EffectiveUtc,RecordedUtc,EvidenceId,SaleObservationId) values(?,?,?,?,?,?,?)',('ledger-sale','ledger-sale','Sale',now,now,'e','lot-five'))
db.execute("insert into FinancialTransactions values('ledger-flow','ledger-sale','0','FB','In','Sale',50,'Known',NULL)")
legacy="SELECT COALESCE(SUM(json_extract(s.Json,'$.Revenue')),0) FROM Sales s WHERE s.Id LIKE 'ledger-%' AND NOT EXISTS(SELECT 1 FROM BusinessEvents e WHERE e.SaleObservationId=json_extract(s.Json,'$.ObservationId'))"
canonical=db.execute(legacy).fetchone()[0]+db.execute("select sum(Amount) from FinancialTransactions where Id='ledger-flow'").fetchone()[0]
assert canonical==50;checks.append('five_units_one_lot_counted_once')
db.execute('insert into BusinessEvents(Id,IdempotencyKey,Kind,EffectiveUtc,RecordedUtc,EvidenceId) values(?,?,?,?,?,?)',('ledger-undo','ledger-undo','Compensation',now,now,'e'))
db.execute("insert into FinancialTransactions values('ledger-reverse','ledger-undo','0','FB','Out','Compensation',50,'Known','ledger-flow')")
assert db.execute("select sum(case Direction when 'In' then Amount else -Amount end) from FinancialTransactions where Id like 'ledger-%'").fetchone()[0]==0
assert db.execute("select count(*) from Sales where Id like 'ledger-%'").fetchone()[0]==5
checks.append('counter_entry_keeps_original_sales_without_income')
reject('double_financial_compensation',"insert into FinancialTransactions values('ledger-repeat','ledger-undo','1','FB','Out','Compensation',50,'Known','ledger-flow')")
db.execute('rollback to finance_fixture');db.execute('release finance_fixture');db.commit()

# Prototype: stock, outbox event, movement, cash flow and revision in ONE transaction.
catch_id=db.execute('select Id from Catches where Held=1 limit 1').fetchone()[0]
expected_epoch=db.execute('select Epoch from InventoryRevision').fetchone()[0]
def write(connection,key,expected,fault=None):
    try:
        connection.execute('begin immediate')
        if connection.execute('select 1 from BusinessEvents where IdempotencyKey=?',(key,)).fetchone():connection.rollback();return 'replay'
        if connection.execute('select Revision from InventoryRevision').fetchone()[0]!=expected:connection.rollback();return 'stale'
        if connection.execute('select Epoch from InventoryRevision').fetchone()[0]!=expected_epoch:connection.rollback();return 'stale-epoch'
        row=connection.execute('select Json from Catches where Id=? and Held=1',(catch_id,)).fetchone()
        if not row:connection.rollback();return 'stock-changed'
        item=json.loads(row[0]);item['Held']=False
        def step(n):
            if fault==n:raise RuntimeError('simulated interruption')
        connection.execute('insert into BusinessEvents(Id,IdempotencyKey,Kind,EffectiveUtc,RecordedUtc,EvidenceId) values(?,?,?,?,?,?)',(key,key,'Sale',now,now,'e'));step(1)
        connection.execute('update Catches set Held=0,Json=? where Id=?',(json.dumps(item),catch_id));step(2)
        connection.execute('insert into StockMovements values(?,?,?,?,?,NULL)',(key,key,item['FishId'],item['Variant'],-1));step(3)
        connection.execute('insert into FinancialTransactions values(?,?,?,?,?,?,?,?,NULL)',(key,key,'0','FB','In','Sale',None,'Unknown'));step(4)
        connection.execute('update InventoryRevision set Revision=Revision+1');step(5)
        connection.commit();return 'applied'
    except Exception:connection.rollback();raise

revision=db.execute('select Revision from InventoryRevision').fetchone()[0]
for stage in range(1,6):
    try:write(db,'interrupted',revision,stage)
    except RuntimeError:pass
    else:raise AssertionError('missing failure')
    assert historical_hash()==before
    assert db.execute("select count(*) from BusinessEvents where Id='interrupted'").fetchone()[0]==0
    assert db.execute('select Revision from InventoryRevision').fetchone()[0]==revision
    checks.append('rollback_after_step_'+str(stage))

db.execute("update InventoryRevision set Epoch='new-restored-profile'");db.commit()
assert write(db,'old-profile-writer',revision)=='stale-epoch';checks.append('restored_epoch_rejects_old_writer_even_with_same_revision')
db.execute('update InventoryRevision set Epoch=?',(expected_epoch,));db.commit()
concurrency_path=a.output/'concurrency-test.db'
with sqlite3.connect(concurrency_path) as copy:db.backup(copy)
barrier=threading.Barrier(2);results=[]
def worker(key):
    c=sqlite3.connect(concurrency_path,timeout=10);c.execute('pragma foreign_keys=on');barrier.wait();results.append((key,write(c,key,revision)));c.close()
threads=[threading.Thread(target=worker,args=(key,)) for key in ('concurrent-a','concurrent-b')]
for t in threads:t.start()
for t in threads:t.join()
assert sorted(r for _,r in results)==['applied','stale'];checks.append('one_concurrent_writer_rejected_as_stale')
applied=next(k for k,r in results if r=='applied')
with sqlite3.connect(concurrency_path) as concurrent:
    assert write(concurrent,applied,revision)=='replay'
    assert concurrent.execute('pragma foreign_key_check').fetchall()==[]
checks.append('committed_event_replay_no_second_effect')
assert historical_hash()==before;checks.append('all_fourteen_original_tables_preserved')
assert db.execute('pragma integrity_check').fetchall()==[('ok',)]
assert db.execute('pragma foreign_key_check').fetchall()==[]
(a.output/'integration-results.json').write_text(json.dumps({'success':True,'checks':checks,'count':len(checks),'prototype_only':True,'not_a_production_journal':True},indent=2))
print(json.dumps({'success':True,'additional_checks':len(checks)}))
