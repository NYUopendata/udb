"""教16 Gate4：正式 SELECT schema/參照與隔離庫逐項相等驗證。"""
import json
from bootstrap_gate4 import ALLOWED, authority, isolated, TABLE, digest
from replay_gate4 import DB, DOC

def inspect(database):
    assert database in ALLOWED
    db=isolated(database); q=db.cursor(as_dict=True)
    q.execute(f'''SELECT c.column_id,c.name,t.name AS type_name,c.max_length,
              c.is_nullable,c.is_identity,c.collation_name FROM sys.columns c
              JOIN sys.types t ON t.user_type_id=c.user_type_id
              WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id''')
    columns=q.fetchall()
    q.execute(f'''SELECT i.name,i.is_unique,i.is_primary_key,ic.key_ordinal,
              c.name AS column_name FROM sys.indexes i
              JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id
              JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
              WHERE i.object_id=OBJECT_ID('dbo.{TABLE}') AND ic.key_ordinal>0
              ORDER BY i.name,ic.key_ordinal''')
    indexes=q.fetchall()
    q.execute('SELECT UNIVERSITY_KEY,UNIVERSITY_ID,UNIVERSITY_NAME,ACTIVE,IS_OLD FROM dbo.SYS_B_UNIVERSITY')
    refs=q.fetchall()
    db.close()
    return columns,indexes,refs

def main():
    cols,idx,unique,formal_refs,formal_existing=authority()
    # Name differs by design; semantic index attributes and ordered key list must match.
    fidx=[{k:v for k,v in x.items() if k!='name'} for x in idx]
    report={'schema':'teacher16.gate4.schema.v1','formalAccess':'SELECT only','formalWrites':0,
      'targetColumns':len(cols),'targetMetadataSha256':digest(cols),
      'uniqueColumns':unique,'referenceRows':len(formal_refs),'referenceSha256':digest(formal_refs),
      'formalExistingRows114':len(formal_existing),'databases':[]}
    for dbname in DB.values():
        local_cols,local_idx,refs=inspect(dbname)
        lidx=[{k:v for k,v in x.items() if k!='name'} for x in local_idx]
        assert local_cols==cols,(dbname,'columns')
        assert sorted(lidx,key=str)==sorted(fidx,key=str),(dbname,'indexes')
        assert sorted(refs,key=lambda x:x['UNIVERSITY_KEY'])==sorted(formal_refs,key=lambda x:x['UNIVERSITY_KEY'])
        report['databases'].append({'database':dbname,'columnsEqual':True,'indexesEqualExceptNames':True,
            'referencesEqual':True,'referenceRows':len(refs)})
    (DOC/'evidence/gate4-schema-summary.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n')
    print(json.dumps({'databases':len(report['databases']),'columns':len(cols),
                      'references':len(formal_refs),'formalWrites':0},ensure_ascii=False))
if __name__=='__main__': main()
