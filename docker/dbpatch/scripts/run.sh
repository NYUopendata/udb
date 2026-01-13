#!/usr/bin/env bash
set -euo pipefail

: "${MSSQL_HOST:=mssql}"
: "${MSSQL_PORT:=1433}"
: "${MSSQL_USER:=sa}"
: "${MSSQL_PASSWORD:?MSSQL_PASSWORD is required}"

: "${DB_NAME:=UDB_CI}"

: "${PATCH_ID_SUFFIX:?PATCH_ID_SUFFIX is required}"
: "${TRX_USER_KEY:=Robot}"
: "${TRX_USER_SERIAL_KEY:=1}"

: "${PATCH_PATH:=Docs/DatabasePatches/20260113_sird_institutional_evaluation_cycle3_fix.sql}"
: "${BOOTSTRAP_PATH:=Docs/DatabasePatches/_ci/bootstrap_sird_institutional_evaluation_schema_seed.sql}"

echo "[dbpatch] Waiting for SQL Server at ${MSSQL_HOST},${MSSQL_PORT}..."
for i in {1..60}; do
  if sqlcmd -S "${MSSQL_HOST},${MSSQL_PORT}" -U "${MSSQL_USER}" -P "${MSSQL_PASSWORD}" -Q "SELECT 1" >/dev/null 2>&1; then
    echo "[dbpatch] SQL Server is ready"
    break
  fi
  sleep 2
done

echo "[dbpatch] Bootstrap schema/seed: ${BOOTSTRAP_PATH}"
sqlcmd -S "${MSSQL_HOST},${MSSQL_PORT}" -U "${MSSQL_USER}" -P "${MSSQL_PASSWORD}" -b \
  -i "/workspace/${BOOTSTRAP_PATH}"

echo "[dbpatch] Apply patch: ${PATCH_PATH} (DB=${DB_NAME})"
sqlcmd -S "${MSSQL_HOST},${MSSQL_PORT}" -U "${MSSQL_USER}" -P "${MSSQL_PASSWORD}" -d "${DB_NAME}" -b \
  -v PatchId="${PATCH_ID_SUFFIX}" TrxUserKey="${TRX_USER_KEY}" TrxUserSerialKey="${TRX_USER_SERIAL_KEY}" \
  -i "/workspace/${PATCH_PATH}"

echo "[dbpatch] Done"
