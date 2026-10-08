"""Run the public 教9 command against an explicit local acceptance database only."""
import argparse
import json
import os
import subprocess
from pathlib import Path

from bootstrap_isolated import ALLOWED, DOC, ROOT, local_options


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--database', required=True, choices=sorted(ALLOWED))
    parser.add_argument('--target', choices=['json', 'mssql'], required=True)
    parser.add_argument('--result', type=Path, required=True)
    args = parser.parse_args()
    normalized = next((DOC / '.local/normalized').glob('*.normalized.xlsx'))
    manifest = next((DOC / '.local/normalized').glob('*.manifest.json'))
    cli = ROOT / 'src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll'
    opts = local_options()
    env = os.environ.copy()
    env['IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT'] = 'Test'
    env['IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING'] = (
        f"Server=127.0.0.1,14349;Database={args.database};User Id=sa;"
        f"Password={opts['password']};Encrypt=false;TrustServerCertificate=true")
    command = ['dotnet', str(cli), 'teacher-private-inside-salary', 'import',
               '--file', str(normalized), '--manifest', str(manifest),
               '--config', str(DOC / 'normalization.json'), '--target', args.target]
    done = subprocess.run(command, cwd=ROOT, env=env, capture_output=True, text=True)
    args.result.parent.mkdir(parents=True, exist_ok=True)
    args.result.write_text(done.stdout)
    parsed = json.loads(done.stdout) if done.stdout.strip() else None
    print(json.dumps({'database': args.database, 'target': args.target,
          'exitCode': done.returncode, 'stdoutPath': str(args.result),
          'stderrPresent': bool(done.stderr),
          'transactionStatus': parsed.get('transactionStatus') if parsed else None,
          'totals': parsed.get('totals') if parsed else None,
          'issueCount': len(parsed.get('issues', [])) if parsed else None},
          ensure_ascii=False))
    if done.stderr:
        raise RuntimeError(done.stderr[:300])
    raise SystemExit(done.returncode)


if __name__ == '__main__':
    main()
