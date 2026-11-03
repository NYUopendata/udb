"""Reproducible read-only formal/isolated environment and target schema check."""
import json
import subprocess
from datetime import datetime, timezone

from bootstrap_gate4 import DB, CONTAINER, TABLE, authority, digest, formal, isolated


def main():
    formal_columns, formal_indexes, periods, schools, existing, codes = authority()
    item = json.loads(subprocess.check_output(['docker', 'inspect', CONTAINER]))[0]
    query_cols = f"""SELECT c.column_id,c.name,t.name AS type_name,c.max_length,
       c.precision,c.scale,c.is_nullable,c.is_identity,c.collation_name
       FROM sys.columns c JOIN sys.types t ON t.user_type_id=c.user_type_id
       WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id"""
    query_idx = f"""SELECT i.is_unique,i.is_primary_key,ic.key_ordinal,c.name AS column_name
       FROM sys.indexes i JOIN sys.index_columns ic ON ic.object_id=i.object_id
       AND ic.index_id=i.index_id JOIN sys.columns c ON c.object_id=ic.object_id
       AND c.column_id=ic.column_id WHERE i.object_id=OBJECT_ID('dbo.{TABLE}')
       AND ic.key_ordinal>0 ORDER BY i.is_primary_key DESC,ic.key_ordinal"""
    formal_keys = sorted([{k:v for k,v in x.items() if k!='name'} for x in formal_indexes],
                         key=lambda x:(-x['is_primary_key'],x['key_ordinal']))
    f = formal()
    try:
        q=f.cursor();q.execute('SELECT DB_NAME(),@@VERSION');formal_db,formal_version=q.fetchone()
    finally:
        f.rollback();f.close()
    databases={}
    for name, database in DB.items():
        connection=isolated(database)
        try:
            q=connection.cursor(as_dict=True)
            q.execute(query_cols);columns=q.fetchall()
            q.execute(query_idx);indexes=q.fetchall()
            assert columns==formal_columns,(name,'columns')
            assert indexes==formal_keys,(name,'index keys')
            q.execute('SELECT DB_NAME() AS Catalog,@@VERSION AS Version')
            version=q.fetchone()
            databases[name]={'catalog':version['Catalog'],
                'serverVersion':version['Version'].splitlines()[0],
                'targetColumns':len(columns),'columnMetadataSha256':digest(columns),
                'indexKeyMetadataSha256':digest(indexes),'matchesFormal':True}
        finally:
            connection.close()
    return {'schema':'teacher19.gate4.environment-parity.v2',
        'capturedUtc':datetime.now(timezone.utc).isoformat(),
        'formal':{'catalog':formal_db,'access':'SELECT only',
                  'serverVersion':formal_version.splitlines()[0],
                  'targetColumnMetadataSha256':digest(formal_columns),
                  'periodRows':len(periods),'relatedSchoolReferences':len(schools),
                  'existingRows':len(existing),'existingSnapshotSha256':digest(existing),
                  'sourceSchoolCodes':len(codes)},
        'isolated':{'endpoint':'127.0.0.1:14352','container':CONTAINER,
            'containerId':item['Id'][:12],'imageId':item['Image'],
            'databases':databases},'credentialsStored':False,'formalWrites':0}


if __name__=='__main__':
    print(json.dumps(main(),ensure_ascii=False,indent=2))
