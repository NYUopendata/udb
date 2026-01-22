#!/usr/bin/env python3
import argparse
import os
import re
from collections import defaultdict


USING_RE = re.compile(r'^\s*using\s+([^;]+);')
NAMESPACE_RE = re.compile(r'^\s*namespace\s+([^\s{]+)')
TYPE_RE = re.compile(
    r'^\s*(public|internal|protected|private)?\s*'
    r'(abstract\s+|sealed\s+|static\s+)?'
    r'(class|interface|struct|enum)\s+(\w+)'
    r'(?:\s*:\s*([^{]+))?'
)
METHOD_HEAD_RE = re.compile(
    r'^\s*(public|internal|protected|private)\s+'
    r'((?:static|async|virtual|override|sealed|new)\s+)*'
    r'([^\s(]+(?:\s*<[^>]+>)?)\s+'
    r'(\w+)\s*\((.*)\)\s*$'
)
PROPERTY_INLINE_RE = re.compile(
    r'^\s*(public|internal|protected|private)\s+'
    r'((?:static|virtual|override|abstract|sealed|new)\s+)*'
    r'([^\s{]+(?:\s*<[^>]+>)?)\s+'
    r'(\w+)\s*\{'
)
PROPERTY_EXPR_RE = re.compile(
    r'^\s*(public|internal|protected|private)\s+'
    r'((?:static|virtual|override|abstract|sealed|new)\s+)*'
    r'([^\s{]+(?:\s*<[^>]+>)?)\s+'
    r'(\w+)\s*=>'
)
XML_SUMMARY_RE = re.compile(r'<summary>(.*?)</summary>', re.IGNORECASE)


def read_file(path):
    with open(path, 'r', encoding='utf-8', errors='ignore') as f:
        return f.read().splitlines()


def clean_summary(lines):
    text = ' '.join(l.strip().lstrip('/').strip() for l in lines)
    m = XML_SUMMARY_RE.search(text)
    if m:
        text = m.group(1)
    text = re.sub(r'<[^>]+>', '', text)
    text = re.sub(r'\s+', ' ', text).strip()
    if not text:
        return None
    return text[:30]


def extract_xml_summary(lines, idx):
    summary_lines = []
    i = idx - 1
    while i >= 0:
        line = lines[i].strip()
        if line.startswith('///'):
            summary_lines.append(line)
            i -= 1
            continue
        break
    if not summary_lines:
        return None
    summary_lines.reverse()
    return clean_summary(summary_lines)


def find_method_body(lines, token_idx, token):
    if token.startswith('=>'):
        expr = token
        k = token_idx + 1
        while ';' not in expr and k < len(lines):
            expr += ' ' + lines[k].strip()
            k += 1
        return [expr]
    if token.startswith(';'):
        return None

    brace_count = 0
    body_lines = []
    k = token_idx
    while k < len(lines):
        line = lines[k]
        brace_count += line.count('{')
        brace_count -= line.count('}')
        if k != token_idx:
            body_lines.append(line)
        if brace_count == 0 and k > token_idx:
            break
        k += 1
    return body_lines


def derive_method_summary(body_lines):
    if not body_lines:
        return None
    text = '\n'.join(body_lines)
    summary = []

    def add_once(item):
        if item not in summary:
            summary.append(item)

    if re.search(r'\b(Log|Logger|writeLog)\b', text):
        add_once('記錄日誌')
    if re.search(r'\b(Validate|IsValid|ModelState)\b', text):
        add_once('執行驗證')
    if re.search(r'\b(HttpClient|WebRequest|HttpWebRequest)\b', text):
        add_once('呼叫外部 API')
    if re.search(r'\b(Repository|DbContext|SaveChanges)\b', text):
        add_once('存取資料庫')
    if re.search(r'\b(Insert|Update|Delete|Add|Remove)\b', text):
        add_once('寫入資料')
    if re.search(r'\b(Select|Get|Find|Query|Where)\b', text):
        add_once('查詢資料')
    if re.search(r'\b(Service|AppService)\b', text):
        add_once('呼叫服務')
    if re.search(r'\breturn\s+Json\b', text):
        add_once('回傳 Json')
    if re.search(r'\breturn\s+(View|PartialView)\b', text):
        add_once('回傳畫面')
    if re.search(r'\bRedirectTo\b', text):
        add_once('導向其他頁面')
    if re.search(r'\b(File|FileResult)\b', text):
        add_once('回傳檔案')

    if not summary:
        return None
    return summary[:3]


def parse_cs(path):
    lines = read_file(path)
    usings = []
    namespaces = []
    types = []
    class_names = set()
    properties = []
    methods = []

    for line in lines:
        m = USING_RE.match(line)
        if m:
            usings.append(m.group(1).strip())
        m = NAMESPACE_RE.match(line)
        if m:
            namespaces.append(m.group(1).strip())
        m = TYPE_RE.match(line)
        if m:
            kind = m.group(3)
            name = m.group(4)
            bases = m.group(5)
            class_names.add(name)
            if bases:
                types.append(f'{kind} {name} : {bases.strip()}')
            else:
                types.append(f'{kind} {name}')

    for i, line in enumerate(lines):
        m = PROPERTY_EXPR_RE.match(line)
        if m:
            prop_type = m.group(3).strip()
            prop_name = m.group(4).strip()
            properties.append(f'{prop_name} : {prop_type}')
            continue
        m = PROPERTY_INLINE_RE.match(line)
        if m:
            prop_type = m.group(3).strip()
            prop_name = m.group(4).strip()
            properties.append(f'{prop_name} : {prop_type}')
            continue

        if re.search(r'\b(public|internal|protected|private)\b', line):
            sig_lines = [line.strip()]
            j = i
            while j + 1 < len(lines) and ')' not in sig_lines[-1]:
                j += 1
                sig_lines.append(lines[j].strip())
            if ')' not in sig_lines[-1]:
                continue
            signature = ' '.join(sig_lines)
            signature = re.sub(r'\s+', ' ', signature)
            m = METHOD_HEAD_RE.match(signature)
            if not m:
                continue
            return_type = m.group(3).strip()
            name = m.group(4).strip()
            if name in class_names:
                continue
            params = ' '.join(m.group(5).split())

            token_idx = j + 1
            token = ''
            if '=>' in signature:
                token_idx = j
                token = signature[signature.find('=>'):].strip()
            else:
                while token_idx < len(lines):
                    token_line = lines[token_idx].strip()
                    if not token_line or token_line.startswith('where'):
                        token_idx += 1
                        continue
                    token = token_line
                    break
            if token and not (token.startswith('{') or token.startswith('=>') or token.startswith(';')):
                continue

            summary = extract_xml_summary(lines, i)
            if not summary:
                body_lines = find_method_body(lines, token_idx, token) if token else None
                derived = derive_method_summary(body_lines)
                if derived:
                    summary = derived
                else:
                    summary = ['未提供註解']
            if isinstance(summary, str):
                summary = [summary]
            summary = [s[:30] for s in summary]
            methods.append({
                'signature': f'{name}({params}) : {return_type}',
                'summary': summary,
            })

    return {
        'usings': sorted(set(usings)),
        'namespaces': sorted(set(namespaces)),
        'types': types,
        'properties': properties,
        'methods': methods,
    }


LAYOUT_RE = re.compile(r'Layout\s*=\s*"([^"]+)"')
SECTION_DEF_RE = re.compile(r'@section\s+(\w+)\s*\{')
SECTION_RENDER_RE = re.compile(r'@RenderSection\(\s*"([^"]+)"')
PARTIAL_RE = re.compile(r'Partial(?:Async)?\(\s*"([^"]+)"')
RENDER_PARTIAL_RE = re.compile(r'RenderPartial(?:Async)?\(\s*"([^"]+)"')
ACTION_RE = re.compile(r'Html\.(?:Action|RenderAction)\(\s*"([^"]+)"')


def parse_cshtml(path):
    content = '\n'.join(read_file(path))
    layout = LAYOUT_RE.findall(content)
    sections_def = SECTION_DEF_RE.findall(content)
    sections_render = SECTION_RENDER_RE.findall(content)
    partials = PARTIAL_RE.findall(content)
    partials += RENDER_PARTIAL_RE.findall(content)
    partials += ACTION_RE.findall(content)
    return {
        'layout': layout,
        'sections_def': sections_def,
        'sections_render': sections_render,
        'partials': partials,
    }


def write_cs_md(out_path, src_path, data):
    lines = []
    lines.append(f'原始路徑: {src_path}')
    lines.append('')
    lines.append('## 參考')
    if data['usings']:
        lines.extend(f'- {u}' for u in data['usings'])
    else:
        lines.append('- 無')
    lines.append('')
    lines.append('## 命名空間')
    if data['namespaces']:
        lines.extend(f'- {n}' for n in data['namespaces'])
    else:
        lines.append('- 無')
    lines.append('')
    lines.append('## 類別與繼承')
    if data['types']:
        lines.extend(f'- {t}' for t in data['types'])
    else:
        lines.append('- 無')
    lines.append('')
    lines.append('## 屬性')
    if data['properties']:
        lines.extend(f'- {p}' for p in data['properties'])
    else:
        lines.append('- 無')
    lines.append('')
    lines.append('## 函式')
    if data['methods']:
        for m in data['methods']:
            lines.append(f'- {m["signature"]}')
            lines.append('  - 實作說明')
            for s in m['summary']:
                lines.append(f'  - {s}')
    else:
        lines.append('- 無')
    lines.append('')
    with open(out_path, 'w', encoding='utf-8') as f:
        f.write('\n'.join(lines))


def write_cshtml_md(out_path, src_path, data):
    lines = []
    lines.append(f'原始路徑: {src_path}')
    lines.append('')
    lines.append('## Layout')
    if data['layout']:
        lines.extend(f'- {l}' for l in sorted(set(data['layout'])))
    else:
        lines.append('- 未指定')
    lines.append('')
    lines.append('## Sections')
    if data['sections_def'] or data['sections_render']:
        if data['sections_def']:
            lines.append('- 定義')
            lines.extend(f'  - {s}' for s in sorted(set(data['sections_def'])))
        if data['sections_render']:
            lines.append('- 使用')
            lines.extend(f'  - {s}' for s in sorted(set(data['sections_render'])))
    else:
        lines.append('- 無')
    lines.append('')
    lines.append('## Partials')
    if data['partials']:
        lines.extend(f'- {p}' for p in sorted(set(data['partials'])))
    else:
        lines.append('- 無')
    lines.append('')
    lines.append('## 層級')
    layout_value = data['layout'][0] if data['layout'] else '未指定'
    lines.append(f'- Layout: {layout_value}')
    lines.append(f'- View: {os.path.basename(src_path)}')
    if data['partials']:
        lines.append('- Partials')
        lines.extend(f'  - {p}' for p in sorted(set(data['partials'])))
    else:
        lines.append('- Partials: 無')
    lines.append('')
    with open(out_path, 'w', encoding='utf-8') as f:
        f.write('\n'.join(lines))


def unique_out_name(out_dir, file_name, name_counts):
    base = file_name + '.md'
    if base not in name_counts:
        name_counts[base] = 1
        return os.path.join(out_dir, base)
    name_counts[base] += 1
    numbered = f'{file_name}_{name_counts[base]}.md'
    return os.path.join(out_dir, numbered)


def gather_files(root, pattern):
    matches = []
    for base, _, files in os.walk(root):
        for f in files:
            if f.endswith(pattern):
                matches.append(os.path.join(base, f))
    return matches


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--root', default='.')
    parser.add_argument('--out', default='Docs/Architecture/map')
    args = parser.parse_args()

    root = os.path.abspath(args.root)
    out_dir = os.path.join(root, args.out)
    os.makedirs(out_dir, exist_ok=True)

    name_counts = defaultdict(int)

    controllers = gather_files(os.path.join(root, 'slnOpenInfo', 'Controllers'), '.cs')
    controllers += gather_files(os.path.join(root, 'slnOpenInfo', 'Areas'), '.cs')
    controllers = [p for p in controllers if os.sep + 'Controllers' + os.sep in p]

    sln_cs = gather_files(os.path.join(root, 'slnOpenInfo'), '.cs')
    sln_non_controller = [p for p in sln_cs if p not in controllers]

    project_roots = [
        'Infrastructure.WebExtension',
        'Infrastructure',
        'IP_Web.DataAccess.Heip',
        'IP_Web.DataAccess.IP',
        'IP_Web.DataAccess.Repository',
        'IP_Web.Domain.Common',
        'IP_Web.Domain.Evaluation',
        'IP_Web.Domain.Finance',
        'IP_Web.Domain.ReportBase',
        'IP_Web.Domain.ReportVerification',
        'IP_Web.Domain.School',
        'IP_Web.Domain.Student',
        'IP_Web.Domain.System',
        'IP_Web.Domain.Teacher',
        'IP_Web.Domain',
        'IP_Web.Service.ReportBase',
        'IP_Web.Service.ReportVerification',
        'IP_Web.Service.Report',
        'IP_Web.Service.System',
        'Service/Research/IP_Web.Domain.Research',
    ]
    project_cs = []
    for pr in project_roots:
        project_cs += gather_files(os.path.join(root, pr), '.cs')

    cshtml_files = gather_files(os.path.join(root, 'slnOpenInfo'), '.cshtml')

    def process_cs(paths):
        for p in sorted(set(paths)):
            data = parse_cs(p)
            out_path = unique_out_name(out_dir, os.path.basename(p), name_counts)
            write_cs_md(out_path, os.path.relpath(p, root), data)

    def process_cshtml(paths):
        for p in sorted(set(paths)):
            data = parse_cshtml(p)
            out_path = unique_out_name(out_dir, os.path.basename(p), name_counts)
            write_cshtml_md(out_path, os.path.relpath(p, root), data)

    process_cs(controllers)
    process_cs(sln_non_controller)
    process_cs(project_cs)
    process_cshtml(cshtml_files)


if __name__ == '__main__':
    main()
