"""Verify foreign-student role ownership from resolved Roslyn symbols.

This is a slice-specific technical guard, not a ban on static/public objects.
Interface/delegate dispatch and path-sensitive runtime behavior need review/tests.
"""
import argparse
import collections
import hashlib
import json
import re
import subprocess
from pathlib import Path

parser = argparse.ArgumentParser()
parser.add_argument('--repo', required=True, type=Path)
parser.add_argument('--raw', required=True, type=Path)
parser.add_argument('--output', required=True, type=Path)
args = parser.parse_args()
raw = json.loads(args.raw.read_text())
methods = {m['id']: m for m in raw['methods']}
adjacent = collections.defaultdict(list)
for edge in raw['calls']:
    if edge['kind'] in ('call', 'construct') and not edge['deferred']:
        adjacent[edge['source']].append(edge['target'])
prefix = 'IPWeb.AccountingImport.Cli.Student.StatForeignStudentStatistics'

def reachable(type_name):
    seen = {m['id'] for m in raw['methods'] if m['type'] == type_name and m['name'] == 'Execute' and m['public']}
    queue = list(seen)
    while queue:
        for target in adjacent[queue.pop()]:
            if target not in seen:
                seen.add(target)
                if methods.get(target, {}).get('hasBody'):
                    queue.append(target)
    return seen

rules = reachable(prefix + 'ApplyBusinessRulesStage')
shape = reachable(prefix + 'ShapeTargetStage')
target_row = 'IPWeb.AccountingImport.Contracts.Student.StatForeignStudentStatisticsRow'
resolver_calls = [methods[e['target']] for e in raw['calls']
                  if methods.get(e['source'], {}).get('type') == 'IPWeb.AccountingImport.Cli.Student.DapperStatForeignStudentStatisticsRptMstKeyResolver'
                  and e['kind'] == 'call']
resolver_file = 'src/cli/src/IPWeb.AccountingImport.Cli/Student/StatForeignStudentStatisticsRptMstKeyResolvers.cs'
query_file = 'src/cli/src/IPWeb.AccountingImport.Cli/Queries/StatForeignStudentStatisticsReportMasterQueryService.cs'
old = subprocess.check_output(['git', 'show', 'd4c6c2a9e7796393407c04cbcd91c28515fe8394:' + resolver_file], cwd=args.repo, text=True)
normalize_sql = lambda text: ' '.join(re.search(r'SELECT TOP 1 RPT_MST_KEY.*?ORDER BY RPT_MST_KEY', text, re.S).group().split())
checks = {
    'no_semantic_errors': not raw['diagnostics'] and all(p['compilationErrors'] == 0 for p in raw['projects']),
    'cross_role_public_helper_removed': not any(t['id'] == prefix + 'PipelineStages' for t in raw['types']),
    'rules_do_not_construct_target_rows': not any(methods[m]['type'] == target_row and methods[m]['kind'] == 'Constructor' for m in rules),
    'shape_constructs_target_rows': any(methods[m]['type'] == target_row and methods[m]['kind'] == 'Constructor' for m in shape),
    'shape_has_no_count_parsing': not any(methods[m]['name'] in ('ParseCount', 'ParseOptionalCount', 'EnsureTotalMatches') for m in shape),
    'resolver_uses_query_service': any(m['type'] == 'IPWeb.AccountingImport.Cli.Queries.IStatForeignStudentStatisticsReportMasterQueryService' for m in resolver_calls),
    'resolver_does_not_execute_dapper': not any(m['type'] == 'Dapper.SqlMapper' for m in resolver_calls),
    'report_master_sql_matches_previous_predicate': normalize_sql(old) == normalize_sql((args.repo / query_file).read_text()),
}
files = [resolver_file, query_file, 'src/cli/src/IPWeb.AccountingImport.Cli/Student/StatForeignStudentStatisticsPipelineStages.cs',
         'src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StatForeignStudentStatisticsCommand.cs',
         'src/cli/src/IPWeb.AccountingImport.Cli/Student/StatForeignStudentStatisticsSeedPipeline.cs']
result = {'engine': raw['engine'], 'roslynVersion': raw['roslynVersion'], 'checks': checks,
          'verdict': 'PASS' if all(checks.values()) else 'FAIL',
          'sourceSha256': {f: hashlib.sha256((args.repo / f).read_bytes()).hexdigest() for f in files},
          'scope': 'resolved call/constructor graph and SQL parity; runtime shape and fail-stop verified by tests'}
args.output.write_text(json.dumps(result, ensure_ascii=False, indent=2) + '\n')
print(json.dumps(result['checks']))
raise SystemExit(0 if all(checks.values()) else 1)
