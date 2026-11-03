"""Raw ACTIVE/strict-name projection only; not a replay of dependent report views."""
from collections import Counter
from unicode_acceptance import *
from verify_unicode_case import source_expected,key,KEY

def main():
 frozen=snapshot();actual=rows('SNAPSHOT');schools={r['UNIVERSITY_KEY']:r for r in frozen['schools']}
 assert [r for r in actual if r['active']=='Y']==frozen['existing']
 baseline=Counter((r['period_key'],r['data_source'],r['active']) for r in frozen['existing'])
 after=Counter((r['period_key'],r['data_source'],r['active']) for r in actual)
 assert sum(v for k,v in baseline.items() if k[2]=='Y')==56792
 assert sum(v for k,v in after.items() if k[2]=='Y')==56792
 assert sum(v for k,v in after.items() if k[2]=='N')==72
 # Query SQL collation itself, not Python spelling, for new and old exact-name groups.
 glyph_targets=[t for g in source_expected('tvedb')[1] for t in g['targets'] if '\uf9be' in t['department_name']]
 assert len(glyph_targets)==8
 names={t['department_name'] for t in glyph_targets};assert len(names)==1
 original_name=next(iter(names));historical_name=original_name.replace('\uf9be','\u6599')
 db=connect('SNAPSHOT')
 try:
  q=db.cursor(as_dict=True)
  q.execute(f'''SELECT department_name,active,COUNT(*) AS raw_rows,COUNT(DISTINCT class) AS rank_groups,SUM([count]) AS count_sum
    FROM dbo.[{TABLE}] WHERE period_key=%s AND data_source=%s AND university_key=%s AND isced_id=%s
    AND department_name IN (%s,%s) GROUP BY department_name,active ORDER BY active''',
    (glyph_targets[0]['period_key'],glyph_targets[0]['data_source'],glyph_targets[0]['university_key'],glyph_targets[0]['isced_id'],original_name,historical_name))
  projected=q.fetchall()
 finally:db.close()
 assert len(projected)==2
 new=next(r for r in projected if r['department_name']==original_name)
 old=next(r for r in projected if r['department_name']==historical_name)
 assert (new['active'],new['raw_rows'],new['rank_groups'])==('N',8,2)
 assert (old['active'],old['raw_rows'],old['rank_groups'])==('Y',8,2)
 assert new['count_sum']==old['count_sum']==sum(t['count'] for t in glyph_targets)
 by_id={r['rpt_seq']:r for r in actual}
 source1195=[t for g in source_expected('moe')[1] for t in g['targets'] if t['university_id']=='1195']
 preserved1085=[]
 for target in source1195:
  matches=[r for r in frozen['existing'] if schools[r['university_key']]['UNIVERSITY_ID']=='1085' and all(str(r[f])==str(target[f]) for f in KEY if f!='university_key')]
  assert len(matches)==1 and matches[0]['count']==target['count']
  assert by_id[matches[0]['rpt_seq']]==matches[0]
  preserved1085.append(matches[0]['rpt_seq'])
 assert len(set(preserved1085))==52
 result={'schema':'teacher20-1.raw-active-visibility-projection.v1','scope':'raw ACTIVE predicate and exact-name grouping only; full report view joins/metadata/output NOT_RUN','formalWrites':0,'database':'IPWEB_TEACHER20U_SNAPSHOT_20261102','historicalActiveYRowsUnchanged':56792,'newActiveNRows':72,'generalActiveYPredicateNewRowsVisible':0,'auditActiveNPredicateNewRowsVisible':72,'glyphGroups':[{'codepoint':'U+F9BE','active':new['active'],'rows':new['raw_rows'],'rankGroups':new['rank_groups'],'countSum':new['count_sum']},{'codepoint':'U+6599','active':old['active'],'rows':old['raw_rows'],'rankGroups':old['rank_groups'],'countSum':old['count_sum']}],'old1085MatchingRowsPreserved':52,'new1195Rows':52,'projectionRisk':'Both glyph representations remain as separate department groups under Unicode; activating both without report review can duplicate logical department totals. Existing ACTIVE/audit/publication remain untouched.','readOnlyDataSha256':digest(actual)}
 write(DOC/'evidence/unicode-visibility-projection-20261102.json',result)
 print('VISIBILITY PROJECTION VERIFIED',56792,72,'glyph pairs',8,8)
if __name__=='__main__':main()
