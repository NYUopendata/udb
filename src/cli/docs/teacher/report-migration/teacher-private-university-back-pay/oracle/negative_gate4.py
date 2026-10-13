"""教18 Gate4 source-tamper rejection at public CLI and XLSX issue verification."""
import hashlib
import json
import shutil
from pathlib import Path

from openpyxl import load_workbook

from replay_gate4 import DB, EVIDENCE, LOCAL, scan
from bootstrap_gate4 import ROOT


def main():
    command=json.loads((EVIDENCE/'gate3-preview.command.json').read_text())['argv']
    flat=Path(command[command.index('--file')+1])
    manifest=Path(command[command.index('--manifest')+1])
    config=Path(command[command.index('--config')+1])
    original_manifest=json.loads(manifest.read_text())
    before,_=scan(DB['MAIN'])
    result={'schema':'teacher18.gate4.negative.v1','formalWrites':0,'cases':[]}
    for label, mutate in [
        ('duplicate_source_key',lambda ws: setattr(ws['D3'],'value',ws['D2'].value)),
        ('illegal_flag',lambda ws: setattr(ws['F2'],'value','■否')),
        ('blank_reason',lambda ws: setattr(ws['J2'],'value','')),
        ('overlong_start',lambda ws: setattr(ws['G2'],'value','x'*20))]:
        folder=LOCAL/label; folder.mkdir(exist_ok=True)
        candidate=folder/'candidate.normalized.xlsx'
        wb=load_workbook(flat);mutate(wb['工作表1']);wb.save(candidate)
        copy=folder/'candidate.manifest.json'
        adjusted=dict(original_manifest)
        adjusted['outputPath']=str(candidate)
        adjusted['outputSha256']=hashlib.sha256(candidate.read_bytes()).hexdigest()
        copy.write_text(json.dumps(adjusted,ensure_ascii=False,indent=2)+'\n')
        report=Path(str(manifest).replace('.manifest.json','.validation-report.json'))
        shutil.copyfile(report,folder/'candidate.validation-report.json')
        # cli() only accepts approved paths; run with the same isolated-only environment pattern.
        import os, subprocess
        item=json.loads(subprocess.check_output(['docker','inspect','udb-acceptance-teacher12-20261012']))[0]
        pw=next(x.split('=',1)[1] for x in item['Config']['Env'] if x.startswith('MSSQL_SA_PASSWORD='))
        env=os.environ.copy();env['IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING']=(
            f'Server=127.0.0.1,14352;Database={DB["MAIN"]};User Id=sa;Password={pw};'
            'Encrypt=False;TrustServerCertificate=True')
        args=command[:]
        args[args.index('--file')+1]=str(candidate)
        args[args.index('--manifest')+1]=str(copy)
        args[args.index('--target')+1]='mssql'
        issue=folder/'issues.xlsx';args[args.index('--error-output')+1]=str(issue)
        run=subprocess.run(args,cwd=ROOT,env=env,capture_output=True,text=True,timeout=240)
        (folder/'stdout.json').write_text(run.stdout)
        (folder/'stderr.txt').write_text(run.stderr)
        (folder/'exit').write_text(str(run.returncode)+'\n')
        parsed=json.loads(run.stdout)
        rows=list(load_workbook(issue,read_only=True,data_only=True).active.values)
        after,_=scan(DB['MAIN'])
        assert run.returncode==2 and after==before and len(rows)==2 and len(rows[0])==15
        assert all(x is None for x in (list(rows[1])+[None]*15)[:11])
        assert 'checksum' in parsed['message']
        result['cases'].append({'case':label,'exit':run.returncode,'issueRows':1,
            'issueXlsxSha256':hashlib.sha256(issue.read_bytes()).hexdigest(),
            'flatSha256':hashlib.sha256(candidate.read_bytes()).hexdigest(),
            'rejectedAt':'approved-source-checksum','targetBeforeSha256':before['rowsSha256'],
            'targetAfterSha256':after['rowsSha256']})
    (EVIDENCE/'gate4-source-negative-summary.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n')
    print(json.dumps({'cases':len(result['cases']),'targetUnchanged':True,'formalWrites':0}))


if __name__=='__main__':main()
