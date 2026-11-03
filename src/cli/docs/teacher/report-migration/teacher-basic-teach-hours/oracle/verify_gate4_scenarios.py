"""Read-only postconditions for isolated 教19 Gate 4 scenarios."""
import json
from collections import Counter
from decimal import Decimal

from bootstrap_gate4 import DB, authority, digest
from verify_gate4_oracle import oracle, LOCAL
from verify_gate4_sql import scan


def compare_source(source, database, expected_active_y, expected_active_n):
    _, _, _, schools, _, _ = authority()
    refs={x['UNIVERSITY_KEY']:x['UNIVERSITY_ID'] for x in schools}
    records,_=oracle(source,database)
    snapshot,all_rows=scan(database)
    data_source=source.upper()
    rows=[x for x in all_rows if x['data_source']==data_source]
    by_code={(x['period_key'],refs[x['university_key']],x['class']):x for x in rows}
    assert len(rows)==len(by_code)==len(records)*4
    compared=0
    for number,_,candidates in records:
        for candidate in candidates:
            key=(candidate['PeriodKey'],candidate['UniversityId'],candidate['Class'])
            item=by_code[key]
            assert item['serial_number']==1 and Decimal(str(item['hours']))==candidate['Hours'],(number,key)
            compared+=2
    active=Counter(x['active'] for x in rows)
    assert (active['Y'],active['N'])==(expected_active_y,expected_active_n)
    return {'database':database,'source':data_source,'rawRows':len(rows),
        'originalSourceRowsCompared':len(records),'businessFieldsCompared':compared,
        'activeY':active['Y'],'activeN':active['N'],'differences':0,
        'sourceRowsSha256':digest(rows),'databaseRowsSha256':snapshot['rowsSha256']}


def main():
    result={'schema':'teacher19.gate4.scenario-postconditions.v1','formalWrites':0,
        'sources':{
        'main_tvedb':compare_source('tvedb',DB['MAIN'],584,4),
        'main_moe':compare_source('moe',DB['MAIN'],592,4),
        'partial_moe':compare_source('moe',DB['PARTIAL'],588,8),
        'fault_retry_moe':compare_source('moe',DB['FAULT'],592,4)}}
    first=json.loads((LOCAL/'main-moe-first.stdout.json').read_text())
    old=[x for x in first['rows'] if x['target']['UniversityId']=='0007']
    assert len(old)==8 and all(x['status']=='ignored_legacy_key' for x in old)
    result['old0007']={'sourceRows':2,'rawRows':8,
        'publicCliStatus':'ignored_legacy_key','preserved':True}
    print(json.dumps(result,ensure_ascii=False,indent=2))


if __name__=='__main__':
    main()
