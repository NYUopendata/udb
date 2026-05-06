#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(cd "${SCRIPT_DIR}/../.." && pwd)"
ENV_FILE="${SCRIPT_DIR}/.env"

if [ ! -f "${ENV_FILE}" ]; then
  echo "[accounting-db] ERROR: ${ENV_FILE} not found. Run docker/accounting-import-mssql/run.sh first or copy .env.example." >&2
  exit 1
fi

set -a
# shellcheck disable=SC1090
source "${ENV_FILE}"
set +a

: "${MSSQL_SA_PASSWORD:?MSSQL_SA_PASSWORD is required}"

TARGET="${REPO_ROOT}/src/cli/src/IPWeb.AccountingImport.Cli/appsettings.local.json"
PORT="${MSSQL_PORT:-14334}"
DATABASE="${DB_NAME:-IPWEB_ACCOUNTING_IT}"

python3 - "$TARGET" "$PORT" "$DATABASE" <<'PY'
import json
import os
import sys
from pathlib import Path

target, port, database = sys.argv[1:]
connection_string = (
    f"Server=localhost,{port};"
    f"Database={database};"
    f"User Id=sa;"
    f"Password={os.environ['MSSQL_SA_PASSWORD']};"
    "Encrypt=True;"
    "TrustServerCertificate=True"
)
Path(target).write_text(
    json.dumps(
        {
            "EnvironmentName": "Test",
            "ConnectionStrings": {
                "HEIP_Conn_Debug": connection_string,
                "HEIP_Conn_Test": connection_string,
            },
        },
        ensure_ascii=False,
        indent=2,
    ) + "\n",
    encoding="utf-8",
)
print(f"[accounting-db] Wrote {target}")
PY
