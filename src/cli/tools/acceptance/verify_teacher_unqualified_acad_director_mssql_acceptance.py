#!/usr/bin/env python3
"""Independent 教12 source/CLI/isolated SQL replay; formal connection is SELECT-only."""

import argparse
import hashlib
import json
import os
import pathlib
import re
import subprocess
import sys
import xml.etree.ElementTree as ET

import openpyxl
import pymssql


ROOT = pathlib.Path(__file__).resolve().parents[4]
DOC = ROOT / "src/cli/docs/teacher/report-migration/teacher-unqualified-acad-director"
EVIDENCE = DOC / "evidence"
RUN_DIR = pathlib.Path("/tmp/udb-teacher12-gate4")
SOURCE_ROOT = pathlib.Path("/home/cys/external/plan-work/匯入資料")
SOURCES = {
    "tvedb": ("11410/資訊公開/教育部/技職司/教12. 學校學術主管不符合聘任資格統計表-以「校」統計.xlsx", "工作表1", 11),
    "hedb": ("11410/資訊公開/教育部/高教司/教12. 高教-學校學術主管不符合聘任資格統計表-以「校」統計.xlsx", "工作表2", 12),
}
DBS = {name: "IPWEB_TEACHER12_" + name.upper() + "_20261012"
       for name in ("main", "partial", "null_diff", "text_diff", "fault")}
TARGET = "dbo.SIRD_UNQUALIFIED_ACAD_DIRECTOR"
COLLATION = "Chinese_Taiwan_Stroke_CI_AS"


def sha(path):
    return hashlib.sha256(pathlib.Path(path).read_bytes()).hexdigest()


def must(condition, message):
    if not condition:
        raise AssertionError(message)


def formal_connection():
    add = next(x for x in ET.parse(ROOT / "ImportExcel/App.config").getroot()
               .findall(".//connectionStrings/add") if x.get("name") == "HEIP_Conn")
    parts = {k.strip().lower(): v.strip() for item in add.get("connectionString").split(";")
             if "=" in item for k, v in [item.split("=", 1)]}
    return pymssql.connect(server=parts["data source"], user=parts["user id"],
                           password=parts["password"], database=parts["initial catalog"],
                           autocommit=False)


def local_connection(db="master"):
    return pymssql.connect(server="127.0.0.1", port=14352, user="sa",
                           password=(RUN_DIR / "local-sa-password").read_text(),
                           database=db, autocommit=True)


def rows(cursor, query, args=()):
    cursor.execute(query, args)
    return cursor.fetchall()


SCHEMA_QUERY = """
SELECT c.column_id,c.name,t.name,c.max_length,c.is_nullable,c.is_identity,c.collation_name
FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id
WHERE c.object_id=OBJECT_ID('dbo.SIRD_UNQUALIFIED_ACAD_DIRECTOR') ORDER BY c.column_id
"""
INDEX_QUERY = """
SELECT i.name,i.is_unique,i.is_primary_key,ic.key_ordinal,c.name
FROM sys.indexes i JOIN sys.index_columns ic ON i.object_id=ic.object_id AND i.index_id=ic.index_id
JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
WHERE i.object_id=OBJECT_ID('dbo.SIRD_UNQUALIFIED_ACAD_DIRECTOR')
ORDER BY i.index_id,ic.key_ordinal
"""


def source_oracle():
    import glob
    oracle = []
    args = ["teacher-unqualified-acad-director", "import"]
    source_info = {}
    for source_id, (rel, sheet, count) in SOURCES.items():
        original = SOURCE_ROOT / rel
        flat = pathlib.Path(glob.glob(f"/tmp/udb-teacher12-gate2/{source_id}/*.normalized.xlsx")[0])
        manifest = pathlib.Path(glob.glob(f"/tmp/udb-teacher12-gate2/{source_id}/*.manifest.json")[0])
        mapping = DOC / f"normalization-{source_id}.json"
        wb = openpyxl.load_workbook(original, read_only=True, data_only=True)
        sheet_obj = wb[sheet]
        original_rows = [["" if cell is None else str(cell) for cell in row]
                         for row in sheet_obj.iter_rows(min_row=1, max_row=count + 1,
                                                       min_col=1, max_col=8, values_only=True)]
        wb.close()
        wb = openpyxl.load_workbook(flat, read_only=True, data_only=True)
        flat_rows = [["" if cell is None else str(cell) for cell in row]
                     for row in wb[sheet].iter_rows(min_row=1, max_row=count + 1,
                                                     min_col=1, max_col=8, values_only=True)]
        wb.close()
        must(original_rows == flat_rows, f"{source_id} original/normalized differs")
        for number, cells in enumerate(original_rows[1:], 2):
            must(len(cells) == 8, f"{source_id}:{number} missing cells")
            oracle.append({"source": source_id, "sourceRowNumber": number,
                           "originalCells": cells})
        source_info[source_id] = {"sourceSha256": sha(original), "outputSha256": sha(flat),
                                  "rows": count, "cellsCompared": (count + 1) * 8,
                                  "sourceSheet": sheet}
        args += [f"--{source_id}-file", str(flat), f"--{source_id}-manifest", str(manifest),
                 f"--{source_id}-config", str(mapping)]
    return oracle, source_info, args


def formal_snapshot(oracle):
    ids = sorted({r["originalCells"][3] for r in oracle})
    conn = formal_connection()
    try:
        cur = conn.cursor()
        columns = rows(cur, SCHEMA_QUERY)
        indexes = rows(cur, INDEX_QUERY)
        refs = rows(cur, """
            SELECT UNIVERSITY_ID,UNIVERSITY_KEY,UNIVERSITY_NAME,ACTIVE,IS_OLD
            FROM dbo.SYS_B_UNIVERSITY
            WHERE RIGHT('00'+CAST(UNIVERSITY_ID AS VARCHAR),4) IN %s
              AND ACTIVE='Y' AND (IS_OLD IS NULL OR IS_OLD<>'Y')
            ORDER BY UNIVERSITY_ID,UNIVERSITY_KEY
        """, (tuple(ids),))
        existing = rows(cur, "SELECT COUNT(*) FROM dbo.SIRD_UNQUALIFIED_ACAD_DIRECTOR WHERE [YEAR]=114 AND DATA_SOURCE='MOE'")[0][0]
        conn.rollback()
    finally:
        conn.close()
    must(len(columns) == 14, "formal target columns != 14")
    must(len(refs) == len(ids), "formal university references not unique")
    refmap = {str(r[0]).rjust(4, "0"): r[1] for r in refs}
    must(set(refmap) == set(ids), "formal university ids differ")
    return {"columns": columns, "indexes": indexes, "universityReferences": refs,
            "formal114MoeCount": existing}, refmap


def setup_db(db, refs):
    conn = local_connection()
    cur = conn.cursor()
    cur.execute(f"IF DB_ID('{db}') IS NOT NULL BEGIN ALTER DATABASE [{db}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{db}] END")
    cur.execute(f"CREATE DATABASE [{db}] COLLATE {COLLATION}")
    conn.close()
    conn = local_connection(db)
    cur = conn.cursor()
    cur.execute("""
        CREATE TABLE dbo.SYS_B_UNIVERSITY(
          UNIVERSITY_ID varchar(4) NOT NULL, UNIVERSITY_KEY varchar(12) NOT NULL,
          UNIVERSITY_NAME nvarchar(200) NOT NULL, ACTIVE varchar(1) NOT NULL,
          IS_OLD varchar(1) NULL)
    """)
    cur.executemany("INSERT INTO dbo.SYS_B_UNIVERSITY VALUES (%s,%s,%s,%s,%s)", refs)
    cur.execute("CREATE TABLE dbo.SYS_SEQ(ID varchar(12) NOT NULL PRIMARY KEY, NOW_VALUE int NOT NULL)")
    cur.execute("INSERT INTO dbo.SYS_SEQ VALUES ('SEQ_RPT',0)")
    cur.execute("""
        CREATE TABLE dbo.SIRD_UNQUALIFIED_ACAD_DIRECTOR(
          RPT_SEQ int IDENTITY(1,1) NOT NULL CONSTRAINT PK_SIRD_UNQUALIFIED_ACAD_DIRECTOR PRIMARY KEY,
          UNQUALIFIED_DIRECTOR_KEY varchar(12) NOT NULL,
          UNQUALIFIED_DIRECTOR_SERIAL_KEY int NOT NULL,
          [YEAR] int NOT NULL, DATA_SOURCE varchar(12) NOT NULL,
          UNIVERSITY_KEY varchar(12) NOT NULL, UNIT_NAME varchar(200) NOT NULL,
          MANAGER_TYPE varchar(12) NOT NULL, HAVE_DATA varchar(1) NOT NULL,
          ACTIVE varchar(1) NOT NULL, TRX_DATE varchar(19) NOT NULL,
          TRX_USER_KEY varchar(12) NOT NULL, TRX_USER_SERIAL_KEY int NOT NULL,
          COMMENT nvarchar(200) NULL,
          CONSTRAINT UK_SIRD_UNQUALIFIED_ACAD_DIRECTOR UNIQUE
            ([YEAR],DATA_SOURCE,UNIVERSITY_KEY,UNIT_NAME,MANAGER_TYPE))
    """)
    meta = {"columns": rows(cur, SCHEMA_QUERY), "indexes": rows(cur, INDEX_QUERY)}
    conn.close()
    return meta


def cli(db, args, target="mssql"):
    env = os.environ.copy()
    secret = (RUN_DIR / "local-sa-password").read_text()
    env["IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING"] = (
        f"Server=127.0.0.1,14352;Database={db};User Id=sa;Password={secret};"
        "Encrypt=False;TrustServerCertificate=True")
    command = ["dotnet", "run", "--no-build", "--project",
               str(ROOT / "src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj"),
               "--", *args, "--target", target]
    p = subprocess.run(command, cwd=ROOT, env=env, capture_output=True, text=True)
    try:
        result = json.loads(p.stdout)
    except json.JSONDecodeError as exc:
        raise AssertionError(f"CLI did not return JSON: {p.stderr[:400]}") from exc
    return p.returncode, result


def snapshot(db):
    conn = local_connection(db)
    cur = conn.cursor()
    values = rows(cur, """
        SELECT UNQUALIFIED_DIRECTOR_KEY,UNQUALIFIED_DIRECTOR_SERIAL_KEY,[YEAR],DATA_SOURCE,
          UNIVERSITY_KEY,CONVERT(varbinary(200),UNIT_NAME),MANAGER_TYPE,HAVE_DATA,ACTIVE,
          TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,COMMENT
        FROM dbo.SIRD_UNQUALIFIED_ACAD_DIRECTOR
        ORDER BY UNIVERSITY_KEY,UNIT_NAME,MANAGER_TYPE
    """)
    seq = rows(cur, "SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")[0][0]
    conn.close()
    serial = [[x.hex() if isinstance(x, bytes) else x for x in row] for row in values]
    digest = hashlib.sha256(json.dumps(serial, ensure_ascii=False, sort_keys=True).encode()).hexdigest()
    return {"rowCount": len(values), "seqRpt": seq, "digest": digest, "rows": values}


def full_rows(db):
    """All 14 target columns, including the identity and original audit values."""
    conn = local_connection(db)
    cur = conn.cursor()
    result = rows(cur, """
        SELECT RPT_SEQ,UNQUALIFIED_DIRECTOR_KEY,UNQUALIFIED_DIRECTOR_SERIAL_KEY,
          [YEAR],DATA_SOURCE,UNIVERSITY_KEY,CONVERT(varbinary(200),UNIT_NAME),
          MANAGER_TYPE,HAVE_DATA,ACTIVE,TRX_DATE,TRX_USER_KEY,
          TRX_USER_SERIAL_KEY,COMMENT
        FROM dbo.SIRD_UNQUALIFIED_ACAD_DIRECTOR
        ORDER BY UNIVERSITY_KEY,UNIT_NAME,MANAGER_TYPE
    """)
    conn.close()
    return result


def compare_sql(oracle, preview, snap, refmap, expected_active=None):
    expected = {}
    for source in oracle:
        cells = source["originalCells"]
        typ = {"學術(學院)主管": "Col", "學術(系、所、學位學程)主管": "Dept",
               "學術(科)主管": "Div"}[cells[5]]
        key = (refmap[cells[3]], cells[6], typ)
        must(key not in expected, f"oracle duplicate {key}")
        expected[key] = cells[7]
    must(len(snap["rows"]) == len(expected), "SQL row count differs")
    business_keys = [row[0] for row in snap["rows"]]
    must(len(set(business_keys)) == len(expected) and
         all(re.fullmatch(r"[0-9A-F]{12}", key) for key in business_keys),
         "SQL business keys invalid or repeated")
    checked = 0
    max_bytes = 0
    empty_comments = 0
    for row in snap["rows"]:
        (_, serial, year, source, school, unit_bytes, typ, have, active,
         trx_date, trx_user, trx_serial, comment) = row
        must(isinstance(unit_bytes, bytes), "SQL UNIT_NAME raw bytes unavailable")
        unit = unit_bytes.decode("big5", "strict")
        max_bytes = max(max_bytes, len(unit_bytes))
        key = (school, unit, typ)
        must(key in expected, f"SQL unexpected key {key}")
        must((serial, year, source, have, trx_user, trx_serial) == (1, 114, "MOE", "Y", "Robot", 1),
             f"SQL fixed values differ {key}")
        must(comment == expected[key], f"SQL COMMENT differs {key}")
        empty_comments += comment == ""
        must(len(unit_bytes) <= 200 and unit.encode("big5") == unit_bytes, f"varchar bytes differ {key}")
        if expected_active is not None:
            must(active == expected_active(key), f"ACTIVE differs {key}")
        must(len(trx_date) == 19, "TRX_DATE length differs")
        checked += 12
    must(preview["totals"]["original"] == 23 and preview["totals"]["written"] == 0,
         "preview totals differ")
    must(len(preview["rows"]) == len(oracle), "preview row count differs")
    for p, o in zip(preview["rows"], oracle):
        must((p["source"], p["sourceRowNumber"], p["originalCells"]) ==
             (o["source"], o["sourceRowNumber"], o["originalCells"]), "preview original differs")
        c = o["originalCells"]
        must((p["target"]["UniversityKey"], p["target"]["UnitName"],
              p["target"]["Comment"]) == (refmap[c[3]], c[6], c[7]), "preview target differs")
    must(empty_comments == 13, "SQL blank COMMENT count differs")
    return {"sqlBusinessFieldsChecked": checked, "maxUnitNameBytes": max_bytes,
            "emptyStringComments": empty_comments, "nonemptyComments": len(expected) - empty_comments,
            "previewOriginalCellsChecked": len(oracle) * 8}


def seed_from_main(db, count, null_comment=False, text_diff=False):
    conn = local_connection(db)
    cur = conn.cursor()
    source = DBS["main"]
    predicate = "COMMENT <> N''" if text_diff else "COMMENT = N''"
    cur.execute(f"""
        INSERT INTO dbo.SIRD_UNQUALIFIED_ACAD_DIRECTOR
        (UNQUALIFIED_DIRECTOR_KEY,UNQUALIFIED_DIRECTOR_SERIAL_KEY,[YEAR],DATA_SOURCE,
         UNIVERSITY_KEY,UNIT_NAME,MANAGER_TYPE,HAVE_DATA,ACTIVE,TRX_DATE,
         TRX_USER_KEY,TRX_USER_SERIAL_KEY,COMMENT)
        SELECT TOP {count} UNQUALIFIED_DIRECTOR_KEY,UNQUALIFIED_DIRECTOR_SERIAL_KEY,[YEAR],
          DATA_SOURCE,UNIVERSITY_KEY,UNIT_NAME,MANAGER_TYPE,HAVE_DATA,'Y',TRX_DATE,
          TRX_USER_KEY,TRX_USER_SERIAL_KEY,COMMENT
        FROM [{source}].dbo.SIRD_UNQUALIFIED_ACAD_DIRECTOR WHERE {predicate}
        ORDER BY RPT_SEQ
    """)
    if null_comment:
        cur.execute("UPDATE dbo.SIRD_UNQUALIFIED_ACAD_DIRECTOR SET COMMENT=NULL")
    if text_diff:
        cur.execute("UPDATE dbo.SIRD_UNQUALIFIED_ACAD_DIRECTOR SET COMMENT=N'異值備註'")
    cur.execute("UPDATE dbo.SYS_SEQ SET NOW_VALUE=%s WHERE ID='SEQ_RPT'", (count,))
    conn.close()


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.parse_args(argv)
    EVIDENCE.mkdir(exist_ok=True)
    oracle, sources, args = source_oracle()
    formal, refmap = formal_snapshot(oracle)
    refs = formal["universityReferences"]
    report = {"schema": "ipweb.teacher12.isolated-sql-acceptance.v1",
              "sourceOracle": sources, "formalReadOnly": {"columns": formal["columns"],
              "indexes": formal["indexes"], "universityReferences": refs,
              "existing114MoeRows": formal["formal114MoeCount"]}, "scenarios": {}}
    metas = {}
    for name, db in DBS.items():
        metas[name] = setup_db(db, refs)
        must(metas[name]["columns"] == formal["columns"], f"{name} schema differs")
        must(metas[name]["indexes"] == formal["indexes"], f"{name} indexes differ")
    report["isolatedSchemaParity"] = {"databases": DBS, "columns": 14, "indexColumns": 6,
                                       "allEqual": True}
    code, preview = cli(DBS["main"], args, "json")
    must(code == 0 and preview["transactionStatus"] == "preview", "JSON preview failed")
    must(snapshot(DBS["main"])["rowCount"] == 0, "JSON preview wrote rows")
    report["scenarios"]["preview"] = {"exit": code, "totals": preview["totals"]}
    code, result = cli(DBS["main"], args)
    main_snap = snapshot(DBS["main"])
    must(code == 0 and result["totals"]["written"] == 23 and main_snap["seqRpt"] == 23,
         "first import failed")
    report["scenarios"]["firstImport"] = {"exit": code, "totals": result["totals"],
                                          "snapshot": {k: main_snap[k] for k in ("rowCount", "seqRpt", "digest")},
                                          "oracle": compare_sql(oracle, preview, main_snap, refmap,
                                                                lambda _: "N")}
    code, result = cli(DBS["main"], args)
    same_snap = snapshot(DBS["main"])
    must(code == 0 and result["totals"]["ignored"] == 23 and
         (same_snap["digest"], same_snap["seqRpt"]) == (main_snap["digest"], 23),
         "preserved reimport differs")
    report["scenarios"]["reimport"] = {"exit": code, "totals": result["totals"],
                                       "digestUnchanged": True, "seqUnchanged": True}
    seed_from_main(DBS["partial"], 2)
    partial_before = snapshot(DBS["partial"])
    full_before = full_rows(DBS["partial"])
    code, result = cli(DBS["partial"], args)
    partial_after = snapshot(DBS["partial"])
    full_after = full_rows(DBS["partial"])
    preserved = {(r[4], r[5], r[6]) for r in partial_before["rows"]}
    old_by_key = {(r[5], r[6], r[7]): r for r in full_before}
    new_by_key = {(r[5], r[6], r[7]): r for r in full_after}
    must(len(old_by_key) == 2 and len(new_by_key) == 23,
         "partial natural key count differs")
    must(all(new_by_key.get(key) == original for key, original in old_by_key.items()),
         "partial existing rows changed in at least one of 14 columns")
    must(code == 0 and result["totals"]["ignored"] == 2 and result["totals"]["written"] == 21
         and partial_after["seqRpt"] == 23, "partial insert differs")
    partial_oracle = compare_sql(oracle, preview, partial_after, refmap,
                                lambda key: "Y" if (key[0], key[1].encode("big5"), key[2]) in preserved else "N")
    report["scenarios"]["partial"] = {"exit": code, "totals": result["totals"],
                                      "seqBefore": 2, "seqAfter": 23,
                                      "preservedRowsCompared": 2,
                                      "preservedColumnsComparedPerRow": 14,
                                      "allExistingColumnsUnchanged": True,
                                      "oracle": partial_oracle}
    for name, null_comment, text_diff in (("null_diff", True, False), ("text_diff", False, True)):
        seed_from_main(DBS[name], 1, null_comment, text_diff)
        before = snapshot(DBS[name])
        code, result = cli(DBS[name], args)
        after = snapshot(DBS[name])
        must(code == 2 and result["transactionStatus"] == "rejected"
             and result["totals"]["written"] == 0
             and (before["digest"], before["seqRpt"]) == (after["digest"], after["seqRpt"]),
             f"{name} rejection differs")
        must(any("COMMENT" in r["reason"] for r in result["rows"] if r["status"] == "rejected"),
             f"{name} reason missing")
        report["scenarios"][name] = {"exit": code, "totals": result["totals"],
                                     "digestUnchanged": True, "seqUnchanged": True}
    conn = local_connection(DBS["fault"])
    cur = conn.cursor()
    cur.execute("ALTER TABLE dbo.SIRD_UNQUALIFIED_ACAD_DIRECTOR ADD CONSTRAINT CK_T12_FAIL CHECK ([YEAR] <> 114)")
    conn.close()
    before = snapshot(DBS["fault"])
    code, result = cli(DBS["fault"], args)
    after = snapshot(DBS["fault"])
    fault_reasons = sorted({row["reason"] for row in result.get("rows", [])
                            if row["status"] == "rolled_back"})
    must(len(fault_reasons) == 1 and "CK_T12_FAIL" in fault_reasons[0],
         "fault result does not identify test CHECK constraint")
    must(code == 2 and result["transactionStatus"] == "rolled_back"
         and result["totals"]["rolledBack"] == 23 and result["totals"]["written"] == 0
         and (before["digest"], before["seqRpt"]) == (after["digest"], after["seqRpt"]),
         "real SQL fault rollback differs")
    conn = local_connection(DBS["fault"])
    conn.cursor().execute("ALTER TABLE dbo.SIRD_UNQUALIFIED_ACAD_DIRECTOR DROP CONSTRAINT CK_T12_FAIL")
    conn.close()
    code_retry, retry = cli(DBS["fault"], args)
    retry_snap = snapshot(DBS["fault"])
    must(code_retry == 0 and retry["totals"]["written"] == 23 and retry_snap["seqRpt"] == 23,
         "retry differs")
    retry_oracle = compare_sql(oracle, preview, retry_snap, refmap, lambda _: "N")
    report["scenarios"]["faultRetry"] = {"faultExit": code, "faultTotals": result["totals"],
                                         "faultCauseVerified": "CK_T12_FAIL",
                                         "faultReason": fault_reasons[0],
                                         "rollbackDigestUnchanged": True, "rollbackSeqUnchanged": True,
                                         "retryExit": code_retry, "retryTotals": retry["totals"],
                                         "oracle": retry_oracle}
    out = EVIDENCE / "gate4-evidence.json"
    out.write_text(json.dumps(report, ensure_ascii=False, indent=2, default=str) + "\n")
    print(json.dumps({"success": True, "evidence": str(out),
                      "sourceRows": len(oracle), "scenarios": list(report["scenarios"]),
                      "formalWrites": 0}, ensure_ascii=False))


if __name__ == "__main__":
    main()
