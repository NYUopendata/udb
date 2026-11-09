import contextlib
import io
import json
import sys
from pathlib import Path

import pytest
import jsonschema

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / 'tools' / 'excel'))
from workbook_normalization import _openxml
from workbook_normalization.orchestrator import main
from workbook_normalization._text import sha256_file


def run_normalization(tmp_path, domain, mapping):
    source = tmp_path / 'original.xlsx'
    _openxml.write_single_sheet_xlsx(source, '原件', [['說明'], ['原校', '學制', '人數', '備註'], ['0001', '五年制專科班', '', ' 未選欄 '], ['0002', '未知值', 'NULL', '保留']])
    config = tmp_path / 'config.json'
    config.write_text(json.dumps({'schema':f'ipweb.{domain}.normalization-config.v1','mappings':[mapping]},ensure_ascii=False))
    stdout, stderr = io.StringIO(), io.StringIO()
    with contextlib.redirect_stdout(stdout), contextlib.redirect_stderr(stderr):
        code = main(['--source',str(source),'--config',str(config),'--out',str(tmp_path/'out')])
    assert code == 0, stderr.getvalue() + stdout.getvalue()
    item = json.loads(stdout.getvalue())['succeeded'][0]
    return source,config,item,json.loads(Path(item['manifestPath']).read_text()),json.loads(Path(item['validationReportPath']).read_text())


def mapping():
    return {'id':'generic','fileNamePattern':'.*','sheetName':'原件','sourceHeaders':[['原校','學制','人數','備註']], 'headers':['校碼','學制','人數'], 'columnMapping':[1,2,3], 'stopBefore':[]}


def test_declared_missing_column_is_blank_and_keeps_full_original_row(tmp_path):
    spec=mapping();spec['columnMapping']=[1,None,3]
    spec['missingColumns']=[{'outputColumn':2,'reason':'來源缺欄，留空由CLI處理'}]
    _,_,item,manifest,report=run_normalization(tmp_path,'student',spec)
    matrix=_openxml.read_sheet_matrix(Path(item['outputPath']),_openxml.read_workbook(Path(item['outputPath']))['原件'])
    assert matrix[1] == ['0001']  # reader omits trailing empty cells; ledger retains full output width
    assert report['normalizedDataRows'][0]['outputValues'] == ['0001','','']
    assert report['sourceDataRows'][0]['sourceValues']==['0001','五年制專科班','',' 未選欄 ']
    assert report['columnMappings'][1]['sourceColumn'] is None
    assert report['columnMappings'][1]['reason']==spec['missingColumns'][0]['reason']


def test_declared_text_alias_is_exact_and_unmapped_values_are_preserved(tmp_path):
    spec=mapping();spec['valueTransforms']=[{'operation':'mapText','outputColumns':[2],'mapping':{'五年制專科班':'五專(日)'},'unmapped':'preserve','reason':'名稱格式別名'}]
    _,_,item,_,report=run_normalization(tmp_path,'student',spec)
    matrix=_openxml.read_sheet_matrix(Path(item['outputPath']),_openxml.read_workbook(Path(item['outputPath']))['原件'])
    assert [r[1] for r in matrix[1:]]==['五專(日)','未知值']
    assert report['valueTransformations'][0]['sourceRowNumber']==3
    assert report['valueTransformations'][0]['sourceValue']=='五年制專科班'


@pytest.mark.parametrize('domain',['student','research','school','teacher'])
def test_every_profile_binds_full_original_rows_and_validation_report(domain,tmp_path):
    source,config,item,manifest,report=run_normalization(tmp_path,domain,mapping())
    assert 'sourceDataRows' in report
    assert report['sourceDataRows'][0]=={'sourceRowNumber':3,'sourceValues':['0001','五年制專科班','',' 未選欄 ']}
    assert manifest.get('validationReportSha256')==sha256_file(Path(item['validationReportPath']))
    assert manifest.get('validationReportPath')==item['validationReportPath']
    assert report['sourceSha256']==sha256_file(source)
    assert report['outputSha256']==sha256_file(Path(item['outputPath']))
    assert report['configSha256']==sha256_file(config)
    assert manifest['sourceRowMapping']['sourceStartRow']==3


def test_student_schema_accepts_declared_plain_mapping_and_text_alias():
    path=Path(__file__).resolve().parents[2]/'docs/contracts/schemas/student-normalization-config.schema.json'
    spec=mapping();spec['columnMapping']=[1,2,None];spec['missingColumns']=[{'outputColumn':3,'reason':'來源缺欄'}]
    spec['valueTransforms']=[{'operation':'mapText','outputColumns':[2],'mapping':{'五年制專科班':'五專(日)'},'unmapped':'preserve','reason':'名稱格式別名'}]
    errors=list(jsonschema.Draft7Validator(json.loads(path.read_text())).iter_errors({'schema':'ipweb.student.normalization-config.v1','mappings':[spec]}))
    assert not errors, [error.message for error in errors]


def test_declared_multiline_header_allows_internal_blank_separator_without_dropping_data(tmp_path):
    from workbook_normalization._config import load_config
    from workbook_normalization._normalization import normalize_with_rule
    config=tmp_path/'config.json'
    spec=mapping();spec['sourceHeaders']=[['原校','學制','人數','備註'],['','','','']]
    config.write_text(json.dumps({'schema':'ipweb.student.normalization-config.v1','mappings':[spec]}))
    try:
        rule=load_config(config,'ipweb.student.normalization-config.v1')[0]
    except ValueError as error:
        pytest.fail(f'explicit blank separator inside nonempty header block was rejected: {error}')
    result=normalize_with_rule([['原校','學制','人數','備註'],[],['0001','學士班','0','備註值']],rule)
    assert result.source_header_rows==[1,2]
    assert result.source_data_start_row==3
    assert result.data_rows==[['0001','學士班','0']]


@pytest.mark.parametrize('invalid', ['singleBlank','allBlank','numberDefault','missingReason','extraMissing','mixedMode','unknownMapKey'])
def test_invalid_plain_declarations_are_rejected_before_reading_source(invalid,tmp_path):
    from workbook_normalization._config import load_config
    spec=mapping()
    if invalid=='singleBlank':spec['sourceHeaders']=[['']]
    if invalid=='allBlank':spec['sourceHeaders']=[[''],['']]
    if invalid=='numberDefault':spec['valueTransforms']=[{'operation':'mapText','outputColumns':[3],'mapping':{'--':'0'},'unmapped':'preserve','reason':'數值補零'}]
    if invalid=='missingReason':spec['columnMapping']=[1,None,3]
    if invalid=='extraMissing':spec['missingColumns']=[{'outputColumn':2,'reason':'不對稱'}]
    if invalid=='mixedMode':spec['physicalProjection']={}
    if invalid=='unknownMapKey':spec['valueTransforms']=[{'operation':'mapText','outputColumns':[2],'mapping':{'NULL':''},'unmapped':'preserve','reason':'文字缺值','default':'0'}]
    path=tmp_path/'invalid.json';path.write_text(json.dumps({'schema':'ipweb.student.normalization-config.v1','mappings':[spec]}))
    with pytest.raises(ValueError):load_config(path,'ipweb.student.normalization-config.v1')


def test_null_text_alias_preserves_empty_text_without_numeric_default(tmp_path):
    spec=mapping();spec['valueTransforms']=[{'operation':'mapText','outputColumns':[3],'mapping':{'NULL':''},'unmapped':'preserve','reason':'文字NULL轉空'}]
    _,_,_,_,report=run_normalization(tmp_path,'student',spec)
    assert report['normalizedDataRows'][1]['outputValues'][2]==''
    assert report['sourceDataRows'][1]['sourceValues'][2]=='NULL'
    assert report['valueTransformations'][0]['sourceValue']=='NULL'
