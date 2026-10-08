"""Add one active current source-master collision in local INVALID database."""

import json
import pymssql

from bootstrap_isolated import local_options

DB = 'IPWEB_TEACHER10_INVALID_20261008'
SQL = '''INSERT INTO dbo.SYS_B_UNIVERSITY
    (UNIVERSITY_KEY,UNIVERSITY_SERIAL_KEY,UNIVERSITY_ID,UNIVERSITY_NAME,
     SHORT_NAME,ENGLISH_NAME,UNIVERSITY_TYPE,UNIVERSITY_SORT,UNIVERSITY_KIND,
     WEB_ADDRESS,COMMENT,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,
     IS_OLD,CUSTOMIEZ_UNIVERSITY_ID)
    SELECT 'AMBIG0000001',UNIVERSITY_SERIAL_KEY,UNIVERSITY_ID,UNIVERSITY_NAME,
     SHORT_NAME,ENGLISH_NAME,UNIVERSITY_TYPE,UNIVERSITY_SORT,UNIVERSITY_KIND,
     WEB_ADDRESS,COMMENT,'Y',TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,
     'N',CUSTOMIEZ_UNIVERSITY_ID
    FROM dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_ID='0003' AND ACTIVE='Y'
      AND ISNULL(IS_OLD,'N')<>'Y' '''


def main():
    connection = pymssql.connect(**local_options(), database=DB)
    cursor = connection.cursor(as_dict=True)
    cursor.execute("SELECT COUNT(*) AS n FROM dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_ID='0003' AND ACTIVE='Y' AND ISNULL(IS_OLD,'N')<>'Y'")
    assert cursor.fetchone()['n'] == 1
    cursor.execute(SQL)
    connection.commit()
    cursor.execute("SELECT COUNT(DISTINCT UNIVERSITY_KEY) AS n FROM dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_ID='0003' AND ACTIVE='Y' AND ISNULL(IS_OLD,'N')<>'Y'")
    matched = cursor.fetchone()['n']
    assert matched == 2
    connection.close()
    print(json.dumps({'database': DB, 'syntheticSchoolCode': '0003',
        'eligibleCurrentKeys': matched, 'formalWrites': 0,
        'result': 'PASS'}, ensure_ascii=False))


if __name__ == '__main__':
    main()
