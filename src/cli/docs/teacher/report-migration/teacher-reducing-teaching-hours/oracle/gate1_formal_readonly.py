"""教21-1: SELECT-only HEIP formal schema/reference aggregate snapshot."""

import json
import xml.etree.ElementTree as ET
from collections import Counter
from datetime import datetime, timezone
from pathlib import Path

import openpyxl
import pymssql


ROOT = Path(__file__).resolve().parents[7]
SOURCE = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部')
TABLE = 'dbo.sird_regular_teacher_reducing_teaching_hours'


def connection():
    config = ET.parse(ROOT / 'ImportExcel/App.config').getroot()
    raw = next(node.attrib['connectionString'] for node in config.findall('.//connectionStrings/add')
               if node.attrib.get('name') == 'HEIP_Conn')
    fields = dict((key.strip().lower(), value.strip()) for key, value in
                  (part.split('=', 1) for part in raw.strip(';').split(';') if '=' in part))
    if fields['initial catalog'] != 'HEIP_114_PRODUCTION':
        raise ValueError('unexpected catalog')
    return pymssql.connect(server=fields['data source'], user=fields['user id'],
                           password=fields['password'], database=fields['initial catalog'],
                           login_timeout=8, timeout=25)


def source_codes():
    files = ((SOURCE / '技職司/教21.技專-專任教師減授授課時數情形-以「系(所)」統計.xlsx', 4),
             (SOURCE / '第二次/2.xlsx', 2))
    return sorted({str(row[index]).zfill(4) for path, index in files
                   for row in openpyxl.load_workbook(path, read_only=True, data_only=True).active.values
                   if str(row[0]) in ('113', '114') and row[index] is not None})


def main():
    evidence = {
        'captured_utc': datetime.now(timezone.utc).isoformat(),
        'mode': 'SELECT-only formal HEIP_114_PRODUCTION; rollback on close',
        'table': TABLE,
        'source_scope': '11410 TVEDB flat and MOE second 2.xlsx school codes only',
    }
    db = connection()
    try:
        cur = db.cursor(as_dict=True)

        def fetch(sql, args=()):
            cur.execute(sql, args)
            return cur.fetchall()

        evidence['catalog'] = fetch('SELECT DB_NAME() AS name')[0]['name']
        if evidence['catalog'] != 'HEIP_114_PRODUCTION':
            raise ValueError('unexpected connected database')
        evidence['columns'] = fetch(
            'SELECT c.column_id,c.name,t.name AS type_name,c.max_length,c.precision,c.scale,'
            'c.is_nullable,c.is_identity,c.collation_name FROM sys.columns c JOIN sys.types t '
            'ON t.user_type_id=c.user_type_id WHERE c.object_id=OBJECT_ID(%s) ORDER BY c.column_id',
            (TABLE,))
        evidence['indexes'] = fetch(
            'SELECT i.name,i.is_unique,i.is_primary_key,i.type_desc,ic.key_ordinal,c.name AS column_name '
            'FROM sys.indexes i JOIN sys.index_columns ic ON ic.object_id=i.object_id '
            'AND ic.index_id=i.index_id JOIN sys.columns c ON c.object_id=ic.object_id '
            'AND c.column_id=ic.column_id WHERE i.object_id=OBJECT_ID(%s) AND ic.key_ordinal>0 '
            'ORDER BY i.index_id,ic.key_ordinal', (TABLE,))
        evidence['constraints'] = fetch(
            "SELECT 'default' AS kind,COUNT(*) AS n FROM sys.default_constraints WHERE parent_object_id=OBJECT_ID(%s) "
            "UNION ALL SELECT 'foreign_key',COUNT(*) FROM sys.foreign_keys WHERE parent_object_id=OBJECT_ID(%s) "
            "UNION ALL SELECT 'check',COUNT(*) FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID(%s)",
            (TABLE, TABLE, TABLE))
        evidence['periods'] = fetch(
            'SELECT [year],semester,ACTIVE,COUNT(*) AS n,MIN(rpt_mst_key) AS min_key,MAX(rpt_mst_key) AS max_key '
            'FROM dbo.SYS_RPT_MST WHERE ([year]=113 AND semester=2) OR ([year]=114 AND semester=1) '
            'GROUP BY [year],semester,ACTIVE ORDER BY [year],semester,ACTIVE')
        evidence['existing'] = fetch(
            'SELECT m.[year] AS year,m.semester,r.data_source,r.active,COUNT(*) AS rows,'
            'COUNT(DISTINCT r.university_key) AS university_keys,COUNT(DISTINCT u.UNIVERSITY_ID) AS university_ids,'
            'SUM(CASE WHEN u.IS_OLD=\'Y\' THEN 1 ELSE 0 END) AS old_key_rows,'
            'SUM(CASE WHEN u.UNIVERSITY_ID IS NULL THEN 1 ELSE 0 END) AS missing_school_rows '
            f'FROM {TABLE} r JOIN dbo.SYS_RPT_MST m ON m.RPT_MST_KEY=r.period_key '
            'LEFT JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY=r.university_key '
            'WHERE (m.[year]=113 AND m.semester=2) OR (m.[year]=114 AND m.semester=1) '
            'GROUP BY m.[year],m.semester,r.data_source,r.active '
            'ORDER BY m.[year],m.semester,r.data_source,r.active')
        codes = source_codes()
        refs = fetch('SELECT UNIVERSITY_ID,ACTIVE,IS_OLD FROM dbo.SYS_B_UNIVERSITY '
                     'WHERE UNIVERSITY_ID IN (' + ','.join(['%s'] * len(codes)) + ')', tuple(codes))
        count = Counter(r['UNIVERSITY_ID'] for r in refs if r['ACTIVE'] == 'Y' and r['IS_OLD'] == 'N')
        evidence['source_school_codes'] = len(codes)
        evidence['current_reference_anomalies'] = [{'code': code, 'n': count[code]}
                                                   for code in codes if count[code] != 1]
        evidence['reference_old_key_codes'] = sorted({r['UNIVERSITY_ID'] for r in refs
                                                      if r['IS_OLD'] == 'Y'})
    finally:
        db.rollback()
        db.close()
    print(json.dumps(evidence, ensure_ascii=False, indent=2, default=str))


if __name__ == '__main__':
    main()
