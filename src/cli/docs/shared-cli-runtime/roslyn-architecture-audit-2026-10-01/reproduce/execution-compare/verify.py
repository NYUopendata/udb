"""Validate the extracted graph against independent source/probe controls."""
import json
import sys
from pathlib import Path

raw=json.loads(Path(sys.argv[1]).read_text())
main=json.loads(Path(sys.argv[2]).read_text())
comparison=json.loads(Path(sys.argv[3]).read_text())
probe=json.loads(Path(sys.argv[4]).read_text())
assert not raw['diagnostics'] and not main['diagnostics']
methods={m['id']:m for m in raw['methods']}
student=comparison['student']
assert student['importerCount']==32 and student['executorPathCount']==31
assert comparison['main']['importerCount']==11 and comparison['main']['executorPathCount']==11
foreign=next(r for r in student['importers'] if r['importer'].endswith('.StatForeignStudentStatisticsImporter'))
cash=next(r for r in student['importers'] if r['importer'].endswith('.CashFlowsImporter'))
assert not foreign['executorPathFound'] and len(foreign['roleBindings'])==7
assert cash['executorPathFound'] and not cash['rules']
assert {tuple(b['roles']) for b in foreign['directRoleBypasses']}=={('ReadSource',),('Validate',),('ApplyBusinessRules',),('PrepareWrite',),('Commit',)}
assert {methods[b['target']]['name'] for b in foreign['directRoleBypasses'] if b['static']}=={'ValidateSource','ApplyBusinessRules','PrepareWrite'}
assert all(methods[b['target']]['type'].startswith('IPWeb.') for b in foreign['directRoleBypasses'])
assert len(foreign['manualTraceSites'])==7
for snapshot in comparison.values():
    assert all(c['sevenRolesInOrder'] and c['typedTransitionsMatch'] for c in snapshot['definitionChecks'])
    for row in snapshot['importers']:
        if row['executorPathFound']:
            assert set(row['resolvedExecutorDefinitions'])<={b['definitionSource'] for b in row['roleBindings']}
# Negative control: static helpers invoked inside a bound stage are legitimate
# for this orchestration check. No raw static declaration is treated as drift.
cash_stage_types={b['stageType'] for b in cash['roleBindings']}
legal_helpers=[e for e in raw['calls'] if e['kind']=='call' and methods.get(e['source'],{}).get('type') in cash_stage_types and methods[e['target']]['isStatic'] and methods[e['target']]['hasBody'] and not methods[e['target']]['stageRole']]
assert legal_helpers
# Behavioral control independently exercises current public entry and existing
# dormant Seed with the same XLSX fixture and mock persistence.
assert probe['publicImporter']['success'] and probe['publicImporter']['commitCalled']
assert not probe['existingSeedPipeline']['success'] and not probe['existingSeedPipeline']['commitCalled']
assert probe['existingSeedPipeline']['issues'][0]['Code']=='MissingDataRows'
print(json.dumps({'semanticGraphs':'0 errors','configuredDefinitionsChecked':43,'actualDefinitionArgumentsMatched':42,'foreignHelperBypasses':3,'legalStaticHelperControl':'passed','emptySourceBehaviorDifference':'reproduced'},ensure_ascii=False))
