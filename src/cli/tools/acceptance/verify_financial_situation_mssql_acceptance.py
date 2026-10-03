#!/usr/bin/env python3
"""Read-only financial upsert verification from XLSX and a pre-import snapshot."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import sys

from oracles.financial_situation import expected_rows
from oracles.financial_upsert import project_upsert, compare_state, validate_state
from oracles.identity import validate_identity

SCHEMA='ipweb.accounting.financial-situation.mssql-acceptance.v3'

def read_query(args,sql):
    import pymssql
    host,separator,port=args.server.removeprefix('tcp:').partition(',')
    options=dict(server=host,user=args.user,password=args.password,database=args.database,
        login_timeout=15,timeout=120,charset='UTF-8',as_dict=True,autocommit=True)
    if separator:options['port']=int(port)
    with pymssql.connect(**options) as connection:
        with connection.cursor() as cursor:
            cursor.execute(sql)
            return cursor.fetchall()

def read_university_map(args):
    rows=read_query(args,"""
        SELECT DISTINCT RIGHT('00'+CAST(u.UNIVERSITY_ID AS varchar),4) code,
          u.UNIVERSITY_KEY ukey,u.UNIVERSITY_NAME
        FROM dbo.SYS_B_UNIVERSITY u
        WHERE u.ACTIVE='Y' AND (u.IS_OLD IS NULL OR u.IS_OLD <> 'Y') AND EXISTS (
          SELECT 1 FROM dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL m
          WHERE m.STAT_UNIVERSITY_ID=u.UNIVERSITY_ID
          AND UPPER(LTRIM(RTRIM(m.UNIVERSITY_STATE)))='CURRENT')
        """)
    result={r['code']:r['ukey'] for r in rows}
    if len(result)!=len(rows):raise ValueError('Ambiguous current university mapping')
    return result

def read_state(args):
    # JSON preserves NULL and text; avoid the lossy tab-delimited transport.
    def table(name):
        rows=read_query(args,f"SELECT COALESCE((SELECT * FROM dbo.{name} ORDER BY FINANCIAL_SITUATION_KEY,FINANCIAL_SITUATION_SERIAL_KEY FOR JSON PATH, INCLUDE_NULL_VALUES),N'[]') AS payload")
        return json.loads(rows[0]['payload'])
    return dict(main=table('ACCOUNTING_FINANCIAL_SITUATION'),
        log=table('ACCOUNTING_FINANCIAL_SITUATION_LOG'),
        sequence=int(read_query(args,"SELECT NOW_VALUE value FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")[0]['value']))

def main(argv=None):
    p=argparse.ArgumentParser(description=__doc__)
    for name in ('xlsx','sheet','before','server','database'):
        p.add_argument('--'+name,required=True)
    p.add_argument('--user',default='sa')
    p.add_argument('--expected-first-rpt-seq',type=int,required=True)
    p.add_argument('--expected-rpt-seq-increment',type=int,required=True)
    p.add_argument('--log-mode',choices=['copy','identity'],required=True)
    p.add_argument('--expected-first-log-rpt-seq',type=int)
    p.add_argument('--expected-log-rpt-seq-increment',type=int)
    args=p.parse_args(argv)
    args.password=os.environ.get('MSSQL_SA_PASSWORD')
    try:
        validate_identity(args.expected_first_rpt_seq,args.expected_rpt_seq_increment)
        if args.log_mode=='identity':
            validate_identity(args.expected_first_log_rpt_seq,args.expected_log_rpt_seq_increment)
        elif args.expected_first_log_rpt_seq is not None or args.expected_log_rpt_seq_increment is not None:
            raise ValueError('Copy LOG must not specify identity')
        before_bytes=Path(args.before).read_bytes()
        before=json.loads(before_bytes);validate_state(before)
        source,count=expected_rows(Path(args.xlsx),{},args.sheet)
        if not source:raise ValueError('No expanded source rows')
        if not args.password:raise ValueError('MSSQL_SA_PASSWORD is required')
        lookup=read_university_map(args)
        all_codes={r['code'] for r in read_query(args,"SELECT DISTINCT RIGHT('00'+CAST(UNIVERSITY_ID AS varchar),4) code FROM dbo.SYS_B_UNIVERSITY")}
        source_codes={r['_school'] for r in source}
        missing=sorted(source_codes-all_codes)
        if missing:raise ValueError('Incomplete reference fixture, missing schools: '+','.join(missing))
        for row in source:row['UNIVERSITY_KEY']=lookup.get(row['_school'],'')
        wanted=project_upsert(source,before,main_first=args.expected_first_rpt_seq,
            main_increment=args.expected_rpt_seq_increment,log_mode=args.log_mode,
            log_first=args.expected_first_log_rpt_seq,log_increment=args.expected_log_rpt_seq_increment)
        result=compare_state(wanted,read_state(args))
        result.update(sourceRowCount=count,expandedRowCount=len(source),excludedCurrent=sorted(source_codes-lookup.keys()),
            sourceSha256=hashlib.sha256(Path(args.xlsx).read_bytes()).hexdigest(),
            beforeSha256=hashlib.sha256(before_bytes).hexdigest())
    except (ValueError,OSError,KeyError) as error:
        result=dict(success=False,mismatches=[str(error)])
    except Exception as error:
        result=dict(success=False,mismatches=['Database or workbook failure: '+type(error).__name__])
    result['schema']=SCHEMA
    print(json.dumps(result,ensure_ascii=False,indent=2))
    return 0 if result['success'] else 2

if __name__=='__main__':
    sys.exit(main())
