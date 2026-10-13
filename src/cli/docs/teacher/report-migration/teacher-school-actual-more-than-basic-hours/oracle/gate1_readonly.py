"""教20-2 來源與正式 view 的唯讀 Gate 1 重播；stdout 只有摘要。"""

import hashlib
import json
import sys
from collections import Counter, defaultdict
from pathlib import Path

import openpyxl


ROOT = Path(__file__).resolve().parents[7]
SOURCE = Path('/home/cys/external/plan-work/匯入資料/11210/資訊公開/教育部/高教司/原始資料/(1階)高教-教20-1+20-2.xlsx')
sys.path.insert(0, str(ROOT / 'src/cli/docs/teacher/report-migration/teacher-basic-teach-hours/oracle'))
from gate1_formal_readonly import connection  # 已有正式連線唯讀 helper；憑證不輸出


def source_rows(sheet, rank_index, value_start):
    result = []
    for number, row in enumerate(sheet.values, 1):
        if number < 4:
            continue
        assert row[0] in (111, 112) and str(row[1]) in ('1', '2'), number
        key = (row[0], int(row[1]), str(row[4]), str(row[5]), str(row[rank_index]))
        values = tuple(int(value or 0) for value in row[value_start:value_start + 4])
        assert len(values) == 4 and all(value >= 0 for value in values), number
        result.append((number, key, values))
    return result


def main():
    workbook = openpyxl.load_workbook(SOURCE, read_only=True, data_only=True)
    raw = source_rows(workbook['資訊公開-教20-1'], 8, 9)
    school = source_rows(workbook['資訊公開-教20-2'], 6, 7)
    aggregated = defaultdict(lambda: [0, 0, 0, 0])
    for _, key, values in raw:
        aggregated[key] = [left + right for left, right in zip(aggregated[key], values)]
    expected = {}
    for number, key, values in school:
        assert key not in expected, ('duplicate school key', number)
        expected[key] = list(values)
    assert aggregated == expected, 'source 20-1 / 20-2 mismatch'
    evidence = {
        'source_sha256': hashlib.sha256(SOURCE.read_bytes()).hexdigest(),
        'source_read_only': True,
        'raw_rows': len(raw),
        'school_rows': len(school),
        'school_by_period': [{'year': year, 'semester': semester, 'rows': count}
                             for (year, semester), count in sorted(Counter((key[0], key[1]) for _, key, _ in school).items())],
        'school_source_groups': len(expected),
        'school_source_value_differences': 0,
        'school_source_totals': [sum(values[index] for values in expected.values()) for index in range(4)],
        'school_source_reason_blank_cells': [sum((row[index] is None or row[index] == '') for row in
                                                   workbook['資訊公開-教20-2'].iter_rows(min_row=4, values_only=True))
                                              for index in range(7, 11)],
        'school_source_reason_explicit_zero_cells': [sum(row[index] == 0 for row in
                                                           workbook['資訊公開-教20-2'].iter_rows(min_row=4, values_only=True))
                                                     for index in range(7, 11)],
        'mode': 'SELECT only; rollback and close; no formal writes',
    }
    database = connection()
    try:
        cursor = database.cursor(as_dict=True)
        cursor.execute('SELECT DB_NAME() AS name')
        evidence['catalog'] = cursor.fetchone()['name']
        assert evidence['catalog'] == 'HEIP_114_PRODUCTION'
        cursor.execute("SELECT definition FROM sys.sql_modules WHERE object_id=OBJECT_ID('dbo.OPENDATA_T_SIRD_UNIVERSITY_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW')")
        definition = cursor.fetchone()['definition']
        assert 'sird_regular_teacher_teaching_hours_greater_then_rules' in definition.lower()
        evidence['view_definition_sha256'] = hashlib.sha256(definition.encode()).hexdigest()
        cursor.execute("SELECT [YEAR] AS yr,SEMESTER,UNIVERSITY_ID,UNIVERSITY_NAME,Class,Student_Num,Course,Guide,Other,ACTIVE FROM dbo.OPENDATA_T_SIRD_UNIVERSITY_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW WHERE ([YEAR]=111 AND SEMESTER=2) OR ([YEAR]=112 AND SEMESTER=1)")
        formal = {}
        formal_names = {}
        active = Counter()
        for row in cursor.fetchall():
            rank = row['Class'].encode('latin1').decode('cp950')
            key = (row['yr'], row['SEMESTER'], row['UNIVERSITY_ID'], rank)
            assert key not in formal, 'duplicate view key'
            formal[key] = [row[name] for name in ('Student_Num', 'Course', 'Guide', 'Other')]
            formal_names[key] = row['UNIVERSITY_NAME']
            active[row['ACTIVE']] += 1
        expected_by_code = {(key[0], key[1], key[2], key[4]): values for key, values in expected.items()}
        assert len(expected_by_code) == len(expected), 'duplicate source school code/rank'
        source_names = {(key[0], key[1], key[2], key[4]): key[3] for key in expected}
        source_keys = set(expected_by_code)
        formal_keys = set(formal)
        evidence['formal_view_rows'] = len(formal)
        evidence['formal_active_counts'] = dict(active)
        evidence['source_keys_missing_from_view'] = len(source_keys - formal_keys)
        evidence['view_keys_not_in_source'] = len(formal_keys - source_keys)
        evidence['shared_key_value_differences'] = sum(expected_by_code[key] != formal[key] for key in source_keys & formal_keys)
        evidence['shared_key_school_name_differences'] = sum(source_names[key] != formal_names[key] for key in source_keys & formal_keys)
        evidence['school_name_difference_examples'] = [
            {'school_code': code, 'source_name': next(source_names[key] for key in source_keys if key[2] == code),
             'view_name': next(formal_names[key] for key in source_keys & formal_keys if key[2] == code)}
            for code in sorted({key[2] for key in source_keys & formal_keys if source_names[key] != formal_names[key]})
        ]
        codes = sorted({key[2] for key in source_keys})
        cursor.execute('SELECT UNIVERSITY_ID,UNIVERSITY_KEY,ACTIVE,IS_OLD FROM dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_ID IN ('
                       + ','.join(['%s'] * len(codes)) + ')', tuple(codes))
        refs = defaultdict(list)
        for row in cursor.fetchall():
            refs[row['UNIVERSITY_ID']].append(row)
        evidence['source_school_codes'] = len(codes)
        evidence['current_active_reference_counts'] = dict(Counter(
            sum(row['ACTIVE'] == 'Y' and row['IS_OLD'] == 'N' for row in refs[code]) for code in codes))
        evidence['source_codes_with_old_reference'] = sorted(
            code for code in codes if any(row['IS_OLD'] == 'Y' for row in refs[code]))
        cursor.execute('SELECT STAT_UNIVERSITY_ID,UNIVERSITY_STATE,UNIVERSITY_KEY,UNIVERSITY_GROUP_KEY '
                       'FROM dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL WHERE STAT_UNIVERSITY_ID IN ('
                       + ','.join(['%s'] * len(codes)) + ')', tuple(codes))
        mtl = defaultdict(list)
        for row in cursor.fetchall():
            mtl[row['STAT_UNIVERSITY_ID']].append(row)
        evidence['mtl_reference_counts'] = dict(Counter(len(mtl[code]) for code in codes))
        evidence['non_current_mtl_school_codes'] = sorted(code for code in codes if any(
            row['UNIVERSITY_STATE'] != 'Current' for row in mtl[code]))
        evidence['historical_key_examples'] = {
            code: {'source_code': code, 'raw_ref_keys': [row['UNIVERSITY_KEY'] for row in refs[code]],
                   'view_output_key': (mtl[code][0]['UNIVERSITY_GROUP_KEY'] if
                                       mtl[code][0]['UNIVERSITY_STATE'] != 'Current' else
                                       mtl[code][0]['UNIVERSITY_KEY'])}
            for code in ('0007', '1195') if code in refs and code in mtl
        }
        cursor.execute("SELECT m.[year] AS yr,m.semester,r.data_source,r.active,COUNT(*) AS rows_count,SUM(r.[count]) AS total FROM dbo.sird_regular_teacher_teaching_hours_greater_then_rules r JOIN dbo.SYS_RPT_MST m ON m.RPT_MST_KEY=r.period_key WHERE (m.[year]=111 AND m.semester=2) OR (m.[year]=112 AND m.semester=1) GROUP BY m.[year],m.semester,r.data_source,r.active ORDER BY yr,m.semester,r.data_source,r.active")
        evidence['formal_raw_summary'] = cursor.fetchall()
    finally:
        database.rollback()
        database.close()
    print(json.dumps(evidence, ensure_ascii=False, indent=2))


if __name__ == '__main__':
    main()
