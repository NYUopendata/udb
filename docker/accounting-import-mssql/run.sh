#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ENV_FILE="${SCRIPT_DIR}/.env"

if [ ! -f "${ENV_FILE}" ]; then
  cp "${SCRIPT_DIR}/.env.example" "${ENV_FILE}"
  echo "[accounting-db] Created ${ENV_FILE} from .env.example"
fi

set -a
# shellcheck disable=SC1090
source "${ENV_FILE}"
set +a

: "${SOURCE_EXCEL_DIR:?SOURCE_EXCEL_DIR is required}"

GENERATED_DIR="${SCRIPT_DIR}/.local/generated"
mkdir -p "${GENERATED_DIR}"

python3 "${SCRIPT_DIR}/scripts/render-queryservice-schema-from-erd.py" \
  --erd-tables-dir "${SCRIPT_DIR}/../../Docs/ERD/HEIP_114_PRODUCTION/tables" \
  --erd-views-dir "${SCRIPT_DIR}/../../Docs/ERD/HEIP_114_PRODUCTION/views" \
  --output "${GENERATED_DIR}/01-queryservice-schema.sql"

python3 "${SCRIPT_DIR}/scripts/render-accounting-schema-from-erd.py" \
  --erd-tables-dir "${SCRIPT_DIR}/../../Docs/ERD/HEIP_114_PRODUCTION/tables" \
  --output "${GENERATED_DIR}/02-accounting-schema.sql"

python3 "${SCRIPT_DIR}/scripts/render-institutional-evaluation-schema-from-authority.py" \
  --erd-tables-dir "${SCRIPT_DIR}/../../Docs/ERD/HEIP_114_PRODUCTION/tables" \
  --log-authority "${SCRIPT_DIR}/../../Docs/DatabasePatches/20260113_sird_institutional_evaluation_cycle3_fix.sql" \
  --output "${GENERATED_DIR}/02-institutional-evaluation-schema.sql"

python3 "${SCRIPT_DIR}/scripts/generate-university-seed.py" \
  --source-dir "${SOURCE_EXCEL_DIR}" \
  --output "${GENERATED_DIR}/03-seed-universities.sql" \
  --report "${GENERATED_DIR}/university-seed-report.json"

docker compose --env-file "${ENV_FILE}" -f "${SCRIPT_DIR}/docker-compose.yml" build accounting-db-init
docker compose --env-file "${ENV_FILE}" -f "${SCRIPT_DIR}/docker-compose.yml" up -d mssql
docker compose --env-file "${ENV_FILE}" -f "${SCRIPT_DIR}/docker-compose.yml" run --rm accounting-db-init

echo "[accounting-db] Ready on localhost:${MSSQL_PORT:-14334}, database ${DB_NAME:-IPWEB_ACCOUNTING_IT}"
