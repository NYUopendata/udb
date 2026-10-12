"""Create only new allowlisted 教14 isolated SQL databases.

The formal HEIP connection is used exclusively by SELECT statements.
"""

import hashlib
import json
import subprocess
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

import pymssql
from openpyxl import load_workbook


ROOT = Path(__file__).resolve().parents[7]
SOURCE = Path(
    "/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室/"
    "教14.公立學校、政府機關(構)退休再任私立學校人數.xlsx"
)
TABLE = "SIRD_WORKING_AFTER_RETIREMENT"
ALLOWED = {
    "IPWEB_TEACHER14_MAIN_20261012",
    "IPWEB_TEACHER14_YBOOT_20261012",
    "IPWEB_TEACHER14_PARTIAL_20261012",
    "IPWEB_TEACHER14_DIFF_20261012",
    "IPWEB_TEACHER14_FAULT_20261012",
}


def digest(value):
    return hashlib.sha256(json.dumps(value, ensure_ascii=False, sort_keys=True,
                                     default=str).encode()).hexdigest()


def source_codes():
    sheet = load_workbook(SOURCE, read_only=True, data_only=True)["工作表1"]
    codes = [str(row[3]) for row in sheet.iter_rows(min_row=2, max_row=101, values_only=True)]
    assert len(codes) == len(set(codes)) == 100
    return codes


def formal():
    app = ET.parse(ROOT / "ImportExcel/App.config").getroot()
    raw = next(item.attrib["connectionString"]
               for item in app.findall(".//connectionStrings/add")
               if item.attrib.get("name") == "HEIP_Conn")
    parts = dict((key.strip().lower(), value.strip())
                 for key, value in (part.split("=", 1) for part in raw.strip(";").split(";")
                                    if "=" in part))
    assert parts["initial catalog"] == "HEIP_114_PRODUCTION"
    return pymssql.connect(server=parts["data source"], user=parts["user id"],
                           password=parts["password"], database=parts["initial catalog"])


def isolated(database="master"):
    assert database == "master" or database in ALLOWED
    item = json.loads(subprocess.check_output(
        ["docker", "inspect", "udb-acceptance-teacher12-20261012"]))[0]
    assert item["State"]["Running"]
    password = next(part.split("=", 1)[1] for part in item["Config"]["Env"]
                    if part.startswith("MSSQL_SA_PASSWORD="))
    return pymssql.connect(server="127.0.0.1", port=14352, user="sa",
                           password=password, database=database, autocommit=True)


def authority():
    connection = formal()
    cursor = connection.cursor(as_dict=True)
    cursor.execute("""SELECT c.column_id,c.name,t.name AS type_name,c.max_length,
                      c.is_nullable,c.is_identity,c.collation_name
                      FROM sys.columns c JOIN sys.types t ON t.user_type_id=c.user_type_id
                      WHERE c.object_id=OBJECT_ID('dbo.SIRD_WORKING_AFTER_RETIREMENT')
                      ORDER BY c.column_id""")
    columns = cursor.fetchall()
    assert len(columns) == 11 and columns[0]["name"] == "rpt_seq"
    cursor.execute("""SELECT i.name,i.is_unique,i.is_primary_key,ic.key_ordinal,
                      c.name AS column_name FROM sys.indexes i
                      JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id
                      JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
                      WHERE i.object_id=OBJECT_ID('dbo.SIRD_WORKING_AFTER_RETIREMENT')
                        AND ic.key_ordinal>0 ORDER BY i.name,ic.key_ordinal""")
    indexes = cursor.fetchall()
    unique = [row["column_name"] for row in indexes
              if row["is_unique"] and not row["is_primary_key"]]
    assert unique == ["serial_number", "year", "data_source", "university_key", "position"]
    codes = source_codes()
    placeholders = ",".join(["%s"] * len(codes))
    cursor.execute("SELECT UNIVERSITY_KEY,UNIVERSITY_ID,UNIVERSITY_NAME,ACTIVE,IS_OLD "
                   "FROM dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_ID IN (" + placeholders + ")", tuple(codes))
    schools = cursor.fetchall()
    current = [row for row in schools if row["ACTIVE"] == "Y" and row["IS_OLD"] != "Y"]
    assert len(current) == 100 and {row["UNIVERSITY_ID"] for row in current} == set(codes)
    cursor.execute("SELECT r.serial_number,r.[year],r.data_source,r.university_key,"
                   "r.position,r.[count],r.active FROM dbo.SIRD_WORKING_AFTER_RETIREMENT r "
                   "WHERE r.[year]=114 AND r.data_source='MOE'")
    existing = cursor.fetchall()
    assert len(existing) == 300
    connection.rollback()
    connection.close()
    return columns, indexes, unique, current, existing


def bootstrap(database):
    assert database in ALLOWED
    local = isolated()
    cursor = local.cursor()
    cursor.execute("SELECT DB_ID(%s)", (database,))
    assert cursor.fetchone()[0] is None, "Refusing to reuse existing acceptance database"
    columns, indexes, unique, schools, existing = authority()
    cursor.execute(f"CREATE DATABASE [{database}] COLLATE Chinese_Taiwan_Stroke_CI_AS")
    local.close()
    local = isolated(database)
    cursor = local.cursor()
    definitions = []
    for col in columns:
        typ = col["type_name"]
        assert typ in ("varchar", "int")
        sql_type = (f"varchar({col['max_length']}) COLLATE {col['collation_name']}"
                    if typ == "varchar" else "int")
        definitions.append(f"[{col['name']}] {sql_type}"
                           + (" IDENTITY(1,1)" if col["is_identity"] else "")
                           + (" NULL" if col["is_nullable"] else " NOT NULL"))
    cursor.execute(f"CREATE TABLE dbo.[{TABLE}] (" + ",".join(definitions) + ")")
    cursor.execute(f"ALTER TABLE dbo.[{TABLE}] ADD CONSTRAINT PK_T14 PRIMARY KEY ([rpt_seq])")
    cursor.execute(f"CREATE UNIQUE INDEX UK_T14 ON dbo.[{TABLE}] ("
                   + ",".join(f"[{name}]" for name in unique) + ")")
    cursor.execute("""CREATE TABLE dbo.SYS_B_UNIVERSITY (
        UNIVERSITY_KEY varchar(12) NOT NULL, UNIVERSITY_ID varchar(12) NOT NULL,
        UNIVERSITY_NAME nvarchar(200) NOT NULL, ACTIVE varchar(1) NOT NULL,
        IS_OLD varchar(1) NULL)""")
    cursor.executemany("INSERT dbo.SYS_B_UNIVERSITY VALUES (%s,%s,%s,%s,%s)",
                       [(row["UNIVERSITY_KEY"], row["UNIVERSITY_ID"],
                         row["UNIVERSITY_NAME"], row["ACTIVE"], row["IS_OLD"])
                        for row in schools])
    cursor.execute(f"SELECT COUNT(*) FROM dbo.[{TABLE}]")
    assert cursor.fetchone()[0] == 0
    local.close()
    return {
        "schema": "teacher14.gate4.bootstrap.v1", "database": database,
        "endpoint": "127.0.0.1:14352", "targetColumns": len(columns),
        "targetColumnMetadataSha256": digest(columns),
        "targetUniqueColumns": unique, "targetIndexMetadataSha256": digest(indexes),
        "schoolReferenceRows": len(schools), "schoolReferenceSha256": digest(schools),
        "formalExistingRows114": len(existing),
        "formalExistingSha256": digest(existing),
        "targetRows": 0, "formalAccess": "SELECT only", "formalWrites": 0,
    }


if __name__ == "__main__":
    print(json.dumps(bootstrap(sys.argv[1]), ensure_ascii=False, indent=2))
