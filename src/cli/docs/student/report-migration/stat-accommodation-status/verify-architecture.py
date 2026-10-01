"""Slice-specific stage ownership guard over real Roslyn API output."""
import argparse
from collections import defaultdict
import hashlib
import json
import re
import subprocess
from pathlib import Path

parser = argparse.ArgumentParser()
parser.add_argument('--repo', required=True, type=Path)
parser.add_argument('--raw', required=True, type=Path)
parser.add_argument('--comparison', required=True, type=Path)
parser.add_argument('--output', required=True, type=Path)
args = parser.parse_args()
raw = json.loads(args.raw.read_text())
comparison = json.loads(args.comparison.read_text())
methods = {m['id']:m for m in raw['methods']}
edges = defaultdict(list)
for edge in raw['calls']:
    if edge['kind'] in ('call', 'construct') and not edge['deferred']:
        edges[edge['source']].append(edge['target'])
prefix = 'IPWeb.AccountingImport.Cli.Student.StatAccommodationStatus'

def reach(role):
    seen = {m['id'] for m in raw['methods'] if m['type'] == prefix+role+'Stage' and m['name'] == 'Execute' and m['public']}
    queue = list(seen)
    while queue:
        for target in edges[queue.pop()]:
            if target not in seen:
                seen.add(target)
                if methods.get(target, {}).get('hasBody'):
                    queue.append(target)
    return [methods[m] for m in seen]

rules = reach('ApplyBusinessRules'); shape = reach('ShapeTarget'); prepare = reach('PrepareWrite')
row = 'IPWeb.AccountingImport.Contracts.Student.StatAccommodationStatusRow'
importer = next(r for r in comparison['student']['importers'] if r['importer'] == prefix+'Importer')
query = (args.repo/'src/cli/src/IPWeb.AccountingImport.Cli/Queries/StatAccommodationStatusReferenceQueryService.cs').read_text()
sql = re.search(r'SELECT TOP 1 RPT_MST_KEY.*?SEMESTER=@Semester', query, re.S).group()
checks = dict(county_preserves_unfiltered_unsorted_name_lookup="DATA_TYPE='CITY' AND DATA_NAME=@Name" in query and 'ORDER BY' not in query,
    report_master_preserves_unsorted_first_key='ORDER BY' not in query and all(p in sql for p in ['YEAR=@Year', 'SEMESTER=@Semester', "ACTIVE='Y'"]),
    no_semantic_errors=not raw['diagnostics'] and all(p['compilationErrors']==0 for p in raw['projects']),
    importer_delegates_to_seed=importer['executorPathFound'] and not importer['rules'] and importer['configuredRoleCount']==7,
    rules_do_not_construct_target_rows=not any(m['type']==row and m['kind']=='Constructor' for m in rules),
    shape_constructs_target_rows=any(m['type']==row and m['kind']=='Constructor' for m in shape),
    shape_does_not_parse_numeric=not any(m['name'] in ('ParseInt','ParseDecimal','TryParse','Parse') for m in shape),
    rules_use_query_port=any(m['type']=='IPWeb.AccountingImport.Cli.Queries.IStatAccommodationStatusReferenceQueryService' for m in rules),
    stages_do_not_execute_dapper=not any(m['type']=='Dapper.SqlMapper' for m in rules+shape+prepare),
    no_cross_role_public_business_helper=not any(t['id']==prefix+'PipelineStages' for t in raw['types']))
files = sorted((args.repo/'src/cli/src/IPWeb.AccountingImport.Cli/Student').glob('StatAccommodationStatus*.cs'))
files += list((args.repo/'src/cli/src/IPWeb.AccountingImport.Contracts/Student').glob('StatAccommodationStatus*.cs'))
files += list((args.repo/'src/cli/src/IPWeb.AccountingImport.Cli/Queries').glob('StatAccommodationStatus*.cs'))
result = dict(sourceBaseRevision=subprocess.check_output(['git','rev-parse','HEAD'], cwd=args.repo, text=True).strip(),
    worktreeIdentity='sourceSha256 pins the uncommitted source snapshot', mainSnapshotRevision='5721e860781df84e69cd148a3e68ab864658c24d',
    rawGraphSha256=hashlib.sha256(args.raw.read_bytes()).hexdigest(), engine=raw['engine'], roslynVersion=raw['roslynVersion'], checks=checks,
    verdict='PASS' if all(checks.values()) else 'FAIL', importer=importer,
    snapshotCounts={k:{n:comparison[k][n] for n in ['importerCount','executorPathCount','configuredRoleBindings','flaggedImporterCount']} for k in ['student','main']},
    sourceSha256={str(p.relative_to(args.repo)):hashlib.sha256(p.read_bytes()).hexdigest() for p in files},
    limitations='Resolved calls/constructors and definition bindings; interface runtime dispatch and per-stage business semantics require tests/review. Other slices are not newly role-reviewed.')
args.output.write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n')
print(json.dumps(checks));raise SystemExit(0 if all(checks.values()) else 1)
