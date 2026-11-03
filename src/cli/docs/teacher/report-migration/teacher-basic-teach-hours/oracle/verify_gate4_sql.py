"""Compare isolated SQL raw rows with independent 教19 original-cell oracle."""
import json
import re
import sys
from collections import Counter
from decimal import Decimal

from bootstrap_gate4 import DB, TABLE, authority, digest, isolated
from verify_gate4_oracle import oracle


def scan(database):
    db = isolated(database)
    try:
        q = db.cursor(as_dict=True)
        q.execute(f'SELECT * FROM dbo.[{TABLE}] ORDER BY rpt_seq')
        rows = q.fetchall()
        q.execute("SELECT last_value,seed_value,increment_value FROM sys.identity_columns "
                  "WHERE object_id=OBJECT_ID(%s)", ('dbo.'+TABLE,))
        identity = q.fetchone()
        identity = {k:(None if v is None else int.from_bytes(v,'little',signed=True)
                       if isinstance(v,bytes) else int(v)) for k,v in identity.items()}
        return {'database':database,'rows':len(rows),'rowsSha256':digest(rows),
            'activeY':sum(x['active']=='Y' for x in rows),
            'activeN':sum(x['active']=='N' for x in rows),
            'uniqueBusinessKeys':len({(x['serial_number'],x['period_key'],x['data_source'],
                                       x['university_key'],x['class']) for x in rows}),
            'identity':identity}, rows
    finally:
        db.close()


def verify(database=DB['MAIN']):
    _, _, _, schools, formal, _ = authority()
    original = []
    for source in ('tvedb','moe'):
        records,_ = oracle(source,database)
        original.extend((source,number,rank) for number,_,ranks in records for rank in ranks)
    assert len(original)==1184
    refs = {x['UNIVERSITY_KEY']:x['UNIVERSITY_ID'] for x in schools}
    before_formal = {x['rpt_seq']:x for x in formal}
    snapshot, rows = scan(database)
    assert snapshot['rows']==snapshot['uniqueBusinessKeys']==1184
    assert snapshot['activeY']==1176 and snapshot['activeN']==8
    existing = [x for x in rows if x['rpt_seq'] in before_formal]
    assert len(existing)==1176 and digest(existing)==digest(formal), 'formal seeded row changed'
    by_business = {}
    for row in rows:
        key = (row['data_source'],row['period_key'],refs[row['university_key']],row['class'])
        assert key not in by_business, ('duplicate code business key',key)
        by_business[key]=row
    assert len(by_business)==1184
    compared = 0
    new_codes = Counter()
    for _, number, candidate in original:
        key = (candidate['DataSource'],candidate['PeriodKey'],candidate['UniversityId'],candidate['Class'])
        item = by_business[key]
        assert item['serial_number']==candidate['SerialNumber']
        assert item['period_key']==candidate['PeriodKey']
        assert item['data_source']==candidate['DataSource']
        assert refs[item['university_key']]==candidate['UniversityId']
        assert item['class']==candidate['Class']
        assert Decimal(str(item['hours']))==candidate['Hours'], (number,key,'hours mismatch')
        if item['rpt_seq'] not in before_formal:
            assert item['active']=='N' and item['university_key']==candidate['UniversityKey']
            assert item['trx_user']=='Robot' and item['trx_user_serial_key']==1
            assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}',item['trx_date'])
            new_codes[(candidate['DataSource'],candidate['UniversityId'])]+=1
        else:
            assert item['active']=='Y'
            if candidate['UniversityId']!='0007':
                assert item['university_key']==candidate['UniversityKey']
            else:
                assert item['university_key']!=candidate['UniversityKey']
        compared += 8
    assert new_codes=={('MOE','1R04'):4,('TVEDB','1148'):4}
    assert sum(x['IS_OLD']=='Y' and x['UNIVERSITY_ID']=='0007' for x in schools)==1
    old_0007=[x for x in rows if refs[x['university_key']]=='0007']
    assert len(old_0007)==8 and all(x['rpt_seq'] in before_formal and x['active']=='Y' for x in old_0007)
    return {'schema':'teacher19.gate4.sql-oracle.v1','database':database,
        'formalWrites':0,'sourceRows':296,'expectedRawRows':1184,
        'sqlRowsCompared':1184,'sqlBusinessCellsCompared':compared,
        'formalExistingRowsComparedUnchanged':1176,
        'formalExistingSnapshotSha256':digest(formal),
        'actualExistingSnapshotSha256':digest(existing),
        'newSchoolGroups':{f'{source}:{code}':n for (source,code),n in new_codes.items()},
        'old0007RowsPreserved':len(old_0007),'differentCells':0,'snapshot':snapshot}


if __name__=='__main__':
    print(json.dumps(verify(),ensure_ascii=False,indent=2))
