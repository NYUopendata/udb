#!/usr/bin/env python3
"""SELECT-only import dictionaries/period snapshot. Never queries teacher or sequence values."""
import argparse
import datetime
import json
from pathlib import Path
import sys
from schema_metadata import read_config


def collect(connection, year, semester):
    with connection.cursor(as_dict=True) as cursor:
        cursor.execute('SELECT PERIOD_KEY,YEAR,SEMESTER FROM dbo.SYS_B_PERIOD WHERE YEAR=%s AND SEMESTER=%s', (year, semester))
        periods = cursor.fetchall()
        cursor.execute('SELECT CONVERT(nvarchar(12),SYSTEM_DET_KEY) AS SYSTEM_DET_KEY,CONVERT(nvarchar(80),SCHOOL_SYSTEM) AS SCHOOL_SYSTEM,CONVERT(nvarchar(80),DATABASE_DATA_CODE) AS DATABASE_DATA_CODE FROM dbo.SYS_SYSTEM_DET ORDER BY SYSTEM_DET_KEY')
        systems = cursor.fetchall()
        cursor.execute("SELECT CONVERT(nvarchar(80),DATA_ID) AS DATA_ID,CONVERT(nvarchar(800),DATA_NAME) AS DATA_NAME FROM dbo.SSYS_COMBOBOX_LIST WHERE DATA_TYPE=N'CITY' ORDER BY DATA_ID,DATA_NAME")
        cities = cursor.fetchall()
    return dict(schema_version='ulist.import-reference-snapshot.v1', captured_at_utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),
                year=year, semester=semester, periods=periods, systems=systems, cities=cities)


def main():
    import pymssql
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--config', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    parser.add_argument('--year', type=int, required=True)
    parser.add_argument('--semester', type=int, choices=(1, 2), required=True)
    args = parser.parse_args()
    if args.output.exists(): raise ValueError('OutputAlreadyExists')
    config = read_config(args.config)
    with pymssql.connect(server=config['data source'], user=config['user id'], password=config['password'],
                         database=config['initial catalog'], encryption='require', read_only=True,
                         login_timeout=10, timeout=30, appname='UlistReferenceReadOnly') as connection:
        snapshot = collect(connection, args.year, args.semester)
    with args.output.open('x') as stream:
        json.dump(snapshot, stream, ensure_ascii=False, indent=2)
        stream.write('\n')
    args.output.chmod(0o600)
    print(json.dumps(dict(status='ReferenceReadOnly', periods=len(snapshot['periods']), systems=len(snapshot['systems']), cities=len(snapshot['cities']))))


if __name__ == '__main__':
    try: main()
    except Exception as error:
        print(json.dumps(dict(status='ReferenceReadFailed', error_type=type(error).__name__)), file=sys.stderr)
        raise SystemExit(3)
