#!/usr/bin/env python3
"""Verify teacher 1-5 against raw Excel, the approved STAT profile, and formal view."""

import argparse
from collections import Counter
import hashlib
import json
from pathlib import Path

from openpyxl import load_workbook
import pymssql

from report_oracles.teacher_integration import appointment_degree_totals, stat_degree_comparison_label

RAW_SHA = "31ec9f601695b894d62b0f9f445fd42137316a91e4c824bbbdbc4ced00550aa6"
STAT_SHA = "9884ff07191c83ed02b20d53ca552d669baac455bb81f0edccecdf66cd1f0507"
TECH_SHA = "d4742f2a57929174b2b16d2dd30b7b5cf79f3e7430016a7454eb31087bbc886c"
VIEW = "OPENDATA_T_STAT_UNIVERSITY_REGULAR_TEACHER_PREPARE_BY_DEGREE_REPORT_VIEW"
NUMERIC = ("TOTAL", "PROFESSOR", "ASSOCIATE_PROFESSOR", "ASSISTANT_PROFESSOR", "LECTURER",
           "PROJECT_PROFESSOR", "PROJECT_ASSOCIATE_PROFESSOR", "PROJECT_ASSISTANT_PROFESSOR", "PROJECT_LECTURER",
           "TECHNOLOGY_PROFESSOR", "TECHNOLOGY_ASSOCIATE_PROFESSOR", "TECHNOLOGY_ASSISTANT_PROFESSOR",
           "TECHNOLOGY_LECTURER", "OTHER")
TEXT = ("BUILD_TYPE_ID", "UNIVERSITY_TYPE_ID", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME",
        "UNIVERSITY_ID", "UNIVERSITY_NAME", "OFFICIAL_POST_ID", "OFFICIAL_POST", "DEGREE", "DEGREE_NAME",
        "ACTIVE", "UNIVERSITY_KEY")
RAW_DEGREES = {"博士": "D", "碩士": "M", "學士": "B", "副學士": "B1", "其他": "O"}


def sha256(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def sheet_rows(path, name):
    book = load_workbook(path, read_only=True, data_only=True)
    try:
        return [["" if cell is None else str(cell).strip() for cell in row]
                for row in book[name].values]
    finally:
        book.close()


def connection(path, key, database, *, loopback):
    raw = json.loads(path.read_text())["ConnectionStrings"][key]
    parts = {name.strip().lower(): value.strip() for token in raw.split(";") if "=" in token
             for name, value in [token.split("=", 1)]}
    assert parts["database"] == database if loopback else database == "HEIP_114_PRODUCTION"
    if loopback:
        server, port = parts["server"].split(",")
        assert server == "127.0.0.1" and port.isdigit()
        return pymssql.connect(server=server, port=int(port), user=parts["user id"],
                               password=parts["password"], database=database, charset="UTF-8",
                               login_timeout=8, timeout=60, as_dict=True)
    return pymssql.connect(server=parts["data source"], user=parts["user id"],
                           password=parts["password"], database=database, charset="UTF-8",
                           login_timeout=8, timeout=60, as_dict=True,
                           appname="TeacherPreparedDegreeReadOnlyAcceptance")


def view_rows(db):
    with db.cursor() as cursor:
        cursor.execute("SELECT name FROM sys.columns WHERE object_id=OBJECT_ID(%s) ORDER BY column_id", ("dbo." + VIEW,))
        columns = [row["name"] for row in cursor.fetchall()]
        assert len(columns) == 27 and columns[0] == "YEAR" and set(columns) == {"YEAR", *TEXT, *NUMERIC}
        projection = ",".join(("[" + name + "]" if name == "YEAR" or name in NUMERIC else
                               "CONVERT(nvarchar(max),[" + name + "]) AS [" + name + "]") for name in columns)
        cursor.execute("SELECT " + projection + " FROM dbo.[" + VIEW + "] WHERE [YEAR]=114")
        return columns, list(cursor.fetchall())


def verify_stat(raw, stat):
    assert len(stat) == 477 and len(stat[0]) == 74 and len(stat[6:]) == 471
    assert stat[0][0] == "大專校院及宗教研修學院專任教師數-校別、學歷別"
    assert stat[2][5] == "學歷別"
    headers = [row[:] for row in stat[2:6]]
    for row in headers[:3]:
        previous = ""
        for column in range(6, 74):
            if row[column]:
                previous = row[column]
            else:
                row[column] = previous
    bucket = Counter()
    for row in raw:
        if row[7] != "專任":
            continue
        kind = "專業技術人員及教師" if row[13] in ("專業技術人員", "專業技術教師") else row[13]
        gender = {"M": "男", "F": "女"}.get(row[15], row[15])
        bucket[(row[0], row[3], row[12], row[10], kind, row[14], gender)] += int(row[16])
    covered = set()
    mapped_rows = mapped_cells = nonzero_buckets = mapped_people = 0
    for row in stat[6:]:
        assert row[0] == "114" and len(row) == 74
        degree = stat_degree_comparison_label(row[5], source_sha256=STAT_SHA, sheet_name="1-5")
        if row[5] == "專科":
            mapped_rows += 1
        for column in range(6, 74):
            key = (row[0], row[3], degree, headers[0][column][:3], headers[1][column],
                   headers[2][column], headers[3][column])
            covered.add(key)
            actual = int(row[column])
            assert actual == bucket[key], (row[:6], column + 1, actual, bucket[key])
            if row[5] == "專科":
                mapped_cells += 1
                if actual:
                    nonzero_buckets += 1
                    mapped_people += actual
    assert not set(bucket) - covered
    assert (mapped_rows, mapped_cells, nonzero_buckets, mapped_people) == (35, 2380, 49, 54)
    return {"rows": 471, "numericCells": 32028, "mappedRows": mapped_rows,
            "mappedCells": mapped_cells, "mappedNonzeroBuckets": nonzero_buckets,
            "mappedTeachers": mapped_people, "uncoveredRawBuckets": 0}


def verify_tech(oracle, tech):
    rows = [row for row in tech[6:] if row[3] and row[5] in ("編制內", "編制外")]
    assert len(rows) == 426
    for row in rows:
        key = (row[0], row[3].rjust(4, "0"), "In" if row[5] == "編制內" else "Out", RAW_DEGREES[row[6]])
        assert [int(value) for value in row[7:21]] == [oracle[key][field] for field in NUMERIC]
    return {"rows": 426, "numericCells": 5964}


def verify_view(oracle, acceptance, formal):
    columns, actual = view_rows(acceptance)
    formal_columns, historical = view_rows(formal)
    assert columns == formal_columns and len(actual) == len(historical) == len(oracle) == 777
    seen = set()
    for row in actual:
        key = (str(row["YEAR"]), row["UNIVERSITY_ID"], row["OFFICIAL_POST_ID"], row["DEGREE"])
        assert key not in seen and row["ACTIVE"] == "N"
        seen.add(key)
        assert {field: row[field] for field in NUMERIC} == oracle[key], key
        assert row["DEGREE_NAME"] == {"D": "博士", "M": "碩士", "B": "學士", "B1": "副學士", "O": "其他"}.get(row["DEGREE"], "其他")
    assert seen == set(oracle) and sum(row["TOTAL"] for row in actual) == 41649
    without_active = lambda rows: Counter(json.dumps({key: value for key, value in row.items() if key != "ACTIVE"},
                                                    ensure_ascii=False, sort_keys=True) for row in rows)
    assert without_active(actual) == without_active(historical), "Formal view differs beyond publication state"
    assert {row["ACTIVE"] for row in historical} == {"Y"}
    return {"rows": 777, "columns": 27, "numericCells": 10878, "metadataCells": 10101,
            "rawNumericMismatches": 0, "formalViewMismatchesExcludingActive": 0,
            "activeDifference": "acceptance_N_formal_Y", "totalTeachers": 41649}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--raw", required=True, type=Path)
    parser.add_argument("--stat", required=True, type=Path)
    parser.add_argument("--technical", required=True, type=Path)
    parser.add_argument("--acceptance-settings", required=True, type=Path)
    parser.add_argument("--production-settings", required=True, type=Path)
    parser.add_argument("--output", required=True, type=Path)
    args = parser.parse_args()
    assert not args.output.exists() and not args.output.is_symlink()
    hashes = {"raw": sha256(args.raw), "stat": sha256(args.stat), "technical": sha256(args.technical)}
    assert hashes == {"raw": RAW_SHA, "stat": STAT_SHA, "technical": TECH_SHA}
    raw_rows = sheet_rows(args.raw, "工作表1")
    assert len(raw_rows) == 58099 and len(raw_rows[0]) == 17
    raw = raw_rows[1:]
    oracle = appointment_degree_totals(raw)
    assert len(oracle) == 777 and sum(row["TOTAL"] for row in oracle.values()) == 41649
    stat = verify_stat(raw, sheet_rows(args.stat, "1-5"))
    technical = verify_tech(oracle, sheet_rows(args.technical, "教1-5"))
    database = "IPWEB_TEACHER_REAL_LEVEL_20261007"
    with connection(args.acceptance_settings, "HEIP_Conn_Test", database, loopback=True) as acceptance, \
            connection(args.production_settings, "HEIP_Conn_Production", "HEIP_114_PRODUCTION", loopback=False) as formal:
        view = verify_view(oracle, acceptance, formal)
        with acceptance.cursor() as cursor:
            cursor.execute("SELECT COUNT_BIG(*) rows,SUM(CONVERT(bigint,[COUNT])) people FROM dbo.STAT_TEACHER_INTEGATION_STATISTICS")
            target = cursor.fetchone()
            assert target == {"rows": 58098, "people": 81512}
            cursor.execute("SELECT NOW_VALUE value FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")
            assert cursor.fetchone()["value"] == 58098
        acceptance.rollback()
        formal.rollback()
    result = {"schema": "ipweb.teacher.prepared-degree.formal-acceptance.v1", "success": True,
              "sourceHashes": hashes, "sourceRows": 58098, "acceptanceDatabase": database,
              "formalDatabase": "HEIP_114_PRODUCTION", "productionAccess": "SELECT_only",
              "productionWrites": 0, "rawDegreeAuthority": "副學士_to_B1",
              "statComparisonOnly": "專科_to_副學士_for_exact_1-5_profile",
              "stat": stat, "technical": technical, "view": view,
              "targetRows": 58098, "businessSequence": 58098,
              "limits": ["formal_production_import_not_run", "derived_report_view_acceptance_only"]}
    args.output.parent.mkdir(parents=True, exist_ok=True)
    with args.output.open("x") as stream:
        json.dump(result, stream, ensure_ascii=False, indent=2)
    print(json.dumps({"success": True, "statCells": stat["numericCells"],
                      "viewRows": view["rows"], "viewColumns": view["columns"]}, ensure_ascii=False))


if __name__ == "__main__":
    main()
