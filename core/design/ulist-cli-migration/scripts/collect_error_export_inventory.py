"""Extract the checked-in WinForms report contract; no DB or business data access.

This is a deliberately narrow source extractor, not a general C# parser. Unknown
shapes fail rather than silently claiming complete coverage. --check detects drift.
"""
import argparse
import hashlib
import json
from pathlib import Path
import re

ROOT = Path(__file__).resolve().parents[4]
DEST = ROOT / 'core/design/ulist-cli-migration/evidence/error-export-inventory-i39.json'


def one(pattern, value):
    matches = list(re.finditer(pattern, value, re.S))
    if len(matches) != 1:
        raise ValueError('ExpectedOneSourceMatch:' + pattern)
    return matches[0]


def extract(root):
    folder = root / 'ImportExcel/Queries/ErrorExport'
    form_path = root / 'ImportExcel/Ulist/FrmUlistErrorExport.cs'
    query_path = folder / 'UlistErrorQueries.cs'
    form = form_path.read_text(encoding='utf-8-sig')
    queries = query_path.read_text(encoding='utf-8-sig')
    process = form.split('public bool ProcessSummary()', 1)[1].split('public void GenerateCompleteReport', 1)[0]
    internal = form.split('public void CreateInternalErrorReport', 1)[1].split('public void CreateErrorSheet', 1)[0]
    order = re.findall(r'"([^"]+)"', one(r'string\[\] ErrorReportList = \{(.*?)\};', process)[1])
    inner_order = re.findall(r'"([^"]+)"', one(r'string\[\] InternalErrorReportList = \{(.*?)\};', internal)[1])
    calls = dict(re.findall(r'case "([^"]+)":\s*(?:var \w+ = )?ulistQueries\.(\w+)\(', process + internal))
    # Internal call is nested inside CreateErrorSheet; record it explicitly from that case.
    for name, body in re.findall(r'case "([^"]+)":(.*?)break;', internal, re.S):
        calls[name] = one(r'ulistQueries\.(\w+)\(', body)[1]
    school_cases = re.findall(r'case "([^"]+)":', process)
    if len(order) != 16 or len(calls) != 16 or len(school_cases) != 11 or len(inner_order) != 5:
        raise ValueError('ReportBranchCountChanged')
    models = {}
    for path in sorted(folder.glob('*.cs')):
        text = path.read_text(encoding='utf-8-sig')
        if 'Headers =>' not in text and not re.search(r'Headers\s*=>', text):
            continue
        name = one(r'class (\w+)\s*:\s*AbstractErrorItem<', text)[1]
        headers = re.findall(r'"([^"]*)"', one(r'Headers\s*=>.*?\{(.*?)\}', text)[1])
        values = re.findall(r'yield return\s+(\w+)\s*;', text)
        models[name] = (path, headers, values)
    methods = {}
    for m in re.finditer(r'        public ([\w<>]+) (\w+)\(', queries):
        end = queries.find('\n        public ', m.end())
        methods[m[2]] = (m[1], queries[m.start():end if end != -1 else len(queries)], queries[:m.start()].count('\n') + 1)
    schema = json.loads((root / 'docker/ulist-import-mssql/full-schema-source.json').read_text())
    reports = []
    inputs = {form_path, query_path, folder / 'AbstractErrorItem.cs', folder / 'IErrorExport.cs'}
    for name in order:
        method = calls[name]
        model, body, line = methods[method]
        path, headers, values = models[model]
        if len(headers) != len(values):
            raise ValueError('ReportColumnWidthMismatch:' + model)
        inputs.add(path)
        sql = one(r'var sql = \$@"(.*?)";', body)[1]
        active_sql = re.sub(r'--[^\n]*', '', sql)
        tables = sorted(set(re.findall(r'\b(?:FROM|JOIN)\s+(\w+)', active_sql, re.I)))
        bindings = dict(re.findall(r'^\s+(\w+) = (.+?)(?:,)?\s*$', body, re.M))
        if any(prop not in bindings for prop in values):
            raise ValueError('ReportPropertyBindingMissing:' + method)
        labels = one(r'var sourceTableName = (.*?);', body)[1]
        reports.append(dict(sheet=name, group='internal' if name in inner_order else 'school_and_total',
                            method=method, method_line=line, model=model, model_path=str(path.relative_to(root)),
                            columns=[dict(position=i + 1, header=h, property=p, assignment=bindings[p])
                                     for i, (h, p) in enumerate(zip(headers, values))],
                            source_table_expression=labels, sql=sql, referenced_tables=tables,
                            missing_from_container_schema=[t for t in tables if t not in schema['tables']],
                            distinct=bool(re.search(r'\bSELECT\s+DISTINCT\b', active_sql, re.I)),
                            order_by=re.search(r'\bORDER BY\s+(.*)', active_sql, re.S | re.I)[1].strip()
                            if re.search(r'\bORDER BY\s+', active_sql, re.I) else None))
    dead_path, dead_headers, dead_values = models['CanNotImportDepartment']
    inputs.add(dead_path)
    return dict(schema_version='ulist.error-export-inventory.v1', evidence_kind='static_source_only',
                source_files=[dict(path=str(p.relative_to(root)), sha256=hashlib.sha256(p.read_bytes()).hexdigest())
                              for p in sorted(inputs)],
                hardcoded_year=114, hardcoded_section='FIRST', hardcoded_wrong_after='2025/11/06',
                declared_order=order, school_and_total_order=[s for s in order if s in school_cases],
                internal_order=inner_order, reports=reports,
                dormant=dict(model='CanNotImportDepartment', header_count=len(dead_headers), value_count=len(dead_values),
                             query='GetCanNotImportDepartment returns null; no output branch'),
                database_queried=False, output_equivalence_verified=False)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--check', action='store_true')
    args = parser.parse_args()
    data = extract(ROOT)
    rendered = json.dumps(data, ensure_ascii=False, indent=2) + '\n'
    if args.check:
        if not DEST.exists() or DEST.read_text() != rendered:
            raise SystemExit('ErrorExportInventoryDrift')
    else:
        DEST.write_text(rendered)
    print(json.dumps(dict(status='Matched' if args.check else 'Extracted', reports=len(data['reports']),
                          column_positions=sum(len(r['columns']) for r in data['reports']),
                          database_queried=False)))


if __name__ == '__main__':
    main()
