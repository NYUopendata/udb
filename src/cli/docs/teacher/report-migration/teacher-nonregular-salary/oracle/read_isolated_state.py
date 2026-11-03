"""SELECT-only digests for allowlisted local 教10 acceptance databases."""

import argparse
import hashlib
import json

import pymssql

from bootstrap_isolated import ALLOWED, local_options


def digest(rows):
    lines = sorted(json.dumps(row, ensure_ascii=False, sort_keys=True, default=str)
                   for row in rows)
    return hashlib.sha256('\n'.join(lines).encode()).hexdigest()


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--database', choices=sorted(ALLOWED), required=True)
    args = parser.parse_args()
    connection = pymssql.connect(**local_options(), database=args.database)
    cursor = connection.cursor(as_dict=True)
    cursor.execute('SELECT * FROM dbo.SYS_B_UNIVERSITY')
    schools = cursor.fetchall()
    cursor.execute('SELECT * FROM dbo.SYS_SEQ')
    sequence = cursor.fetchall()
    cursor.execute('SELECT * FROM dbo.MOE_TEACHER_AVG_SALARY ORDER BY RPT_SEQ')
    raw = cursor.fetchall()
    connection.close()
    groups = {}
    for row in raw:
        groups[row['DATA_SOURCE']] = groups.get(row['DATA_SOURCE'], 0) + 1
    print(json.dumps({'database': args.database, 'schoolRows': len(schools),
        'schoolSha256': digest(schools), 'sequenceRows': len(sequence),
        'sequenceSha256': digest(sequence), 'rawRows': len(raw),
        'rawSha256': digest(raw), 'rawBySource': groups}, ensure_ascii=False))


if __name__ == '__main__':
    main()
