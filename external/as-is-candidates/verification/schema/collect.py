"""Static, scoped schema evidence. Run from repository root; no DB connection."""
from pathlib import Path
import importlib.util
import hashlib
import json
import re
import subprocess
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[4]
OUT = Path(__file__).resolve().parent
spec = importlib.util.spec_from_file_location('scan', ROOT / '.agents/skills/erd-maintain/scripts/scan_code_tables.py')
scanner = importlib.util.module_from_spec(spec)
spec.loader.exec_module(scanner)
files = []
for pattern in ['slnOpenInfo/Areas/Backend/Controllers/Verification/Qa*Controller.cs',
                'IP_Web.Service.ReportVerification/Qa*Service.cs',
                'IP_Web.Domain.ReportVerification/Qa*.cs']:
    files.extend(ROOT.glob(pattern))
files.append(ROOT / 'slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs')
refs = []
for p in sorted(set(files)):
    refs.extend(scanner.scan_file(str(p), str(ROOT)))
    # Supplement Db.TABLE.ToList and new ENTITY patterns missed by skill scanner.
    for n, line in enumerate(p.read_text(encoding='utf-8-sig').splitlines(), 1):
        if line.strip().startswith('//'):
            continue
        for token in sorted(set(re.findall(r'\b(?:QA_|SYS_|SBR_|SBRD_)[A-Z][A-Z0-9_]+\b', line))):
            refs.append({'table': token, 'file': str(p.relative_to(ROOT)), 'line': n,
                         'pattern': 'supplemental_identifier_candidate'})
edmx = ROOT / 'IP_Web.DataAccess.IP/IP.edmx'
ssdl = '{http://schemas.microsoft.com/ado/2009/11/edm/ssdl}'
entities = {e.attrib['Name']: e for e in ET.parse(edmx).iter(ssdl + 'EntityType')}
core = ['QA_OPENDATA_STAT_AUDIT_' + suffix for suffix in ['FORM', 'RESULT', 'SIGNATURE', 'NOTIFY']]
names = core + [n + '_LOG' for n in core] + ['SYS_B_FILE', 'SYS_B_PERIOD', 'SYS_B_USER',
    'SYS_B_USER_GROUP', 'SYS_B_USER_GROUP_MATCH', 'SBRD_UNIVERSITY_MTL',
    'SBR_REPORT_DISPLAY', 'SBR_REPORT_GROUP', 'SBR_REPORT_OPERATOR', 'SBR_REPORT_DISPLAY_CONTACT',
    'QA_OPENDATA_STAT_AUDIT_FORM_VIEW', 'QA_OPENDATA_STAT_FORM_CURRENT_STATUS']
result = {'status': 'candidate-static', 'live_db': 'NOT_RUN',
          'revision': subprocess.check_output(['git', 'rev-parse', 'HEAD'], cwd=ROOT, text=True).strip(),
          'excluded_controllers': ['QcTeacherExpertise', 'QcTExpertiseError', 'QcPublished', 'QcPublishedError'],
          'scope': 'selected direct sources plus manually identified view dependencies; not full transitive scan',
          'references': refs, 'objects': {}, 'source_hashes': {}}
for p in sorted(set(files + [edmx])):
    result['source_hashes'][str(p.relative_to(ROOT))] = hashlib.sha256(p.read_bytes()).hexdigest()
lines = ['# 靜態 Schema 欄位清冊', '', 'status: candidate；live DB: NOT_RUN。由 collect.py 產生。', '',
         '欄位取自 EF SSDL，只代表模型快照；DDL 為既有文件。View 的模型 Key 不代表 DB 有 PK。', '',
         'IN_USE 表示限定來源有引用；DEPENDENCY 表示人工走查 View 依賴；不得由此判定整個資料庫 UNUSED。', '']
for name in names:
    e = entities.get(name)
    obj = {'status': 'IN_USE' if any(x['table'] == name for x in refs) else 'DEPENDENCY',
           'pk_in_ssdl': [], 'columns': []}
    if e is not None:
        key = e.find(ssdl + 'Key')
        obj['pk_in_ssdl'] = [p.attrib['Name'] for p in key] if key is not None else []
        obj['columns'] = [p.attrib for p in e.findall(ssdl + 'Property')]
    docs = [p for family in ['tables', 'views'] if (p := ROOT / 'Docs/ERD/IP_114_PRODUCTION' / family / (name + '.md')).exists()]
    obj['ddl_documents'] = [str(p.relative_to(ROOT)) for p in docs]
    for p in docs:
        result['source_hashes'][str(p.relative_to(ROOT))] = hashlib.sha256(p.read_bytes()).hexdigest()
    result['objects'][name] = obj
    lines += [f'## {name}', '', f"- 範圍內狀態：{obj['status']}",
              f"- SSDL Key：{', '.join(obj['pk_in_ssdl']) or '未找到'}",
              '- DDL：' + ('、'.join(f'[{p.name}]({p})' for p in docs) or '既有 ERD 無此文件；需現行 DB 補齊'), '',
              '| 欄位 | 型別／長度 | Nullable | 生成方式 |', '|---|---|---|---|']
    for col in obj['columns']:
        lines.append(f"| {col['Name']} | {col['Type']} {col.get('MaxLength', '')} | {col.get('Nullable', 'true')} | {col.get('StoreGeneratedPattern', '未標示')} |")
    lines.append('')
(OUT / 'static-evidence.json').write_text(json.dumps(result, ensure_ascii=False, indent=2) + '\n')
(OUT / 'inventory.md').write_text('\n'.join(lines).rstrip('\n') + '\n')
print(f'{len(files)} scoped source files; {len(names)} objects; live DB NOT_RUN')
