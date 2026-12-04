"""Versioned local-only legacy enhancement database. No destructive downgrade path."""
import argparse
from contextlib import closing
import hashlib
import importlib
import json
import re
from pathlib import Path
import pymssql

import catalog
import manage

plan_module = importlib.import_module('legacy-consolidated-probe')
TARGET = 'VerificationLegacyConsolidated'
MARKER = 'udb.verification.consolidated.version'


def connect():
    port = manage.endpoint()
    secret = manage.credentials()
    connection = pymssql.connect(server='127.0.0.1',port=str(port),user='sa',password=secret['sa_password'],
        database=TARGET,login_timeout=3,timeout=30,charset='UTF-8',autocommit=True)
    cursor = connection.cursor()
    cursor.execute('SELECT DB_NAME()')
    if cursor.fetchone()[0] != TARGET:
        connection.close()
        raise RuntimeError('Wrong local database')
    return connection


def fingerprint(cursor):
    queries = [
        "SELECT s.name,o.name,o.type FROM sys.objects o JOIN sys.schemas s ON s.schema_id=o.schema_id WHERE o.is_ms_shipped=0 ORDER BY s.name,o.name,o.type",
        "SELECT OBJECT_NAME(c.object_id),c.column_id,c.name,TYPE_NAME(c.user_type_id),c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,c.collation_name FROM sys.columns c JOIN sys.objects o ON o.object_id=c.object_id WHERE o.is_ms_shipped=0 ORDER BY o.name,c.column_id",
        "SELECT OBJECT_NAME(i.object_id),i.name,i.is_unique,i.is_disabled,i.filter_definition,k.key_ordinal,k.index_column_id,k.is_included_column,COL_NAME(k.object_id,k.column_id) FROM sys.indexes i JOIN sys.index_columns k ON k.object_id=i.object_id AND k.index_id=i.index_id JOIN sys.objects o ON o.object_id=i.object_id WHERE o.is_ms_shipped=0 ORDER BY o.name,i.name,k.index_column_id",
        "SELECT name,definition,is_disabled,is_not_trusted FROM sys.check_constraints ORDER BY name",
        "SELECT name,definition FROM sys.default_constraints ORDER BY name",
        "SELECT OBJECT_NAME(object_id),definition FROM sys.sql_modules ORDER BY OBJECT_NAME(object_id)",
        "SELECT name FROM sys.foreign_keys ORDER BY name",
    ]
    facts = [catalog.rows(cursor,q) for q in queries]
    return hashlib.sha256(json.dumps(facts,ensure_ascii=False,default=str,separators=(',',':')).encode()).hexdigest()


def inputs():
    definition,scripts = plan_module.plan()
    batches,model,snapshot,constraints = catalog.plan()
    payload = [definition,batches,constraints]
    digest = hashlib.sha256(json.dumps(payload,ensure_ascii=False,default=str,sort_keys=True).encode()).hexdigest()
    return scripts,batches,constraints,digest


def property_value(cursor,name):
    cursor.execute('SELECT CONVERT(nvarchar(128),value) FROM sys.extended_properties WHERE class=0 AND name=%s',(name,))
    row=cursor.fetchone()
    return row[0] if row else None


def verify_cursor(cursor,digest):
    if property_value(cursor,MARKER) != '1' or property_value(cursor,MARKER+'.inputs') != digest:
        raise RuntimeError('Unknown version or changed migration inputs')
    audit_hash=property_value(cursor,MARKER+'.form-audit')
    if audit_hash is not None and audit_hash != hashlib.sha256(Path(__file__).with_name('legacy-form-audit.sql').read_bytes()).hexdigest():
        raise RuntimeError('FORM audit migration input drift')
    config_hash=property_value(cursor,MARKER+'.form-config')
    if config_hash is not None and config_hash != hashlib.sha256(Path(__file__).with_name('legacy-form-config.sql').read_bytes()).hexdigest():
        raise RuntimeError('FORM configuration migration input drift')
    create_hash=property_value(cursor,MARKER+'.form-create-audit')
    if create_hash is not None and create_hash != hashlib.sha256(Path(__file__).with_name('legacy-form-create-audit.sql').read_bytes()).hexdigest():
        raise RuntimeError('FORM creation audit migration input drift')
    receipt_index_hash=property_value(cursor,MARKER+'.form-create-receipt-index')
    if receipt_index_hash is not None and receipt_index_hash != hashlib.sha256(Path(__file__).with_name('legacy-form-create-receipt-index.sql').read_bytes()).hexdigest():
        raise RuntimeError('FORM creation receipt index migration input drift')
    update_hash=property_value(cursor,MARKER+'.form-update-audit')
    if update_hash is not None and update_hash != hashlib.sha256(Path(__file__).with_name('legacy-form-update-audit.sql').read_bytes()).hexdigest():
        raise RuntimeError('FORM update audit migration input drift')
    scope_hash=property_value(cursor,MARKER+'.school-scope')
    if scope_hash is not None and scope_hash != hashlib.sha256(Path(__file__).with_name('legacy-school-scope.sql').read_bytes()).hexdigest():
        raise RuntimeError('School scope migration input drift')
    response_hash=property_value(cursor,MARKER+'.result-response')
    if response_hash is not None and response_hash != hashlib.sha256(Path(__file__).with_name('legacy-result-response.sql').read_bytes()).hexdigest():
        raise RuntimeError('School check result response migration input drift')
    upload_hash=property_value(cursor,MARKER+'.signature-upload')
    if upload_hash is not None and upload_hash != hashlib.sha256(Path(__file__).with_name('legacy-signature-upload.sql').read_bytes()).hexdigest():
        raise RuntimeError('Signature upload migration input drift')
    submission_hash=property_value(cursor,MARKER+'.signature-submission')
    if submission_hash is not None and submission_hash != hashlib.sha256(Path(__file__).with_name('legacy-signature-submission.sql').read_bytes()).hexdigest():
        raise RuntimeError('Signature submission migration input drift')
    deletion_hash=property_value(cursor,MARKER+'.signature-deletion')
    if deletion_hash is not None and deletion_hash != hashlib.sha256(Path(__file__).with_name('legacy-signature-deletion.sql').read_bytes()).hexdigest():
        raise RuntimeError('Signature deletion migration input drift')
    catalog_hash=property_value(cursor,MARKER+'.form-catalog-revision')
    if catalog_hash is not None and catalog_hash != hashlib.sha256(Path(__file__).with_name('legacy-form-catalog-revision.sql').read_bytes()).hexdigest():
        raise RuntimeError('FORM creation catalog revision migration input drift')
    actual=fingerprint(cursor)
    if property_value(cursor,MARKER+'.schema') != actual:
        raise RuntimeError('Schema drift; refusing automatic repair')
    cursor.execute('SELECT COUNT(*) FROM sys.foreign_keys')
    if cursor.fetchone()[0] != 0: raise RuntimeError('Unexpected foreign keys')
    return actual


def apply():
    scripts,batches,constraints,digest=inputs()
    with closing(manage.connect('master',admin=True)) as admin:
        cursor=admin.cursor()
        cursor.execute('SELECT DB_ID(%s)',(TARGET,))
        if cursor.fetchone()[0] is None:
            cursor.execute('CREATE DATABASE [VerificationLegacyConsolidated] COLLATE Chinese_Taiwan_Stroke_CI_AS')
    with closing(connect()) as connection:
        connection.autocommit(False)
        cursor=connection.cursor()
        try:
            cursor.execute("SET XACT_ABORT ON; DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource='udb-consolidated-migration',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=10000; SELECT @r")
            if cursor.fetchone()[0]<0: raise RuntimeError('Migration lock unavailable')
            if property_value(cursor,MARKER) is not None:
                actual=verify_cursor(cursor,digest)
                connection.commit()
                return {'status':'ALREADY_APPLIED','schema_sha256':actual}
            cursor.execute('SELECT COUNT(*) FROM sys.objects WHERE is_ms_shipped=0')
            if cursor.fetchone()[0]: raise RuntimeError('Unmarked nonempty database; refusing adoption')
            for _,sql in batches: cursor.execute(sql)
            for constraint in constraints: cursor.execute(constraint['sql'])
            for script in scripts:
                for batch in re.split(r'(?im)^GO\s*$',script):
                    if batch.strip(): cursor.execute(batch)
            actual=fingerprint(cursor)
            for name,value in ((MARKER,'1'),(MARKER+'.inputs',digest),(MARKER+'.schema',actual)):
                cursor.execute('EXEC sys.sp_addextendedproperty @name=%s,@value=%s',(name,value))
            verify_cursor(cursor,digest)
            connection.commit()
            return {'status':'APPLIED','schema_sha256':actual}
        except Exception:
            connection.rollback()
            raise


def verify():
    _,_,_,digest=inputs()
    with closing(connect()) as connection:
        cursor=connection.cursor()
        actual=verify_cursor(cursor,digest)
        cursor.execute("SELECT COUNT(*) FROM sys.tables WHERE SCHEMA_NAME(schema_id)='dbo'")
        count=cursor.fetchone()[0]
    return {'status':'PASS','database':TARGET,'version':1,'tables':count,'foreign_keys':0,
            'schema_sha256':actual,'live_database':'NOT_ACCESSED','http_acceptance':'NOT_RUN'}


if __name__ == '__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('action',choices=['apply','verify'])
    args=parser.parse_args()
    print(json.dumps(apply() if args.action=='apply' else verify()))
