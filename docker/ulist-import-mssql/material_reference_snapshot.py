#!/usr/bin/env python3
"""SELECT-only teacher-material dictionaries; no business or sequence writes."""
import argparse
import datetime
import json
import os
from pathlib import Path
import sys
from schema_metadata import read_config

SQL="""SELECT COMBOBOX_KEY,COMBOBOX_SERIAL_KEY,DATA_TYPE,DATA_ID,CONVERT(nvarchar(800),DATA_NAME) AS DATA_NAME,ACTIVE
FROM dbo.SSYS_COMBOBOX_LIST WHERE DATA_TYPE IN ('BUILD_TYPE','UNIVERSITY_TYPE','RANK') ORDER BY RPT_SEQ"""

def collect(connection):
    with connection.cursor(as_dict=True) as cursor:
        cursor.execute(SQL)
        return dict(schema_version='ulist.material-reference.v1',captured_at_utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),rows=cursor.fetchall())

def main():
    import pymssql
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--config',type=Path,required=True);parser.add_argument('--output',type=Path,required=True)
    args=parser.parse_args()
    if args.output.exists():raise ValueError('OutputAlreadyExists')
    config=read_config(args.config)
    with pymssql.connect(server=config['data source'],user=config['user id'],password=config['password'],database=config['initial catalog'],
                         encryption='require',read_only=True,login_timeout=10,timeout=30,appname='UlistMaterialReferenceReadOnly') as connection:
        snapshot=collect(connection)
    with os.fdopen(os.open(args.output,os.O_WRONLY|os.O_CREAT|os.O_EXCL,0o600),'w') as stream:
        json.dump(snapshot,stream,ensure_ascii=False);stream.write('\n')
    print(json.dumps(dict(status='MaterialReferenceReadOnly',rows=len(snapshot['rows']))))

if __name__=='__main__':
    try:main()
    except Exception as error:
        print(json.dumps(dict(status='MaterialReferenceFailed',error_type=type(error).__name__)),file=sys.stderr);raise SystemExit(3)
