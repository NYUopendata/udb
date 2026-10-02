"""Compare Roslyn operation graphs against the existing seven-role Seed design.

Facts are extracted from resolved symbols. Binding edges describe configured
runtime dispatch, not ordinary C# calls. A found executor path is not proof that
all runtime branches obey the design. Lambda/delegate/interface effects remain
explicitly uncertain rather than fabricated as direct calls.
"""
import argparse
import collections
import csv
import json
from pathlib import Path

ROLES = ['ReadSource', 'Validate', 'ApplyBusinessRules', 'ShapeTarget', 'PrepareWrite', 'Commit', 'ProjectResult']
INTERFACES = ['IReadSourceStage<TRequest,TSourceBatch>', 'IValidateStage<TSourceBatch,TValidatedBatch>', 'IApplyBusinessRulesStage<TValidatedBatch,TRuledBatch>', 'IShapeTargetStage<TRuledBatch,TShapedBatch>', 'IPrepareWriteStage<TShapedBatch,TWritePlan>', 'ICommitStage<TWritePlan,TCommitReceipt>', 'IProjectResultStage<TCommitReceipt,TResponse>']


def analyze(raw):
    methods = {m['id']: m for m in raw['methods']}
    types = {t['id']: t for t in raw['types']}
    adjacent = collections.defaultdict(list)
    for edge in raw['calls']:
        if edge['kind'] == 'call' and not edge['deferred']:
            adjacent[edge['source']].append(edge)
    definitions = collections.defaultdict(list)
    for binding in raw['stageBindings']:
        definitions[binding['pipelineType']].append(binding)
    for bindings in definitions.values():
        bindings.sort(key=lambda b: (b['file'], b['line']))

    def walk(start):
        paths = {start: []}
        queue = collections.deque([start])
        while queue:
            source = queue.popleft()
            for edge in adjacent[source]:
                if edge['target'] in paths:
                    continue
                paths[edge['target']] = paths[source] + [edge]
                if methods.get(edge['target'], {}).get('hasBody'):
                    queue.append(edge['target'])
        return paths

    roots = [m for m in methods.values() if types.get(m['type'], {}).get('isImporter') and m['name'] == 'Import' and m['public'] and m['hasBody']]
    rows = []
    findings = []
    for root in sorted(roots, key=lambda m: m['type']):
        paths = walk(root['id'])
        executors = [target for target in paths if methods.get(target, {}).get('type') == 'Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor' and methods[target]['name'] == 'Execute']
        wired = {methods[e['target']]['type'] for e in raw['calls'] if e['kind'] == 'construct' and methods.get(e['source'], {}).get('type') == root['type'] and methods[e['target']]['type'] in definitions}
        if not wired:
            wired = {pipeline for pipeline, bindings in definitions.items() if bindings and bindings[0]['inputType'] == (root['parameters'][0] if root['parameters'] else None)}
        expected = sorted(wired)
        relevant_bindings = [b for pipeline in expected for b in definitions[pipeline]]
        active_pipeline_types = sorted({methods[target]['type'] for target in paths if methods.get(target, {}).get('type') in definitions})
        role_helpers = collections.defaultdict(set)
        for binding in relevant_bindings:
            public_execute = [m for m in methods.values() if m['type'] == binding['stageType'] and m['name'] == 'Execute' and m['public'] and m['hasBody']]
            for method in public_execute:
                for edge in adjacent[method['id']]:
                    target = methods[edge['target']]
                    if not target['stageRole'] and (target['type'] in types or target['hasBody']):
                        role_helpers[target['id']].add(binding['role'])
        bypasses = []
        importer_calls = [e for e in raw['calls'] if e['kind'] == 'call' and not e['deferred'] and e['source'] in paths and methods.get(e['source'], {}).get('type') == root['type']]
        for edge in importer_calls:
            if edge['target'] in role_helpers:
                target = methods[edge['target']]
                bypasses.append({'roles': sorted(role_helpers[edge['target']], key=ROLES.index), 'target': edge['target'], 'static': target['isStatic'], 'interface': target['isInterface'], 'file': edge['file'], 'line': edge['line'], 'path': paths[edge['source']] + [edge]})
        bypasses.sort(key=lambda b: (b['file'], b['line']))
        commit_bypasses = [b for b in bypasses if 'Commit' in b['roles'] and methods[b['target']]['isInterface']]
        trace_edges = [e for e in raw['calls'] if e['kind'] == 'construct' and e['source'] in paths and methods.get(e['source'], {}).get('type') == root['type'] and methods[e['target']]['type'].endswith('StageTrace')]
        rules = []
        def finding(rule, description, evidence):
            rules.append(rule)
            findings.append({'rule': rule, 'importer': root['type'], 'entryMethod': root['id'], 'description': description, 'evidence': evidence})
        if not executors:
            finding('DRIFT01', '公共 Import 的可解析呼叫路徑未進入 Seed executor。', [{'file': root['file'], 'line': root['line'], 'method': root['id']}])
        if bypasses:
            finding('DRIFT02', 'Importer 直接呼叫由既有 stage 承載的處理方法，繞過 stage 介面與 Seed 編排；static helper 只是其中一種路徑。', bypasses)
        if commit_bypasses:
            finding('DRIFT03', 'Importer 直接呼叫 persistence port 的 Commit，提交控制沒有經過 Seed Commit stage。', commit_bypasses)
        inactive = [pipeline for pipeline in expected if pipeline not in active_pipeline_types]
        if inactive:
            finding('DRIFT04', '存在與入口 request 相符的七階段定義，但公共 Import 的可解析路徑未使用；不能以定義存在認定架構一致。', [{'pipeline': pipeline, 'bindings': definitions[pipeline]} for pipeline in inactive])
        if trace_edges and not executors:
            finding('DRIFT05', 'Importer 手動建立成功 stage trace，公共 trace 不能證明 Seed 曾執行。', trace_edges)
        rows.append({'importer': root['type'], 'entryMethod': root['id'], 'file': root['file'], 'line': root['line'], 'expectedPipelines': expected, 'candidateMapping': 'constructor-wiring' if active_pipeline_types or len(expected) == 1 and any(e['kind'] == 'construct' and methods.get(e['source'], {}).get('type') == root['type'] and methods[e['target']]['type'] in expected for e in raw['calls']) else 'request-type-match', 'executorPathFound': bool(executors), 'executorPaths': [paths[e] for e in executors], 'activePipelineTypes': active_pipeline_types, 'configuredRoleCount': len(relevant_bindings), 'resolvedExecutorDefinitions': [paths[e][-1].get('definitionArgument') for e in executors], 'roles': [b['role'] for b in relevant_bindings], 'roleBindings': relevant_bindings, 'directRoleBypasses': bypasses, 'manualTraceSites': trace_edges, 'rules': rules})
    return {'importerCount': len(rows), 'executorPathCount': sum(r['executorPathFound'] for r in rows), 'configuredDefinitions': len(definitions), 'configuredRoleBindings': len(raw['stageBindings']), 'flaggedImporterCount': sum(bool(r['rules']) for r in rows), 'definitionChecks': [{'pipeline': pipeline, 'sevenRolesInOrder': [b['role'] for b in bindings] == ROLES, 'typedTransitionsMatch': all(a['outputType'] == b['inputType'] for a,b in zip(bindings,bindings[1:])), 'bindings': bindings} for pipeline,bindings in sorted(definitions.items())], 'importers': rows, 'findings': findings}


def compact(raw):
    types = raw['types']
    method_nodes = [{k: v for k, v in m.items() if k != 'signature'} for m in raw['methods']]
    known = {m['id'] for m in method_nodes}
    for source in sorted({e['source'] for e in raw['calls']} - known):
        site = next(e for e in raw['calls'] if e['source'] == source)
        method_nodes.append({'id': source, 'kind': 'Initializer', 'file': site['file'], 'line': site['line'], 'hasBody': False})
    files = sorted({t['file'] for t in types} | {m['file'] for m in method_nodes if m.get('file')} | {e['file'] for e in raw['calls']})
    files_index = {f: i for i, f in enumerate(files)}
    node_index = {m['id']: i for i, m in enumerate(method_nodes)}
    for t in types:
        t['file'] = files_index[t['file']]
    for m in method_nodes:
        if m.get('file'):
            m['file'] = files_index[m['file']]
    return {'schemaVersion': 1, 'engine': raw['engine'], 'roslynVersion': raw['roslynVersion'], 'projects': raw['projects'], 'files': files, 'types': types, 'methods': method_nodes, 'edgeColumns': ['sourceMethodIndex', 'targetMethodIndex', 'kind', 'fileIndex', 'line', 'deferred', 'receiverType', 'stageTraceLabel', 'definitionArgument'], 'calls': [[node_index[e['source']], node_index[e['target']], e['kind'], files_index[e['file']], e['line'], e['deferred'], e.get('receiverType'), e.get('stageTraceLabel'), e.get('definitionArgument')] for e in raw['calls']], 'stageBindings': raw['stageBindings'], 'diagnostics': raw['diagnostics']}


def mermaid_expected():
    labels = ['ReadSource<br/>來源集合 batch', 'Validate<br/>已驗證的多形式 batch', 'ApplyBusinessRules<br/>以介面組合不同情境物件', 'ShapeTarget<br/>同一目標 schema 的 batch', 'PrepareWrite<br/>完整 write plan', 'Commit<br/>一次交易提交', 'ProjectResult<br/>投影 outcome']
    lines = ['flowchart TD', '    entry[Public Importer.Import] --> executor[Seed TrackedPipelineExecutor]', '    subgraph pipeline[七階段：由 Seed definition 與 executor 管理]']
    lines.extend(f'        r{i}["{label}"]' for i, label in enumerate(labels))
    lines.append('        ' + ' --> '.join(f'r{i}' for i in range(7)))
    lines += ['    end', '    executor --> r0', '    r2 -.組合／分派.-> h1[國別規則物件]', '    r2 -.組合／分派.-> h2[年級規則物件]', '    r2 -.組合／分派.-> h3[畢業規則物件]', '    r6 --> outcome[CLI outcome]', '    classDef seed fill:#e6f4ea,stroke:#188038;', '    class executor,r0,r1,r2,r3,r4,r5,r6 seed;']
    return '\n'.join(lines)


def mermaid_actual(row, raw, control=False):
    methods = {m['id']: m for m in raw['methods']}
    lines = ['flowchart TD', f'    entry["{row["importer"].split(".")[-1]}.Import"]']
    if row['executorPathFound']:
        path = row['executorPaths'][0]
        previous = 'entry'
        for i, edge in enumerate(path):
            method = methods[edge['target']]
            node = f'p{i}'
            lines.append(f'    {node}["{method["type"].split(".")[-1]}.{method["name"]}"]')
            lines.append(f'    {previous} -->|resolved call L{edge["line"]}| {node}')
            previous = node
        lines += ['    subgraph configured[Roslyn 取得的 definition bindings；不是一般直接方法呼叫]']
        for i, binding in enumerate(row['roleBindings']):
            lines.append(f'        s{i}["{binding["role"]}<br/>{binding["stageType"].split(".")[-1]}"]')
        if row['roleBindings']:
            lines.append('        ' + ' -.binding order.-> '.join(f's{i}' for i in range(len(row['roleBindings']))))
        lines += ['    end', f'    {previous} -.由 Seed 依 definition dispatch.-> s0']
        for i, binding in enumerate(row['roleBindings']):
            owners = {m['id'] for m in raw['methods'] if m['type'] == binding['stageType'] and m['name'] == 'Execute' and m['public']}
            helper_edges = [e for e in raw['calls'] if e['kind'] == 'call' and e['source'] in owners and methods[e['target']]['isStatic'] and methods[e['target']]['hasBody'] and not methods[e['target']]['stageRole']]
            if helper_edges:
                edge = helper_edges[0]
                helper = methods[edge['target']]
                lines.append(f'    h{i}["{helper["type"].split(".")[-1]}.{helper["name"]}<br/>static helper，由 stage 呼叫"]')
                lines.append(f'    s{i} -->|resolved call L{edge["line"]}| h{i}')
        lines += ['    classDef seed fill:#e6f4ea,stroke:#188038;', f'    class {previous} seed;']
    else:
        lines += ['    entry --> loop[選擇 sheets／foreach／合併 allRows：importer 自行控制]']
        for i, bypass in enumerate(row['directRoleBypasses']):
            target = methods[bypass['target']]
            label = target['type'].split('.')[-1] + '.' + target['name']
            suffix = 'static helper' if bypass['static'] else 'interface port' if bypass['interface'] else 'instance method'
            lines.append(f'    b{i}["{label}<br/>{suffix}；L{bypass["line"]}<br/>繞過 {" / ".join(bypass["roles"])} stage"]')
            lines.append(f'    loop --> b{i}')
        lines += ['    loop --> traces[手動建立 StageTrace／outcome]', '    subgraph unused[存在但公共入口未使用的 Seed definition]']
        for i, binding in enumerate(row['roleBindings']):
            lines.append(f'        s{i}["{binding["role"]}<br/>{binding["stageType"].split(".")[-1]}"]')
        if row['roleBindings']:
            lines.append('        ' + ' -.binding order.-> '.join(f's{i}' for i in range(len(row['roleBindings']))))
        lines += ['    end', '    classDef bypass fill:#fce8e6,stroke:#c5221f;', '    classDef unused fill:#f1f3f4,stroke:#80868b,stroke-dasharray:5 5;', '    class entry,loop,traces,' + ','.join(f'b{i}' for i in range(len(row['directRoleBypasses']))) + ' bypass;', '    class ' + ','.join(f's{i}' for i in range(len(row['roleBindings']))) + ' unused;']
    return '\n'.join(lines)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--student', required=True)
    parser.add_argument('--main', required=True)
    parser.add_argument('--output', required=True)
    args = parser.parse_args()
    out = Path(args.output)
    out.mkdir(parents=True, exist_ok=True)
    raw = {label: json.loads(Path(path).read_text()) for label, path in [('student', args.student), ('main', args.main)]}
    result = {label: analyze(graph) for label, graph in raw.items()}
    expected = {'schemaVersion': 1, 'authority': ['User clarified seven-role composable Seed design', 'infrastructure-seed-pipeline-migration-sop.md direct-stage rules', 'infrastructure-seed-adoption-plan.md runtime contract', 'Infrastructure.Seed/Contract 3.2.0 actual referenced API'], 'roles': [{'order': i + 1, 'role': role, 'interface': interface} for i, (role, interface) in enumerate(zip(ROLES, INTERFACES))], 'invariants': ['Public importer delegates workflow execution to Seed', 'Role order and fail-stop/status are owned by Seed', 'Generic stage inputs/outputs may carry multi-source batches', 'Format handlers can be composed through interfaces inside role implementations', 'Helpers are allowed within stage implementations; they do not replace Seed orchestration', 'Multi-sheet results form one write plan and one transaction for this report'], 'edgeKinds': {'resolved-call': 'Roslyn IInvocationOperation; conditional branches not distinguished', 'delegate-binding': 'method passed as delegate, not proof of invocation', 'definition-binding': 'Roslyn-resolved Seed generic builder binding, executor dispatch inferred from Seed contract'}}
    (out / 'expected-design.json').write_text(json.dumps(expected, ensure_ascii=False, indent=2) + '\n')
    (out / 'comparison.json').write_text(json.dumps(result, ensure_ascii=False, indent=2) + '\n')
    with (out / 'importer-comparison.csv').open('w', newline='') as f:
        writer = csv.writer(f)
        writer.writerow(['snapshot', 'importer', 'configured_roles', 'seed_executor_path_found', 'active_pipelines', 'audit_rules', 'file', 'line'])
        for label, comparison in result.items():
            for row in comparison['importers']:
                writer.writerow([label, row['importer'], row['configuredRoleCount'], row['executorPathFound'], ';'.join(row['activePipelineTypes']), ';'.join(row['rules']), row['file'], row['line']])
    expected_diagram = mermaid_expected()
    (out / 'expected.mmd').write_text(expected_diagram + '\n')
    diagram_rows = []
    foreign = next(row for row in result['student']['importers'] if row['importer'].endswith('.StatForeignStudentStatisticsImporter'))
    cash = next(row for row in result['student']['importers'] if row['importer'].endswith('.CashFlowsImporter'))
    actual_diagram = mermaid_actual(foreign, raw['student'])
    control_diagram = mermaid_actual(cash, raw['student'], True)
    (out / 'foreign-actual.mmd').write_text(actual_diagram + '\n')
    (out / 'cash-flows-control.mmd').write_text(control_diagram + '\n')
    (out / 'architecture-diagrams.md').write_text('# 七階段 Seed：預期、實際與對照\n\n## 預期設計\n\n七個 role 固定，generic batch / 情境實作可組合；由 Seed 執行。\n\n```mermaid\n' + expected_diagram + '\n```\n\n## 境外學生：實際路徑\n\n實線是 resolved call；灰色區是有定義但未接上公共入口的七階段。紅色線路表示 importer 取代了階段編排。箭頭分支表示呼叫關係，不表示同時執行；目前 importer 依來源行號按順序呼叫，並自行迴圈與合併。\n\n```mermaid\n' + actual_diagram + '\n```\n\n## 會計 CashFlows：對照路徑\n\n實線為 source-level resolved call，虛線為 definition binding / Seed 契約 dispatch。這個對照證明 checker 能區分 delegation 與 helper 旁路，並非完整業務驗收。\n\n```mermaid\n' + control_diagram + '\n```\n')
    for label, graph in raw.items():
        (out / (label + '-method-graph.json')).write_text(json.dumps(compact(graph), ensure_ascii=False, separators=(',', ':')) + '\n')
    print(json.dumps({label: {key: comparison[key] for key in ['importerCount', 'executorPathCount', 'configuredDefinitions', 'configuredRoleBindings', 'flaggedImporterCount']} for label, comparison in result.items()}))


if __name__ == '__main__':
    main()
