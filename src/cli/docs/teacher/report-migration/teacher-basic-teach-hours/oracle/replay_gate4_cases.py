"""教19 Gate 4 isolated SQL cases. Never drops or resets a database."""
import csv
import json
from pathlib import Path

from bootstrap_gate4 import DB, DOC, TABLE, isolated
from verify_gate4_oracle import LOCAL, cli
from verify_gate4_sql import scan

EVIDENCE = DOC / 'evidence'
OUTPUT = EVIDENCE / 'gate4-cases.json'


def issue_rows(label):
    with (LOCAL / f'{label}.issues.csv').open(encoding='utf-8-sig', newline='') as stream:
        return list(csv.DictReader(stream))


def run_case(summary, name, source, database, expected_exit, expected_written=None,
             expected_ignored=None, unchanged=False):
    before, before_rows = scan(database)
    run = cli(source, database, 'mssql', name)
    after, after_rows = scan(database)
    response = run['response']
    issues = issue_rows(name)
    assert run['exit'] == expected_exit, (name, response)
    if expected_exit == 0:
        assert response['transactionStatus'] == 'committed'
        if expected_written is not None: assert response['totals']['written'] == expected_written
        if expected_ignored is not None: assert response['totals']['ignored'] == expected_ignored
        assert not issues
    else:
        assert issues and response['code'] in ('TeacherBasicTeachHoursValidationFailed',
                                                'TeacherBasicTeachHoursImportFailed')
        for issue in issues:
            assert set(issue) == {'source_row','data_source','university_id',
                'original_cells_json','column_name','raw_value','reason','conflict_key','existing_value'}
            if issue['source_row']:
                cells = json.loads(issue['original_cells_json'])
                assert len(cells) == (10 if issue['data_source']=='TVEDB' else 8)
    if unchanged:
        assert after['rowsSha256'] == before['rowsSha256'] and after['rows'] == before['rows']
        assert {(x['rpt_seq'],x['active'],x['trx_date'],x['trx_user']) for x in after_rows} == {
                (x['rpt_seq'],x['active'],x['trx_date'],x['trx_user']) for x in before_rows}
    public = {key:run[key] for key in ('label','target','database','command','exit',
                                      'stdoutSha256','stderrSha256','issueCsvSha256')}
    public.update({'transactionStatus':response.get('transactionStatus'),
                   'code':response.get('code'), 'message':response.get('message'),
                   'totals':response.get('totals'), 'issueCount':len(issues),
                   'issueColumns':sorted({x['column_name'] for x in issues}),
                   'issueOriginalCellsValidated':sum(bool(x['source_row']) for x in issues),
                   'before':before,'after':after,
                   'rowSnapshotUnchanged':before['rowsSha256']==after['rowsSha256']})
    summary['cases'].append(public)
    OUTPUT.write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n')
    return public


def mutate(database, sql, params=()):
    db = isolated(database)
    try:
        db.cursor().execute(sql, params)
    finally:
        db.close()


def main():
    summary={'schema':'teacher19.gate4.cases.v1','formalWrites':0,
             'allowlist':sorted(DB.values()),'cases':[]}
    # MAIN already contains both first imports, independently compared in gate4-main-sql-oracle.json.
    baseline,_=scan(DB['MAIN'])
    assert baseline['rows']==1184 and baseline['activeY']==1176 and baseline['activeN']==8
    run_case(summary,'main-tvedb-repeat','tvedb',DB['MAIN'],0,0,588,True)
    run_case(summary,'main-moe-repeat','moe',DB['MAIN'],0,0,596,True)

    # A complete four-class school-period group is absent; insert that group plus 1R04.
    mutate(DB['PARTIAL'], f"""DELETE r FROM dbo.[{TABLE}] r
       JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY=r.university_key
       WHERE r.period_key='00001F02B421' AND r.data_source='MOE'
         AND u.UNIVERSITY_ID='0001'""")
    before,_=scan(DB['PARTIAL']); assert before['rows']==1172
    run_case(summary,'partial-complete-group-fill','moe',DB['PARTIAL'],0,8,588)

    # One existing value differs; all source rows must be rejected with no write.
    mutate(DB['DIFF'], f"""UPDATE r SET hours=hours+0.5 FROM dbo.[{TABLE}] r
       JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY=r.university_key
       WHERE r.period_key='00001F02B421' AND r.data_source='MOE'
         AND u.UNIVERSITY_ID='0001' AND r.class='Prof'""")
    run_case(summary,'existing-value-difference','moe',DB['DIFF'],2,unchanged=True)

    # A current-key group missing one class cannot be silently repaired.
    mutate(DB['INCOMPLETE'], f"""DELETE r FROM dbo.[{TABLE}] r
       JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY=r.university_key
       WHERE r.period_key='00001F02B421' AND r.data_source='MOE'
         AND u.UNIVERSITY_ID='0001' AND r.class='Lecturer'""")
    before,_=scan(DB['INCOMPLETE']); assert before['rows']==1175
    run_case(summary,'incomplete-current-key-group','moe',DB['INCOMPLETE'],2,unchanged=True)

    # Existing 0007 old-key group differs in one class.
    mutate(DB['OLDKEY'], f"""UPDATE r SET hours=hours+0.5 FROM dbo.[{TABLE}] r
       JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY=r.university_key
       WHERE r.period_key='00001F02B421' AND r.data_source='MOE'
         AND u.UNIVERSITY_ID='0007' AND u.IS_OLD='Y' AND r.class='Lecturer'""")
    run_case(summary,'old-0007-different-value','moe',DB['OLDKEY'],2,unchanged=True)

    # Add a same-value current-key duplicate group alongside the four old-key rows.
    mutate(DB['DOUBLEKEY'], f"""INSERT dbo.[{TABLE}]
       (serial_number,period_key,data_source,university_key,[class],hours,
        active,trx_date,trx_user,trx_user_serial_key)
       SELECT r.serial_number,r.period_key,r.data_source,c.UNIVERSITY_KEY,r.class,r.hours,
              'Y',r.trx_date,r.trx_user,r.trx_user_serial_key
       FROM dbo.[{TABLE}] r
       JOIN dbo.SYS_B_UNIVERSITY o ON o.UNIVERSITY_KEY=r.university_key
       JOIN dbo.SYS_B_UNIVERSITY c ON c.UNIVERSITY_ID=o.UNIVERSITY_ID
          AND c.ACTIVE='Y' AND ISNULL(c.IS_OLD,'N')<>'Y'
       WHERE r.period_key='00001F02B421' AND r.data_source='MOE'
         AND o.UNIVERSITY_ID='0007' AND o.IS_OLD='Y'""")
    before,_=scan(DB['DOUBLEKEY']); assert before['rows']==1180
    run_case(summary,'old-and-current-0007-both-exist','moe',DB['DOUBLEKEY'],2,unchanged=True)

    # A real SQL constraint rejects the last class in the four-row insert batch.
    mutate(DB['FAULT'], f"""ALTER TABLE dbo.[{TABLE}] ADD CONSTRAINT CK_T19_FAULT
       CHECK ([class]<>'Lecturer' OR active='Y')""")
    run_case(summary,'sql-constraint-rollback','moe',DB['FAULT'],2,unchanged=True)
    mutate(DB['FAULT'], f'ALTER TABLE dbo.[{TABLE}] DROP CONSTRAINT CK_T19_FAULT')
    run_case(summary,'retry-after-sql-fault','moe',DB['FAULT'],0,4,592)
    print(json.dumps({'cases':len(summary['cases']),'formalWrites':0,
        'caseNames':[x['label'] for x in summary['cases']]},ensure_ascii=False))


if __name__=='__main__':
    main()
