"""Read-only PostgreSQL snapshot to a new isolated SQL Express database."""
from pathlib import Path
import argparse,datetime,os,re,json
import pyodbc,hashlib
root=Path(__file__).resolve().parent
schema=json.loads((root/'schema.json').read_text())
def connect(name):
 return pyodbc.connect(r'DRIVER={ODBC Driver 17 for SQL Server};SERVER=.\SQLEXPRESS;Trusted_Connection=yes;DATABASE='+name,autocommit=True)
def check(db):
 cur=db.cursor()
 actual={(row[0],row[1]) for row in cur.execute("SELECT TABLE_NAME,COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA='dbo' AND TABLE_NAME!='__EFMigrationsHistory'")}
 expected={(t,c) for t,info in schema['tables'].items() for c in info['columns']}
 expected.update({('human_inspection_reviews','checklist_json'),('users','department'),('users','duty_station'),('work_evidence','file_content'),('work_evidence','preview_content'),('contract_documents','document_content')})
 if expected!=actual:raise RuntimeError(str(expected^actual))
 def require(label,expected,found):
  if expected!=found:raise ValueError((label,expected^found))
 fk={tuple(row) for row in cur.execute("""SELECT OBJECT_NAME(parent_object_id),COL_NAME(parent_object_id,parent_column_id),
 OBJECT_NAME(referenced_object_id),COL_NAME(referenced_object_id,referenced_column_id) FROM sys.foreign_key_columns""")}
 require('foreign keys',{tuple(x[:4]) for x in schema['foreignKeys']},fk)
 require('sequences',set(schema['sequences']),{r[0] for r in cur.execute('SELECT name FROM sys.sequences')})
 require('checks',{(t,n) for n,t,_ in schema['checks']},{tuple(r) for r in cur.execute('SELECT OBJECT_NAME(parent_object_id),name FROM sys.check_constraints')})
 if cur.execute('SELECT COUNT(*) FROM sys.foreign_keys WHERE is_disabled=1 OR is_not_trusted=1').fetchval() or cur.execute('SELECT COUNT(*) FROM sys.check_constraints WHERE is_disabled=1 OR is_not_trusted=1').fetchval():
  raise ValueError('Untrusted constraints')
 indexes={}
 primary={}
 unique=set()
 for t,n,pk,u,col,desc in cur.execute("""SELECT OBJECT_NAME(i.object_id),i.name,i.is_primary_key,i.is_unique,
 COL_NAME(i.object_id,c.column_id),c.is_descending_key FROM sys.indexes i
 JOIN sys.index_columns c ON c.index_id=i.index_id AND c.object_id=i.object_id
 JOIN sys.tables t ON t.object_id=i.object_id WHERE t.is_ms_shipped=0 AND i.is_disabled=0 AND c.key_ordinal>0 AND OBJECT_NAME(i.object_id)!='__EFMigrationsHistory' ORDER BY c.key_ordinal"""):
  if pk:primary.setdefault(t,[]).append(col)
  else:
   indexes.setdefault((t,n),[]).append(col+(' DESC' if desc else ''))
   if u:unique.add((t,n))
 require('primary keys',{(t,tuple(d['keys'])) for t,d in schema['tables'].items()},{(t,tuple(keys)) for t,keys in primary.items()})
 require('unique indexes',{(t,n) for n,t,_ in schema['unique']},unique)
 for n,t,cols in schema['indexes']+schema['unique']:
  if indexes.get((t,n))!=[x.strip() for x in cols.split(',')]:raise ValueError((t,n,cols,indexes.get((t,n))))
 print('SQL Server schema verified:',len(schema['tables']),'tables,',len(actual),'columns,',len(schema['foreignKeys']),'foreign keys,',len(schema['indexes']),'named indexes,',len(schema['unique']),'unique indexes,',len(schema['checks']),'checks,',len(schema['sequences']),'sequences')
def create_structure(dest):
 sql=(root/'schema.sql').read_text(encoding='utf-8-sig')
 ddl=sql[:sql.index('INSERT INTO system_metadata')]+sql[sql.index('INSERT INTO [__EFMigrationsHistory]'):]
 ddl=ddl.replace('BEGIN TRANSACTION;','').replace('COMMIT;','')
 if re.search(r'(?i)INSERT\s+INTO\s+(?!\[__EFMigrationsHistory\])',ddl):
  raise RuntimeError('Unexpected seed data in transfer DDL')
 cur=dest.cursor()
 for batch in re.split(r'(?im)^\s*GO\s*$',ddl):
  if batch.strip():cur.execute(batch)
 check(dest)
 return cur

def verify_plan():
 # Isolated empty database, never connected to a source or a live application database.
 name='InfraPulse_Migrated_Rehearsal_20261214'
 master=connect('master')
 if master.execute('SELECT DB_ID(?)',name).fetchval() is None:
  master.execute('CREATE DATABASE ['+name+']')
 master.close()
 dest=connect(name)
 if dest.execute('SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped=0').fetchval():
  raise RuntimeError('Rehearsal database must be empty')
 dest.autocommit=False
 try:
  cur=create_structure(dest)
  for table,info in schema['tables'].items():
   keys=','.join(f'[{c}]' for c in info['columns'])
   cur.execute(f'SELECT TOP (0) {keys} FROM dbo.[{table}]')
   if cur.execute(f'SELECT COUNT_BIG(*) FROM dbo.[{table}]').fetchval():raise RuntimeError('Unexpected rows')
  print('Validated all source column projections. No seed rows or source database.')
 finally:
  dest.rollback()
  if dest.execute('SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped=0').fetchval():raise RuntimeError('DDL rollback failed')
  dest.close()
 print('Rehearsal rolled back, zero application tables remaining.')

def media(folder,key,checksum=None):
 if not folder or not key:raise ValueError('Supply a local export of the referenced media files')
 base=Path(folder).resolve(strict=True)
 relative=Path(key)
 if relative.is_absolute() or relative.drive or '..' in relative.parts:raise ValueError('Invalid storage path')
 path=(base/relative).resolve(strict=True)
 if not path.is_relative_to(base):raise ValueError('Storage key outside export directory')
 data=path.read_bytes()
 if checksum and hashlib.sha256(data).hexdigest()!=checksum.lower():raise ValueError('Media hash mismatch')
 return data

def run(name):
 import psycopg
 if not re.fullmatch(r'InfraPulse_Import_[A-Za-z0-9_]{1,50}',name):raise ValueError('Use a fresh database name starting with InfraPulse_Import_')
 with psycopg.connect(os.environ['INFRAPULSE_PG_DSN'],options='-c default_transaction_read_only=on -c timezone=UTC') as source:
  source.execute('SET TRANSACTION ISOLATION LEVEL REPEATABLE READ, READ ONLY')
  for t,info in schema['tables'].items():
   cols={x[0] for x in source.execute("SELECT column_name FROM information_schema.columns WHERE table_schema='public' AND table_name=%s",(t,))}
   if cols!=set(info['columns']): raise RuntimeError('Source schema mismatch for '+t)
  master=connect('master')
  if master.execute('SELECT DB_ID(?)',name).fetchval() is not None:raise RuntimeError('Target already exists. Refusing to write.')
  master.execute('CREATE DATABASE ['+name+']')
  master.close()
  dest=connect(name)

  dest.autocommit=False
  try:
   cur=create_structure(dest)
   for table in schema['tables']:cur.execute(f'ALTER TABLE dbo.[{table}] NOCHECK CONSTRAINT ALL')
   for table,info in schema['tables'].items():
    cols=info['columns']
    keys=','.join(f'[{key}]' for key in cols)
    quoted=','.join(f'"{key}"' for key in cols)
    identity=any(c[0].endswith('SERIAL') for c in cols.values())
    if identity:cur.execute(f'SET IDENTITY_INSERT dbo.[{table}] ON')
    count=0
    with source.cursor(name='scan_'+table) as reader:
     reader.execute(f'SELECT {quoted} FROM public."{table}"')
     for row in reader:
      vals=tuple(v.isoformat(timespec='microseconds') if isinstance(v,datetime.datetime) else v for v in row)
      cur.execute(f'INSERT INTO dbo.[{table}] ({keys}) VALUES ('+','.join('?' for v in row)+')',vals)
      if table in ('work_evidence','contract_documents'):
       rec=dict(zip(cols,row))
       if table=='work_evidence':
        data=media(os.getenv('INFRAPULSE_EVIDENCE_EXPORT'),rec['storage_key'],rec['checksum_sha256'])
        preview=media(os.getenv('INFRAPULSE_EVIDENCE_EXPORT'),rec['preview_storage_key']) if rec['preview_storage_key'] else None
        cur.execute("UPDATE dbo.work_evidence SET file_content=?,preview_content=?,storage_provider='SQL_SERVER' WHERE id=?",data,preview,rec['id'])
       else:
        data=media(os.getenv('INFRAPULSE_DOCUMENT_EXPORT'),rec['storage_path'],rec['sha256_hash'])
        cur.execute("UPDATE dbo.contract_documents SET document_content=? WHERE id=?",data,rec['id'])
      count+=1
    if identity:cur.execute(f'SET IDENTITY_INSERT dbo.[{table}] OFF')
    if cur.execute(f'SELECT COUNT_BIG(*) FROM dbo.[{table}]').fetchval()!=count:raise RuntimeError('Row count mismatch '+table)
    print(table,count)
   # SERIAL identities have their own PostgreSQL sequences, independent of the named code generators.
   for table,info in schema['tables'].items():
    for col,details in info['columns'].items():
     if not details[0].endswith("SERIAL"):continue
     serial=source.execute("SELECT pg_get_serial_sequence(%s,%s)",("public."+table,col)).fetchone()[0]
     if not serial:raise ValueError("Missing serial sequence for "+table)
     seqname=source.execute("SELECT relname FROM pg_class WHERE oid=%s::regclass",(serial,)).fetchone()[0]
     last,called=source.execute(psycopg.sql.SQL('SELECT last_value,is_called FROM {}').format(psycopg.sql.Identifier("public",seqname))).fetchone()
     populated=cur.execute(f'SELECT COUNT_BIG(*) FROM dbo.[{table}]').fetchval()
     # Empty new tables use the reseed value directly. Populated tables increment first.
     seed=int(last)+int(called)-int(bool(populated))
     cur.execute(f"DBCC CHECKIDENT ('dbo.[{table}]', RESEED, {seed}) WITH NO_INFOMSGS")
   for seq in schema['sequences']:
    last,called=source.execute(f'SELECT last_value,is_called FROM public."{seq}"').fetchone()
    cur.execute(f'ALTER SEQUENCE dbo.[{seq}] RESTART WITH {int(last)+int(called)}')
   for table in schema['tables']:cur.execute(f'ALTER TABLE dbo.[{table}] WITH CHECK CHECK CONSTRAINT ALL')
   check(dest)
   dest.commit()
  except BaseException:
   dest.rollback()
   raise
  finally:dest.close()
if __name__=='__main__':
 p=argparse.ArgumentParser()
 p.add_argument('--target')
 p.add_argument('--verify-plan',action='store_true')
 p.add_argument('--approved-transfer',action='store_true')
 args=p.parse_args()
 if args.verify_plan:verify_plan()
 elif args.target and args.approved_transfer:run(args.target)
 elif args.target:p.error('Historical transfer requires explicit user approval')
 else:check(connect('InfraPulse_Migrated_20261214'))