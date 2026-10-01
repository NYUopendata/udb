#!/usr/bin/env python3
"""Roslyn facts, not a semantic approval of all business roles."""
import argparse,hashlib,json,subprocess,re
from collections import defaultdict
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--repo',type=Path,required=True);p.add_argument('--raw',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
g=json.loads(a.raw.read_text());methods={m['id']:m for m in g['methods']};types={t['id']:t for t in g['types']};edges=defaultdict(list)
for e in g['calls']:
 if e['kind'] in ('call','construct'):edges[e['source']].append(e)
def reach(stage):
 seen={m['id'] for m in g['methods'] if m['type']==stage and m['name']=='Execute' and m['public']};queue=list(seen)
 while queue:
  for e in edges[queue.pop()]:
   if e['target'] not in seen:
    seen.add(e['target'])
    if methods.get(e['target'],{}).get('hasBody'):queue.append(e['target'])
 return [methods[x] for x in seen]
by=defaultdict(dict)
for b in g['stageBindings']:
 if b['pipelineType'].startswith('IPWeb.AccountingImport.Cli.Student.'):
  by[b['pipelineType']][b['role']]=b
results=[]
for pipeline,bindings in sorted(by.items()):
 roles={}
 for role,b in bindings.items():
  reached=reach(b['stageType']);stage=types[b['stageType']]
  roles[role]=dict(stage=b['stageType'],input=b['inputType'],output=b['outputType'],boundary=stage['boundary'],file=stage['file'],line=stage['line'],constructedTypes=sorted({m['type'] for m in reached if m['kind']=='Constructor'}),queryCalls=[dict(symbol=m['id'],file=m['file'],line=m['line']) for m in reached if any(s in m['type'] for s in ('QueryService','KeyResolver','EduSystemResolver','RptMstKeyResolver')) and m['kind']=='Ordinary'],parserCalls=sorted({m['id'] for m in reached if 'ValueParser' in m['type']}),publicBusinessHelpers=sorted({m['type'] for m in reached if '.Student.' in m['type'] and m['public'] and m['isStatic'] and m['stageRole'] is None and not any(s in m['type'] for s in ('SeedStageExecution','SeedErrorMapper'))}))
 file=a.repo/roles['ApplyBusinessRules']['file'];s=file.read_text();chunk=s[s.index('[Stage("ShapeTarget"'):s.index('[Stage("PrepareWrite"')]
 results.append(dict(pipeline=pipeline,roles=roles,facts=dict(queryInPureRules=roles['ApplyBusinessRules']['boundary']=='Pure' and bool(roles['ApplyBusinessRules']['queryCalls']),shapeWrapsRulesRows=bool(re.search(r'=>\s*new\(\s*input.Rows',chunk)),shapeCallsValueParser=bool(roles['ShapeTarget']['parserCalls'])),sourceSha256=hashlib.sha256(file.read_bytes()).hexdigest()))
out=dict(engine=g['engine'],roslynVersion=g['roslynVersion'],sourceRevision=subprocess.check_output(['git','rev-parse','HEAD'],cwd=a.repo,text=True).strip(),rawGraphSha256=hashlib.sha256(a.raw.read_bytes()).hexdigest(),compilation=g['projects'],diagnostics=g['diagnostics'],studentPipelines=len(results),roleBindings=sum(len(x['roles']) for x in results),factsSummary=dict(queryInPureRules=sum(x['facts']['queryInPureRules'] for x in results),shapeWrapsRulesRows=sum(x['facts']['shapeWrapsRulesRows'] for x in results),shapeCallsValueParser=sum(x['facts']['shapeCallsValueParser'] for x in results)),pipelines=results,limitations='Includes deferred call expressions as lexical evidence; interface dispatch, domain vs target semantics and helper necessity require independent code/contract review; wrapper finding alone is not verdict.')
a.output.write_text(json.dumps(out,ensure_ascii=False,indent=2)+'\n');print(json.dumps({k:out[k] for k in ['studentPipelines','roleBindings','factsSummary','diagnostics']}))
