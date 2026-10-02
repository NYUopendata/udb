"""Independent snapshot oracle for shared.university_lookup; no runtime SQL reuse."""
import json


def sql_text(value):
    # SQL Server's identifier/status comparisons ignore trailing spaces and case.
    return (value or '').rstrip(' ').upper()


def select_current_universities(masters, states):
    current_ids = {sql_text(row['ID']) for row in states
                   if (row.get('STATE') or '').strip(' ').upper() == 'CURRENT'}
    eligible = {}
    for row in masters:
        if sql_text(row.get('ACTIVE')) != 'Y' or sql_text(row.get('IS_OLD')) == 'Y':
            continue
        if sql_text(row['RAW_ID']) not in current_ids:
            continue
        eligible.setdefault(row['ID'], set()).add((row['K'], row['NAME']))
    ambiguous = sorted(code for code, candidates in eligible.items() if len(candidates) != 1)
    if ambiguous:
        raise ValueError('Ambiguous current university reference: ' + ','.join(ambiguous))
    return [dict(ID=code, K=next(iter(candidates))[0]) for code, candidates in sorted(eligible.items())]


def snapshot_current_universities(args, sql_json):
    masters = sql_json(args, """SELECT RIGHT('00'+CAST(UNIVERSITY_ID AS VARCHAR),4) AS ID,
        UNIVERSITY_ID AS RAW_ID, UNIVERSITY_KEY AS K, UNIVERSITY_NAME AS NAME,
        ACTIVE, IS_OLD FROM SYS_B_UNIVERSITY FOR JSON PATH, INCLUDE_NULL_VALUES""")
    states = sql_json(args, """SELECT STAT_UNIVERSITY_ID AS ID, UNIVERSITY_STATE AS STATE
        FROM OPENDATA_B_SBRD_UNIVERSITY_MTL FOR JSON PATH, INCLUDE_NULL_VALUES""")
    # Retain all reference rows, even when eligibility subsequently fails.
    (args.run_dir / 'university-lookup-snapshot.json').write_text(json.dumps(
        dict(contract='shared.university_lookup/2.0.0', masters=masters, states=states),
        ensure_ascii=False, indent=2) + '\n')
    return select_current_universities(masters, states)
