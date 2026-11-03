"""教16 Gate 1: inspect 114 source candidates and formal schema/data with SELECT only."""

import hashlib
import json
import xml.etree.ElementTree as ET
from collections import Counter, defaultdict
from pathlib import Path

import pymssql
from openpyxl import load_workbook


ROOT = Path(__file__).resolve().parents[7]
SOURCES = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室')
FLAT = SOURCES / '教16.兼任教師不予再聘理由.xlsx'
ANNOUNCEMENT = SOURCES / '1141208---提供高教司及校庫---公開教9、14、15、16、17、18計6表冊.xlsx'
TABLE = 'dbo.sird_part_time_teacher_not_rehire_reasons'


def school_rows(path, sheet, code_col):
    ws = load_workbook(path, read_only=True, data_only=True)[sheet]
    rows = [(n, tuple(v)) for n, v in enumerate(ws.iter_rows(values_only=True), 1)
            if v[0] == 114 and v[code_col] is not None]
    by_code = {str(v[code_col]): (n, v) for n, v in rows}
    return ws, rows, by_code


def formal_connection():
    root = ET.parse(ROOT / 'ImportExcel/App.config').getroot()
    raw = next(e.attrib['connectionString'] for e in root.findall('.//connectionStrings/add')
               if e.attrib.get('name') == 'HEIP_Conn')
    fields = dict((k.strip().lower(), v.strip()) for k, v in
                  (part.split('=', 1) for part in raw.strip(';').split(';') if '=' in part))
    assert fields['initial catalog'] == 'HEIP_114_PRODUCTION'
    return pymssql.connect(server=fields['data source'], user=fields['user id'],
                           password=fields['password'], database=fields['initial catalog'])


def main():
    fw, fr, flat = school_rows(FLAT, '工作表1', 3)
    aw, ar, announcement = school_rows(ANNOUNCEMENT, '114-教16', 4)
    common = flat.keys() & announcement.keys()
    differences = [{'school_code': code, 'column': j + 6,
                    'flat_row': flat[code][0], 'announcement_row': announcement[code][0]}
                   for code in sorted(common) for j in range(19)
                   if flat[code][1][5 + j] != announcement[code][1][6 + j]]
    aligned_announcement_columns = [0] + list(range(2, 25))
    all_column_differences = [{'school_code': code, 'flat_column': j + 1,
                               'flat_row': flat[code][0], 'announcement_row': announcement[code][0]}
                              for code in sorted(common) for j in range(24)
                              if flat[code][1][j] != announcement[code][1][aligned_announcement_columns[j]]]
    values = [v[6 + j] for _, v in fr for j in range(18)]
    totals = [v[5] for _, v in fr]
    expected = {(code, str(reason)): v[6 + reason - 1]
                for code, (_, v) in flat.items() for reason in range(1, 19)}

    db = formal_connection()
    try:
        cur = db.cursor(as_dict=True)
        cur.execute('SELECT DB_NAME() AS catalog')
        catalog = cur.fetchone()['catalog']
        cur.execute("SELECT c.name,t.name AS type_name,c.max_length,c.is_nullable,c.is_identity "
                    "FROM sys.columns c JOIN sys.types t ON t.user_type_id=c.user_type_id "
                    f"WHERE c.object_id=OBJECT_ID('{TABLE}') ORDER BY c.column_id")
        columns = cur.fetchall()
        cur.execute("SELECT i.name,i.is_unique,i.is_primary_key,c.name AS column_name,ic.key_ordinal "
                    "FROM sys.indexes i JOIN sys.index_columns ic ON ic.object_id=i.object_id "
                    "AND ic.index_id=i.index_id JOIN sys.columns c ON c.object_id=ic.object_id "
                    f"AND c.column_id=ic.column_id WHERE i.object_id=OBJECT_ID('{TABLE}') "
                    "AND ic.key_ordinal>0 ORDER BY i.index_id,ic.key_ordinal")
        indexes = cur.fetchall()
        cur.execute(f"SELECT COUNT(*) AS n FROM sys.default_constraints WHERE parent_object_id=OBJECT_ID('{TABLE}')")
        defaults = cur.fetchone()['n']
        cur.execute(f"SELECT COUNT(*) AS n FROM sys.foreign_keys WHERE parent_object_id=OBJECT_ID('{TABLE}')")
        foreign_keys = cur.fetchone()['n']
        cur.execute("SELECT u.UNIVERSITY_ID,u.UNIVERSITY_NAME,u.ACTIVE AS university_active,u.IS_OLD,"
                    "r.university_key,r.serial_number,r.[year],r.data_source,r.reasons,r.[count],r.active "
                    f"FROM {TABLE} r LEFT JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY=r.university_key "
                    "WHERE r.[year]=114")
        formal = cur.fetchall()
        codes = sorted(flat)
        cur.execute("SELECT UNIVERSITY_ID,UNIVERSITY_NAME,UNIVERSITY_KEY,UNIVERSITY_SERIAL_KEY,ACTIVE,IS_OLD "
                    "FROM dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_ID IN (" + ','.join(['%s'] * len(codes)) + ')', tuple(codes))
        references = cur.fetchall()
    finally:
        db.rollback()
        db.close()

    actual = {(r['UNIVERSITY_ID'], str(r['reasons'])): r['count'] for r in formal}
    current_refs = Counter(r['UNIVERSITY_ID'] for r in references
                           if r['ACTIVE'] == 'Y' and r['IS_OLD'] == 'N')
    source_name_differences = [{'school_code': c, 'source_name': flat[c][1][4],
                                'reference_names': sorted({r['UNIVERSITY_NAME'] for r in references
                                                           if r['UNIVERSITY_ID'] == c and r['ACTIVE'] == 'Y'
                                                           and r['IS_OLD'] == 'N'})}
                               for c in codes if flat[c][1][4] not in
                               {r['UNIVERSITY_NAME'] for r in references
                                if r['UNIVERSITY_ID'] == c and r['ACTIVE'] == 'Y' and r['IS_OLD'] == 'N'}]
    key_usage = defaultdict(set)
    for row in formal:
        key_usage[row['UNIVERSITY_ID']].add(row['university_key'])
    result = {
        'mode': 'formal SELECT only', 'catalog': catalog,
        'source': {
            'flat': {'sha256': hashlib.sha256(FLAT.read_bytes()).hexdigest(), 'sheet': fw.title,
                     'size': [fw.max_row, fw.max_column], 'row_range': [fr[0][0], fr[-1][0]],
                     'effective_rows': len(fr), 'unique_codes': len(flat)},
            'announcement': {'sha256': hashlib.sha256(ANNOUNCEMENT.read_bytes()).hexdigest(),
                             'sheet': aw.title, 'size': [aw.max_row, aw.max_column],
                             'row_range': [ar[0][0], ar[-1][0]],
                             'effective_rows': len(ar), 'unique_codes': len(announcement)},
            'flat_only': sorted(flat.keys() - announcement.keys()),
            'announcement_only': sorted(announcement.keys() - flat.keys()),
            'compared_total_and_reason_cells': len(common) * 19,
            'value_mismatches': differences,
            'compared_all_common_cells': len(common) * 24,
            'all_common_cell_mismatches': all_column_differences,
            'announcement_semesters': dict(Counter(str(v[1]) for _, v in ar)),
            'flat_blank_reason_cells': sum(v is None for v in values),
            'flat_noninteger_reason_cells': sum(not isinstance(v, int) or isinstance(v, bool) for v in values),
            'flat_negative_reason_cells': sum(isinstance(v, int) and v < 0 for v in values),
            'flat_reason_min': min(values), 'flat_reason_max': max(values),
            'flat_total_sum': sum(totals), 'flat_reason_sum': sum(values),
            'flat_subtotal_mismatch_rows': [n for n, v in fr if v[5] != sum(v[6:24])],
            'flat_duplicate_school_rows': len(fr) - len(flat),
        },
        'schema': {'columns': columns, 'indexes': indexes, 'default_count': defaults,
                   'foreign_key_count': foreign_keys},
        'formal_114': {
            'row_count': len(formal), 'distinct_school_keys': len({r['university_key'] for r in formal}),
            'distinct_school_codes': len({r['UNIVERSITY_ID'] for r in formal}),
            'unmapped_rows': sum(r['UNIVERSITY_ID'] is None for r in formal),
            'reason_distribution': dict(Counter(str(r['reasons']) for r in formal)),
            'data_sources': dict(Counter(r['data_source'] for r in formal)),
            'active_values': dict(Counter(r['active'] for r in formal)),
            'serial_numbers': dict(Counter(str(r['serial_number']) for r in formal)),
            'business_duplicate_count': len(formal) - len({(r['serial_number'], r['year'], r['data_source'],
                                                            r['university_key'], r['reasons']) for r in formal}),
            'expected_only_keys': len(expected.keys() - actual.keys()),
            'formal_only_keys': len(actual.keys() - expected.keys()),
            'different_counts': len([k for k in expected.keys() & actual.keys() if expected[k] != actual[k]]),
            'formal_school_codes_with_multiple_keys': {k: sorted(v) for k, v in key_usage.items() if len(v) > 1},
            'formal_rows_using_old_refs': sum(r['IS_OLD'] == 'Y' for r in formal),
            'old_ref_keys_by_school_code': {c: sorted({r['university_key'] for r in formal
                                                        if r['UNIVERSITY_ID'] == c and r['IS_OLD'] == 'Y'})
                                            for c in sorted({r['UNIVERSITY_ID'] for r in formal
                                                             if r['IS_OLD'] == 'Y'})},
        },
        'references': {
            'source_code_count': len(codes),
            'missing_or_nonunique_current': {c: current_refs[c] for c in codes if current_refs[c] != 1},
            'source_name_differences': source_name_differences,
            'school_0007': [r for r in references if r['UNIVERSITY_ID'] == '0007'],
        },
    }
    print(json.dumps(result, ensure_ascii=False, indent=2, default=str))


if __name__ == '__main__':
    main()
