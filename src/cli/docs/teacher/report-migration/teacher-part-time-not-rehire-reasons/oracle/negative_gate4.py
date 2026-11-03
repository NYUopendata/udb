"""教16衍生測資：錯誤 CSV、完整問題清單與零 SQL 寫入。"""
import hashlib
import json
import shutil
from pathlib import Path
from openpyxl import load_workbook
from replay_gate4 import DOC, LOCAL, DB, cli, scan

COMMAND=json.loads((DOC/'evidence/gate3-preview.command.json').read_text())
SOURCE=Path(COMMAND[COMMAND.index('--file')+1])
MANIFEST=Path(COMMAND[COMMAND.index('--manifest')+1])
REPORT=Path(str(MANIFEST).replace('.manifest.json','.validation-report.json'))

def variant(name,edits):
    folder=LOCAL/'negative'/name; folder.mkdir(parents=True,exist_ok=True)
    path=folder/f'{name}.normalized.xlsx'
    man=folder/f'{name}.manifest.json'
    report=folder/f'{name}.validation-report.json'
    wb=load_workbook(SOURCE); ws=wb['工作表1']
    for row,col,value in edits:
        ws.cell(row,col).value=value
    wb.save(path)
    payload=json.loads(MANIFEST.read_text())
    payload['outputPath']=str(path)
    payload['outputSha256']=hashlib.sha256(path.read_bytes()).hexdigest()
    man.write_text(json.dumps(payload,ensure_ascii=False,indent=2)+'\n')
    shutil.copyfile(REPORT,report)
    return path,man

def main():
    ws=load_workbook(SOURCE,read_only=True,data_only=True)['工作表1']
    old_total=int(ws.cell(2,6).value)
    duplicate=ws.cell(2,4).value
    cases=[
      ('multi_invalid',[(2,7,None),(2,8,'1.5'),(2,9,-1),(2,10,'2147483648'),(3,6,999999)],5),
      ('duplicate_school',[(3,4,duplicate)],1),
      ('subtotal_mismatch',[(2,6,old_total+1)],1),
    ]
    report={'schema':'teacher16.gate4.negative.v1','formalWrites':0,'cases':[]}
    for name,edits,min_issues in cases:
        file,manifest=variant(name,edits)
        before,_=scan(DB['SOURCE'])
        run=cli(DB['SOURCE'],f'negative-{name}','mssql',{'--file':file,'--manifest':manifest})
        after,_=scan(DB['SOURCE'])
        issues=run['_issues']
        assert run['exit']==2 and before==after and len(issues)>=min_issues,(name,run)
        assert run['code']=='TeacherPartTimeNotRehireValidationFailed'
        assert all(set(i)=={'source_row','university_id','column_name','raw_value','reason'} for i in issues)
        assert [int(i['source_row']) for i in issues]==sorted(int(i['source_row']) for i in issues)
        if name=='multi_invalid':
            assert {i['column_name'] for i in issues if i['source_row']=='2'} >= {
                '僅規劃單一學期開課','課程調整無開課需求','兼任教師專業與課程不符','原開設課程改由專任教師授課'}
            assert any(i['source_row']=='3' and i['column_name']=='總計' for i in issues)
        if name=='duplicate_school':
            assert any(i['source_row']=='3' and '首次出現於原列 2' in i['reason'] for i in issues)
        report['cases'].append({'case':name,'before':before,'after':after,
            'exit':run['exit'],'errorCode':run['code'],'csvRows':len(issues),
            'csvSha256':run['csvSha256'],'sourceRows':sorted({int(i['source_row']) for i in issues})})
    # Path is an existing directory: error-output preflight must reject before importer/SQL.
    before,_=scan(DB['SOURCE'])
    run=cli_unwritable(DB['SOURCE'])
    after,_=scan(DB['SOURCE'])
    assert run['exit']==2 and before==after
    report['cases'].append({'case':'unwritable_error_output_preflight','before':before,'after':after,
        'exit':run['exit'],'stderrSha256':run['stderrSha256']})
    (DOC/'evidence/gate4-negative-summary.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n')
    print(json.dumps({'cases':len(report['cases']),'formalWrites':0},ensure_ascii=False))

def cli_unwritable(database):
    import os,subprocess
    from bootstrap_gate4 import isolated
    command=list(COMMAND)
    command[command.index('--target')+1]='mssql'
    folder=LOCAL/'negative'/'unwritable.csv'
    folder.mkdir(parents=True,exist_ok=True)
    command[command.index('--error-output')+1]=str(folder)
    item=json.loads(subprocess.check_output(['docker','inspect','udb-acceptance-teacher12-20261012']))[0]
    password=next(x.split('=',1)[1] for x in item['Config']['Env'] if x.startswith('MSSQL_SA_PASSWORD='))
    env=os.environ.copy()
    env['IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING']=(
        f'Server=127.0.0.1,14352;Database={database};User Id=sa;Password={password};Encrypt=False;TrustServerCertificate=True')
    output=subprocess.run(command,cwd=DOC.parents[5],env=env,capture_output=True,text=True,timeout=60)
    assert '錯誤清單無法寫入' in output.stderr
    return {'exit':output.returncode,'stderrSha256':hashlib.sha256(output.stderr.encode()).hexdigest()}
if __name__=='__main__': main()
