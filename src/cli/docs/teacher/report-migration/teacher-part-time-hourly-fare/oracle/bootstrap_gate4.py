"""Build allowlisted 教13 acceptance databases on the local teacher12 SQL container.

Formal HEIP is opened only for SELECT of schema and references. This script never
executes any statement other than SELECT against the formal connection.
"""

import hashlib
import json
import subprocess
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

import pymssql


ROOT = Path(__file__).resolve().parents[7]
ALLOWED = {"IPWEB_TEACHER13_MAIN_20261012", "IPWEB_TEACHER13_PARTIAL_20261012",
           "IPWEB_TEACHER13_DIFF_20261012", "IPWEB_TEACHER13_FAULT_20261012",
           "IPWEB_TEACHER13_DUP_20261012"}
TABLE = "SIRD_PART_TIME_TEACHER_HOURLY_FARE"


def formal():
    app = ET.parse(ROOT / "ImportExcel/App.config").getroot()
    raw = next(x.attrib["connectionString"] for x in app.findall(".//connectionStrings/add")
               if x.attrib.get("name") == "HEIP_Conn")
    fields = dict((k.strip().lower(), v.strip()) for k, v in
                  (part.split("=", 1) for part in raw.strip(";").split(";") if "=" in part))
    assert fields["initial catalog"] == "HEIP_114_PRODUCTION"
    return pymssql.connect(server=fields["data source"], user=fields["user id"],
                           password=fields["password"], database=fields["initial catalog"])


def isolated(database="master"):
    item = json.loads(subprocess.check_output(
        ["docker", "inspect", "udb-acceptance-teacher12-20261012"]))[0]
    assert item["State"]["Running"]
    password = next(x.split("=", 1)[1] for x in item["Config"]["Env"]
                    if x.startswith("MSSQL_SA_PASSWORD="))
    return pymssql.connect(server="127.0.0.1", port=14352, user="sa",
                           password=password, database=database, autocommit=True)


def digest(rows):
    return hashlib.sha256(json.dumps(rows, ensure_ascii=False, sort_keys=True,
                       default=str).encode()).hexdigest()


def bootstrap(database):
    assert database in ALLOWED
    local = isolated()
    q = local.cursor()
    q.execute("SELECT DB_ID(%s)", (database,))
    assert q.fetchone()[0] is None, "Refusing to reuse an existing acceptance database"
    source = formal()
    s = source.cursor(as_dict=True)
    s.execute("""SELECT c.column_id,c.name,t.name type_name,c.max_length,c.is_nullable,c.is_identity,
               c.collation_name FROM sys.columns c JOIN sys.types t ON t.user_type_id=c.user_type_id
               WHERE c.object_id=OBJECT_ID('dbo.SIRD_PART_TIME_TEACHER_HOURLY_FARE') ORDER BY c.column_id""")
    columns = s.fetchall()
    assert len(columns) == 16 and columns[0]["name"] == "RptSeq"
    s.execute("""SELECT i.name,ic.key_ordinal,c.name column_name FROM sys.indexes i
               JOIN sys.index_columns ic ON i.object_id=ic.object_id AND i.index_id=ic.index_id
               JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
               WHERE i.object_id=OBJECT_ID('dbo.SIRD_PART_TIME_TEACHER_HOURLY_FARE')
                 AND ic.key_ordinal>0 ORDER BY i.name,ic.key_ordinal""")
    indexes = s.fetchall()
    assert len(indexes) == 8
    s.execute("""SELECT UNIVERSITY_KEY,UNIVERSITY_ID,UNIVERSITY_NAME,ACTIVE,IS_OLD
               FROM dbo.SYS_B_UNIVERSITY""")
    schools = s.fetchall()
    s.execute("""SELECT RPT_MST_KEY,[YEAR],SEMESTER,ACTIVE FROM dbo.SYS_RPT_MST
               WHERE [YEAR]=114 AND SEMESTER=1 AND ACTIVE='Y'""")
    masters = s.fetchall()
    assert len(masters) == 1 and masters[0]["RPT_MST_KEY"] == "00002090C5F2"
    s.execute("SELECT ID,DESCRIPTION,NOW_VALUE,START_VAL,MAX_VAL,ID_LEN FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")
    sequences = s.fetchall()
    assert len(sequences) == 1
    source.close()

    q.execute(f"CREATE DATABASE [{database}] COLLATE Chinese_Taiwan_Stroke_CI_AS")
    local.close()
    local = isolated(database)
    q = local.cursor()
    definitions = []
    for col in columns:
        typ = col["type_name"]
        assert typ in ("varchar", "int")
        sql_type = f"varchar({col['max_length']}) COLLATE {col['collation_name']}" if typ == "varchar" else "int"
        definitions.append(f"[{col['name']}] {sql_type}"
                           + (" IDENTITY(1,1)" if col["is_identity"] else "")
                           + (" NULL" if col["is_nullable"] else " NOT NULL"))
    q.execute(f"CREATE TABLE dbo.[{TABLE}] (" + ",".join(definitions) + ")")
    q.execute(f"ALTER TABLE dbo.[{TABLE}] ADD CONSTRAINT PK_{TABLE} PRIMARY KEY ([RptSeq])")
    unique = [x["column_name"] for x in indexes if x["name"] == "UK_" + TABLE]
    assert len(unique) == 7
    q.execute(f"CREATE UNIQUE INDEX UK_{TABLE} ON dbo.[{TABLE}] (" + ",".join(f"[{x}]" for x in unique) + ")")
    q.execute("""CREATE TABLE dbo.SYS_B_UNIVERSITY (
        UNIVERSITY_KEY nvarchar(12) NOT NULL, UNIVERSITY_ID nvarchar(12) NOT NULL,
        UNIVERSITY_NAME nvarchar(80) NOT NULL, ACTIVE nvarchar(1) NOT NULL,
        IS_OLD nvarchar(1) NULL)""")
    q.executemany("INSERT dbo.SYS_B_UNIVERSITY VALUES (%s,%s,%s,%s,%s)",
                  [(x["UNIVERSITY_KEY"], x["UNIVERSITY_ID"], x["UNIVERSITY_NAME"],
                    x["ACTIVE"], x["IS_OLD"]) for x in schools])
    q.execute("""CREATE TABLE dbo.SYS_RPT_MST (RPT_MST_KEY varchar(12) NOT NULL,
        [YEAR] int NOT NULL, SEMESTER int NOT NULL, ACTIVE varchar(1) NOT NULL)""")
    q.executemany("INSERT dbo.SYS_RPT_MST VALUES (%s,%s,%s,%s)",
                  [(x["RPT_MST_KEY"], x["YEAR"], x["SEMESTER"], x["ACTIVE"]) for x in masters])
    q.execute("""CREATE TABLE dbo.SYS_SEQ (ID varchar(20) NOT NULL PRIMARY KEY,
        DESCRIPTION varchar(50) NULL, NOW_VALUE bigint NULL, START_VAL int NULL,
        MAX_VAL bigint NULL, ID_LEN int NULL)""")
    q.executemany("INSERT dbo.SYS_SEQ VALUES (%s,%s,%s,%s,%s,%s)",
                  [(x["ID"], x["DESCRIPTION"], x["NOW_VALUE"], x["START_VAL"],
                    x["MAX_VAL"], x["ID_LEN"]) for x in sequences])
    q.execute(f"SELECT COUNT(*) FROM dbo.[{TABLE}]")
    assert q.fetchone()[0] == 0
    local.close()
    return {"schema": "teacher13.gate4.bootstrap.v1", "database": database,
            "endpoint": "127.0.0.1:14352", "targetColumns": len(columns),
            "targetUniqueColumns": unique, "targetRows": 0,
            "schoolReferenceRows": len(schools), "schoolReferenceSha256": digest(schools),
            "periodReferenceRows": len(masters), "periodReferenceSha256": digest(masters),
            "sequenceReferenceRows": len(sequences), "sequenceStart": sequences[0]["NOW_VALUE"],
            "formalAccess": "SELECT only", "formalWrites": 0}


if __name__ == "__main__":
    print(json.dumps(bootstrap(sys.argv[1]), ensure_ascii=False, indent=2))
