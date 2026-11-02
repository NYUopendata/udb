#!/usr/bin/env python3
"""Read only the published baseline fields needed by expertise comparison; never writes to the source database."""
import argparse
import datetime
import json
import os
from pathlib import Path
import sys
from schema_metadata import read_config

# Fixed SELECTs only. No sequence values, QC state, contact information or source mutations.
CTE = """
WITH U AS (SELECT U.* FROM dbo.SYS_B_UNIVERSITY U JOIN dbo.SYS_B_PERIOD P ON P.PERIOD_KEY=U.RPT_MST_KEY
 WHERE U.ACTIVE='Y' AND P.YEAR=%s AND P.SEMESTER=%s AND U.UNIVERSITY_TYPE IN ('Reg','Rel','Air','Tech')),
 C AS (SELECT C.* FROM dbo.SYS_B_COLLEGE C JOIN U ON U.UNIVERSITY_KEY=C.UNIVERSITY_KEY),
 CG AS (SELECT G.* FROM dbo.SYS_B_COLLEGE_GROUP G JOIN C ON C.COLLEGE_KEY=G.COLLEGE_KEY),
 D AS (SELECT D.* FROM dbo.SYS_B_DEPARTMENT D WHERE EXISTS(SELECT 1 FROM CG WHERE CG.DEPARTMENT_KEY=D.DEPARTMENT_KEY)),
 T AS (SELECT T.* FROM dbo.SYS_B_TEACHER T WHERE T.TEACHER_TYPE='Teacher' AND T.IMPORT_TYPE=%s AND
 (EXISTS(SELECT 1 FROM dbo.SYS_B_UNI_TEA X JOIN U ON U.UNIVERSITY_KEY=X.UNIVERSITY_KEY WHERE X.TEACHER_KEY=T.TEACHER_KEY)
 OR EXISTS(SELECT 1 FROM dbo.SYS_B_COL_TEA X JOIN C ON C.COLLEGE_KEY=X.COLLEGE_KEY WHERE X.TEACHER_KEY=T.TEACHER_KEY)
 OR EXISTS(SELECT 1 FROM dbo.SYS_B_DEP_TEA X JOIN D ON D.DEPARTMENT_KEY=X.DEPARTMENT_KEY WHERE X.TEACHER_KEY=T.TEACHER_KEY)))
"""
QUERIES = {
 'SYS_B_PERIOD': 'SELECT PERIOD_KEY,YEAR,SEMESTER FROM dbo.SYS_B_PERIOD WHERE PERIOD_KEY IN (SELECT RPT_MST_KEY FROM U) ORDER BY PERIOD_KEY',
 'SYS_B_UNIVERSITY': 'SELECT UNIVERSITY_KEY,RPT_MST_KEY,UNIVERSITY_ID,UNIVERSITY_NAME,UNIVERSITY_TYPE,IMPORT_TYPE,ACTIVE,CUSTOMIEZ_UNIVERSITY_ID FROM U ORDER BY UNIVERSITY_KEY',
 'SYS_B_COLLEGE': 'SELECT COLLEGE_KEY,UNIVERSITY_KEY,COLLEGE_NAME,CUSTOMIEZ_COLLEGE_ID FROM C ORDER BY COLLEGE_KEY',
 'SYS_B_DEPARTMENT': 'SELECT DEPARTMENT_KEY,DEPARTMENT_NAME,CUSTOMIEZ_DEPARTMENT_ID FROM D ORDER BY DEPARTMENT_KEY',
 'SYS_B_COLLEGE_GROUP': 'SELECT COLLEGE_GROUP_KEY,COLLEGE_KEY,DEPARTMENT_KEY FROM CG ORDER BY COLLEGE_GROUP_KEY',
 'SYS_B_TEACHER': 'SELECT TEACHER_KEY,RPT_MST_KEY,TEACHER_TYPE,TEACHER_NAME,EXPERTISE,OFFICE,IMPORT_TYPE,ACTIVE FROM T ORDER BY TEACHER_KEY',
 'SYS_B_UNI_TEA': 'SELECT X.UNI_TEA_KEY,X.UNIVERSITY_KEY,X.TEACHER_KEY FROM dbo.SYS_B_UNI_TEA X JOIN U ON U.UNIVERSITY_KEY=X.UNIVERSITY_KEY JOIN T ON T.TEACHER_KEY=X.TEACHER_KEY ORDER BY X.UNI_TEA_KEY',
 'SYS_B_COL_TEA': 'SELECT X.COL_TEA_KEY,X.COLLEGE_KEY,X.TEACHER_KEY FROM dbo.SYS_B_COL_TEA X JOIN C ON C.COLLEGE_KEY=X.COLLEGE_KEY JOIN T ON T.TEACHER_KEY=X.TEACHER_KEY ORDER BY X.COL_TEA_KEY',
 'SYS_B_DEP_TEA': 'SELECT X.DEP_TEA_KEY,X.DEPARTMENT_KEY,X.TEACHER_KEY FROM dbo.SYS_B_DEP_TEA X JOIN D ON D.DEPARTMENT_KEY=X.DEPARTMENT_KEY JOIN T ON T.TEACHER_KEY=X.TEACHER_KEY ORDER BY X.DEP_TEA_KEY',
}


def collect(connection, year, semester, section):
    sql=';\n'.join(CTE+query for query in QUERIES.values())
    with connection.cursor(as_dict=True) as cursor:
        cursor.execute(sql,tuple([year,semester,section]*len(QUERIES)))
        tables={}
        for i,name in enumerate(QUERIES):
            if i: assert cursor.nextset(), 'MissingBaselineResultSet'
            tables[name]=cursor.fetchall()
    if len(tables['SYS_B_PERIOD']) != 1 or not tables['SYS_B_UNIVERSITY'] or not tables['SYS_B_TEACHER']:
        raise ValueError('MissingOrAmbiguousPublishedBaseline')
    return dict(schema_version='ulist.expertise-baseline.v1',year=year,semester=semester,section=section,
                captured_at_utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),tables=tables)


def main():
    import pymssql
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--config',type=Path,required=True)
    parser.add_argument('--output',type=Path,required=True)
    parser.add_argument('--year',type=int,required=True)
    parser.add_argument('--semester',type=int,choices=(1,2),required=True)
    parser.add_argument('--section',choices=('first','second','third'),required=True)
    args=parser.parse_args()
    if args.output.exists():raise ValueError('OutputAlreadyExists')
    config=read_config(args.config)
    with pymssql.connect(server=config['data source'],user=config['user id'],password=config['password'],database=config['initial catalog'],
                         encryption='require',read_only=True,login_timeout=10,timeout=120,appname='UlistExpertiseBaselineReadOnly') as connection:
        snapshot=collect(connection,args.year,args.semester,args.section)
    with os.fdopen(os.open(args.output,os.O_WRONLY|os.O_CREAT|os.O_EXCL,0o600),'w') as stream:
        json.dump(snapshot,stream,ensure_ascii=False);stream.write('\n')
    print(json.dumps(dict(status='PublishedExpertiseBaselineReadOnly',counts={k:len(v) for k,v in snapshot['tables'].items()})))


if __name__=='__main__':
    try:main()
    except Exception as error:
        print(json.dumps(dict(status='BaselineReadFailed',error_type=type(error).__name__)),file=sys.stderr)
        raise SystemExit(3)
