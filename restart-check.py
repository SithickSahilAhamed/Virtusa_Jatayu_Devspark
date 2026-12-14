"""Run with both migrated APIs stopped. Never evict another user's session."""
from transfer import connect,check,schema,root
import json,datetime,time,pyodbc
pyodbc.pooling=False
names=['InfraPulse_Migrated_20261214','InfraPulse_Migrated_QA_20261214']
def snapshot(name):
 db=connect(name)
 try:
  check(db)
  state={}
  for table,info in schema['tables'].items():
   keys=','.join('['+c+']' for c in info['keys'])
   row=db.execute(f"""SELECT COUNT_BIG(*),CONVERT(varchar(64), HASHBYTES('SHA2_256',
    (SELECT * FROM dbo.[{table}] ORDER BY {keys} FOR JSON PATH, INCLUDE_NULL_VALUES)),2) FROM dbo.[{table}]""").fetchone()
   state[table]={'rows':row[0],'sha256':row[1]}
  return state
 finally:db.close()
def state(master,name):
 return master.execute('SELECT state_desc FROM sys.databases WHERE name=?',name).fetchval()
def run():
 report={}
 master=connect('master')
 master.timeout=30
 master.execute('SET LOCK_TIMEOUT 15000')
 for name in names:
  if state(master,name)!='ONLINE':raise RuntimeError('Database must already be online')
  print('Snapshot',name,flush=True)
  before=snapshot(name)
  if master.execute("SELECT COUNT(*) FROM sys.dm_exec_sessions WHERE database_id=DB_ID(?) AND is_user_process=1",name).fetchval():
   raise RuntimeError('Another database session is connected')
  at=datetime.datetime.now(datetime.timezone.utc).isoformat()
  try:
   master.execute('ALTER DATABASE ['+name+'] SET OFFLINE WITH NO_WAIT')
   offline=state(master,name)
   print(name,offline,flush=True)
   if offline!='OFFLINE':raise RuntimeError('Offline transition failed')
  finally:
   if state(master,name)=='OFFLINE':
    master.execute('ALTER DATABASE ['+name+'] SET ONLINE')
  for _ in range(60):
   if state(master,name)=='ONLINE':break
   time.sleep(1)
  online=state(master,name)
  after=snapshot(name)
  report[name]=dict(atUtc=at,offline=offline,online=online,before=before,after=after,equal=before==after)
  (root/'sql-restart.json').write_text(json.dumps(report,indent=2))
  if before!=after:raise RuntimeError('Row hash or count changed')
  print(name,online,len(after),'table hashes match',sum(r['rows'] for r in before.values()),'rows')
 master.close()
if __name__=='__main__':run()