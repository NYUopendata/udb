"""Isolated SQL Server simulation, synthetic data only. No production connections."""
from pathlib import Path
import hashlib
import json
import os
import re
import secrets
import subprocess
import time
import uuid
import pymssql

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[3]
EVIDENCE = HERE.parent / 'schema/static-evidence.json'
IMAGE = 'mcr.microsoft.com/mssql/server:2022-latest'
DB = 'VerificationSimulation'

def docker(*args, **kwargs):
    return subprocess.check_output(['docker', *args], text=True, **kwargs).strip()

def run():
    name = 'udb-verification-sim-' + uuid.uuid4().hex[:10]
    password = 'Sim!' + secrets.token_hex(24)
    env = dict(os.environ, MSSQL_SA_PASSWORD=password)
    docker('run', '-d', '--name', name, '--label', 'udb.purpose=verification-simulation',
           '-e', 'ACCEPT_EULA=Y', '-e', 'MSSQL_PID=Developer', '-e', 'MSSQL_SA_PASSWORD',
           '-e', 'MSSQL_MEMORY_LIMIT_MB=2048', '--memory', '3g', '-p', '127.0.0.1::1433', IMAGE, env=env)
    report = {'status': 'RUNNING', 'container': name, 'database': DB, 'source': 'synthetic',
              'image_id': docker('inspect', '--format', '{{.Image}}', name),
              'schema_source_sha256': hashlib.sha256(EVIDENCE.read_bytes()).hexdigest(),
              'checks': [], 'limitations': ['Not the legacy MVC application or new API.',
              'SSDL snapshot schema with Identity hypothesis; no verified live FK/UK/default/trigger metadata.',
              'sim schema is a disposable behavior prototype, not an approved migration schema.',
              'No IdentityServer, real file storage or email integration.']}
    try:
        port = docker('port', name, '1433/tcp').split(':')[-1]
        def connect(database):
            class Connection:
                def __init__(self):
                    self.raw = pymssql.connect(server='127.0.0.1', port=port, user='sa', password=password,
                                               database=database, login_timeout=2, timeout=30, autocommit=True)
                def execute(self, sql, *args):
                    cursor = self.raw.cursor()
                    cursor.execute(sql.replace('?', '%s'), tuple(args) if args else None)
                    return cursor
                def close(self):
                    self.raw.close()
            return Connection()
        conn = None
        for _ in range(50):
            try:
                conn = connect('master')
                break
            except pymssql.Error:
                time.sleep(1)
        if conn is None:
            raise RuntimeError('Container readiness timed out')
        conn.execute(f'CREATE DATABASE [{DB}] COLLATE Chinese_Taiwan_Stroke_CI_AS')
        conn.close()
        conn = connect(DB)
        conn.timeout = 30
        schema = json.loads(EVIDENCE.read_text())['objects']
        ddl = []
        views = {'QA_OPENDATA_STAT_AUDIT_FORM_VIEW', 'QA_OPENDATA_STAT_FORM_CURRENT_STATUS'}
        for table, obj in schema.items():
            if table in views:
                continue
            cols = []
            for c in obj['columns']:
                typ = c['Type']
                if c.get('MaxLength'):
                    typ += '(' + c['MaxLength'] + ')'
                elif typ in ('decimal', 'numeric'):
                    typ += '(' + c.get('Precision', '18') + ',' + c.get('Scale', '0') + ')'
                identity = ' IDENTITY(1,1)' if c.get('StoreGeneratedPattern') == 'Identity' else ''
                cols.append(f"[{c['Name']}] {typ}{identity} " + ('NOT NULL' if c.get('Nullable') == 'false' else 'NULL'))
            cols.append('PRIMARY KEY (' + ','.join('['+k+']' for k in obj['pk_in_ssdl']) + ')')
            sql = f'CREATE TABLE dbo.[{table}] (' + ','.join(cols) + ');'
            ddl.append(sql)
            conn.execute(sql)
        for view in sorted(views):
            source = ROOT / f'Docs/ERD/IP_114_PRODUCTION/views/{view}.md'
            sql = re.search(r'```sql\s*(.*?)```', source.read_text(), re.S).group(1).strip()
            conn.execute(sql)
        (HERE / 'generated-schema.sql').write_text('-- MODEL SNAPSHOT ONLY; IDENTITY from SSDL. Not production DDL.\n'+'\n'.join(ddl)+'\n')
        def scalar(sql, *args):
            return conn.execute(sql, *args).fetchone()[0]
        def check(label, actual, expected, kind='legacy-characterization'):
            report['checks'].append({'name': label, 'kind': kind, 'actual': actual, 'expected': expected,
                                     'pass': actual == expected})
            if actual != expected:
                raise AssertionError(label)
        def insert(table, **values):
            payload = {}
            for c in schema[table]['columns']:
                n = c['Name']
                if c.get('StoreGeneratedPattern') == 'Identity':
                    continue
                if n in values:
                    payload[n] = values[n]
                elif c.get('Nullable') == 'false':
                    payload[n] = 1 if c['Type'] in ('int','bigint','smallint','tinyint','bit','decimal','numeric') else 'X'
                    if n == 'ACTIVE': payload[n] = 'Y'
                    if n == 'TRX_DATE': payload[n] = '2026-11-17 00:00:00'
            missing = set(values) - set(payload)
            if missing: raise RuntimeError('Unknown fixture columns: '+str(missing))
            conn.execute(f'INSERT dbo.[{table}] ('+','.join('['+n+']' for n in payload)+') VALUES ('+','.join('?' for _ in payload)+')', *payload.values())
        insert('SYS_B_PERIOD', PERIOD_KEY='P1', YEAR=115, SEMESTER=1)
        insert('SBR_REPORT_GROUP', REPORT_GROUP_KEY='RG', GROUP_NAME='Synthetic')
        insert('SBR_REPORT_DISPLAY', REPORT_DISPLAY_KEY='R1', REPORT_GROUP_KEY='RG', REPORT_NAME='Synthetic report', REPORT_ID='SyntheticR1')
        insert('SYS_B_USER_GROUP', USER_GROUP_KEY='G1', USER_GROUP_ID='Synthetic')
        insert('SBR_REPORT_OPERATOR', REPORT_OPERATOR_KEY='OP1', REPORT_DISPLAY_KEY='R1', OPERATOR_KEY='G1', OPERATOR_STATUS='DataIdentifier')
        insert('QA_OPENDATA_STAT_AUDIT_FORM', QA_OPENDATA_STAT_KEY='F1', PERIOD_KEY='P1', SECTION='First', FORM_KEY='R1', CHECK_STATUS='Processing')
        for i in range(1,151):
            school, user = f'S{i:03}', f'U{i:03}'
            insert('SBRD_UNIVERSITY_MTL', UNIVERSITY_KEY=school, STAT_UNIVERSITY_ID=school,
                   UNIVERSITY_CHT_NAME=school, UNIVERSITY_STATE='Current', UNIVERSITY_TYPE='Reg')
            insert('SYS_B_USER', USER_KEY=user, USER_ID=user, USER_NAME=user, ORGAN_ID=school)
            insert('SYS_B_USER_GROUP_MATCH', USER_GROUP_MATCH_KEY=f'M{i:03}', USER_KEY=user, USER_GROUP_KEY='G1')
        check('legacy assigned school rows', scalar('SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_VIEW'),150)
        check('legacy pending school count', scalar("SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_FORM_CURRENT_STATUS WHERE STATUS='N'"),150)
        insert('QA_OPENDATA_STAT_AUDIT_RESULT', AUDIT_RESULT_KEY='AR1', QA_OPENDATA_STAT_KEY='F1',
               UNIVERSITY_KEY='S001', TRX_USER_KEY='U001', ERROR_ID='已檢核', COMMENT='Synthetic data issue')
        check('issue comment does not prevent completion', scalar("SELECT FINISH_COUNT FROM dbo.QA_OPENDATA_STAT_FORM_CURRENT_STATUS WHERE UNIVERSITY_KEY='S001'"),1)
        insert('QA_OPENDATA_STAT_AUDIT_RESULT', AUDIT_RESULT_KEY='AR2', QA_OPENDATA_STAT_KEY='F1',
               UNIVERSITY_KEY='S001', TRX_USER_KEY='U001', ERROR_ID='其他')
        check('legacy different error codes inflate completed count', scalar("SELECT FINISH_COUNT FROM dbo.QA_OPENDATA_STAT_FORM_CURRENT_STATUS WHERE UNIVERSITY_KEY='S001'"),2)
        check('legacy pending count becomes negative', scalar("SELECT UNDONE_COUNT FROM dbo.QA_OPENDATA_STAT_FORM_CURRENT_STATUS WHERE UNIVERSITY_KEY='S001'"),-1)
        try:
            conn.execute('BEGIN TRANSACTION; DELETE dbo.QA_OPENDATA_STAT_AUDIT_RESULT; THROW 51000, \'synthetic failure\', 1;')
        except pymssql.Error:
            conn.execute('IF @@TRANCOUNT > 0 ROLLBACK;')
        check('rollback preserves legacy fixture rows', scalar('SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT'),2)
        # Separate, deliberately small behavior prototype for confirmed interview rules.
        sql = (HERE / 'behavior-prototype.sql').read_text()
        for batch in re.split(r'^GO\s*$',sql,flags=re.M):
            if batch.strip(): conn.execute(batch)
        check('prototype 150 schools x 2 reports x 2 periods', scalar('SELECT COUNT(*) FROM sim.Work'),600,'candidate-behavior')
        conn.execute("EXEC sim.DataChanged 'P1','R1','S001'; EXEC sim.DataChanged 'P1','R1','S002';")
        check('only two changed school-report pairs reopen',scalar('SELECT COUNT(*) FROM sim.Work WHERE Completed=0'),2,'candidate-behavior')
        check('other 148 schools remain complete',scalar("SELECT COUNT(*) FROM sim.Work WHERE Period='P1' AND Report='R1' AND Completed=1"),148,'candidate-behavior')
        check('unaffected reports and periods remain locked',scalar("SELECT COUNT(*) FROM sim.Work WHERE (Period='P2' OR Report='R2') AND Locked=1 AND Completed=1"),450,'candidate-behavior')
        conn.execute("EXEC sim.Respond 'P1','R1','S001','OperatorA',N'問題另行修正'; EXEC sim.Respond 'P1','R1','S002','OperatorB',N'';")
        check('recheck requires renewed signature',scalar("SELECT COUNT(*) FROM sim.Signature WHERE Period='P1' AND Valid=0"),2,'candidate-behavior')
        conn.execute("EXEC sim.UploadSignature 'P1','S001';")
        try:
            conn.execute("EXEC sim.Respond 'P1','R1','S001','OperatorA',N'blocked';")
            blocked=False
        except pymssql.Error: blocked=True
        check('upload locks response mutation',blocked,True,'candidate-behavior')
        try:
            conn.execute("EXEC sim.Unlock 0,'P1','S001','R1';")
            denied=False
        except pymssql.Error: denied=True
        check('school cannot issue administrative unlock',denied,True,'candidate-behavior')
        conn.execute("EXEC sim.Unlock 1,'P1','S001','R1';")
        check('single report unlock scope',scalar("SELECT COUNT(*) FROM sim.Work WHERE School='S001' AND Locked=0"),1,'candidate-behavior')
        conn.execute("EXEC sim.Respond 'P1','R1','S001','OperatorB',N'更正備註';")
        check('admin unlocked edit invalidates current signature',scalar("SELECT CONVERT(int,Valid) FROM sim.Signature WHERE Period='P1' AND School='S001'"),0,'candidate-behavior')
        check('school result records actual operator',scalar("SELECT Actor FROM sim.Work WHERE Period='P1' AND School='S001' AND Report='R1'"),'OperatorB','candidate-behavior')
        conn.execute("EXEC sim.UploadSignature 'P1','S001'; EXEC sim.Unlock 1,'P1','S001',NULL;")
        check('whole period unlock remains one school and period',scalar("SELECT COUNT(*) FROM sim.Work WHERE School='S001' AND Period='P1' AND Locked=0"),2,'candidate-behavior')
        check('other period stays locked',scalar("SELECT COUNT(*) FROM sim.Work WHERE School='S001' AND Period='P2' AND Locked=1"),2,'candidate-behavior')
        report['object_counts']={'tables':18,'legacy_views':2}
        report['status']='PASS'
        conn.close()
    except Exception as exc:
        report['status']='FAIL'
        report['error_type']=type(exc).__name__
        # Deliberately exclude connection exception strings / passwords from persistent output.
        raise
    finally:
        docker('stop', '-t', '10', name)
        report['container_state']='stopped; retained for inspection'
        (HERE / 'result.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n')
        print(json.dumps({'status':report['status'],'container':name,'checks':len(report['checks'])}))

if __name__ == '__main__':
    run()
