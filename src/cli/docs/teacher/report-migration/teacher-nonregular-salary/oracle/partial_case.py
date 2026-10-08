"""Seed and verify source-row partial-existence behavior in one local DB."""

import argparse
import hashlib
import json

import pymssql

from bootstrap_isolated import local_options
from verify_raw import expected, verify_sql

DB = 'IPWEB_TEACHER10_PARTIAL_20261008'
SEEDS = {
    'tvedb': {'rank': 'PROF', 'salary': '9,999,999', 'ratio': '77.77',
              'businessKey': '999999999991'},
    'hedb': {'rank': 'AP', 'salary': '1', 'ratio': '1',
             'businessKey': '999999999992'},
}


def seed_rows(source):
    rows, _, _ = expected(source, DB)
    spec = SEEDS[source]
    first_line = min(row['sourceRowNumber'] for row in rows)
    seeded = next(row.copy() for row in rows if row['sourceRowNumber'] == first_line
                  and row['CONTRACT_RANK'] == spec['rank'])
    seeded['AVG_SALARY'] = spec['salary']
    seeded['AVG_RATIO'] = spec['ratio']
    seeded['ACTIVE'] = 'Y'
    return rows, seeded


def digest_row(cursor, key):
    cursor.execute('SELECT * FROM dbo.MOE_TEACHER_AVG_SALARY WHERE NON_REGULAR_AVG_SALARY_KEY=%s', (key,))
    rows = cursor.fetchall()
    assert len(rows) == 1
    return hashlib.sha256(json.dumps(rows[0], ensure_ascii=False, sort_keys=True,
        default=str).encode()).hexdigest()


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--action', choices=('seed', 'verify'), required=True)
    args = parser.parse_args()
    connection = pymssql.connect(**local_options(), database=DB)
    cursor = connection.cursor(as_dict=True)
    details = []
    for source in ('tvedb', 'hedb'):
        rows, seeded = seed_rows(source)
        spec = SEEDS[source]
        if args.action == 'seed':
            cursor.execute('''INSERT INTO dbo.MOE_TEACHER_AVG_SALARY
                (NON_REGULAR_AVG_SALARY_KEY,NON_REGULAR_AVG_SALARY_SERIAL_KEY,
                 YEAR,DATA_SOURCE,UNIVERSITY_KEY,OFFICIAL_POST,TEACHER_KIND,
                 CONTRACT_RANK,AVG_SALARY,AVG_RATIO,HAVE_DATA,ACTIVE,TRX_DATE,
                 TRX_USER_KEY,TRX_USER_SERIAL_KEY)
                VALUES (%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)''',
                (spec['businessKey'], 1, seeded['YEAR'], seeded['DATA_SOURCE'],
                 seeded['UNIVERSITY_KEY'], seeded['OFFICIAL_POST'],
                 seeded['TEACHER_KIND'], seeded['CONTRACT_RANK'],
                 seeded['AVG_SALARY'], seeded['AVG_RATIO'], seeded['HAVE_DATA'],
                 seeded['ACTIVE'], '2020/01/01 00:00:00', 'Robot', 1))
            connection.commit()
        row_digest = digest_row(cursor, spec['businessKey'])
        details.append({'source': source, 'seedBusinessKey': spec['businessKey'],
            'seedRowSha256': row_digest, 'seededRank': spec['rank'],
            'expectedRawRows': len(rows)})
    connection.close()
    if args.action == 'verify':
        for source in ('tvedb', 'hedb'):
            rows, seeded = seed_rows(source)
            spec = SEEDS[source]
            adjusted = [seeded if row['UNIVERSITY_KEY'] == seeded['UNIVERSITY_KEY']
                and row['TEACHER_KIND'] == seeded['TEACHER_KIND']
                and row['CONTRACT_RANK'] == seeded['CONTRACT_RANK'] else row for row in rows]
            verify_sql(adjusted, DB, source.upper())
    print(json.dumps({'action': args.action, 'database': DB,
        'seededRows': len(details), 'rows': details,
        'formalWrites': 0, 'result': 'PASS'}, ensure_ascii=False))


if __name__ == '__main__':
    main()
