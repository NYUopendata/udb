"""Optional explicit mapping selection never bypasses source validation."""
import json
from pathlib import Path
import subprocess
import sys

import pytest

EXCEL = Path(__file__).resolve().parents[2] / 'tools/excel'
sys.path.insert(0, str(EXCEL))
from workbook_normalization._openxml import write_workbook


def rule(id, sheet='Data', **extra):
    return dict(id=id, fileNamePattern=r'^input\.xlsx$', sheetName=sheet,
                sourceHeaders=[['value']], headers=['value'], stopBefore=[], **extra)


def invoke(tmp_path, rules, selection=None, sheets=None, schema='school'):
    source = tmp_path / 'input.xlsx'
    config = tmp_path / 'config.json'
    output = tmp_path / 'out'
    write_workbook(source, sheets or {'Data': [['value'], ['original']]})
    config.write_text(json.dumps(dict(schema=f'ipweb.{schema}.normalization-config.v1', mappings=rules)))
    args = [sys.executable, str(EXCEL / 'normalize_excel.py'), '--source', str(source),
            '--config', str(config), '--out', str(output)]
    if selection is not None:
        args += ['--mapping-id', selection]
    result = subprocess.run(args, capture_output=True, text=True)
    return result, output


@pytest.mark.parametrize('schema', ['school', 'student', 'accounting'])
@pytest.mark.parametrize('selection', [None, 'one'])
def test_single_match_optional_for_all_domains(tmp_path, schema, selection):
    p, _ = invoke(tmp_path, [rule('one')], selection, schema=schema)
    assert p.returncode == 0, p.stderr + p.stdout
    assert len(json.loads(p.stdout)['succeeded']) == 1


def test_distinct_sheets_still_run_together(tmp_path):
    p, _ = invoke(tmp_path, [rule('one'), rule('two', 'Other')],
                  sheets={'Data': [['value'], ['a']], 'Other': [['value'], ['b']]})
    assert p.returncode == 0, p.stderr + p.stdout
    assert len(json.loads(p.stdout)['succeeded']) == 2


@pytest.mark.parametrize('same_sheet', [True, False])
def test_ambiguity_rejected_before_any_output_even_if_sheet_missing(tmp_path, same_sheet):
    rules = [rule('one'), rule('two', 'Data' if same_sheet else 'Missing')]
    if not same_sheet:
        for item in rules:
            item['exclusiveGroup'] = 'source-variants'
    p, output = invoke(tmp_path, rules)
    assert p.returncode == 2, p.stderr + p.stdout
    failure = json.loads(p.stdout)['failed'][0]
    assert failure['code'] == 'AmbiguousMapping'
    assert all(id in failure['message'] for id in ['one', 'two', '--mapping-id'])
    assert not output.exists()


def test_explicit_selection_skips_other_variant_and_binds_manifest(tmp_path):
    p, _ = invoke(tmp_path, [rule('one', exclusiveGroup='versions'),
                             rule('two', 'Missing', exclusiveGroup='versions')], 'one')
    assert p.returncode == 0, p.stderr + p.stdout
    items = json.loads(p.stdout)['succeeded']
    assert len(items) == 1
    manifest = json.loads(Path(items[0]['manifestPath']).read_text())
    assert manifest['configMapping']['id'] == 'one'


@pytest.mark.parametrize('mode,code', [('unknown', 'UnknownMappingId'), ('filename', 'MappingFileNameMismatch')])
def test_invalid_selection_has_no_output(tmp_path, mode, code):
    item = rule('one')
    if mode == 'filename':
        item['fileNamePattern'] = '^different.xlsx$'
    p, output = invoke(tmp_path, [item], 'unknown' if mode == 'unknown' else 'one')
    assert p.returncode == 2
    assert json.loads(p.stdout)['failed'][0]['code'] == code
    assert not output.exists()


@pytest.mark.parametrize('mode,code', [('sheet', 'SheetNotFound'), ('header', 'HeaderRowNotFound')])
def test_selected_mapping_still_validates_source(tmp_path, mode, code):
    item = rule('one', 'Missing' if mode == 'sheet' else 'Data')
    p, _ = invoke(tmp_path, [item], 'one', sheets={'Data': [['wrong'], ['a']]})
    assert p.returncode == 3
    assert json.loads(p.stdout)['failed'][0]['code'] == code


def test_duplicate_ids_are_invalid_even_when_explicit(tmp_path):
    p, output = invoke(tmp_path, [rule('one'), rule('one', 'Other')], 'one')
    assert p.returncode == 2
    assert 'duplicate mapping id' in p.stderr
    assert not output.exists()
