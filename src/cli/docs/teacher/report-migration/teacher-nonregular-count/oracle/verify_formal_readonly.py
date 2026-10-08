"""Read-only formal 教11 comparison against independent original oracle."""

import json
from decimal import Decimal
from xml.etree import ElementTree as ET

import pymssql

from verify_original import ROOT, oracle


def formal_connection():
    config = ET.parse(ROOT / 'ImportExcel/App.config')
    value = next(x.attrib['connectionString'] for x in config.findall('.//connectionStrings/add')
                 if x.attrib.get('name') == 'HEIP_Conn')
    parts = dict(item.strip().split('=', 1) for item in value.split(';') if '=' in item)
    assert parts['Initial Catalog'] == 'HEIP_114_PRODUCTION'
    return pymssql.connect(server=parts['Data Source'], database=parts['Initial Catalog'],
                           user=parts['User ID'], password=parts['password'])


def main():
    expected, _ = oracle('IPWEB_TEACHER11_MAIN_20261008')
    connection = formal_connection()
    cursor = connection.cursor(as_dict=True)
    cursor.execute("""SELECT UNIVERSITY_KEY,TeacherType,REGULAR_TEACHER,
        NON_REGULAR_TEACHER,NON_REGULAR_PROF,NON_REGULAR_AP,
        NON_REGULAR_ASST_PROF,NON_REGULAR_INSTRUCTOR,NON_REGULAR_RATIO,
        NON_REGULAR_TEACHER_SERIAL_KEY,HAVE_DATA,ACTIVE
        FROM dbo.MOE_NON_REGULAR_TEACHER_STATISTICS
        WHERE YEAR=114 AND DATA_SOURCE='MOE'""")
    actual = cursor.fetchall()
    connection.close()
    assert len(actual) == 441
    lookup = {(x['UNIVERSITY_KEY'], x['TeacherType']): x for x in actual}
    assert len(lookup) == 441
    numeric = [('RegularTeacher', 'REGULAR_TEACHER'),
               ('NonRegularTeacher', 'NON_REGULAR_TEACHER'),
               ('Prof', 'NON_REGULAR_PROF'), ('Ap', 'NON_REGULAR_AP'),
               ('AsstProf', 'NON_REGULAR_ASST_PROF'),
               ('Instructor', 'NON_REGULAR_INSTRUCTOR')]
    compared = 0
    for item in expected:
        target = item['target']
        if target is None:
            continue
        row = lookup[(target['UniversityKey'], target['TeacherType'])]
        for field, name in numeric:
            assert row[name] == target[field], (item['source'], item['sourceRowNumber'], name)
            compared += 1
        assert Decimal(row['NON_REGULAR_RATIO']) == Decimal(target['Ratio'])
        assert row['NON_REGULAR_TEACHER_SERIAL_KEY'] == 1 and row['HAVE_DATA'] == 'Y'
        compared += 3
    return {'schema': 'teacher11.gate4.formal-readonly.v1', 'database': 'HEIP_114_PRODUCTION',
            'formalRows': len(actual), 'uniqueNaturalKeys': len(lookup),
            'businessValuesCompared': compared, 'businessMismatches': 0,
            'formalWrites': 0, 'result': 'PASS'}


if __name__ == '__main__':
    print(json.dumps(main(), ensure_ascii=False))
