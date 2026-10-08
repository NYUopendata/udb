"""Read-only aggregate and sys.* inspection of local 教9 acceptance databases."""
import argparse
import hashlib
import json

import pymssql

from bootstrap_isolated import ALLOWED, DOC, TABLE, local_options
from verify_raw import digest

QUERIES = {
    'columns': '''SELECT c.column_id,c.name,t.name AS type_name,c.max_length,c.precision,
        c.scale,c.is_nullable,c.is_identity,c.collation_name FROM sys.columns c
        JOIN sys.types t ON c.user_type_id=t.user_type_id
        WHERE c.object_id=OBJECT_ID('dbo.MOE_TEACHER_AVG_SALARY') ORDER BY c.column_id''',
    'indexes': '''SELECT i.name,i.index_id,i.is_unique,i.is_primary_key,i.is_unique_constraint,
        i.type_desc,i.has_filter,i.filter_definition,ic.key_ordinal,ic.is_included_column,
        c.name AS column_name FROM sys.indexes i JOIN sys.index_columns ic
        ON ic.object_id=i.object_id AND ic.index_id=i.index_id JOIN sys.columns c
        ON c.object_id=ic.object_id AND c.column_id=ic.column_id
        WHERE i.object_id=OBJECT_ID('dbo.MOE_TEACHER_AVG_SALARY')
        ORDER BY i.index_id,ic.index_column_id''',
    'target': 'SELECT * FROM dbo.MOE_TEACHER_AVG_SALARY ORDER BY RPT_SEQ',
    'sequence': "SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'",
}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--database', choices=sorted(ALLOWED), required=True)
    args = parser.parse_args()
    conn = pymssql.connect(**local_options(), database=args.database)
    cur = conn.cursor(as_dict=True)
    formal = json.loads((DOC / 'formal-schema-readonly-snapshot.json').read_text())
    results = {}
    for key in ('columns', 'indexes'):
        cur.execute(QUERIES[key])
        actual = cur.fetchall()
        expected = formal['queries'][key]['rows']
        assert actual == expected, f'Isolated {key} differs from formal snapshot'
        results[key] = {'count': len(actual), 'matchesFormalSnapshot': True,
                        'digestSha256': digest(actual)}
    cur.execute(QUERIES['target'])
    rows = cur.fetchall()
    cur.execute(QUERIES['sequence'])
    seq = cur.fetchone()['NOW_VALUE']
    conn.close()
    keys = [(r['YEAR'],r['DATA_SOURCE'],r['UNIVERSITY_KEY'],r['OFFICIAL_POST'],
             r['TEACHER_KIND'],r['CONTRACT_RANK']) for r in rows]
    assert len(keys) == len(set(keys))
    assert all(r['YEAR'] == 114 and r['DATA_SOURCE'] == 'MOE' and
               r['OFFICIAL_POST'] == 'In' and r['TEACHER_KIND'] == 'Normal'
               for r in rows)
    fixed = {'activeY': sum(r['ACTIVE']=='Y' for r in rows),
             'activeN': sum(r['ACTIVE']=='N' for r in rows),
             'haveDataY': sum(r['HAVE_DATA']=='Y' for r in rows),
             'serial1': sum(r['NON_REGULAR_AVG_SALARY_SERIAL_KEY']==1 for r in rows),
             'trxRobot1': sum(r['TRX_USER_KEY']=='Robot' and
                              r['TRX_USER_SERIAL_KEY']==1 for r in rows)}
    print(json.dumps({'schema':'teacher9.isolated-sql-observed.v1',
        'database':args.database,'formalSchemaSnapshotSha256':hashlib.sha256(
        (DOC / 'formal-schema-readonly-snapshot.json').read_bytes()).hexdigest(),
        'queries':QUERIES,'schemaChecks':results,'targetRows':len(rows),
        'targetFullDigestSha256':digest(rows),'distinctNaturalKeys':len(keys),
        'rankCounts':{rank:sum(r['CONTRACT_RANK']==rank for r in rows)
            for rank in ('PROF','AP','Asst Prof','INSTRUCTOR')},
        'fixedFields':fixed,'sequenceNowValue':seq,'formalWrites':0,
        'result':'PASS'},ensure_ascii=False,default=str))


if __name__=='__main__':
    main()
