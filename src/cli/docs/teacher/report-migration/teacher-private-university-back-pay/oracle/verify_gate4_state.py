"""Independent Gate4 schema, isolated state, issue XLSX and formal SELECT-only audit."""
import hashlib
import json
from pathlib import Path

from openpyxl import load_workbook

from bootstrap_gate4 import ALLOWED, SOURCE, TABLE, authority, isolated, digest
from replay_gate4 import DB, EVIDENCE, LOCAL, scan


def main():
    columns,indexes,unique,schools,existing=authority()  # formal SELECT only
    formal_meta=[(x['name'],x['type_name'],x['max_length'],x['is_nullable'],
                  x['is_identity'],x['collation_name']) for x in columns]
    formal_refs={(x['UNIVERSITY_KEY'],x['UNIVERSITY_ID'],x['UNIVERSITY_NAME'],x['ACTIVE'],x['IS_OLD'])
                 for x in schools}
    assert len(formal_refs)==len(schools) and len(existing)==100
    counts={};active={}
    for name in sorted(ALLOWED):
        db=isolated(name);q=db.cursor(as_dict=True)
        q.execute(f'''SELECT c.name,t.name AS type_name,c.max_length,c.is_nullable,c.is_identity,
                     c.collation_name FROM sys.columns c JOIN sys.types t ON t.user_type_id=c.user_type_id
                     WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id''')
        actual=[(x['name'],x['type_name'],x['max_length'],x['is_nullable'],
                 x['is_identity'],x['collation_name']) for x in q.fetchall()]
        assert actual==formal_meta
        q.execute(f'''SELECT i.is_unique,i.is_primary_key,ic.key_ordinal,c.name column_name FROM sys.indexes i
                     JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id
                     JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
                     WHERE i.object_id=OBJECT_ID('dbo.{TABLE}') AND ic.key_ordinal>0
                     ORDER BY i.is_primary_key DESC,ic.key_ordinal''')
        idx=q.fetchall();assert [x['column_name'] for x in idx if x['is_unique'] and not x['is_primary_key']]==unique
        q.execute('SELECT UNIVERSITY_KEY,UNIVERSITY_ID,UNIVERSITY_NAME,ACTIVE,IS_OLD FROM dbo.SYS_B_UNIVERSITY')
        refs={(x['UNIVERSITY_KEY'],x['UNIVERSITY_ID'],x['UNIVERSITY_NAME'],x['ACTIVE'],x['IS_OLD'])
              for x in q.fetchall()};assert refs==formal_refs
        db.close()
        state,_=scan(name);counts[name]=state['count'];active[name]={'Y':state['activeY'],'N':state['activeN']}
    assert counts=={DB['MAIN']:100,DB['YBOOT']:100,DB['PARTIAL']:100,
                    DB['DIFF']:1,DB['OLDKEY']:1,DB['FAULT']:100}
    assert active[DB['MAIN']]=={'Y':0,'N':100}
    assert active[DB['YBOOT']]=={'Y':100,'N':0}
    assert active[DB['PARTIAL']]=={'Y':50,'N':50}
    source=list(load_workbook(SOURCE,read_only=True,data_only=True)['工作表1'].values)
    issue_cases=['diff-back_pay','diff-start_date','diff-last_date','diff-improvement_date',
                 'diff-reason','oldkey']
    issue_cells=0
    for label in issue_cases:
        rows=list(load_workbook(LOCAL/f'{label}.issues.xlsx',read_only=True,data_only=True).active.values)
        assert len(rows)==2 and len(rows[0])==15
        item=list(rows[1])+[None]*15;row_no=int(item[0]);assert 2<=row_no<=101
        expected=['' if x is None else str(x) for x in source[row_no-1][:10]]
        actual=['' if x is None else str(x) for x in item[1:11]]
        assert actual==expected and item[11] and item[12] and item[13] and item[14]
        issue_cells+=10
        if label=='oldkey':
            assert 'old=' in item[13] and 'back_pay=' in item[14]
    fault=list(load_workbook(LOCAL/'sql-fault.issues.xlsx',read_only=True,data_only=True).active.values)
    assert len(fault)==2 and all(x is None for x in (list(fault[1])+[None]*15)[:11])
    summary={'schema':'teacher18.gate4.state.v1','formalAccess':'SELECT only','formalWrites':0,
             'formalExisting114':len(existing),'formalTargetColumns':len(columns),
             'targetSchemaMatchesFormal':True,'targetUniqueColumns':unique,
             'referenceRows':len(schools),'isolatedReferencesMatchFormal':True,
             'isolatedCounts':counts,'isolatedActive':active,
             'rowSpecificIssueXlsxCases':len(issue_cases),'issueOriginalCellsCompared':issue_cells,
             'issueOriginalDifferences':0,'sqlFaultIssueOriginalBlank':True}
    (EVIDENCE/'gate4-state-summary.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n')
    print(json.dumps({'isolatedDbs':len(ALLOWED),'issueCases':len(issue_cases),
                      'issueCells':issue_cells,'formalWrites':0}))


if __name__=='__main__':main()
