"""Small derived-view extension of the established bootstrap artifact format."""
import hashlib
import json
from pathlib import Path
import sys

import pytest

sys.path.insert(0,str(Path(__file__).resolve().parents[2]/'tools'/'acceptance'))
from acceptance_db import research_derived_bootstrap as subject

REPO = Path(__file__).resolve().parents[4]
VIEW = REPO/'Docs/ERD/HEIP_114_PRODUCTION/views/OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW.md'
FILES = ['00-create-database.sql','01-shared-reference-schema.sql','02-slice-target-schema.sql','03-reference-seed.sql','04-reset-target-tables.sql','90-verify-bootstrap.sql']


def base_bundle(tmp_path):
    for name in FILES:
        content = 'SELECT 1;\n'
        if name.startswith('02'):
            content = f'CREATE TABLE [dbo].[{subject.RAW}] ([RPT_SEQ] int NOT NULL, [NT] decimal(12,0));\nGO\n'
        (tmp_path/name).write_text(content)
    manifest = dict(schema='ipweb.acceptance-db.bootstrap-render.v1',success=True,database='IPWEB_SYNTHETIC',upstreamProvenance={'id':'fixture'},periodSeeds=[dict(year=112,semester=1,periodKey='PERIOD-112-1')],artifacts={name:dict(path=name,sha256=subject.sha256(tmp_path/name),size=(tmp_path/name).stat().st_size) for name in FILES})
    (tmp_path/'bootstrap-summary.json').write_text(json.dumps(manifest))
    return [dict(YEAR=112,UNIVERSITY_ID='0001',REGULAR='Full',COUNT=7),dict(YEAR=112,UNIVERSITY_ID='0001',REGULAR='Part',COUNT=4)]


def test_r15_extension_full_schema_original_view_and_manifest(tmp_path):
    rows = base_bundle(tmp_path)
    base_sha = subject.sha256(tmp_path/'02-slice-target-schema.sql')
    unchanged = {name:(tmp_path/name).read_bytes() for name in FILES if name[:2] in ('00','01','04')}
    result = subject.append_bundle(tmp_path,rows,REPO,subject.sha256(VIEW),101,3,
        school_rows=[['1','公立','技專校院','0001','校']])
    assert result is not None
    schema = (tmp_path/'02-slice-target-schema.sql').read_text()
    assert schema.count('IDENTITY(101,3)') == 1
    for table in subject.TEACHERS:
        assert f'CREATE TABLE [dbo].[{table}]' in schema
    assert '[CONTRACT_RANK] NVARCHAR(30) NOT NULL' in schema
    assert 'CREATE  VIEW [dbo].[OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW]' in schema
    seed = (tmp_path/'03-reference-seed.sql').read_text()
    assert 'TECHNICAL VIEW-INPUT FIXTURE' in seed
    assert 'UT-0001' in seed and "'Full'" in seed and "'Part'" in seed
    verify = (tmp_path/'90-verify-bootstrap.sql').read_text()
    assert subject.TEACHERS[2] in verify and 'COUNT(*)' in verify
    manifest = json.loads((tmp_path/'bootstrap-summary.json').read_text())
    assert manifest['derivedExtension']['sourceViewSha256'] == subject.sha256(VIEW)
    assert manifest['derivedExtension']['baseSchemaSha256'] == base_sha
    assert manifest['derivedExtension']['teacherFixtureRows'] == 2
    assert manifest['derivedExtension']['formalReference'] == 'NOT_RUN'
    assert manifest['upstreamProvenance'] == {'id':'fixture'}
    assert {name:(tmp_path/name).read_bytes() for name in unchanged} == unchanged
    for name in FILES:
        assert manifest['artifacts'][name]['sha256'] == subject.sha256(tmp_path/name)


@pytest.mark.parametrize('name',FILES)
def test_r15_stale_base_hash_rejected_before_any_write(tmp_path,name):
    rows = base_bundle(tmp_path)
    (tmp_path/name).write_text('tampered')
    before = {p.name:p.read_bytes() for p in tmp_path.iterdir()}
    with pytest.raises(ValueError,match='hash'):
        subject.append_bundle(tmp_path,rows,REPO,subject.sha256(VIEW),101,3)
    assert {p.name:p.read_bytes() for p in tmp_path.iterdir()} == before


def test_r15_stale_view_hash_rejected(tmp_path):
    rows = base_bundle(tmp_path)
    with pytest.raises(ValueError,match='view'):
        subject.append_bundle(tmp_path,rows,REPO,'0'*64,101,3)


def test_r15_repeated_extension_rejected(tmp_path):
    rows = base_bundle(tmp_path)
    manifest_path = tmp_path/'bootstrap-summary.json'
    manifest = json.loads(manifest_path.read_text())
    manifest['derivedExtension'] = {'existing':True}
    manifest_path.write_text(json.dumps(manifest))
    with pytest.raises(ValueError,match='already'):
        subject.append_bundle(tmp_path,rows,REPO,subject.sha256(VIEW),101,3)
