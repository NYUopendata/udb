"""SELECT-only reconciliation of 0007, 1148 and 1195 with public JSON targets."""

import json
from pathlib import Path

from verify_gate4_original_flat_json import connection, DOC, LOCAL


OUTPUT = DOC / 'evidence/gate4-formal-existing-readonly.json'


def targets(name, school):
    response = json.loads((LOCAL / f'{name}-preview.stdout.json').read_text())
    return [target for group in response['groups'] for target in group['targets']
            if target['UniversityId'] == school]


def existing(db, code, source):
    q = db.cursor(as_dict=True)
    q.execute("""SELECT r.period_key,r.data_source,r.university_key,r.isced_id,
                r.department_name,r.class,r.reasons,r.[count],r.active,r.serial_number,
                u.UNIVERSITY_ID,u.IS_OLD
                FROM dbo.sird_regular_teacher_teaching_hours_greater_then_rules r
                JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY=r.university_key
                WHERE r.period_key IN ('00001F02B421','00002090C5F2')
                  AND r.data_source=%s AND u.UNIVERSITY_ID=%s""", (source, code))
    return q.fetchall()


def key(row):
    return (row['period_key'], row['data_source'], row['isced_id'],
            row['department_name'], row['class'], int(row['reasons']))


def target_key(row):
    return (row['PeriodKey'], row['DataSource'], row['IscedId'],
            row['DepartmentName'], row['Class'], row['Reason'])


def main():
    _, db = connection()
    try:
        old = existing(db, '0007', 'MOE')
        old_source = targets('moe', '0007')
        assert len(old) == len(old_source) == 408
        assert {x['IS_OLD'] for x in old} == {'Y'}
        assert {x['active'] for x in old} == {'Y'}
        assert len({x['university_key'] for x in old}) == 1
        old_by_key = {key(row): row for row in old}
        assert len(old_by_key) == 408
        assert all(old_by_key[target_key(row)]['count'] == row['Count']
                   for row in old_source)
        tech1148 = targets('tvedb', '1148')
        assert len(tech1148) == 12 and existing(db, '1148', 'TVEDB') == []
        moe1195 = targets('moe', '1195')
        assert len(moe1195) == 52 and existing(db, '1195', 'MOE') == []
        code1085 = existing(db, '1085', 'MOE')
        by_key1085 = {key(row): row for row in code1085}
        matched = sum(target_key(row) in by_key1085
                      and by_key1085[target_key(row)]['count'] == row['Count']
                      for row in moe1195)
        assert matched == 52
        result = {
            'mode': 'formal HEIP_114_PRODUCTION SELECT only; no writes',
            'old0007': {'sourceGroups': len(old_source) // 4,
                'sourceReasonRows': len(old_source), 'formalReasonRows': len(old),
                'formalIsOldY': len(old), 'formalActiveY': len(old),
                'fourReasonValueMatches': len(old_source), 'existingOldSchoolKeys': 1},
            'source1148': {'sourceGroups': len(tech1148) // 4,
                'sourceReasonRows': len(tech1148), 'formalSameCodeReasonRows': 0},
            'source1195': {'sourceGroups': len(moe1195) // 4,
                'sourceReasonRows': len(moe1195), 'formalSameCodeReasonRows': 0,
                'formal1085SameLogicalValueRows': matched,
                'formal1085AllReasonRows': len(code1085)},
        }
    finally:
        db.rollback()
        db.close()
    OUTPUT.write_text(json.dumps(result, ensure_ascii=False, indent=2) + '\n')
    print(json.dumps(result, ensure_ascii=False))


if __name__ == '__main__':
    main()
