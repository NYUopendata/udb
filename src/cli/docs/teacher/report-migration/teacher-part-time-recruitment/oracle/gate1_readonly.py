"""教15 Gate 1: independent source comparison and formal SELECT-only snapshot."""

import hashlib
import json
import xml.etree.ElementTree as ET
from collections import Counter
from pathlib import Path

import pymssql
from openpyxl import load_workbook


ROOT = Path(__file__).resolve().parents[7]
SOURCE = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室')
FLAT = SOURCE / '教15.兼任教師聘任情形.xlsx'
ANNOUNCEMENT = SOURCE / '1141208---提供高教司及校庫---公開教9、14、15、16、17、18計6表冊.xlsx'
SITUATIONS = [('fired', 'Y', 5), ('fired', 'N', 6),
              ('rehired', 'Y', 7), ('rehired', 'N', 8),
              ('new', 'Y', 9), ('new', 'N', 10)]
ANNOUNCEMENT_COLUMNS = (6, 7, 9, 10, 12, 13)


def rows(path, sheet, code_index):
    ws = load_workbook(path, read_only=True, data_only=True)[sheet]
    observed = [(i, tuple(v)) for i, v in enumerate(ws.iter_rows(values_only=True), 1)
                if str(v[0]) == '114' and v[code_index] is not None]
    by_code = {str(v[code_index]): (i, v) for i, v in observed}
    return ws, observed, by_code


def connection():
    app = ET.parse(ROOT / 'ImportExcel/App.config').getroot()
    raw = next(x.attrib['connectionString'] for x in app.findall('.//connectionStrings/add')
               if x.attrib.get('name') == 'HEIP_Conn')
    f = dict((k.strip().lower(), v.strip()) for k, v in
             (p.split('=', 1) for p in raw.strip(';').split(';') if '=' in p))
    assert f['initial catalog'] == 'HEIP_114_PRODUCTION'
    return pymssql.connect(server=f['data source'], user=f['user id'],
                           password=f['password'], database=f['initial catalog'])


def main():
    fw, fr, flat = rows(FLAT, '工作表1', 3)
    aw, ar, announcement = rows(ANNOUNCEMENT, '114-教15', 3)
    common = flat.keys() & announcement.keys()
    details = [
        {'code': code, 'flat_row': flat[code][0], 'announcement_row': announcement[code][0],
         'field': j, 'flat': flat[code][1][5+j], 'announcement': announcement[code][1][ANNOUNCEMENT_COLUMNS[j]]}
        for code in sorted(common) for j in range(6)
        if flat[code][1][5+j] != announcement[code][1][ANNOUNCEMENT_COLUMNS[j]]
    ]
    all_values = [v[5+j] for _, v in fr for j in range(6)]
    expected = {(code, situation, major): v[index]
                for code, (_, v) in flat.items() for situation, major, index in SITUATIONS}

    db = connection()
    try:
        cur = db.cursor(as_dict=True)
        cur.execute("SELECT c.name,t.name AS type_name,c.max_length,c.is_nullable,c.is_identity "
                    "FROM sys.columns c JOIN sys.types t ON t.user_type_id=c.user_type_id "
                    "WHERE c.object_id=OBJECT_ID('dbo.sird_part_time_teacher_recruitment') ORDER BY c.column_id")
        columns = cur.fetchall()
        cur.execute("SELECT i.name,i.is_unique,i.is_primary_key,c.name AS column_name,ic.key_ordinal "
                    "FROM sys.indexes i JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id "
                    "JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id "
                    "WHERE i.object_id=OBJECT_ID('dbo.sird_part_time_teacher_recruitment') "
                    "ORDER BY i.index_id,ic.key_ordinal")
        indexes = cur.fetchall()
        cur.execute("SELECT COUNT(*) AS n FROM sys.default_constraints "
                    "WHERE parent_object_id=OBJECT_ID('dbo.sird_part_time_teacher_recruitment')")
        defaults = cur.fetchone()['n']
        cur.execute("SELECT COUNT(*) AS n FROM sys.foreign_keys "
                    "WHERE parent_object_id=OBJECT_ID('dbo.sird_part_time_teacher_recruitment')")
        foreign_keys = cur.fetchone()['n']
        cur.execute("SELECT u.UNIVERSITY_ID,u.UNIVERSITY_SERIAL_KEY,u.ACTIVE AS university_active,u.IS_OLD,"
                    "r.university_key,r.serial_number,r.[year],r.data_source,r.situation,r.major_job,r.[count],r.active "
                    "FROM dbo.sird_part_time_teacher_recruitment r "
                    "LEFT JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY=r.university_key WHERE r.[year]=114")
        formal = cur.fetchall()
        cur.execute("SELECT UNIVERSITY_ID,UNIVERSITY_NAME,UNIVERSITY_KEY,UNIVERSITY_SERIAL_KEY,ACTIVE,IS_OLD "
                    "FROM dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_ID='0007' ORDER BY IS_OLD,UNIVERSITY_KEY")
        school_0007 = cur.fetchall()
        codes = sorted(flat)
        cur.execute("SELECT UNIVERSITY_ID,UNIVERSITY_KEY,ACTIVE,IS_OLD FROM dbo.SYS_B_UNIVERSITY "
                    "WHERE UNIVERSITY_ID IN (" + ','.join(['%s'] * len(codes)) + ')', tuple(codes))
        school_references = cur.fetchall()
    finally:
        db.rollback()
        db.close()

    actual = {(r['UNIVERSITY_ID'], r['situation'], r['major_job']): r['count'] for r in formal}
    current_reference_counts = Counter(r['UNIVERSITY_ID'] for r in school_references
                                       if r['ACTIVE'] == 'Y' and r['IS_OLD'] == 'N')
    reference_anomalies = {code: current_reference_counts[code] for code in codes
                           if current_reference_counts[code] != 1}
    result = {
        'mode': 'formal SELECT only',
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
            'compared_detail_cells': len(common) * 6,
            'detail_mismatches': details,
            'flat_blank_detail_cells': sum(v is None for v in all_values),
            'flat_noninteger_detail_cells': sum(not isinstance(v, int) or isinstance(v, bool) for v in all_values),
            'flat_negative_detail_cells': sum(isinstance(v, int) and v < 0 for v in all_values),
            'flat_detail_min': min(all_values), 'flat_detail_max': max(all_values),
            'flat_count_totals': {f'{situation}:{major}': sum(v[index] for _, v in fr)
                                  for situation, major, index in SITUATIONS},
            'announcement_subtotal_mismatches': [code for code, (_, v) in announcement.items()
                                                 if any(v[base] != v[base+1] + v[base+2]
                                                        for base in (5, 8, 11, 14))
                                                 or any(v[14+j] != v[8+j] + v[11+j]
                                                        for j in range(3))],
            'announcement_subtotal_min': min(v[base] for _, v in ar for base in (5, 8, 11, 14)),
            'announcement_subtotal_max': max(v[base] for _, v in ar for base in (5, 8, 11, 14)),
        },
        'formal': {
            'database': 'HEIP_114_PRODUCTION', 'table': 'dbo.sird_part_time_teacher_recruitment',
            'columns': columns, 'indexes': indexes, 'defaults': defaults, 'foreign_keys': foreign_keys,
            'rows': len(formal), 'business_keys': len(actual),
            'missing': len(expected.keys() - actual.keys()), 'extra': len(actual.keys() - expected.keys()),
            'value_mismatches': sum(expected[k] != actual[k] for k in expected.keys() & actual.keys()),
            'source_values': dict(Counter(r['data_source'] for r in formal)),
            'active_values': dict(Counter(r['active'] for r in formal)),
            'serial_values': dict(Counter(r['serial_number'] for r in formal)),
            'noncurrent_university_rows': sum(r['university_active'] != 'Y' or r['IS_OLD'] != 'N' for r in formal),
            'unmapped_university_rows': sum(r['UNIVERSITY_ID'] is None for r in formal),
            'source_codes_with_unique_current_reference': len(codes) - len(reference_anomalies),
            'source_current_reference_anomalies': reference_anomalies,
            'school_0007_source_name': flat['0007'][1][4],
            'school_0007_references': school_0007,
            'school_0007_existing_rows': [dict(university_key=r['university_key'], situation=r['situation'],
                                               major_job=r['major_job'], count=r['count'], active=r['active'])
                                           for r in formal if r['UNIVERSITY_ID'] == '0007'],
        },
    }
    print(json.dumps(result, ensure_ascii=False, indent=2))


if __name__ == '__main__':
    main()
