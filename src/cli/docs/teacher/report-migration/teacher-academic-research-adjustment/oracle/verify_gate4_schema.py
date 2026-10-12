"""以正式 SELECT metadata 再核對教17六個隔離庫及參照快照。"""
import json
from pathlib import Path

from bootstrap_gate4 import DOC, DB, TABLE, authority, digest, isolated


def main():
    formal_columns, formal_indexes, formal_periods, formal_schools, _ = authority()
    outputs = []
    for name,database in DB.items():
        db = isolated(database)
        try:
            q = db.cursor(as_dict=True)
            q.execute(f'''SELECT c.column_id,c.name,t.name AS type_name,c.max_length,
                         c.is_nullable,c.is_identity,c.collation_name
                         FROM sys.columns c JOIN sys.types t ON t.user_type_id=c.user_type_id
                         WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id''')
            columns = q.fetchall()
            assert columns == formal_columns
            q.execute(f'''SELECT i.is_unique,i.is_primary_key,ic.key_ordinal,c.name AS column_name
                         FROM sys.indexes i JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id
                         JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
                         WHERE i.object_id=OBJECT_ID('dbo.{TABLE}') AND ic.key_ordinal>0
                         ORDER BY i.is_primary_key DESC,ic.key_ordinal''')
            actual_indexes = q.fetchall()
            expected_indexes = [{k:r[k] for k in ('is_unique','is_primary_key','key_ordinal','column_name')}
                                for r in formal_indexes]
            expected_indexes.sort(key=lambda r:(-r['is_primary_key'],r['key_ordinal']))
            assert actual_indexes == expected_indexes
            q.execute('SELECT RPT_MST_KEY,[YEAR],SEMESTER,ACTIVE FROM dbo.SYS_RPT_MST '
                      'ORDER BY [YEAR],SEMESTER,RPT_MST_KEY')
            periods = q.fetchall()
            q.execute('SELECT UNIVERSITY_KEY,UNIVERSITY_ID,UNIVERSITY_NAME,ACTIVE,IS_OLD '
                      'FROM dbo.SYS_B_UNIVERSITY ORDER BY UNIVERSITY_ID,UNIVERSITY_KEY')
            schools = q.fetchall()
            assert sorted(periods,key=lambda r:(r['YEAR'],r['SEMESTER'],r['RPT_MST_KEY'])) == sorted(
                formal_periods,key=lambda r:(r['YEAR'],r['SEMESTER'],r['RPT_MST_KEY']))
            assert schools == sorted(formal_schools,key=lambda r:(r['UNIVERSITY_ID'],r['UNIVERSITY_KEY']))
            outputs.append({'case':name,'database':database,'columns':len(columns),
                'columnMetadataSha256':digest(columns),'indexColumns':len(actual_indexes),
                'periodRows':len(periods),'schoolReferenceRows':len(schools),
                'periodsMatchFormal':True,'schoolsMatchFormal':True,'columnSchemaMatchesFormal':True,
                'uniqueIndexColumnsMatchFormal':True})
        finally:
            db.close()
    result = {'schema':'teacher17.gate4.schema-verify.v1','formalAccess':'SELECT only',
              'formalWrites':0,'formalColumnMetadataSha256':digest(formal_columns),
              'formalPeriodSha256':digest(formal_periods),
              'formalSchoolReferenceSha256':digest(formal_schools),
              'cases':outputs}
    out = DOC/'evidence/gate4-schema-comparison.json'
    out.write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n')
    print(json.dumps({'databases':len(outputs),'columns':len(formal_columns),
        'periods':len(formal_periods),'schools':len(formal_schools),'mismatches':0},ensure_ascii=False))


if __name__ == '__main__': main()
