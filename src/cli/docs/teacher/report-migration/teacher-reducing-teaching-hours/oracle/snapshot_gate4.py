"""Read-only full-table digest including identity, audit and ACTIVE for local replay."""
from __future__ import annotations
import hashlib
import json
import sys
from bootstrap_gate4 import DB, TABLE, isolated


def snapshot(name):
    db = isolated(DB[name], charset='utf8' if name.startswith('U') else 'cp950')
    try:
        q=db.cursor(as_dict=True)
        q.execute(f'''SELECT rpt_seq,serial_number,period_key,data_source,university_key,
                     CONVERT(nvarchar(12),isced_id) isced_id,department_name,class,reasons,
                     hours,active,trx_date,trx_user,trx_user_serial_key
                     FROM dbo.[{TABLE}] ORDER BY rpt_seq''')
        digest=hashlib.sha256();count=0;active={};hours=0
        for row in q:
            digest.update(json.dumps(row,ensure_ascii=False,sort_keys=True,default=str,
                                     separators=(',',':')).encode());digest.update(b'\n')
            count+=1;active[row['active']]=active.get(row['active'],0)+1;hours+=row['hours']
        return {'database':DB[name],'rows':count,'active':active,'hours':str(hours),
                'fullRowSha256':digest.hexdigest()}
    finally:
        db.close()


if __name__=='__main__':
    print(json.dumps(snapshot(sys.argv[1]),ensure_ascii=False,indent=2))
