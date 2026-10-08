"""Run 教11 CLI against named local-only acceptance DBs; keep credentials in memory."""

import argparse
import glob
import hashlib
import json
import os
import subprocess
from pathlib import Path

from verify_original import ALLOWED, DOC, LOCAL, ROOT, local_options


def run(database, label, target):
    assert database in ALLOWED and target in ('json', 'mssql')
    assert label.replace('-', '').replace('_', '').isalnum()
    opts = local_options()
    connection = (f"Server={opts['server']},{opts['port']};Database={database};"
                  f"User Id={opts['user']};Password={opts['password']};"
                  'Encrypt=False;TrustServerCertificate=True')
    env = os.environ.copy()
    env['IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING'] = connection
    args = ['dotnet', 'run', '--no-build', '--project',
            str(ROOT / 'src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj'),
            '--', 'teacher-nonregular-count', 'import']
    for source in ('tvedb', 'hedb-main', 'hedb-correction'):
        directory = LOCAL / source
        files = glob.glob(str(directory / '*.normalized.xlsx'))
        manifests = glob.glob(str(directory / '*.manifest.json'))
        assert len(files) == len(manifests) == 1
        args += [f'--{source}-file', files[0], f'--{source}-manifest', manifests[0],
                 f'--{source}-config', str(DOC / f'normalization-{source}.json')]
    args += ['--target', target]
    result = subprocess.run(args, cwd=ROOT / 'src/cli', env=env,
                            capture_output=True, text=True)
    output_dir = LOCAL / 'gate4'
    output_dir.mkdir(exist_ok=True)
    stdout = output_dir / f'{label}.stdout.json'
    stderr = output_dir / f'{label}.stderr.log'
    stdout.write_text(result.stdout)
    stderr.write_text(result.stderr)
    (output_dir / f'{label}.exit').write_text(str(result.returncode) + '\n')
    payload = json.loads(result.stdout) if result.stdout else {}
    return {'schema': 'teacher11.gate4.cli-run.v1', 'database': database,
            'label': label, 'target': target, 'exit': result.returncode,
            'transactionStatus': payload.get('transactionStatus'),
            'totals': payload.get('totals'), 'errorCode': payload.get('code'),
            'stdoutPath': str(stdout), 'stdoutSha256': hashlib.sha256(result.stdout.encode()).hexdigest(),
            'stderrBytes': len(result.stderr), 'formalWrites': 0}


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('--database', choices=sorted(ALLOWED), required=True)
    parser.add_argument('--label', required=True)
    parser.add_argument('--target', choices=['json', 'mssql'], required=True)
    args = parser.parse_args()
    print(json.dumps(run(args.database, args.label, args.target), ensure_ascii=False))
