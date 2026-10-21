"""Persistent regression coverage for database-owned identity DDL."""
import importlib.util
from pathlib import Path
from types import SimpleNamespace
from unittest.mock import patch

import pytest
from jinja2 import Environment, FileSystemLoader

ROOT = Path(__file__).resolve().parents[1]


def load(name):
    spec = importlib.util.spec_from_file_location(name, ROOT / 'scripts' / (name + '.py'))
    module = importlib.util.module_from_spec(spec)
    # The pure extraction/renderer tests need no native ODBC driver or DB login.
    with patch.dict('sys.modules', {'pyodbc': SimpleNamespace(Connection=object)}):
        spec.loader.exec_module(module)
    return module


def column(**changes):
    return dict(name='RPT_SEQ', data_type='int', nullable=False, is_identity=True,
                identity_seed='7', identity_increment='3', identity_not_for_replication=False) | changes


def render(tmp_path, columns, table_type='BASE TABLE'):
    generator = load('generate_erd')
    template = Environment(loader=FileSystemLoader(str(ROOT / 'templates'))).get_template('table_schema.md.j2')
    generator._render_schema_file('EXAMPLE', dict(schema='dbo', type=table_type,
        columns=columns, pk=['RPT_SEQ'], view_definition='CREATE VIEW dbo.EXAMPLE AS SELECT 1 AS RPT_SEQ;'),
        str(tmp_path), template, 'fixed')
    return (tmp_path / 'EXAMPLE.md').read_text()


@pytest.mark.parametrize('identity,seed,increment,nfr', [
    (True, '7', '3', False), (True, '-10', '-2', True),
    (True, '9999999999999999999999999999999999999', '1', False),
    (False, None, None, None), (None, None, None, None),
])
def test_extraction_preserves_identity_metadata_exactly(identity, seed, increment, nfr):
    extractor = load('extract_db_schema')
    row = SimpleNamespace(TABLE_SCHEMA='dbo', TABLE_NAME='Example', COLUMN_NAME='RPT_SEQ', DATA_TYPE='int',
        CHARACTER_MAXIMUM_LENGTH=None, NUMERIC_PRECISION=10, NUMERIC_SCALE=0,
        IS_NULLABLE='NO', COLUMN_DEFAULT=None, ORDINAL_POSITION=1,
        IS_IDENTITY=identity, IDENTITY_SEED=seed, IDENTITY_INCREMENT=increment,
        IDENTITY_NOT_FOR_REPLICATION=nfr)
    class Cursor:
        def execute(self, sql):
            assert 'sys.identity_columns' in sql
            assert 'sys.columns' in sql
            assert 'TABLE_SCHEMA' in sql
        def fetchall(self): return [row]
    result = extractor.fetch_columns(SimpleNamespace(cursor=lambda: Cursor()))['EXAMPLE'][0]
    assert result['is_identity'] is identity
    assert result['identity_seed'] == seed
    assert result['identity_increment'] == increment
    assert result['identity_not_for_replication'] is nfr


@pytest.mark.parametrize('seed,increment,nfr,clause', [
    ('7','3',False,'IDENTITY(7, 3)'),
    ('-10','-2',True,'IDENTITY(-10, -2) NOT FOR REPLICATION'),
    ('9999999999999999999999999999999999999','1',False,'IDENTITY(9999999999999999999999999999999999999, 1)'),
])
def test_identity_ddl_uses_captured_values(tmp_path,seed,increment,nfr,clause):
    wide = len(seed)>19
    col=column(identity_seed=seed,identity_increment=increment,identity_not_for_replication=nfr)
    if wide: col.update(data_type='decimal',precision=38,scale=0)
    text=render(tmp_path,[col])
    typ='DECIMAL(38, 0)' if wide else 'INT'
    assert f'[RPT_SEQ] {typ} {clause} NOT NULL' in text


def test_confirmed_nonidentity_is_not_inferred_from_primary_key(tmp_path):
    text=render(tmp_path,[column(is_identity=False,identity_seed=None,identity_increment=None)])
    assert '[RPT_SEQ] INT NOT NULL' in text and 'IDENTITY(' not in text


@pytest.mark.parametrize('changes', [
    {'is_identity':None}, {'is_identity':'false'}, {'identity_seed':None},
    {'identity_increment':None}, {'identity_increment':'0'}, {'identity_seed':'1.5'},
    {'identity_seed':'1); DROP TABLE x;--'}, {'identity_not_for_replication':None},
    {'nullable':True},
])
def test_unknown_or_invalid_identity_metadata_refuses_document(tmp_path,changes):
    with pytest.raises(ValueError): render(tmp_path,[column(**changes)])
    assert not (tmp_path/'EXAMPLE.md').exists()


def test_legacy_snapshot_without_identity_flag_requires_recapture(tmp_path):
    old=column();old.pop('is_identity')
    with pytest.raises(ValueError): render(tmp_path,[old])
    assert not (tmp_path/'EXAMPLE.md').exists()


def test_view_definition_does_not_require_storage_identity(tmp_path):
    old=column();old.pop('is_identity')
    text=render(tmp_path,[old],table_type='VIEW')
    assert 'CREATE VIEW dbo.EXAMPLE AS SELECT 1 AS RPT_SEQ;' in text
    assert 'CREATE TABLE' not in text


def test_unknown_metadata_preserves_existing_document(tmp_path):
    target=tmp_path/'EXAMPLE.md'; target.write_text('reviewed document')
    with pytest.raises(ValueError):render(tmp_path,[column(is_identity=None)])
    assert target.read_text()=='reviewed document'


def test_same_table_name_in_different_schemas_is_rejected():
    extractor=load('extract_db_schema')
    rows=[SimpleNamespace(TABLE_SCHEMA=s,TABLE_NAME='Example',COLUMN_NAME='RPT_SEQ',DATA_TYPE='int',
        CHARACTER_MAXIMUM_LENGTH=None,NUMERIC_PRECISION=10,NUMERIC_SCALE=0,IS_NULLABLE='NO',
        COLUMN_DEFAULT=None,ORDINAL_POSITION=1,IS_IDENTITY=False,IDENTITY_SEED=None,
        IDENTITY_INCREMENT=None,IDENTITY_NOT_FOR_REPLICATION=None) for s in ('dbo','audit')]
    cursor=SimpleNamespace(execute=lambda sql:None,fetchall=lambda:rows)
    with pytest.raises(ValueError,match='schema'):
        extractor.fetch_columns(SimpleNamespace(cursor=lambda:cursor))
