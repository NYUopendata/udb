"""Audit Gate 4 receipts against local raw logs and bind artifacts to commands."""
import hashlib
import json
from datetime import datetime, timezone
from pathlib import Path

from bootstrap_gate4 import DB, DOC
from verify_gate4_oracle import LOCAL, artifacts

EVIDENCE = DOC / 'evidence'
ORACLE = DOC / 'oracle'


def sha(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()


def assert_local(label, expected, suffix):
    path=LOCAL/f'{label}.{suffix}'
    assert path.exists(), path
    assert sha(path)==expected,(label,suffix)
    return str(path)


def main():
    checks=[]
    original=json.loads((EVIDENCE/'gate4-original-flat-json-oracle.json').read_text())
    for source,item in original['sources'].items():
        flat,manifest,config=artifacts(source)
        assert sha(flat)==item['flatSha256']
        assert sha(manifest)==item['manifestSha256']
        assert sha(config)==item['mappingSha256']
        label=f'oracle-{source}'
        assert_local(label,item['stdoutSha256'],'stdout.json')
        assert_local(label,item['stderrSha256'],'stderr.txt')
        assert_local(label,item['issueCsvSha256'],'issues.csv')
        assert item['command'][item['command'].index('--file')+1]==str(flat)
        checks.append({'label':label,'command':item['command'],'localLogsMatch':True})
    main_imports=json.loads((EVIDENCE/'gate4-main-import-commands.json').read_text())
    for item in main_imports['runs']:
        label=item['label']
        assert_local(label,item['stdoutSha256'],'stdout.json')
        assert_local(label,item['stderrSha256'],'stderr.txt')
        assert_local(label,item['issueCsvSha256'],'issues.csv')
        assert item['argv'][item['argv'].index('--target')+1]=='mssql'
        assert item['database']==DB['MAIN']
        checks.append({'label':label,'command':item['argv'],'localLogsMatch':True})
    cases=json.loads((EVIDENCE/'gate4-cases.json').read_text())
    for item in cases['cases']:
        label=item['label']
        assert_local(label,item['stdoutSha256'],'stdout.json')
        assert_local(label,item['stderrSha256'],'stderr.txt')
        assert_local(label,item['issueCsvSha256'],'issues.csv')
        assert item['command'][item['command'].index('--target')+1]=='mssql'
        assert item['database'] in DB.values()
        checks.append({'label':label,'command':item['command'],'localLogsMatch':True})
    assert len(checks)==13

    bootstrap=[]
    for name, database in DB.items():
        path=EVIDENCE/f'gate4-bootstrap-{name.lower()}.json'
        item=json.loads(path.read_text())
        assert item['database']==database and item['formalWrites']==0
        assert item['existingRows']==1176
        bootstrap.append({'database':database,'receipt':str(path.relative_to(DOC)),
            'sha256':sha(path),'sourceScriptSha256':sha(ORACLE/'bootstrap_gate4.py')})
    assert len({x['sourceScriptSha256'] for x in bootstrap})==1
    v2_path=EVIDENCE/'gate4-main-sql-oracle-v2.json'
    v2=json.loads(v2_path.read_text())
    assert v2['sqlRowsCompared']==1184 and v2['sqlBusinessCellsCompared']==9472
    assert v2['differentCells']==0
    assert (EVIDENCE/'gate4-main-sql-oracle-9472-prereview.json').read_bytes()==v2_path.read_bytes()
    legacy=json.loads((EVIDENCE/'gate4-main-sql-oracle-v1-reconstructed.json').read_text())
    assert legacy['sqlBusinessCellsCompared']==4736 and legacy['differentCells']==0
    assert (EVIDENCE/'gate4-cases.exit').read_text().strip()=='0'

    commands={
      'gate4-original-flat-json-oracle.json':'python3 oracle/verify_gate4_oracle.py > evidence/gate4-original-flat-json-oracle.json',
      'gate4-main-import-commands.json':'inline Python summarizer over original main-tvedb-first/main-moe-first CLI logs; each exact CLI argv in receipt',
      'gate4-main-sql-oracle.json':'python3 oracle/verify_gate4_sql.py > evidence/gate4-main-sql-oracle.json (overwritten historical path; now 9472)',
      'gate4-main-sql-oracle-9472-prereview.json':'cp evidence/gate4-main-sql-oracle.json evidence/gate4-main-sql-oracle-9472-prereview.json',
      'gate4-main-sql-oracle-v1-reconstructed.json':'derived by replacing 9472 with 4736 in prereview JSON; reconstruction, not original file',
      'gate4-main-sql-oracle-v2.json':'PYTHONDONTWRITEBYTECODE=1 python3 oracle/verify_gate4_sql.py > evidence/gate4-main-sql-oracle-v2.json',
      'gate4-cases.json':'python3 oracle/replay_gate4_cases.py > /tmp/udb-teacher19-gate4-cases.stdout.txt',
      'gate4-cases.exit':'exit status captured from replay_gate4_cases.py invocation',
      'gate4-scenario-postconditions.json':'python3 oracle/verify_gate4_scenarios.py > evidence/gate4-scenario-postconditions.json',
      'gate4-environment-schema-v2.json':'PYTHONDONTWRITEBYTECODE=1 python3 oracle/verify_gate4_environment.py > evidence/gate4-environment-schema-v2.json',
      'gate4-environment.json':'ad hoc inline Python SELECT, preserved as historical; replaced by reproducible environment-schema-v2',
      'gate4-schema-parity.json':'ad hoc inline Python SELECT, preserved as historical; replaced by reproducible environment-schema-v2',
    }
    for name in DB:
        filename=f'gate4-bootstrap-{name.lower()}.json'
        commands[filename]=(f'bootstrap_gate4.bootstrap("{DB[name]}") via Python; '
            'MAIN invoked as python3 oracle/bootstrap_gate4.py <database>; '
            'remaining six invoked in one inline Python loop')
    scripts={
      'gate4-original-flat-json-oracle.json':'verify_gate4_oracle.py',
      'gate4-main-import-commands.json':'verify_gate4_oracle.py',
      'gate4-main-sql-oracle-v2.json':'verify_gate4_sql.py',
      'gate4-main-sql-oracle-9472-prereview.json':'verify_gate4_sql.py',
      'gate4-cases.json':'replay_gate4_cases.py',
      'gate4-cases.exit':'replay_gate4_cases.py',
      'gate4-scenario-postconditions.json':'verify_gate4_scenarios.py',
      'gate4-environment-schema-v2.json':'verify_gate4_environment.py',
    }
    for name in DB:
        scripts[f'gate4-bootstrap-{name.lower()}.json']='bootstrap_gate4.py'
    artifacts_list=[]
    for path in sorted(EVIDENCE.glob('gate4*')):
        if path.name=='gate4-artifact-provenance.json': continue
        assert path.name in commands,path.name
        artifacts_list.append({'artifact':str(path.relative_to(DOC)),
            'sha256':sha(path),'originCommand':commands[path.name],
            'sourceScript':scripts.get(path.name),
            'sourceScriptSha256':sha(ORACLE/scripts[path.name]) if path.name in scripts else None,
            'classification':('reconstructed_history' if 'v1-reconstructed' in path.name
                              else 'superseded_history' if path.name in ('gate4-environment.json',
                                  'gate4-schema-parity.json','gate4-main-sql-oracle.json')
                              else 'current_or_original_receipt')})
    return {'schema':'teacher19.gate4.provenance.v1',
        'capturedUtc':datetime.now(timezone.utc).isoformat(),
        'formalWrites':0,'credentialsStored':False,
        'localRawLogRoot':str(LOCAL),'localCliRunCountVerified':len(checks),
        'localCliRunChecks':checks,'bootstrapReceipts':bootstrap,
        'sqlOracleV2':{'command':commands['gate4-main-sql-oracle-v2.json'],
            'scriptSha256':sha(ORACLE/'verify_gate4_sql.py'),
            'outputSha256':sha(v2_path),'rows':1184,'fieldsPerRow':8,'fieldsCompared':9472},
        'artifacts':artifacts_list,'allLocalLogHashesMatch':True}


if __name__=='__main__':
    print(json.dumps(main(),ensure_ascii=False,indent=2))
