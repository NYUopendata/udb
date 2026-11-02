"""Canonical consumer IDs differ from source display labels."""
import sys
from pathlib import Path

import pytest

sys.path.insert(0,str(Path(__file__).resolve().parents[2]/'tools'/'acceptance'))
from acceptance_db import research_derived_bootstrap as subject
from test_research_derived_bundle import base_bundle, REPO, VIEW


@pytest.mark.parametrize('build,build_id,combo_id',[('公立','Public','PUBLIC'),('私立','Private','PRIVATE')])
@pytest.mark.parametrize('kind,kind_id',[('一般大學','Reg'),('宗教研修學院','Rel'),('技專校院','Tech')])
def test_r16_codes_and_original_labels_are_distinct(build,build_id,combo_id,kind,kind_id):
    name = '公立技專校院名稱不得全字串取代'
    assert subject.classification_rows([['1',build,kind,'0001',name]]) == [dict(school_code='0001',school_name=name,build_label=build,type_label=kind,build_id=build_id,build_combo_id=combo_id,type_id=kind_id)]


@pytest.mark.parametrize('build,kind',[('未知','技專校院'),('公立','未知'),('公立','空中大學')])
def test_r16_unknown_source_classification_fails_closed(build,kind):
    with pytest.raises(ValueError):
        subject.classification_rows([['1',build,kind,'0001','校']])


def test_r16_duplicate_school_code_fails_closed():
    row = ['1','公立','技專校院','0001','校']
    with pytest.raises(ValueError):
        subject.classification_rows([row,row])


def test_r16_religious_source_identifier_preserved():
    try:
        actual = subject.classification_rows([['154','私立','宗教研修學院','1R02','宗教學校']])
    except ValueError:
        actual = []
    assert actual == [dict(school_code='1R02',school_name='宗教學校',
        build_label='私立',type_label='宗教研修學院',build_id='Private',
        build_combo_id='PRIVATE',type_id='Rel')]


@pytest.mark.parametrize('code',['','1R020'])
def test_r16_invalid_school_identifier_control(code):
    with pytest.raises(ValueError):
        subject.classification_rows([['154','私立','宗教研修學院',code,'宗教學校']])


def test_r16_sql_updates_only_classification_fields():
    sql = subject.classification_seed_sql([['1','公立','技專校院','0001','公立技專校院特殊校名']])
    assert 'SYS_B_UNIVERSITY' in sql and 'OPENDATA_B_SBRD_UNIVERSITY_MTL' in sql and 'SSYS_COMBOBOX_LIST' in sql
    assert "N'Public'" in sql and "N'Tech'" in sql and "N'PUBLIC'" in sql
    assert 'UNIVERSITY_NAME' not in sql and 'UNIVERSITY_CHT_NAME' not in sql and 'DATA_NAME' not in sql
    assert 'INSERT INTO dbo.SSYS_COMBOBOX_LIST' not in sql


def test_r16_bundle_includes_classification_and_consumer_codes(tmp_path):
    rows = base_bundle(tmp_path)
    subject.append_bundle(tmp_path,rows,REPO,subject.sha256(VIEW),101,3,school_rows=[['1','公立','技專校院','0001','校']])
    seed = (tmp_path/'03-reference-seed.sql').read_text()
    assert 'CLASSIFICATION CODE OVERLAY' in seed
    assert "N'Public'" in seed and "N'Tech'" in seed
    mapped = subject.classification_rows([['1','公立','技專校院','0001','校']])[0]
    # Exact existing consumer operations: BuildType.ToUpper, UniversityType Contains.
    assert mapped['build_id'].upper() in ['PUBLIC']
    assert mapped['type_id'] in ['Tech']
