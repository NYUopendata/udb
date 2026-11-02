#!/usr/bin/env python3
"""SELECT-only book ordering and organization/education dictionaries; no teacher or sequence data."""
import argparse
import datetime
import json
import os
from pathlib import Path
import sys
from schema_metadata import read_config

QUERIES={
    'SSYS_COMBOBOX_LIST':"""SELECT CONVERT(nvarchar(12),COMBOBOX_KEY) AS COMBOBOX_KEY,COMBOBOX_SERIAL_KEY,
        CONVERT(nvarchar(80),DATA_TYPE) AS DATA_TYPE,CONVERT(nvarchar(80),DATA_ID) AS DATA_ID,
        CONVERT(nvarchar(800),DATA_NAME) AS DATA_NAME,SORTING_CODE,CONVERT(nvarchar(1),ACTIVE) AS ACTIVE
        FROM dbo.SSYS_COMBOBOX_LIST WHERE DATA_TYPE IN ('BUILD_TYPE','UNIVERSITY_TYPE') ORDER BY RPT_SEQ""",
    'ORAGAN_RELATION':"SELECT RELATION_KEY,RELATION_SERIAL_KEY,JOB_TITLE,ORGANE,R_JOB_TITLE,R_ORGAN,SEQ,ORGAN_SEQ,ACTIVE FROM dbo.ORAGAN_RELATION ORDER BY RELATION_KEY,RELATION_SERIAL_KEY",
    'SYS_QUERY_EDU_SYSTEM':"SELECT EDU_SYSTEM_KEY,EDU_SYSTEM_SERIAL_KEY,QUERY_EDU_SYSTEM,QUERY_EDU_SYSTEM_NAME,BASIC_EDU_SYSTEM,SORING_CODE,LEVEL,ACTIVE FROM dbo.SYS_QUERY_EDU_SYSTEM ORDER BY EDU_SYSTEM_KEY,EDU_SYSTEM_SERIAL_KEY"
}

def collect(connection):
    tables={}
    with connection.cursor(as_dict=True) as cursor:
        for table,query in QUERIES.items():
            cursor.execute(query);tables[table]=cursor.fetchall()
    return dict(schema_version='ulist.book-reference.v1',captured_at_utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),tables=tables)

def main():
    import pymssql
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--config',type=Path,required=True);parser.add_argument('--output',type=Path,required=True)
    args=parser.parse_args()
    if args.output.exists():raise ValueError('OutputAlreadyExists')
    config=read_config(args.config)
    with pymssql.connect(server=config['data source'],user=config['user id'],password=config['password'],database=config['initial catalog'],
                         encryption='require',read_only=True,login_timeout=10,timeout=30,appname='UlistBookReferenceReadOnly') as connection:
        snapshot=collect(connection)
    with os.fdopen(os.open(args.output,os.O_WRONLY|os.O_CREAT|os.O_EXCL,0o600),'w') as stream:
        json.dump(snapshot,stream,ensure_ascii=False);stream.write('\n')
    print(json.dumps(dict(status='BookReferenceReadOnly',counts={k:len(v) for k,v in snapshot['tables'].items()})))

if __name__=='__main__':
    try:main()
    except Exception as error:
        print(json.dumps(dict(status='BookReferenceFailed',error_type=type(error).__name__)),file=sys.stderr);raise SystemExit(3)
