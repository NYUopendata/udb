"""Reproduce 教14 114 source and formal read-only Gate 1 facts.

Uses the existing HEIP_Conn only after checking its catalog name. Every SQL
statement below is SELECT; this script does not import or update any data.
"""

import hashlib
import json
import xml.etree.ElementTree as ET
from collections import Counter
from pathlib import Path

import pymssql
from openpyxl import load_workbook


ROOT = Path(__file__).resolve().parents[7]
SOURCE_ROOT = Path("/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室")
SOURCES = {
    "flat": ("教14.公立學校、政府機關(構)退休再任私立學校人數.xlsx", "工作表1"),
    "announcement": ("1141208---提供高教司及校庫---公開教9、14、15、16、17、18計6表冊.xlsx", "教14"),
}


def source(name, sheet):
    path = SOURCE_ROOT / name
    worksheet = load_workbook(path, read_only=True, data_only=True)[sheet]
    valid = [
        (number, tuple(values[:9]))
        for number, values in enumerate(worksheet.iter_rows(values_only=True), 1)
        if str(values[0]) == "114" and values[3] is not None
    ]
    rows = {
        str(values[3]): (number, values)
        for number, values in valid
    }
    return {
        "sha256": hashlib.sha256(path.read_bytes()).hexdigest(),
        "sheet": sheet,
        "size": [worksheet.max_row, worksheet.max_column],
        "valid_row_count": len(valid),
        "rows": rows,
    }


def formal_connection():
    app = ET.parse(ROOT / "ImportExcel/App.config").getroot()
    raw = next(
        item.attrib["connectionString"]
        for item in app.findall(".//connectionStrings/add")
        if item.attrib.get("name") == "HEIP_Conn"
    )
    fields = dict(
        (key.strip().lower(), value.strip())
        for key, value in (part.split("=", 1) for part in raw.strip(";").split(";") if "=" in part)
    )
    assert fields["initial catalog"] == "HEIP_114_PRODUCTION"
    return pymssql.connect(
        server=fields["data source"],
        user=fields["user id"],
        password=fields["password"],
        database=fields["initial catalog"],
    )


def main():
    observed = {key: source(*value) for key, value in SOURCES.items()}
    flat, announcement = observed["flat"]["rows"], observed["announcement"]["rows"]
    common = flat.keys() & announcement.keys()
    difference = [code for code in common if flat[code][1] != announcement[code][1]]
    expected = {
        (code, position): cells[index]
        for code, (_, cells) in flat.items()
        for position, index in (("regular", 6), ("vocational", 7), ("research", 8))
    }

    connection = formal_connection()
    try:
        cursor = connection.cursor(as_dict=True)
        cursor.execute(
            "SELECT c.name,t.name AS type_name,c.max_length,c.is_nullable,c.is_identity "
            "FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id "
            "WHERE c.object_id=OBJECT_ID('dbo.SIRD_WORKING_AFTER_RETIREMENT') ORDER BY c.column_id"
        )
        columns = cursor.fetchall()
        cursor.execute(
            "SELECT i.name,i.is_unique,i.is_primary_key,c.name AS column_name,ic.key_ordinal "
            "FROM sys.indexes i JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id "
            "JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id "
            "WHERE i.object_id=OBJECT_ID('dbo.SIRD_WORKING_AFTER_RETIREMENT') "
            "ORDER BY i.index_id,ic.key_ordinal"
        )
        indexes = cursor.fetchall()
        cursor.execute("SELECT COUNT(*) AS n FROM sys.default_constraints "
                       "WHERE parent_object_id=OBJECT_ID('dbo.SIRD_WORKING_AFTER_RETIREMENT')")
        default_count = cursor.fetchone()["n"]
        cursor.execute("SELECT COUNT(*) AS n FROM sys.foreign_keys "
                       "WHERE parent_object_id=OBJECT_ID('dbo.SIRD_WORKING_AFTER_RETIREMENT')")
        foreign_key_count = cursor.fetchone()["n"]
        cursor.execute(
            "SELECT u.UNIVERSITY_ID,u.UNIVERSITY_SERIAL_KEY,u.ACTIVE AS university_active,u.IS_OLD,"
            "r.position,r.[count],r.serial_number,r.active,r.data_source "
            "FROM dbo.SIRD_WORKING_AFTER_RETIREMENT r "
            "LEFT JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY=r.university_key "
            "WHERE r.[year]=114"
        )
        formal = cursor.fetchall()
    finally:
        connection.rollback()
        connection.close()

    actual = {(row["UNIVERSITY_ID"], row["position"]): row["count"] for row in formal}
    result = {
        "source": {
            key: {"sha256": value["sha256"], "sheet": value["sheet"],
                  "size": value["size"], "valid_rows": value["valid_row_count"],
                  "unique_schools": len(value["rows"]),
                  "duplicate_school_rows": value["valid_row_count"] - len(value["rows"])}
            for key, value in observed.items()
        },
        "source_comparison": {
            "flat_only": sorted(flat.keys() - announcement.keys()),
            "announcement_only": sorted(announcement.keys() - flat.keys()),
            "different_school_values": sorted(difference),
            "equal_cells": 9 * len(common) - sum(
                a != b for code in common for a, b in zip(flat[code][1], announcement[code][1])
            ),
            "flat_count_totals": [sum(cells[index] for _, cells in flat.values()) for index in range(5, 9)],
            "flat_blank_count_cells": sum(cells[index] is None for _, cells in flat.values()
                                          for index in range(5, 9)),
            "flat_noninteger_count_cells": sum(
                not isinstance(cells[index], int) or isinstance(cells[index], bool)
                for _, cells in flat.values() for index in range(5, 9)
            ),
            "flat_subtotal_mismatches": [code for code, (_, cells) in flat.items()
                                         if cells[5] != sum(cells[6:9])],
        },
        "formal": {
            "database": "HEIP_114_PRODUCTION",
            "mode": "SELECT only",
            "columns": columns,
            "indexes": indexes,
            "default_count": default_count,
            "foreign_key_count": foreign_key_count,
            "rows": len(formal),
            "business_keys": len(actual),
            "missing": len(expected.keys() - actual.keys()),
            "extra": len(actual.keys() - expected.keys()),
            "value_mismatches": sum(expected[key] != actual[key] for key in expected.keys() & actual.keys()),
            "source_values": dict(Counter(row["data_source"] for row in formal)),
            "active_values": dict(Counter(row["active"] for row in formal)),
            "serial_values": dict(Counter(row["serial_number"] for row in formal)),
            "noncurrent_university_rows": sum(row["university_active"] != "Y" or row["IS_OLD"] != "N"
                                              for row in formal),
            "unmapped_university_rows": sum(row["UNIVERSITY_ID"] is None for row in formal),
            "university_serial_1002": sorted({row["UNIVERSITY_SERIAL_KEY"] for row in formal
                                               if row["UNIVERSITY_ID"] == "1002"}),
        },
    }
    print(json.dumps(result, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
