"""Architecture scope distinguishes school 5 from school 6 without hiding new types."""
import json
from pathlib import Path
import subprocess
import sys
import pytest
CLI=Path(__file__).resolve().parents[2]
SLICE=CLI/'docs/school/report-migration/stat-university-libeary'
@pytest.mark.parametrize('change',['other-slice','own-new-file','own-new-helper'])
def test_school5_type_scope_preserves_new_type_detection(tmp_path,change):
    expected=json.loads((SLICE/'physical-projection/expected-graph.json').read_text())
    own='School/StatUniversityLibearyStages.cs'
    types=[dict(id=id,file=own) for id in expected['types']]
    for binding in expected['bindings']:
        t=next(t for t in types if t['id']==binding['stageType'])
        t.update(stageRole=binding['role'],boundary=expected['boundaries'][binding['role']])
    prefix='IPWeb.AccountingImport.Cli.'
    calls=[dict(source='M:'+prefix+'School.StatUniversityLibearyImporter.Import',target='M:TrackedPipelineExecutor.Execute',definitionArgument='Definition',file=own)]
    for source,target in [('CommandLine.StatUniversityLibearyCommand','School.StatUniversityLibearyImporter.Import'),('School.StatUniversityLibearyReadSourceStage','Queries.IStatUniversityLibearyQueryService.GetUniversityKey'),('School.StatUniversityLibearyCommitStage','School.IStatUniversityLibearyPersistence.Commit')]:
        calls.append(dict(source='M:'+prefix+source+'.Execute',target='M:'+prefix+target,file=own))
    added=prefix+('School.StatUniversityLibearyAvgFeeReadSourceStage' if change=='other-slice' else 'School.StatUniversityLibearyNewDto' if change=='own-new-file' else 'School.NewInternalHelper')
    types.append(dict(id=added,file='School/StatUniversityLibearyAvgFeeStages.cs' if change=='other-slice' else 'School/StatUniversityLibearyNewDto.cs' if change=='own-new-file' else own))
    calls.append(dict(source='M:Program.Main',target='M:'+prefix+'CommandLine.StatUniversityLibearyAvgFeeCommand.Run',file='Program.cs'))
    graph=dict(types=types,stageBindings=[dict(b,pipelineType=prefix+'School.StatUniversityLibearyImporter') for b in expected['bindings']],calls=calls,diagnostics=[],roslynVersion='synthetic-scope-test')
    source=tmp_path/'graph.json';source.write_text(json.dumps(graph));output=tmp_path/'observed.json'
    p=subprocess.run([sys.executable,str(SLICE/'architecture.py'),'observed','--roslyn',str(source),'--contract',str(CLI/'docs/contracts/school-stat-university-libeary.contract.yaml'),'--baseline',str(SLICE/'physical-projection/expected-graph.json'),'--output',str(output)],capture_output=True,text=True)
    result=json.loads(output.read_text())
    if change=='other-slice':
        assert p.returncode==0,result['errors']
        assert all('StatUniversityLibearyAvgFee' not in call['target'] for call in result['calls'])
    else:
        assert p.returncode==1
        assert {'type_drift':{'added':[added],'missing':[]}} in result['errors']
