"""Compare local 教11 acceptance schema to formal read-only metadata snapshot."""

import argparse
import hashlib
import json

import pymssql

from verify_original import ALLOWED, DOC, local_options


def main(database):
    assert database in ALLOWED
    snapshot_path = DOC / 'evidence/formal-schema-readonly-snapshot.json'
    snapshot = json.loads(snapshot_path.read_text())
    connection = pymssql.connect(**local_options(), database=database)
    cursor = connection.cursor(as_dict=True)
    result = {}
    for name in ('columns', 'indexes'):
        cursor.execute(snapshot['queries'][name]['sql'])
        result[name] = cursor.fetchall()
    cursor.execute('SELECT COUNT(*) AS n FROM dbo.SYS_B_UNIVERSITY')
    schools = cursor.fetchone()['n']
    connection.close()
    assert result['columns'] == snapshot['queries']['columns']['rows']
    assert result['indexes'] == snapshot['queries']['indexes']['rows']
    assert schools == 206
    return {'schema': 'teacher11.gate4.schema-compare.v1', 'database': database,
            'formalSchemaSnapshotSha256': hashlib.sha256(snapshot_path.read_bytes()).hexdigest(),
            'columns': len(result['columns']), 'indexColumns': len(result['indexes']),
            'sourceMasterRows': schools, 'schemaMatchesFormal': True,
            'formalWrites': 0, 'result': 'PASS'}


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('--database', choices=sorted(ALLOWED), required=True)
    args = parser.parse_args()
    print(json.dumps(main(args.database), ensure_ascii=False))
