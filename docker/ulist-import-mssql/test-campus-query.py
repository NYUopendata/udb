#!/usr/bin/env python3
"""Container-only SQL/CLI acceptance. No production configuration is accepted."""
import argparse
import hashlib
import json
from pathlib import Path
import secrets
import subprocess
import tempfile
import time
import xml.etree.ElementTree as ET

import openpyxl
import pymssql

ROOT = Path(__file__).resolve().parents[2]
SCHEMA = Path(__file__).with_name('campus-schema.sql')


def docker(*args):
    return subprocess.check_output(['docker', *args], text=True).strip()


def run(report, baseline_snapshot=None, standard_workbook=None, skip_campus_schools=None):
    if (baseline_snapshot is None) != (standard_workbook is None):
        raise ValueError('BothBaselineAndWorkbookRequired')
    name = 'ulist-campus-acceptance-' + secrets.token_hex(4)
    password = 'UlistA9!' + secrets.token_hex(24)
    reader_password = 'UlistR9!' + secrets.token_hex(24)
    with tempfile.TemporaryDirectory(prefix='ulist-campus-') as private:
        private = Path(private)
        env = private/'container.env'
        env.write_text('ACCEPT_EULA=Y\nMSSQL_SA_PASSWORD=' + password + '\nMSSQL_PID=Developer\n')
        env.chmod(0o600)
        image = docker('image', 'inspect', 'mcr.microsoft.com/mssql/server:2022-latest', '--format', '{{.Id}}')
        docker('run', '--detach', '--rm', '--name', name, '--label', 'udb-purpose=ulist-campus-acceptance',
               '--publish', '127.0.0.1::1433', '--env-file', str(env), image)
        try:
            info = json.loads(docker('inspect', name))[0]
            assert info['Config']['Labels']['udb-purpose'] == 'ulist-campus-acceptance'
            mapping = info['NetworkSettings']['Ports']['1433/tcp'][0]
            assert mapping['HostIp'] == '127.0.0.1'
            port = int(mapping['HostPort'])
            connection = None
            for _ in range(60):
                try:
                    connection = pymssql.connect('127.0.0.1', 'sa', password, port=port,
                        encryption='require', login_timeout=2, timeout=20, autocommit=True)
                    break
                except pymssql.Error:
                    time.sleep(1)
            if connection is None:raise RuntimeError('ContainerStartTimeout')
            with connection:
                with connection.cursor() as cursor:
                    cursor.execute('CREATE DATABASE UlistCampusAcceptance')
                    cursor.execute('USE UlistCampusAcceptance')
                    cursor.execute(SCHEMA.read_text())
                    for key, year in [('p113',113),('p114',114),('p115',115)]:
                        cursor.execute("INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES(%s,1,%s,1,'Y','2026-11-02','test',1)",(key,year))
                    for key, period, school, category, section, active in [
                        ('u-old','p113','0001','reg','SECOND','Y'),('u-h','p114','0001','reg','SECOND','Y'),
                        ('u-t','p114','0002','tech','SECOND','Y'),('u-third','p114','0001','reg','THIRD','N'),
                        ('u-new','p115','0001','reg','FIRST','N')]:
                        cursor.execute("INSERT dbo.SYS_B_UNIVERSITY(UNIVERSITY_KEY,UNIVERSITY_SERIAL_KEY,RPT_MST_KEY,CUSTOMIEZ_UNIVERSITY_ID,UNIVERSITY_ID,UNIVERSITY_TYPE,UNIVERSITY_KIND,UNIVERSITY_SORT,IMPORT_TYPE,UNIVERSITY_NAME,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES(%s,1,%s,%s,%s,%s,'pub','1',%s,N'測試學校',%s,'2026-11-02','test',1)",(key,period,school,school,category,section,active))
                    for key, school, campus, address, flag in [
                        ('a-old','u-old','本校區','測試路1號','N'),('a-h','u-h','本校區','測試路1號','Y'),
                        ('a-t','u-t','技專校區','測試路2號','N'),('a-dup1','u-h','重名校區','測試路3號','Y'),
                        ('a-dup2','u-h','重名校區','測試路3號','N'),('a-invalid','u-h','缺旗標','測試路4號',None),
                        ('a-third','u-third','本校區','測試路1號','N'),('a-new','u-new','本校區','測試路1號','N')]:
                        cursor.execute("INSERT dbo.SYS_B_UNIVERSITY_AREA(UNIVERSITY_AREA_KEY,UNIVERSITY_AREA_SERIAL_KEY,UNIVERSITY_KEY,AREA_NAME,UNIVERSITY_TYPE,ADDRESS_NUMBER,ADDRESS,COUNTY_ID,COL_OF_LEETER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES(%s,1,%s,%s,'0','000001',%s,'1',%s,'N','2026-11-02','test',1)",(key,school,campus,address,flag))
                    # Only generated hexadecimal passwords are interpolated into DDL for this isolated container.
                    cursor.execute("CREATE LOGIN campus_reader WITH PASSWORD='" + reader_password + "'")
                    cursor.execute('CREATE USER campus_reader FOR LOGIN campus_reader')
                    cursor.execute('ALTER ROLE db_datareader ADD MEMBER campus_reader')
                    cursor.execute('DENY INSERT, UPDATE, DELETE, EXECUTE ON SCHEMA::dbo TO campus_reader')
            xml = ET.Element('configuration');strings = ET.SubElement(xml,'connectionStrings')
            ET.SubElement(strings,'add',name='IP_Conn',connectionString=f'Server=127.0.0.1,{port};Database=UlistCampusAcceptance;User ID=campus_reader;Password={reader_password};Encrypt=True;TrustServerCertificate=True')
            config = private/'Web.config';ET.ElementTree(xml).write(config,encoding='utf-8');config.chmod(0o600)
            workbook = private/'standard.xlsx';book=openpyxl.Workbook();sheet=book.active;sheet.title='校區'
            sheet.append(['來源單位','來源列識別碼','校庫學校唯一識別碼','校區名稱','地址','公函發送地'])
            for row in [
                ['HEDB','r1','0001','本校區','測試路1號',None], ['TVEDB','r2','0002','技專校區','測試路2號',None],
                ['HEDB','r3','0001','重名校區','測試路3號',None], ['HEDB','r4','0001','缺旗標','測試路4號',None],
                ['HEDB','r5','0001','新校區','新地址',None], ['HEDB','r6','0001','本校區','測試路1號','N'],
                ['HEDB','r7','0001','新校區','新地址',None]]:sheet.append(row)
            book.save(workbook);book.close()
            before=hashlib.sha256(workbook.read_bytes()).hexdigest()
            cli=ROOT/'src/ulist-cli/artifacts/publish/ulist'
            output=private/'comparison.json'
            command=[str(cli),'import','--compare-campuses-only','--input',str(workbook),'--config',str(config),'--report',str(output)]
            missing_latest=subprocess.run(command,capture_output=True,text=True)
            assert missing_latest.returncode==3 and not output.exists(), 'Latest year without SECOND must not fall back to an older year'
            # Remove only this container's newer draft fixture; latest populated year becomes 114.
            with pymssql.connect('127.0.0.1','sa',password,database='UlistCampusAcceptance',port=port,encryption='require',autocommit=True) as admin:
                with admin.cursor() as cursor:
                    cursor.execute("DELETE dbo.SYS_B_UNIVERSITY_AREA WHERE UNIVERSITY_KEY='u-new'")
                    cursor.execute("DELETE dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_KEY='u-new'")
            proc=subprocess.run(command,capture_output=True,text=True)
            assert proc.returncode==2, proc.stdout
            result=json.loads(output.read_text())
            assert (result['Baseline']['Year'],result['Baseline']['Semester'],result['Baseline']['Section'])==(114,1,'second')
            assert len(result['Baseline']['Rows'])==5 and result['Filled']==1 and result['DerivedNonDelivery']==4 and result['Unresolved']==1
            expected=[('Filled','Y',None),('Unresolved',None,'SchoolDeliveryCampusMissing'),('DerivedNonDelivery','N',None),
                      ('DerivedNonDelivery','N',None),('DerivedNonDelivery','N',None),
                      ('SourceValuePreserved','N',None),('DerivedNonDelivery','N',None)]
            assert [(r['Status'],r['DeliveryFlag'],r['IssueCode']) for r in result['Rows']]==expected
            assert result['Rows'][2]['BaselineIssueCode']=='CampusBaselineAmbiguous'
            assert result['Rows'][3]['BaselineIssueCode']=='CampusBaselineInvalidFlag'
            assert result['Rows'][4]['ConfirmedDeliverySourceRowId']=='r1'
            assert result['Committed'] is False and before==hashlib.sha256(workbook.read_bytes()).hexdigest()
            old_output=private/'old.json'
            old_command=command[:-1]+[str(old_output),'--baseline-year','113']
            old=subprocess.run(old_command,capture_output=True,text=True)
            assert old.returncode==2 and json.loads(old_output.read_text())['Baseline']['Year']==113
            skip_output=private/'skipped.json'
            skip_command=command[:-1]+[str(skip_output),'--skip-campus-schools','TVEDB:0002']
            skipped_proc=subprocess.run(skip_command,capture_output=True,text=True)
            skipped_result=json.loads(skip_output.read_text())
            assert skipped_proc.returncode==0 and skipped_result['Status']=='ComparedWithSkips'
            assert skipped_result['Skipped']==1 and len(skipped_result['Rows'])==7
            assert skipped_result['Rows'][1]['Status']=='SkippedDataIssue' and skipped_result['Rows'][1]['DeliveryFlag'] is None
            with pymssql.connect('127.0.0.1','campus_reader',reader_password,database='UlistCampusAcceptance',port=port,encryption='require') as reader:
                with reader.cursor() as cursor:
                    cursor.execute('SELECT COUNT_BIG(*) FROM dbo.SYS_B_UNIVERSITY_AREA');assert cursor.fetchone()[0]==7
                    try:
                        cursor.execute("UPDATE dbo.SYS_B_UNIVERSITY_AREA SET COL_OF_LEETER='N' WHERE 1=0")
                    except pymssql.Error:denied=True
                    else:denied=False
                    assert denied
            evidence=dict(status='pass',environment='isolated_container_only',image=image,query_account='db_datareader_with_explicit_write_denial',
                schema_sha256=hashlib.sha256(SCHEMA.read_bytes()).hexdigest(),latest_published_second_verified=True,
                latest_year_without_second_rejected=True,older_explicit_period_verified=True,rows_checked=7,
                source_workbook_unchanged=True,write_denial_verified=True,production_used_for_acceptance=False,
                single_y_per_school_verified=True,explicit_school_skip_preserves_rows=True)
            if baseline_snapshot is not None:
                snapshot=json.loads(baseline_snapshot.read_text());raw=snapshot['rows']
                periods={(r['PERIOD_KEY'],r['YEAR'],r['SEMESTER']) for r in raw};assert len(periods)==1
                period,year,semester=next(iter(periods));schools={r['UNIVERSITY_KEY']:r for r in raw}
                with pymssql.connect('127.0.0.1','sa',password,database='UlistCampusAcceptance',port=port,encryption='require',autocommit=True) as admin:
                    with admin.cursor() as cursor:
                        for table in ('SYS_B_UNIVERSITY_AREA','SYS_B_UNIVERSITY','SYS_B_PERIOD'):cursor.execute('DELETE FROM dbo.'+table)
                        cursor.execute("INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES(%s,1,%s,%s,'Y','2026-11-02','fixture',1)",(period,year,semester))
                        for key,r in schools.items():
                            cursor.execute("INSERT dbo.SYS_B_UNIVERSITY(UNIVERSITY_KEY,UNIVERSITY_SERIAL_KEY,RPT_MST_KEY,CUSTOMIEZ_UNIVERSITY_ID,UNIVERSITY_ID,UNIVERSITY_TYPE,UNIVERSITY_KIND,UNIVERSITY_SORT,IMPORT_TYPE,UNIVERSITY_NAME,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES(%s,1,%s,%s,%s,%s,'pub','1','SECOND',N'基準學校','Y','2026-11-02','fixture',1)",(key,period,r['CUSTOMIEZ_UNIVERSITY_ID'],r['CUSTOMIEZ_UNIVERSITY_ID'],'tech' if r['PROVIDER']=='TVEDB' else 'reg'))
                        for r in raw:
                            if r['UNIVERSITY_AREA_KEY'] is None:continue
                            cursor.execute("INSERT dbo.SYS_B_UNIVERSITY_AREA(UNIVERSITY_AREA_KEY,UNIVERSITY_AREA_SERIAL_KEY,UNIVERSITY_KEY,AREA_NAME,UNIVERSITY_TYPE,ADDRESS_NUMBER,ADDRESS,COUNTY_ID,COL_OF_LEETER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES(%s,1,%s,%s,'0','000001',%s,'1',%s,'N','2026-11-02','fixture',1)",(r['UNIVERSITY_AREA_KEY'],r['UNIVERSITY_KEY'],r['AREA_NAME'],r['ADDRESS'],r['COL_OF_LEETER']))
                original_hash=hashlib.sha256(standard_workbook.read_bytes()).hexdigest()
                real_output=private/'real.json'
                real_command=[str(cli),'import','--compare-campuses-only','--input',str(standard_workbook),'--config',str(config),'--report',str(real_output)]
                if skip_campus_schools:real_command+=['--skip-campus-schools',skip_campus_schools]
                skip_keys={tuple(s.split(':')) for s in skip_campus_schools.split(',')} if skip_campus_schools else set()
                real_proc=subprocess.run(real_command,capture_output=True,text=True)
                assert real_proc.returncode in (0,2),real_proc.stdout
                actual=json.loads(real_output.read_text());assert actual['Baseline']['Year']==year
                book=openpyxl.load_workbook(standard_workbook,read_only=True);sheet=book['校區'];stream=iter(sheet.values);headers=next(stream)
                current=[dict(zip(headers,row)) for row in stream];book.close();assert len(current)==len(actual['Rows'])
                expectations=[]
                for row,result in zip(current,actual['Rows']):
                    assert result['Input']['SourceRowId']==row['來源列識別碼']
                    matches=[r for r in raw if (r['PROVIDER'],r['CUSTOMIEZ_UNIVERSITY_ID'],r['AREA_NAME'],r['ADDRESS'])==(row['來源單位'],row['校庫學校唯一識別碼'],row['校區名稱'],row['地址'])]
                    flag=row.get('公函發送地')
                    if flag not in (None,'','-'):expected=('SourceValuePreserved',flag,None)
                    elif any(row.get(k) in (None,'','-') for k in ('來源單位','校庫學校唯一識別碼','校區名稱','地址')):expected=('Unresolved',flag,'CampusMatchKeyMissing')
                    elif not matches:expected=('Unresolved',flag,'CampusBaselineNotMatched')
                    elif len(matches)>1:expected=('Unresolved',flag,'CampusBaselineAmbiguous')
                    elif matches[0]['COL_OF_LEETER'] not in ('Y','N'):expected=('Unresolved',flag,'CampusBaselineInvalidFlag')
                    else:expected=('Filled',matches[0]['COL_OF_LEETER'],None)
                    expectations.append(expected)
                schools={(r['來源單位'],r['校庫學校唯一識別碼']) for r in current}
                valid_schools=0
                for provider,school in schools:
                    indexes=[i for i,r in enumerate(current) if (r['來源單位'],r['校庫學校唯一識別碼'])==(provider,school)]
                    if (provider,school) in skip_keys:
                        for i in indexes:expectations[i]=('SkippedDataIssue',current[i].get('公函發送地'),'UserApprovedCampusDataIssue')
                        continue
                    marked=[i for i in indexes if expectations[i][1]=='Y']
                    if len(marked)!=1:
                        issue='SchoolDeliveryCampusMissing' if not marked else 'SchoolDeliveryCampusMultiple'
                        for i in indexes:expectations[i]=('Unresolved',None,issue)
                    else:
                        valid_schools+=1
                        for i in indexes:
                            if i!=marked[0] and expectations[i][1]!='N':expectations[i]=('DerivedNonDelivery','N',None)
                        assert sum(actual['Rows'][i]['DeliveryFlag']=='Y' for i in indexes)==1
                        assert all(actual['Rows'][i]['DeliveryFlag'] in ('Y','N') for i in indexes)
                for expected,result in zip(expectations,actual['Rows']):
                    assert (result['Status'],result['DeliveryFlag'],result['IssueCode'])==expected
                assert original_hash==hashlib.sha256(standard_workbook.read_bytes()).hexdigest()
                details=report.with_name(report.stem+'-comparison.json')
                with details.open('x') as stream:stream.write(real_output.read_text())
                details.chmod(0o600)
                evidence['real_source_comparison']=dict(year=year,semester=semester,section='second',baseline_rows=len(raw),
                    baseline_sha256=hashlib.sha256(baseline_snapshot.read_bytes()).hexdigest(),standard_sha256=original_hash,
                    rows=len(current),filled=actual['Filled'],derived_non_delivery=actual['DerivedNonDelivery'],unresolved=actual['Unresolved'],
                    schools=len(schools),valid_single_y_schools=valid_schools,all_results_independently_compared=True,
                    skipped=actual['Skipped'],skipped_schools=actual['SkippedSchools'],
                    other_legacy_columns_seeded_with_synthetic_values=True)
            report.write_text(json.dumps(evidence,indent=2)+'\n')
            print(json.dumps(evidence))
        finally:
            docker('rm','--force',name)


if __name__=='__main__':
    parser=argparse.ArgumentParser();parser.add_argument('--report',type=Path,required=True)
    parser.add_argument('--baseline-snapshot',type=Path);parser.add_argument('--standard-workbook',type=Path)
    parser.add_argument('--skip-campus-schools')
    args=parser.parse_args();run(args.report,args.baseline_snapshot,args.standard_workbook,args.skip_campus_schools)
