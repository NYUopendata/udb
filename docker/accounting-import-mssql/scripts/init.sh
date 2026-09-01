#!/usr/bin/env bash
set -euo pipefail

resolve_sqlcmd() {
  if command -v sqlcmd >/dev/null 2>&1; then
    command -v sqlcmd
    return 0
  fi

  for candidate in \
    /opt/mssql-tools18/bin/sqlcmd \
    /opt/mssql-tools/bin/sqlcmd \
    /opt/mssql-tools17/bin/sqlcmd; do
    if [ -x "$candidate" ]; then
      echo "$candidate"
      return 0
    fi
  done

  return 1
}

SQLCMD="$(resolve_sqlcmd)" || {
  echo "[accounting-db] ERROR: sqlcmd not found" >&2
  find /opt -maxdepth 4 -name sqlcmd -type f -print || true
  exit 127
}

: "${MSSQL_HOST:=mssql}"
: "${MSSQL_PORT:=1433}"
: "${MSSQL_USER:=sa}"
: "${MSSQL_PASSWORD:?MSSQL_PASSWORD is required}"
: "${DB_NAME:=IPWEB_ACCOUNTING_IT}"
: "${SCHEMA_ROOT:=docker/accounting-import-mssql/sql}"
: "${QUERYSERVICE_SCHEMA_PATH:=docker/accounting-import-mssql/.local/generated/01-queryservice-schema.sql}"
: "${ACCOUNTING_SCHEMA_PATH:=docker/accounting-import-mssql/.local/generated/02-accounting-schema.sql}"
: "${INSTITUTIONAL_EVALUATION_SCHEMA_PATH:=docker/accounting-import-mssql/.local/generated/02-institutional-evaluation-schema.sql}"
: "${UNIVERSITY_SEED_PATH:=docker/accounting-import-mssql/.local/generated/03-seed-universities.sql}"

if [[ ! "${DB_NAME}" =~ ^[A-Za-z0-9_]+$ ]]; then
  echo "[accounting-db] ERROR: DB_NAME must match ^[A-Za-z0-9_]+$ for deterministic local SQL rendering" >&2
  exit 64
fi

run_sql() {
  local database="$1"
  local file="$2"
  local rendered="/tmp/$(basename "$file")"

  echo "[accounting-db] sqlcmd -d ${database} -i ${file}"
  sed "s/\$(DB_NAME)/${DB_NAME}/g" "/workspace/${file}" > "${rendered}"
  "$SQLCMD" \
    -S "${MSSQL_HOST},${MSSQL_PORT}" \
    -U "${MSSQL_USER}" \
    -P "${MSSQL_PASSWORD}" \
    -d "${database}" \
    -b \
    -i "${rendered}"
}

echo "[accounting-db] Waiting for SQL Server at ${MSSQL_HOST},${MSSQL_PORT}..."
for i in {1..90}; do
  if "$SQLCMD" -S "${MSSQL_HOST},${MSSQL_PORT}" -U "${MSSQL_USER}" -P "${MSSQL_PASSWORD}" -Q "SELECT 1" >/dev/null 2>&1; then
    echo "[accounting-db] SQL Server is ready"
    break
  fi
  if [ "$i" -eq 90 ]; then
    echo "[accounting-db] ERROR: SQL Server was not ready after 180 seconds" >&2
    exit 1
  fi
  sleep 2
done

if [ ! -f "/workspace/${UNIVERSITY_SEED_PATH}" ]; then
  echo "[accounting-db] ERROR: generated seed not found: ${UNIVERSITY_SEED_PATH}" >&2
  echo "[accounting-db] Run docker/accounting-import-mssql/run.sh so the seed is generated before compose starts." >&2
  exit 2
fi

if [ ! -f "/workspace/${ACCOUNTING_SCHEMA_PATH}" ]; then
  echo "[accounting-db] ERROR: generated accounting schema not found: ${ACCOUNTING_SCHEMA_PATH}" >&2
  echo "[accounting-db] Run docker/accounting-import-mssql/run.sh so ERD-backed schema is generated before compose starts." >&2
  exit 2
fi

if [ ! -f "/workspace/${QUERYSERVICE_SCHEMA_PATH}" ]; then
  echo "[accounting-db] ERROR: generated queryservice schema not found: ${QUERYSERVICE_SCHEMA_PATH}" >&2
  echo "[accounting-db] Run docker/accounting-import-mssql/run.sh so ERD-backed QueryService schema is generated before compose starts." >&2
  exit 2
fi

if [ ! -f "/workspace/${INSTITUTIONAL_EVALUATION_SCHEMA_PATH}" ]; then
  echo "[accounting-db] ERROR: generated institutional-evaluation schema not found: ${INSTITUTIONAL_EVALUATION_SCHEMA_PATH}" >&2
  echo "[accounting-db] Run docker/accounting-import-mssql/run.sh so governed schema is generated before compose starts." >&2
  exit 2
fi

run_sql master "${SCHEMA_ROOT}/00-create-database.sql"
run_sql "${DB_NAME}" "${QUERYSERVICE_SCHEMA_PATH}"
run_sql "${DB_NAME}" "${ACCOUNTING_SCHEMA_PATH}"
run_sql "${DB_NAME}" "${INSTITUTIONAL_EVALUATION_SCHEMA_PATH}"
run_sql "${DB_NAME}" "${SCHEMA_ROOT}/03-reference-seed.sql"
run_sql "${DB_NAME}" "${UNIVERSITY_SEED_PATH}"
run_sql "${DB_NAME}" "${SCHEMA_ROOT}/04-clear-report-tables.sql"
run_sql "${DB_NAME}" "${SCHEMA_ROOT}/90-verify.sql"

echo "[accounting-db] Done"
