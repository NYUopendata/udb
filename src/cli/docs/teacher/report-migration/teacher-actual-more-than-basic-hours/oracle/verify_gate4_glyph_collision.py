"""Read-only formal schema/source and isolated SQL collation probe; no writes."""

import json
import subprocess
import xml.etree.ElementTree as ET
from pathlib import Path

import pymssql
from openpyxl import load_workbook


ROOT = Path('/home/cys/core/projects/udb-teacher')
SOURCE = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/技職司/原始資料/(1階)教19~教21(技職悅音)-回填.xlsx')
OUTPUT = ROOT / 'src/cli/docs/teacher/report-migration/teacher-actual-more-than-basic-hours/evidence/gate4-glyph-collision.json'
CONTAINER = 'udb-acceptance-teacher12-20261012'
PORT = 14352


def formal():
    tree = ET.parse(ROOT / 'ImportExcel/App.config').getroot()
    value = next(x.attrib['connectionString'] for x in tree.findall('.//connectionStrings/add')
                 if x.attrib.get('name') == 'HEIP_Conn')
    fields = dict((key.strip().lower(), val.strip()) for key, val in
                  (part.split('=', 1) for part in value.strip(';').split(';') if '=' in part))
    assert fields['initial catalog'] == 'HEIP_114_PRODUCTION'
    return pymssql.connect(server=fields['data source'], user=fields['user id'],
                           password=fields['password'], database=fields['initial catalog'],
                           charset='CP950', login_timeout=8, timeout=30)


def isolated():
    item = json.loads(subprocess.check_output(['docker', 'inspect', CONTAINER]))[0]
    assert item['State']['Running']
    password = next(value.split('=', 1)[1] for value in item['Config']['Env']
                    if value.startswith('MSSQL_SA_PASSWORD='))
    return pymssql.connect(server='127.0.0.1', port=PORT, user='sa',
                           password=password, database='master', autocommit=True)


def main():
    sheet = load_workbook(SOURCE, read_only=True, data_only=True)['教20-1']
    original = []
    for number in (4362, 4363):
        row = next(sheet.iter_rows(min_row=number, max_row=number, values_only=True))
        assert (str(row[0]), str(row[1]), str(row[4]), str(row[6])) == (
            '114', '上', '1041', '07111035')
        assert row[7] == '半導體材料與製程學士學位學程'
        assert row[8] in ('副教授', '助理教授')
        original.append({'source_row': number, 'rank': row[8], 'reason_values': list(row[9:13])})
    formal_db = formal()
    try:
        q = formal_db.cursor(as_dict=True)
        q.execute("""SELECT TYPE_NAME(c.user_type_id) AS type_name, c.max_length,
                    c.collation_name FROM sys.columns c
                    WHERE c.object_id=OBJECT_ID('dbo.sird_regular_teacher_teaching_hours_greater_then_rules')
                      AND c.name='department_name'""")
        column = q.fetchone()
        assert column == {'type_name': 'varchar', 'max_length': 150,
                          'collation_name': 'Chinese_Taiwan_Stroke_CI_AS'}
        q.execute("""SELECT r.class, r.department_name, r.reasons, r.[count]
                    FROM dbo.sird_regular_teacher_teaching_hours_greater_then_rules r
                    JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY=r.university_key
                    WHERE r.period_key='00002090C5F2' AND r.data_source='TVEDB'
                      AND u.UNIVERSITY_ID='1041' AND r.isced_id='07111035'
                      AND r.class IN ('Associate Prof','Assistant Prof')""")
        existing = q.fetchall()
        assert len(existing) == 8
        assert all(row['department_name'] == '半導體材料與製程學士學位學程'
                   for row in existing)
        assert sorted((x['class'], x['reasons']) for x in existing) == sorted(
            (rank, str(reason)) for rank in ('Associate Prof', 'Assistant Prof')
            for reason in range(1, 5))
    finally:
        formal_db.rollback()
        formal_db.close()
    isolated_db = isolated()
    try:
        q = isolated_db.cursor()
        q.execute("""SELECT
                    CONVERT(varbinary(20), CONVERT(varchar(20), NCHAR(63934)
                        COLLATE Chinese_Taiwan_Stroke_CI_AS)),
                    CONVERT(varbinary(20), CONVERT(varchar(20), NCHAR(26009)
                        COLLATE Chinese_Taiwan_Stroke_CI_AS))""")
        source_bytes, formal_bytes = q.fetchone()
        assert source_bytes == formal_bytes == bytes.fromhex('AEC6')
    finally:
        isolated_db.close()
    result = {
        'mode': 'formal SELECT only; isolated container master SELECT only; no database writes',
        'formal_target': 'dbo.sird_regular_teacher_teaching_hours_greater_then_rules',
        'formal_column': column,
        'source_rows': [x['source_row'] for x in original],
        'source_rank_count': len(original),
        'source_reason_candidates': len(original) * 4,
        'formal_existing_reason_rows': len(existing),
        'source_character': 'U+F9BE',
        'formal_character': 'U+6599',
        'source_varchar_bytes_hex': source_bytes.hex().upper(),
        'formal_varchar_bytes_hex': formal_bytes.hex().upper(),
        'same_varchar_bytes': source_bytes == formal_bytes,
        'effect': 'source glyph converts to the same varchar bytes as formal glyph under the target collation; eight inserts collide with the existing unique business key',
    }
    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    OUTPUT.write_text(json.dumps(result, ensure_ascii=False, indent=2) + '\n')
    print(json.dumps({'source_rows': result['source_rows'],
                      'same_varchar_bytes': result['same_varchar_bytes'],
                      'source_reason_candidates': result['source_reason_candidates']}))


if __name__ == '__main__':
    main()
