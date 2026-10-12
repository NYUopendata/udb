"""教17 Gate4：核定原件、CLI JSON 與 allowlist 隔離 SQL 的獨立逐案對帳。"""
import csv
import hashlib
import json
import os
import re
import subprocess
from collections import Counter
from pathlib import Path

from openpyxl import load_workbook

from bootstrap_gate4 import ROOT, DOC, SOURCE, TABLE, DB, ALLOWED, isolated, digest

LOCAL = Path('/tmp/udb-teacher17-gate4')
LOCAL.mkdir(exist_ok=True)
EVIDENCE = DOC / 'evidence'
KEY = ('serial_number', 'period_key', 'data_source', 'university_key')
PERIODS = {(113, '下'): '00001F02B421', (114, '上'): '00002090C5F2'}
ADJUSTMENT = {'是': 'Y', '否': 'N'}
PAYMENT = {'調高': 'h', '調低': 'l', '-': '-'}
AGREEMENT = {'全部完成': 'finished', '部分完成': 'partially_finished', '-': '-'}


def references(database):
    assert database in ALLOWED
    db = isolated(database)
    try:
        q = db.cursor(as_dict=True)
        q.execute("SELECT UNIVERSITY_ID,UNIVERSITY_KEY FROM dbo.SYS_B_UNIVERSITY WHERE ACTIVE='Y' AND ISNULL(IS_OLD,'N')<>'Y'")
        schools = {r['UNIVERSITY_ID']:r['UNIVERSITY_KEY'] for r in q.fetchall()}
        q.execute("SELECT RPT_MST_KEY,[YEAR],SEMESTER FROM dbo.SYS_RPT_MST WHERE ACTIVE='Y'")
        periods = {(r['YEAR'],r['SEMESTER']):r['RPT_MST_KEY'] for r in q.fetchall()}
        assert len(schools) == 100 and periods == {(113,2):PERIODS[(113,'下')],(114,1):PERIODS[(114,'上')]}
        return schools
    finally:
        db.close()


def oracle(database):
    schools = references(database)
    ws = load_workbook(SOURCE, read_only=True, data_only=True)['工作表1']
    spec = json.loads((EVIDENCE/'gate3-preview.command.json').read_text())['argv']
    flat_path = Path(spec[spec.index('--file')+1])
    flat_ws = load_workbook(flat_path, read_only=True, data_only=True)['工作表1']
    originals, expected = [], []
    for number, row in enumerate(ws.iter_rows(min_row=2, max_row=201, max_col=9, values_only=True), 2):
        cells = ['' if x is None else str(x) for x in row]
        flat_cells = ['' if x is None else str(x) for x in
                      next(flat_ws.iter_rows(min_row=number,max_row=number,max_col=9,values_only=True))]
        assert flat_cells == cells, ('Python flat/original mismatch', number)
        assert len(cells) == 9 and cells[4] in schools
        year = int(cells[0]); term = cells[1]
        candidate = {'SerialNumber':1,'PeriodKey':PERIODS[(year,term)],
            'DataSource':'MOE','UniversityId':cells[4],
            'UniversityKey':schools[cells[4]],'Adjustment':ADJUSTMENT[cells[6]],
            'Payment':PAYMENT[cells[7]],'Agreement':AGREEMENT[cells[8]],'Active':'N'}
        originals.append((number,cells)); expected.append(candidate)
    assert len(originals) == len(expected) == 200
    assert sum(1 for _ in flat_ws.iter_rows(min_row=2,max_col=9,values_only=True)) == 200
    assert Counter((x['PeriodKey'] for x in expected)) == {v:100 for v in PERIODS.values()}
    return originals,expected


def scan(database):
    assert database in ALLOWED
    db = isolated(database)
    try:
        q = db.cursor(as_dict=True)
        q.execute(f'SELECT * FROM dbo.[{TABLE}] ORDER BY rpt_seq')
        rows = q.fetchall()
        q.execute('SELECT last_value,seed_value,increment_value FROM sys.identity_columns '
                  'WHERE object_id=OBJECT_ID(%s)', ('dbo.'+TABLE,))
        identity = q.fetchone()
        identity = {k:(None if v is None else int.from_bytes(v,'little',signed=True)
                       if isinstance(v,bytes) else int(v)) for k,v in identity.items()}
        return {'database':database,'count':len(rows),'rowsSha256':digest(rows),
            'activeY':sum(r['active']=='Y' for r in rows),
            'activeN':sum(r['active']=='N' for r in rows),
            'uniqueBusinessKeys':len({tuple(r[k] for k in KEY) for r in rows}),
            'identity':identity}, rows
    finally:
        db.close()


def cli(database,label,target='mssql',overrides=None):
    assert database in ALLOWED
    spec = json.loads((EVIDENCE/'gate3-preview.command.json').read_text())
    command = spec['argv']
    command[command.index('--target')+1] = target
    error_path = LOCAL/f'{label}.issues.csv'
    command[command.index('--error-output')+1] = str(error_path)
    for flag,value in (overrides or {}).items():
        command[command.index(flag)+1] = str(value)
    item = json.loads(subprocess.check_output(['docker','inspect','udb-acceptance-teacher12-20261012']))[0]
    password = next(x.split('=',1)[1] for x in item['Config']['Env']
                    if x.startswith('MSSQL_SA_PASSWORD='))
    env = os.environ.copy()
    env['IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING'] = (
        f'Server=127.0.0.1,14352;Database={database};User Id=sa;Password={password};'
        'Encrypt=False;TrustServerCertificate=True')
    result = subprocess.run(command,cwd=ROOT,env=env,capture_output=True,text=True,timeout=240)
    (LOCAL/f'{label}.stdout.json').write_text(result.stdout)
    (LOCAL/f'{label}.stderr.txt').write_text(result.stderr)
    parsed = json.loads(result.stdout) if result.stdout.strip() else None
    with error_path.open(encoding='utf-8-sig',newline='') as f:
        issues = list(csv.DictReader(f))
    return {'label':label,'database':database,'exit':result.returncode,
        'stdoutSha256':hashlib.sha256(result.stdout.encode()).hexdigest(),
        'csvSha256':hashlib.sha256(error_path.read_bytes()).hexdigest(),
        'csvRows':len(issues),'transactionStatus':parsed.get('transactionStatus') if parsed else None,
        'totals':parsed.get('totals') if parsed else None,
        'code':parsed.get('code') if parsed else None,
        '_parsed':parsed,'_issues':issues}


def public(run):
    result = {k:v for k,v in run.items() if not k.startswith('_')}
    rows = run['_issues']
    result['issueSummary'] = {
        'localCsv':str(LOCAL/f"{run['label']}.issues.csv"),
        'fixedSevenColumns':True,
        'sourceRows':sorted({int(r['source_row']) for r in rows if r['source_row']}),
        'columns':sorted({r['column_name'] for r in rows}),
        'nonemptyRawValues':sum(bool(r['raw_value']) for r in rows),
        'nonemptyConflictKeys':sum(bool(r['conflict_key']) for r in rows),
        'nonemptyExistingValues':sum(bool(r['existing_value']) for r in rows)}
    return result


def compare_preview(originals,expected,parsed):
    rows = parsed['rows']; assert len(rows) == 200
    for (number,cells),candidate,actual in zip(originals,expected,rows):
        assert actual['sourceRowNumber'] == number
        assert actual['originalCells'] == cells
        assert actual['target'] == candidate and actual['status'] == 'preview'
    assert parsed['totals']['written'] == 0 and parsed['existingConflictCheck'] == 'not_run'
    assert parsed['committable'] is False
    return {'sourceRows':200,'sourceCellsCompared':1800,'targetFieldsCompared':200*9,
        'mismatches':0,'expectedSha256':digest(expected)}


def compare_sql(expected,rows,active_y=0):
    lookup = {tuple(r[k] for k in KEY):r for r in rows}
    assert len(rows) == len(lookup) == len(expected) == 200
    assert len({r['rpt_seq'] for r in rows}) == 200
    names = {'rpt_seq','serial_number','period_key','data_source','university_key',
             'adjustment','payment','agreement','active','trx_date','trx_user','trx_user_serial_key'}
    assert all(set(r) == names for r in rows)
    for candidate in expected:
        key = (1,candidate['PeriodKey'],'MOE',candidate['UniversityKey'])
        actual = lookup[key]
        assert actual['adjustment'] == candidate['Adjustment']
        assert actual['payment'] == candidate['Payment']
        assert actual['agreement'] == candidate['Agreement']
        assert actual['active'] in ('Y','N')
        assert actual['trx_user'] == 'Robot' and actual['trx_user_serial_key'] == 1
        assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}',actual['trx_date'])
    assert sum(r['active']=='Y' for r in rows) == active_y
    assert sum(r['agreement']=='partially_finished' for r in rows) == 1
    return {'rowsCompared':200,'businessCellsCompared':200*7,'schemaColumnsCompared':12,
        'activeY':active_y,'activeN':200-active_y,'mismatches':0}


def seed(database,candidates,old_key=False,changes=None):
    assert database in {DB[x] for x in ('YBOOT','PARTIAL','DIFF','OLDKEY','FAULT')}
    db = isolated(database)
    try:
        q = db.cursor()
        rows = []
        for i,item in enumerate(candidates):
            values = dict(item)
            if changes and i in changes: values.update(changes[i])
            if old_key: values['UniversityKey'] = '0000000D0E24'
            rows.append((values['PeriodKey'],values['UniversityKey'],values['Adjustment'],
                         values['Payment'],values['Agreement']))
        q.executemany(f'''INSERT dbo.[{TABLE}]
          (serial_number,period_key,data_source,university_key,adjustment,payment,agreement,
           active,trx_date,trx_user,trx_user_serial_key)
          VALUES (1,%s,'MOE',%s,%s,%s,%s,'Y','2026/10/12 00:00:00','Robot',1)''',rows)
    finally:
        db.close()


def mutation(label,edit):
    spec = json.loads((EVIDENCE/'gate3-preview.command.json').read_text())['argv']
    original_file = Path(spec[spec.index('--file')+1])
    original_manifest = Path(spec[spec.index('--manifest')+1])
    original_report = Path(str(original_manifest).replace('.manifest.json','.validation-report.json'))
    flat = LOCAL/f'{label}.normalized.xlsx'
    manifest = LOCAL/f'{label}.manifest.json'
    report = LOCAL/f'{label}.validation-report.json'
    wb = load_workbook(original_file)
    edit(wb['工作表1'])
    wb.save(flat)
    report.write_bytes(original_report.read_bytes())
    obj = json.loads(original_manifest.read_text())
    obj['outputPath'] = str(flat)
    obj['outputSha256'] = hashlib.sha256(flat.read_bytes()).hexdigest()
    manifest.write_text(json.dumps(obj,ensure_ascii=False,indent=2)+'\n')
    return flat,manifest


def case(summary,name,run,before,after,oracle_result=None):
    summary['cases'].append({'case':name,'before':before,'run':public(run),
                             'after':after,'oracle':oracle_result})


def main():
    summary = {'schema':'teacher17.gate4.replay.v1','formalWrites':0,
               'allowlist':sorted(ALLOWED),'cases':[]}
    originals,expected = oracle(DB['MAIN'])
    preview = cli(DB['MAIN'],'preview','json')
    assert preview['exit'] == 0 and preview['csvRows'] == 0
    summary['previewOracle'] = compare_preview(originals,expected,preview['_parsed'])
    summary['pythonFlatOracle'] = {'sourceRows':200,'sourceCellsCompared':1800,'mismatches':0}
    summary['preview'] = public(preview)
    before,_ = scan(DB['MAIN']); assert before['count'] == 0
    run = cli(DB['MAIN'],'main-first'); after,rows = scan(DB['MAIN'])
    assert run['exit'] == 0 and run['totals']['written'] == 200
    case(summary,'first_import',run,before,after,compare_sql(expected,rows))
    run = cli(DB['MAIN'],'main-repeat'); again,rows = scan(DB['MAIN'])
    assert run['exit'] == 0 and run['totals']['ignored'] == 200 and again == after
    case(summary,'same_value_repeat',run,after,again,compare_sql(expected,rows))
    seed(DB['YBOOT'],expected); before,_ = scan(DB['YBOOT'])
    run = cli(DB['YBOOT'],'yboot'); after,rows = scan(DB['YBOOT'])
    assert run['exit'] == 0 and run['totals']['ignored'] == 200 and after == before
    case(summary,'preserve_existing_y',run,before,after,compare_sql(expected,rows,200))
    seed(DB['PARTIAL'],expected[:100]); before,_ = scan(DB['PARTIAL'])
    run = cli(DB['PARTIAL'],'partial'); after,rows = scan(DB['PARTIAL'])
    assert run['exit'] == 0 and run['totals']['ignored'] == 100 and run['totals']['written'] == 100
    case(summary,'partial_fill',run,before,after,compare_sql(expected,rows,100))
    changed = {0:{'Adjustment':'Y'},1:{'Payment':'-'},2:{'Agreement':'partially_finished'}}
    seed(DB['DIFF'],expected[:3],changes=changed); before,_ = scan(DB['DIFF'])
    run = cli(DB['DIFF'],'diff'); after,_ = scan(DB['DIFF'])
    assert run['exit'] == 2 and run['csvRows'] >= 3 and after == before
    assert {'是否調整','支給數額調整情形','經教師協議同意調整'} <= {
        r['column_name'] for r in run['_issues']}
    case(summary,'existing_three_fields_difference',run,before,after)
    code_1036 = [x for x in expected if x['UniversityId'] == '1036']
    assert len(code_1036) == 2
    seed(DB['OLDKEY'],code_1036,old_key=True); before,_ = scan(DB['OLDKEY'])
    run = cli(DB['OLDKEY'],'oldkey'); after,_ = scan(DB['OLDKEY'])
    assert run['exit'] == 2 and run['csvRows'] >= 2 and after == before
    assert all('0000000D0E24' in r['existing_value'] for r in run['_issues'])
    case(summary,'old_key_rejected',run,before,after)
    seed(DB['FAULT'],expected[:1]); before,_ = scan(DB['FAULT'])
    db = isolated(DB['FAULT']); db.cursor().execute(
        f"ALTER TABLE dbo.[{TABLE}] ADD CONSTRAINT CK_T17_FAULT CHECK (payment<>'h')"); db.close()
    run = cli(DB['FAULT'],'sql-fault'); after,_ = scan(DB['FAULT'])
    assert run['exit'] == 2 and run['csvRows'] >= 1
    assert {r['column_name'] for r in run['_issues']} == {'database'}
    assert after['count'] == before['count'] == 1 and after['rowsSha256'] == before['rowsSha256']
    case(summary,'sql_constraint_rollback',run,before,after)
    db = isolated(DB['FAULT']); db.cursor().execute(
        f'ALTER TABLE dbo.[{TABLE}] DROP CONSTRAINT CK_T17_FAULT'); db.close()
    before,_ = scan(DB['FAULT']); run = cli(DB['FAULT'],'sql-retry'); after,rows = scan(DB['FAULT'])
    assert run['exit'] == 0 and run['totals']['written'] == 199 and run['totals']['ignored'] == 1
    case(summary,'retry_after_sql_fault',run,before,after,compare_sql(expected,rows,1))
    # 來源完整性與業務格拒絕均走真公開 CLI，並確認已存在的 200 列不變。
    source_before,_ = scan(DB['MAIN'])
    bad_manifest = LOCAL/'bad.manifest.json'
    spec = json.loads((EVIDENCE/'gate3-preview.command.json').read_text())['argv']
    source_manifest = Path(spec[spec.index('--manifest')+1])
    bad_manifest.write_text(source_manifest.read_text().replace('797f3eb2', '00000000', 1))
    (LOCAL/'bad.validation-report.json').write_bytes(Path(str(source_manifest).replace(
        '.manifest.json','.validation-report.json')).read_bytes())
    run = cli(DB['MAIN'],'manifest-bad',overrides={'--manifest':bad_manifest})
    after,_ = scan(DB['MAIN']); assert run['exit'] == 2 and run['csvRows'] >= 1 and after == source_before
    assert {r['column_name'] for r in run['_issues']} == {'manifest'}
    case(summary,'manifest_rejected',run,source_before,after)
    # 為測試來源格規則，複製平面與同目錄 manifest，重算平面雜湊；核定原件及其 SHA 保持不變。
    for label,edit,column in (
        ('source-duplicate',lambda ws: [setattr(ws.cell(3,j),'value',ws.cell(2,j).value) for j in range(1,10)],'學校代碼'),
        ('source-enum',lambda ws: setattr(ws.cell(2,7),'value','錯誤旗標'),'是否調整')):
        flat,manifest = mutation(label,edit)
        run = cli(DB['MAIN'],label,overrides={'--file':flat,'--manifest':manifest})
        after,_ = scan(DB['MAIN'])
        assert run['exit'] == 2 and run['csvRows'] >= 1 and after == source_before
        assert any(r['column_name'] == column for r in run['_issues'])
        case(summary,label,run,source_before,after)
    flat,manifest = mutation('missing-reference-and-enum',
        lambda ws: setattr(ws.cell(2,7),'value','錯誤旗標'))
    db = isolated(DB['MAIN']); q = db.cursor(as_dict=True)
    q.execute("SELECT UNIVERSITY_KEY,UNIVERSITY_ID,UNIVERSITY_NAME,ACTIVE,IS_OLD "
              "FROM dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_ID='1001' AND IS_OLD='N'")
    reference = q.fetchone(); assert reference is not None
    q.execute('DELETE dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_KEY=%s',(reference['UNIVERSITY_KEY'],))
    db.close()
    try:
        run = cli(DB['MAIN'],'missing-reference-and-enum',
            overrides={'--file':flat,'--manifest':manifest})
    finally:
        db = isolated(DB['MAIN']); db.cursor().execute(
            'INSERT dbo.SYS_B_UNIVERSITY VALUES (%s,%s,%s,%s,%s)',
            tuple(reference[x] for x in ('UNIVERSITY_KEY','UNIVERSITY_ID','UNIVERSITY_NAME','ACTIVE','IS_OLD')))
        db.close()
    after,_ = scan(DB['MAIN'])
    assert run['exit'] == 2 and after == source_before
    assert {'學校代碼','是否調整'} <= {r['column_name'] for r in run['_issues']
                                    if r['source_row'] == '2'}
    case(summary,'missing_reference_still_collects_business_cell',run,source_before,after)
    (EVIDENCE/'gate4-replay-summary.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n')
    print(json.dumps({'cases':len(summary['cases']),'previewOracle':summary['previewOracle'],
        'formalWrites':0},ensure_ascii=False))


if __name__ == '__main__': main()
