"""教20-1 Gate 1 source/formal SELECT audit; emits aggregate facts only.

Reads the existing local HEIP_Conn credential in memory. Never logs the
connection string, source rows, school/department names, or university keys.
"""

import argparse
import hashlib
import json
import xml.etree.ElementTree as ET
from collections import Counter, defaultdict
from datetime import datetime, timezone
from pathlib import Path

import openpyxl
import pymssql


REPO = Path(__file__).resolve().parents[7]
SOURCE = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部')
FILES = {
    'tvedb_original': (SOURCE / '技職司/原始資料/(1階)教19~教21(技職悅音)-回填.xlsx', '教20-1'),
    'tvedb_flat': (SOURCE / '技職司/教20.專任教師實際授課時數大於規定職級之基本授課時數情形.xlsx', '工作表1'),
    'moe_first': (SOURCE / '第一次/教20-1.專任教師實際授課時數大於規定職級之基本授課時數情形-以「系(所)」統計.xlsx', '工作表1'),
    'moe_second': (SOURCE / '第二次/教20-1.專任教師實際授課時數大於規定職級之基本授課時數情形-以「系(所)」統計.xlsx', '工作表3'),
    'summary_first': (SOURCE / '第一次/1.xlsx', 'Sheet1'),
    'summary_second': (SOURCE / '第二次/1.xlsx', 'Sheet1'),
}
RANK = {'教授': 'Prof', '副教授': 'Associate Prof', '助理教授': 'Assistant Prof',
        '講師': 'Lecturer', '助教': 'Teaching Assistant'}
TABLE = 'dbo.sird_regular_teacher_teaching_hours_greater_then_rules'


def workbook_rows(path, sheet, start=2):
    wb = openpyxl.load_workbook(path, read_only=True, data_only=True)
    try:
        return list(wb[sheet].iter_rows(min_row=start, values_only=True))
    finally:
        wb.close()


def original_data(rows):
    # The source workbook has a four-row manually placed rank example at 4-7.
    # Its actual data is a locked contiguous block: Excel rows 8-5463.
    if len(rows) != 5474:
        raise ValueError('TVEDB original worksheet row boundary changed')
    examples = ('□教授', '□副教授', '□助理教授', '□講師')
    for row_number in range(4, 8):
        row = rows[row_number - 1]
        if (row[8] != examples[row_number - 4] or row[4] is not None or
                row[6] is not None or any(value is not None for value in row[9:13])):
            raise ValueError(f'TVEDB source template row {row_number} changed')
    data = []
    for row_number in range(8, 5464):
        row = rows[row_number - 1]
        if len(row) != 13 or row[0] not in ('113', '114') or row[1] not in ('上', '下'):
            raise ValueError(f'TVEDB source data row {row_number} has invalid period or width')
        if any(row[index] is None or str(row[index]).strip() == ''
               for index in (4, 5, 6, 7, 8, 9, 10, 11, 12)):
            raise ValueError(f'TVEDB source data row {row_number} has a missing required cell')
        if row[8] not in RANK:
            raise ValueError(f'TVEDB source data row {row_number} has unknown rank')
        if any(not isinstance(row[index], int) or row[index] < 0 for index in (9, 10, 11, 12)):
            raise ValueError(f'TVEDB source data row {row_number} has invalid reason count')
        data.append(row[:13])
    for row_number in range(5464, len(rows) + 1):
        row = rows[row_number - 1]
        if row[4] is not None or any(value is not None for value in row[9:13]):
            raise ValueError(f'TVEDB source trailing row {row_number} contains data-like cells')
    return data


def cell_diff(left, right, columns):
    assert len(left) == len(right)
    differences = [sum(a[i] != b[i] for a, b in zip(left, right)) for i in range(columns)]
    return {'rows': len(left), 'columns': columns,
            'different_rows': sum(a[:columns] != b[:columns] for a, b in zip(left, right)),
            'different_cells_by_column': differences}


def source_key(ds, row):
    if ds == 'TVEDB':
        year, semester, school, dept, dept_name, rank, reasons = (
            row[0], row[1], row[4], row[6], row[7], row[8], row[9:13])
    else:
        year, semester, school, dept, dept_name, rank, reasons = (
            row[0], row[1], row[2], row[4], row[5], row[6], row[7:11])
    assert year in ('113', '114') and str(semester) in ('下', '上', '1', '2')
    assert school is not None and dept is not None and dept_name is not None
    assert rank in RANK
    period = 2 if str(semester) in ('下', '2') else 1
    return (ds, int(year), period, str(school), str(dept), str(dept_name), RANK[rank]), reasons


def aggregate(rows, ds):
    values = defaultdict(lambda: [0, 0, 0, 0])
    source_counts = Counter()
    school_names = defaultdict(set)
    for row in rows:
        key, reasons = source_key(ds, row)
        school_name = row[5] if ds == 'TVEDB' else row[3]
        school_names[key].add(school_name)
        source_counts[key] += 1
        for index, value in enumerate(reasons):
            if ds == 'TVEDB':
                assert isinstance(value, int) and value >= 0
                values[key][index] += value
            else:
                assert value in ('是', None, '')
                values[key][index] += int(value == '是')
    assert all(len(names) == 1 for names in school_names.values())
    return dict(values), source_counts


def summary_map(rows):
    output = {}
    for row in rows:
        key = tuple(str(x) for x in row[:7])
        assert key not in output
        output[key] = tuple(int(x) for x in row[7:11])
    return output


def connect():
    root = ET.parse(REPO / 'ImportExcel/App.config').getroot()
    raw = next(node.attrib['connectionString'] for node in root.findall('.//connectionStrings/add')
               if node.attrib.get('name') == 'HEIP_Conn')
    fields = dict((name.strip().lower(), value.strip()) for name, value in
                  (segment.split('=', 1) for segment in raw.strip(';').split(';') if '=' in segment))
    assert fields['initial catalog'] == 'HEIP_114_PRODUCTION'
    return pymssql.connect(server=fields['data source'], user=fields['user id'],
                           password=fields['password'], database=fields['initial catalog'],
                           login_timeout=8, timeout=30)


def fetch(cursor, sql, parameters=()):
    cursor.execute(sql, parameters)
    return cursor.fetchall()


def decode_cp950(value):
    if value is None:
        return None
    try:
        return value.encode('latin1').decode('cp950')
    except (UnicodeError, AttributeError):
        return value


def database_facts(source):
    connection = connect()
    try:
        cursor = connection.cursor(as_dict=True)
        catalog = fetch(cursor, 'SELECT DB_NAME() AS catalog')[0]['catalog']
        assert catalog == 'HEIP_114_PRODUCTION'
        columns = fetch(cursor,
            'SELECT c.column_id,c.name,t.name AS type_name,c.max_length,c.precision,c.scale,'
            'c.is_nullable,c.is_identity FROM sys.columns c JOIN sys.types t '
            'ON c.user_type_id=t.user_type_id WHERE c.object_id=OBJECT_ID(%s) ORDER BY c.column_id',
            (TABLE,))
        assert columns and any(x['name'] == 'count' and x['type_name'] == 'int' for x in columns)
        indexes = fetch(cursor,
            'SELECT i.name,i.is_unique,i.is_primary_key,ic.key_ordinal,c.name AS column_name '
            'FROM sys.indexes i JOIN sys.index_columns ic ON i.object_id=ic.object_id '
            'AND i.index_id=ic.index_id JOIN sys.columns c ON c.object_id=ic.object_id '
            'AND c.column_id=ic.column_id WHERE i.object_id=OBJECT_ID(%s) '
            'AND ic.key_ordinal>0 ORDER BY i.index_id,ic.key_ordinal', (TABLE,))
        constraints = fetch(cursor,
            "SELECT 'default' AS kind,COUNT(*) AS n FROM sys.default_constraints WHERE parent_object_id=OBJECT_ID(%s) "
            "UNION ALL SELECT 'foreign_key',COUNT(*) FROM sys.foreign_keys WHERE parent_object_id=OBJECT_ID(%s) "
            "UNION ALL SELECT 'check',COUNT(*) FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID(%s)",
            (TABLE, TABLE, TABLE))
        periods = fetch(cursor,
            'SELECT [year],semester,rpt_mst_key FROM dbo.SYS_RPT_MST '
            'WHERE ([year]=113 AND semester=2) OR ([year]=114 AND semester=1) ORDER BY [year],semester')
        rows = fetch(cursor,
            'SELECT m.[year] AS yr,m.semester,r.data_source,u.UNIVERSITY_ID AS school_code,'
            'u.IS_OLD,r.isced_id,r.department_name,r.class,r.reasons,r.[count] AS reason_count,'
            'r.serial_number,r.active FROM ' + TABLE + ' r '
            'JOIN dbo.SYS_RPT_MST m ON m.RPT_MST_KEY=r.period_key '
            'LEFT JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY=r.university_key '
            'WHERE (m.[year]=113 AND m.semester=2) OR (m.[year]=114 AND m.semester=1)')
        refs = fetch(cursor,
            'SELECT UNIVERSITY_ID,UNIVERSITY_KEY,ACTIVE,IS_OLD FROM dbo.SYS_B_UNIVERSITY')
    finally:
        connection.rollback()
        connection.close()

    formal = defaultdict(dict)
    formal_meta = Counter()
    old_by_source = Counter()
    for row in rows:
        assert row['school_code'] is not None
        key = (row['data_source'], row['yr'], row['semester'], row['school_code'],
               row['isced_id'], decode_cp950(row['department_name']), row['class'])
        reason = int(row['reasons'])
        assert reason in (1, 2, 3, 4) and reason not in formal[key]
        formal[key][reason] = row['reason_count']
        formal_meta[(row['yr'], row['semester'], row['data_source'], row['active'])] += 1
        if row['IS_OLD'] == 'Y':
            old_by_source[row['data_source']] += 1
    assert all(set(group) == {1, 2, 3, 4} for group in formal.values())

    comparisons = {}
    for ds in ('TVEDB', 'MOE'):
        selected = {key: values for key, values in source.items() if key[0] == ds}
        formal_selected = {key: values for key, values in formal.items() if key[0] == ds}
        source_keys, formal_keys = set(selected), set(formal_selected)
        common = source_keys & formal_keys
        unequal = [key for key in common if tuple(selected[key]) !=
                   tuple(formal_selected[key][reason] for reason in (1, 2, 3, 4))]
        comparisons[ds] = {
            'source_groups': len(source_keys), 'formal_groups': len(formal_keys),
            'same_full_key_groups': len(common), 'same_key_value_difference_groups': len(unequal),
            'source_only_groups': len(source_keys - formal_keys),
            'formal_only_groups': len(formal_keys - source_keys),
            'all_formal_reason_groups_complete': True,
        }
        if ds == 'TVEDB':
            missing = source_keys - formal_keys
            tail = [key for key in missing if any(key[:5] == target[:5] and
                    key[6] == target[6] and key[5].rstrip(' ') == target[5]
                    for target in formal_keys - source_keys)]
            glyph = [key for key in missing if any(key[:5] == target[:5] and
                     key[6] == target[6] and key[5].replace('料', '料') == target[5]
                     for target in formal_keys - source_keys)]
            assistant = [key for key in missing if key[6] == 'Teaching Assistant']
            no_formal_school = [key for key in missing if key[3] == '1148']
            assert len(tail) == 7 and len(glyph) == 2 and len(assistant) == 4 and len(no_formal_school) == 3
            assert len(set(tail + glyph + assistant + no_formal_school)) == len(missing)
            comparisons[ds]['source_only_explanation'] = {
                'trailing_space_name_groups': len(tail),
                'compatibility_glyph_name_groups': len(glyph),
                'teaching_assistant_groups': len(assistant),
                'school_1148_groups': len(no_formal_school),
                'teaching_assistant_reason_totals': [sum(selected[key][i] for key in assistant) for i in range(4)],
                'school_1148_reason_totals': [sum(selected[key][i] for key in no_formal_school) for i in range(4)],
            }
            trimmed = {key[:5] + (key[5].strip(),) + key[6:]: values
                       for key, values in selected.items()}
            assert len(trimmed) == len(selected)
            trimmed_common = set(trimmed) & formal_keys
            trimmed_value_diff = sum(tuple(trimmed[key]) !=
                                     tuple(formal_selected[key][i] for i in (1, 2, 3, 4))
                                     for key in trimmed_common)
            assert (len(trimmed_common), len(set(trimmed) - formal_keys),
                    len(formal_keys - set(trimmed)), trimmed_value_diff) == (5447, 9, 2, 0)
            comparisons[ds]['approved_edge_trim_projection_readonly'] = {
                'source_groups': len(trimmed), 'same_full_key_groups': len(trimmed_common),
                'source_only_groups': len(set(trimmed) - formal_keys),
                'formal_only_groups': len(formal_keys - set(trimmed)),
                'same_key_value_difference_groups': trimmed_value_diff,
                'remaining_glyph_difference_groups': 2,
                'remaining_glyph_difference_potential_new_reason_rows': 8,
                'is_sql_acceptance': False,
            }
        else:
            missing = source_keys - formal_keys
            counterpart = formal_keys - source_keys
            assert len(missing) == len(counterpart) == 13
            assert all(key[1:3] == (113, 2) and key[3] == '1195' for key in missing)
            assert all(key[1:3] == (113, 2) and key[3] == '1085' for key in counterpart)
            assert all((key[:3] + ('1085',) + key[4:]) in counterpart and
                       tuple(selected[key]) == tuple(formal_selected[key[:3] + ('1085',) + key[4:]][i]
                                                    for i in (1, 2, 3, 4)) for key in missing)
            comparisons[ds]['source_only_explanation'] = {
                'school_code_1195_to_formal_1085_groups': 13,
                'school_code_1195_reason_totals': [sum(selected[key][i] for key in missing) for i in range(4)],
            }

    source_codes = {key[3] for key in source}
    ref_by_code = defaultdict(list)
    for row in refs:
        if row['UNIVERSITY_ID'] in source_codes:
            ref_by_code[row['UNIVERSITY_ID']].append(row)
    exceptions = {code: [{'active': item['ACTIVE'], 'is_old': item['IS_OLD']}
                         for item in ref_by_code[code]] for code in ('1148', '1195', '1085')}
    return {
        'catalog': catalog, 'target_table': TABLE, 'columns': columns,
        'indexes': indexes, 'constraints': constraints, 'periods': periods,
        'existing_rows_by_period_source_active': [
            {'year': year, 'semester': semester, 'data_source': ds, 'active': active, 'rows': n}
            for (year, semester, ds, active), n in sorted(formal_meta.items())],
        'existing_serial_numbers': dict(Counter(str(row['serial_number']) for row in rows)),
        'existing_old_reference_rows_by_source': dict(old_by_source),
        'reference_summary': {
            'source_school_codes': len(source_codes),
            'missing_source_school_codes': len(source_codes - set(ref_by_code)),
            'source_school_codes_with_multiple_current_active_refs': sum(
                sum(item['ACTIVE'] == 'Y' and item['IS_OLD'] == 'N' for item in ref_by_code[code]) != 1
                for code in source_codes),
            'decision_codes': exceptions,
        },
        'source_formal_comparison': comparisons,
    }


def main(output):
    rows = {name: workbook_rows(*spec, start=1 if name == 'tvedb_original' else 2)
            for name, spec in FILES.items()}
    tvedb_original = original_data(rows['tvedb_original'])
    tvedb_flat = [row[:13] for row in rows['tvedb_flat']]
    tvedb_cell_diff = cell_diff(tvedb_original, tvedb_flat, 13)
    moe_cell_diff = cell_diff(rows['moe_first'], rows['moe_second'], 11)
    summary_cell_diff = cell_diff(rows['summary_first'], rows['summary_second'], 11)
    assert not any(item['different_rows'] for item in (tvedb_cell_diff, moe_cell_diff, summary_cell_diff))

    tvedb, _ = aggregate(tvedb_original, 'TVEDB')
    moe, moe_counts = aggregate(rows['moe_second'], 'MOE')
    # Source school name is present in the 7-field summary key; include it without changing school code.
    moe_named = {}
    for row in rows['moe_second']:
        key, _ = source_key('MOE', row)
        named_key = (str(key[1]), str(key[2]), key[3], str(row[3]), key[4], key[5], str(row[6]))
        if named_key in moe_named:
            assert moe_named[named_key] == key
        moe_named[named_key] = key
    assert len(moe_named) == len(moe)
    summary_first = summary_map(rows['summary_first'])
    summary_second = summary_map(rows['summary_second'])
    assert summary_first == summary_second
    assert set(moe_named) == set(summary_second)
    summary_value_diff = sum(tuple(moe[key]) != summary_second[named_key]
                             for named_key, key in moe_named.items())
    assert summary_value_diff == 0

    facts = {
        'captured_utc': datetime.now(timezone.utc).isoformat(),
        'mode': 'read-only source workbooks and formal SELECT/sys.*; connection rollback and close',
        'source_root': str(SOURCE),
        'source_files': {name: {'relative_path': str(path.relative_to(SOURCE)), 'sheet': sheet,
                                'sha256': hashlib.sha256(path.read_bytes()).hexdigest()}
                         for name, (path, sheet) in FILES.items()},
        'source_comparisons': {
            'tvedb_original_boundary': {
                'template_rows': [4, 5, 6, 7], 'data_first_row': 8,
                'data_last_row': 5463, 'data_rows_validated': len(tvedb_original),
                'trailing_rows_checked': [5464, 5474],
                'required_columns_checked_on_each_data_row': [1, 2, 5, 6, 7, 8, 9, 10, 11, 12, 13],
                'invalid_row_policy': 'raise ValueError; abort entire audit',
            },
            'tvedb_original_to_flat': tvedb_cell_diff,
            'moe_first_to_second': moe_cell_diff,
            'summary_first_to_second': summary_cell_diff,
            'moe_named_to_summary_second': {
                'named_source_rows': len(rows['moe_second']),
                'aggregated_groups': len(moe), 'reason_cells': len(moe) * 4,
                'different_aggregated_reason_groups': summary_value_diff,
                'reason_totals': [sum(values[i] for values in moe.values()) for i in range(4)],
            },
            'tvedb_rows_and_groups': {'source_rows': len(tvedb_original), 'groups': len(tvedb),
                                      'school_1148_source_rows': sum(key[3] == '1148' for key in tvedb),
                                      'teaching_assistant_source_rows': sum(key[6] == 'Teaching Assistant'
                                                                            for key in tvedb)},
            'moe_school_1195_source_rows': sum(moe_counts[key] for key in moe
                                               if key[1:3] == (113, 2) and key[3] == '1195'),
            'moe_duplicate_group_count': sum(n > 1 for n in moe_counts.values()),
            'moe_max_rows_per_group': max(moe_counts.values()),
        },
        'formal': database_facts({**tvedb, **moe}),
        'queries': ['SELECT DB_NAME()', 'SELECT sys.columns/sys.types', 'SELECT sys.indexes/sys.index_columns',
                    'SELECT sys.default_constraints/sys.foreign_keys/sys.check_constraints',
                    'SELECT SYS_RPT_MST', 'SELECT target JOIN SYS_RPT_MST LEFT JOIN SYS_B_UNIVERSITY',
                    'SELECT SYS_B_UNIVERSITY'],
    }
    output.write_text(json.dumps(facts, ensure_ascii=False, indent=2, default=str) + '\n', encoding='utf-8')
    print(json.dumps({'output': str(output), 'catalog': facts['formal']['catalog'],
                      'tvedb_source_rows': len(tvedb_original), 'moe_source_rows': len(rows['moe_second']),
                      'source_formal_comparison': facts['formal']['source_formal_comparison']}, ensure_ascii=False))


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('--output', required=True, type=Path)
    main(parser.parse_args().output)
