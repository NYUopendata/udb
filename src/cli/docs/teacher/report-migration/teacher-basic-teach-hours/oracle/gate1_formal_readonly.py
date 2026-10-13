"""教19 Gate 1 formal SELECT snapshot; stdout contains aggregate facts only."""

import hashlib
import json
import re
import xml.etree.ElementTree as ET
from collections import Counter, defaultdict
from datetime import datetime, timezone
from pathlib import Path

import openpyxl
import pymssql


ROOT = Path(__file__).resolve().parents[7]
SOURCES = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部')
FILES = {
    'moe_first': (SOURCES / '第一次/教19.專任教師基本授課時數-以「校」統計.xlsx', 'MOE', 2, 4),
    'moe_second': (SOURCES / '第二次/教19.專任教師基本授課時數-以「校」統計.xlsx', 'MOE', 2, 4),
    'tvedb': (SOURCES / '技職司/教19.專任教師基本授課時數.xlsx', 'TVEDB', 4, 6),
}
CLASSES = ('Prof', 'Associate Prof', 'Assistant Prof', 'Lecturer')
TABLE = 'dbo.sird_regular_teacher_teaching_hours'
VIEW = 'dbo.OPENDATA_T_SIRD_UNIVERSITY_BASIC_TEACH_HOURS_REPORT_VIEW'


def source_rows(path, code_index, first_hour_index):
    sheet = openpyxl.load_workbook(path, read_only=True, data_only=True).active
    result = {}
    for row_number, row in enumerate(sheet.values, 1):
        if str(row[0]) not in ('113', '114') or row[code_index] is None:
            continue
        semester = {'上': 1, '下': 2}.get(str(row[1]), int(row[1]) if str(row[1]).isdigit() else None)
        key = (int(row[0]), semester, str(row[code_index]))
        if key in result:
            raise ValueError(f'duplicate source key at row {row_number}')
        result[key] = tuple(row[first_hour_index:first_hour_index + 4])
    return result


def connection():
    config = ET.parse(ROOT / 'ImportExcel/App.config').getroot()
    raw = next(node.attrib['connectionString'] for node in config.findall('.//connectionStrings/add')
               if node.attrib.get('name') == 'HEIP_Conn')
    fields = dict((key.strip().lower(), value.strip()) for key, value in
                  (part.split('=', 1) for part in raw.strip(';').split(';') if '=' in part))
    if fields['initial catalog'] != 'HEIP_114_PRODUCTION':
        raise ValueError('unexpected formal catalog')
    return pymssql.connect(server=fields['data source'], user=fields['user id'],
                           password=fields['password'], database=fields['initial catalog'],
                           login_timeout=8, timeout=20)


def fetch(cursor, sql, params=()):
    cursor.execute(sql, params)
    return cursor.fetchall()


def main():
    sources = {name: source_rows(path, code_index, hour_index)
               for name, (path, _, code_index, hour_index) in FILES.items()}
    evidence = {
        'captured_utc': datetime.now(timezone.utc).isoformat(),
        'mode': 'SELECT-only formal snapshot; rollback on close',
        'sources': {name: {'sha256': hashlib.sha256(path.read_bytes()).hexdigest(),
                           'school_period_rows': len(sources[name])}
                    for name, (path, _, _, _) in FILES.items()},
        'query_summary': [
            'SELECT DB_NAME()',
            'SELECT sys.columns JOIN sys.types WHERE object_id = target',
            'SELECT sys.indexes JOIN sys.index_columns JOIN sys.columns WHERE object_id = target',
            'SELECT COUNT(*) FROM sys.default_constraints/sys.foreign_keys/sys.check_constraints',
            'SELECT SYS_RPT_MST WHERE (year, semester) = (113,2) or (114,1)',
            'SELECT target JOIN SYS_RPT_MST LEFT JOIN SYS_B_UNIVERSITY for two periods',
            'SELECT SYS_B_UNIVERSITY for source school codes',
            'SELECT sys.sql_modules for report view definition',
        ],
    }
    db = connection()
    try:
        cursor = db.cursor(as_dict=True)
        evidence['catalog'] = fetch(cursor, 'SELECT DB_NAME() AS name')[0]['name']
        if evidence['catalog'] != 'HEIP_114_PRODUCTION':
            raise ValueError('connected to unexpected catalog')

        evidence['columns'] = fetch(cursor,
            "SELECT c.column_id,c.name,t.name AS type_name,c.max_length,c.precision,c.scale,"
            "c.is_nullable,c.is_identity,c.collation_name FROM sys.columns c JOIN sys.types t "
            "ON t.user_type_id=c.user_type_id WHERE c.object_id=OBJECT_ID(%s) ORDER BY c.column_id", (TABLE,))
        evidence['indexes'] = fetch(cursor,
            "SELECT i.name,i.is_unique,i.is_primary_key,i.type_desc,ic.key_ordinal,c.name AS column_name "
            "FROM sys.indexes i JOIN sys.index_columns ic ON ic.object_id=i.object_id "
            "AND ic.index_id=i.index_id JOIN sys.columns c ON c.object_id=ic.object_id "
            "AND c.column_id=ic.column_id WHERE i.object_id=OBJECT_ID(%s) AND ic.key_ordinal>0 "
            "ORDER BY i.index_id,ic.key_ordinal", (TABLE,))
        evidence['constraints'] = fetch(cursor,
            "SELECT 'default' AS kind,COUNT(*) AS n FROM sys.default_constraints WHERE parent_object_id=OBJECT_ID(%s) "
            "UNION ALL SELECT 'foreign_key',COUNT(*) FROM sys.foreign_keys WHERE parent_object_id=OBJECT_ID(%s) "
            "UNION ALL SELECT 'check',COUNT(*) FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID(%s)",
            (TABLE, TABLE, TABLE))
        evidence['periods'] = fetch(cursor,
            "SELECT [year],semester,COUNT(*) AS n,MIN(rpt_mst_key) AS min_key,MAX(rpt_mst_key) AS max_key "
            "FROM dbo.SYS_RPT_MST WHERE ([year]=113 AND semester=2) OR ([year]=114 AND semester=1) "
            "GROUP BY [year],semester ORDER BY [year],semester")

        rows = fetch(cursor,
            "SELECT m.[year] AS yr,m.semester,u.UNIVERSITY_ID AS code,u.IS_OLD,"
            "u.ACTIVE AS ref_active,r.university_key,r.data_source,r.class,r.hours,r.serial_number,r.active "
            f"FROM {TABLE} r JOIN dbo.SYS_RPT_MST m ON m.RPT_MST_KEY=r.period_key "
            "LEFT JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY=r.university_key "
            "WHERE (m.[year]=113 AND m.semester=2) OR (m.[year]=114 AND m.semester=1)")
        formal = defaultdict(dict)
        for row in rows:
            key = (row['data_source'], row['yr'], row['semester'], row['code'])
            if row['class'] in formal[key]:
                raise ValueError('duplicate formal class row')
            formal[key][row['class']] = row
        evidence['existing'] = {
            'raw_rows': len(rows),
            'by_period_source_class_active': [
                {'year': year, 'semester': semester, 'data_source': data_source,
                 'class': rank, 'active': active, 'rows': n,
                 'sum_hours': str(sum(r['hours'] for r in rows if
                                      (r['yr'], r['semester'], r['data_source'], r['class'], r['active']) ==
                                      (year, semester, data_source, rank, active)))}
                for (year, semester, data_source, rank, active), n in sorted(Counter(
                    (r['yr'], r['semester'], r['data_source'], r['class'], r['active']) for r in rows).items())],
            'serial_numbers': dict(sorted(Counter(str(r['serial_number']) for r in rows).items())),
            'old_reference_rows_by_code': dict(sorted(Counter(r['code'] for r in rows
                                                     if r['IS_OLD'] == 'Y').items())),
            'incomplete_school_period_groups': sum(set(group) != set(CLASSES) for group in formal.values()),
        }

        for name, source in sources.items():
            data_source = FILES[name][1]
            target = {(year, semester, code): group for (ds, year, semester, code), group in formal.items()
                      if ds == data_source}
            common = set(source) & set(target)
            mismatches = [key for key in common if set(target[key]) != set(CLASSES) or
                          any(source[key][i] != target[key][rank]['hours'] for i, rank in enumerate(CLASSES))]
            evidence[name + '_comparison'] = {
                'source_groups': len(source), 'formal_groups': len(target), 'common_groups': len(common),
                'source_only_keys': sorted([list(k) for k in set(source) - set(target)]),
                'formal_only_keys': sorted([list(k) for k in set(target) - set(source)]),
                'different_value_keys': sorted([list(k) for k in mismatches]),
            }

        codes = sorted({key[2] for source in sources.values() for key in source})
        refs = fetch(cursor,
            'SELECT UNIVERSITY_ID,ACTIVE,IS_OLD FROM dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_ID IN (' +
            ','.join(['%s'] * len(codes)) + ')', tuple(codes))
        current = Counter(r['UNIVERSITY_ID'] for r in refs if r['ACTIVE'] == 'Y' and r['IS_OLD'] == 'N')
        evidence['reference_count_anomalies'] = sorted([{'code': code, 'current_count': current[code]}
                                                        for code in codes if current[code] != 1],
                                                       key=lambda r: r['code'])
        evidence['current_reference_for_difference_keys'] = {code: current[code]
                                                              for code in ('1195', '1085', '1R04', '1148')}
        evidence['old_0007_source_value_match'] = {
            'formal_old_rows': sum(r['code'] == '0007' and r['IS_OLD'] == 'Y' for r in rows),
            'source_periods': [
                {'year': year, 'semester': semester,
                 'all_four_values_equal': all(sources['moe_second'][(year, semester, '0007')][i] ==
                                               formal[('MOE', year, semester, '0007')][rank]['hours']
                                               for i, rank in enumerate(CLASSES))}
                for year, semester in ((113, 2), (114, 1))],
        }
        module = fetch(cursor, 'SELECT definition FROM sys.sql_modules WHERE object_id=OBJECT_ID(%s)', (VIEW,))
        definition = module[0]['definition'] if module else None
        evidence['view'] = {'exists': definition is not None,
                            'definition_sha256': hashlib.sha256(definition.encode()).hexdigest() if definition else None,
                            'class_predicates': re.findall(r"class\s*=\s*'[^']+'", definition, re.I) if definition else []}
    finally:
        db.rollback()
        db.close()
    print(json.dumps(evidence, ensure_ascii=False, indent=2, default=str))


if __name__ == '__main__':
    main()
