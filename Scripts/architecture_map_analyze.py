#!/usr/bin/env python3
import os
import re
import collections
from datetime import datetime


ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
MAP_DIR = os.path.join(ROOT, 'Docs', 'Architecture', 'map')

COMPONENT_ROOTS = [
    'slnOpenInfo',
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

SYSTEM_WEB_USINGS = {
    'System.Web',
    'System.Web.Mvc',
    'System.Web.Routing',
    'System.Web.Helpers',
    'Microsoft.Owin',
    'Microsoft.AspNet.Identity',
}

EF_USING_PREFIXES = (
    'System.Data.Entity',
    'EntityFramework',
)


def read_lines(path):
    with open(path, encoding='utf-8', errors='ignore') as f:
        return [l.rstrip('\n') for l in f]


def parse_cs_md(path):
    lines = read_lines(path)
    original_path = None
    sections = collections.defaultdict(list)
    current = None
    for line in lines:
        if line.startswith('原始路徑:'):
            original_path = line.split(':', 1)[1].strip()
        elif line.startswith('## '):
            current = line[3:].strip()
        elif current and line.startswith('- '):
            sections[current].append(line[2:].strip())
    return original_path, sections


def component_from_path(path):
    for root in sorted(COMPONENT_ROOTS, key=len, reverse=True):
        if path.startswith(root + os.sep) or path == root:
            return root
    return path.split(os.sep)[0] if path else 'unknown'


def build_namespace_map(file_entries):
    ns_map = {}
    for entry in file_entries:
        for ns in entry['namespaces']:
            ns_map[ns] = entry['component']
    return ns_map


def map_using_to_component(using, ns_map):
    best = None
    best_len = -1
    for ns in ns_map:
        if using == ns or using.startswith(ns + '.'):
            if len(ns) > best_len:
                best = ns
                best_len = len(ns)
    if best:
        return ns_map[best]
    return None


def analyze():
    cs_md_files = [os.path.join(MAP_DIR, f) for f in os.listdir(MAP_DIR) if f.endswith('.cs.md')]
    file_entries = []
    for path in cs_md_files:
        original_path, sections = parse_cs_md(path)
        if not original_path:
            continue
        component = component_from_path(original_path)
        file_entries.append({
            'path': path,
            'original_path': original_path,
            'component': component,
            'usings': sections.get('參考', []),
            'namespaces': sections.get('命名空間', []),
            'types': sections.get('類別與繼承', []),
        })

    ns_map = build_namespace_map(file_entries)

    component_stats = collections.defaultdict(lambda: {
        'files': 0,
        'types': 0,
        'usings': 0,
        'system_web': 0,
        'ef': 0,
    })
    edge_weights = collections.Counter()

    for entry in file_entries:
        comp = entry['component']
        component_stats[comp]['files'] += 1
        component_stats[comp]['types'] += len(entry['types'])
        component_stats[comp]['usings'] += len(entry['usings'])
        for u in entry['usings']:
            if u in SYSTEM_WEB_USINGS or any(u.startswith(p) for p in SYSTEM_WEB_USINGS):
                component_stats[comp]['system_web'] += 1
            if any(u.startswith(p) for p in EF_USING_PREFIXES):
                component_stats[comp]['ef'] += 1
            target = map_using_to_component(u, ns_map)
            if target and target != comp:
                edge_weights[(comp, target)] += 1

    in_deg = collections.Counter()
    out_deg = collections.Counter()
    for (src, dst), w in edge_weights.items():
        out_deg[src] += w
        in_deg[dst] += w

    risk_scores = {}
    for comp, stats in component_stats.items():
        score = (
            stats['system_web'] * 3 +
            stats['ef'] * 2 +
            in_deg.get(comp, 0) +
            out_deg.get(comp, 0)
        )
        risk_scores[comp] = score

    return {
        'component_stats': component_stats,
        'edge_weights': edge_weights,
        'in_deg': in_deg,
        'out_deg': out_deg,
        'risk_scores': risk_scores,
    }


def write_heatmap(result):
    path = os.path.join(MAP_DIR, 'architecture_dependency_heatmap.md')
    edges = result['edge_weights'].most_common(40)
    lines = []
    lines.append('# 依賴熱點清單（Top 40）')
    lines.append('')
    lines.append(f'產出時間: {datetime.now().isoformat(timespec="seconds")}')
    lines.append('')
    lines.append('| 來源元件 | 目標元件 | 依賴次數 |')
    lines.append('| --- | --- | --- |')
    for (src, dst), w in edges:
        lines.append(f'| {src} | {dst} | {w} |')
    lines.append('')
    with open(path, 'w', encoding='utf-8') as f:
        f.write('\n'.join(lines))


def write_migration_inventory(result):
    path = os.path.join(MAP_DIR, 'migration_inventory.md')
    stats = result['component_stats']
    in_deg = result['in_deg']
    out_deg = result['out_deg']
    risk = result['risk_scores']
    milestones = build_milestone_map(result)
    lines = []
    lines.append('# 遷移清單（in-scope 全量）')
    lines.append('')
    lines.append(f'產出時間: {datetime.now().isoformat(timespec="seconds")}')
    lines.append('')
    lines.append('| 元件 | 檔案數 | 類別數 | 依賴輸入 | 依賴輸出 | Web耦合 | EF耦合 | 風險分數 | 優先序 | 依賴備註 | DoD驗收 | GKE部署 | 可觀測性 | Runbook/演練 | 可審計 | Tag/PR/部署證據 | 里程碑 | Legacy基線 | 降載/下線證據 | 驗收狀態 |')
    lines.append('| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |')
    for comp in sorted(stats.keys()):
        files = stats[comp]['files']
        types = stats[comp]['types']
        indep = in_deg.get(comp, 0)
        outdep = out_deg.get(comp, 0)
        web = stats[comp]['system_web']
        ef = stats[comp]['ef']
        score = risk[comp]
        priority = 'P1' if score > 500 else 'P2' if score > 200 else 'P3'
        note = '高耦合' if indep + outdep > 300 else '中耦合' if indep + outdep > 100 else '低耦合'
        milestone = milestones.get(comp, 'Phase-TBD')
        lines.append(
            f'| {comp} | {files} | {types} | {indep} | {outdep} | {web} | {ef} | {score} | {priority} | {note} |'
            f' 未完成 | 未完成 | 未完成 | 未完成 | 未完成 | 待補 | {milestone} | 待補 | 待補 | 未驗收 |'
        )
    lines.append('')
    lines.append('驗收狀態說明：依 DoD 條件（GKE/可觀測性/可操作性/可審計）標註完成。')
    lines.append('')
    with open(path, 'w', encoding='utf-8') as f:
        f.write('\n'.join(lines))


def write_candidates(result):
    path = os.path.join(MAP_DIR, 'migration_candidates.md')
    stats = result['component_stats']
    in_deg = result['in_deg']
    out_deg = result['out_deg']
    risk = result['risk_scores']
    lines = []
    lines.append('# 可切割模組與候選清單')
    lines.append('')
    lines.append(f'產出時間: {datetime.now().isoformat(timespec="seconds")}')
    lines.append('')
    lines.append('## 可切割模組（低耦合優先）')
    lines.append('| 元件 | 依賴輸入 | 依賴輸出 | 風險分數 | 建議原因 |')
    lines.append('| --- | --- | --- | --- | --- |')
    candidates = []
    for comp in stats:
        indep = in_deg.get(comp, 0)
        outdep = out_deg.get(comp, 0)
        score = risk[comp]
        if indep + outdep <= 120:
            candidates.append((comp, indep, outdep, score))
    for comp, indep, outdep, score in sorted(candidates, key=lambda x: x[3])[:15]:
        reason = '低耦合、可先拆'
        lines.append(f'| {comp} | {indep} | {outdep} | {score} | {reason} |')
    lines.append('')
    lines.append('## 高風險候選（需設計優先）')
    lines.append('| 元件 | 依賴輸入 | 依賴輸出 | 風險分數 | 主要風險 |')
    lines.append('| --- | --- | --- | --- | --- |')
    high_risk = sorted(((c, in_deg.get(c, 0), out_deg.get(c, 0), risk[c]) for c in stats), key=lambda x: x[3], reverse=True)[:10]
    for comp, indep, outdep, score in high_risk:
        risk_note = '耦合高/依賴多'
        lines.append(f'| {comp} | {indep} | {outdep} | {score} | {risk_note} |')
    lines.append('')
    with open(path, 'w', encoding='utf-8') as f:
        f.write('\n'.join(lines))


def write_roadmap(result):
    path = os.path.join(MAP_DIR, 'migration_roadmap.md')
    lines = []
    lines.append('# .NET Core 遷移路線圖（Draft）')
    lines.append('')
    lines.append('## 目標與 DoD 對齊')
    lines.append('- 目標環境：GCP GKE（Kubernetes）')
    lines.append('- DoD：GKE 部署、可觀測性、可操作性、可審計')
    lines.append('')
    lines.append('## 分階段路線圖')
    lines.append('### Phase 0：可觀測性與平台基座')
    lines.append('- 建立 GKE 命名空間、基礎 CI/CD 與部署紀錄')
    lines.append('- 統一日誌、指標、追蹤與告警規則（對齊 KR2-1/2-3 口徑）')
    lines.append('- Runbook 與回滾演練流程定版')
    lines.append('')
    lines.append('### Phase 1：低耦合模組先行（Read-only/Report 類）')
    lines.append('- 選擇低耦合元件，建立第一批 .NET Core 服務')
    lines.append('- 以 Strangler 方式導入流量切換與回退機制')
    lines.append('')
    lines.append('### Phase 2：核心查詢與 API 現代化')
    lines.append('- 將高價值查詢流程與 API 逐步替換')
    lines.append('- 併行舊系統雙讀校驗，建立數據一致性報表')
    lines.append('')
    lines.append('### Phase 3：寫入流程與交易鏈路')
    lines.append('- 針對寫入與交易流程制定雙寫/補償策略')
    lines.append('- 寫入流程完成 DoD 驗收後再切換主路徑')
    lines.append('')
    lines.append('### Phase 4：舊系統降載與下線')
    lines.append('- 依 KR5-3 指標進行降載與下線追蹤')
    lines.append('- 完成成本/資源回收與可審計紀錄')
    lines.append('')
    with open(path, 'w', encoding='utf-8') as f:
        f.write('\n'.join(lines))


def build_milestone_map(result):
    stats = result['component_stats']
    risk = result['risk_scores']
    in_deg = result['in_deg']
    out_deg = result['out_deg']
    def candidate_phase(comp):
        total_dep = in_deg.get(comp, 0) + out_deg.get(comp, 0)
        score = risk.get(comp, 0)
        if comp in ('IP_Web.Domain.Common', 'IP_Web.Domain.ReportBase', 'IP_Web.Domain.ReportVerification', 'IP_Web.Domain.Evaluation'):
            return 'Phase 1'
        if total_dep <= 120 and score <= 150:
            return 'Phase 1'
        if total_dep <= 300 and score <= 450:
            return 'Phase 2'
        if comp == 'slnOpenInfo':
            return 'Phase 4'
        return 'Phase 3'

    milestones = {}
    for comp in stats.keys():
        milestones[comp] = candidate_phase(comp)
    return milestones


def write_milestones(result):
    path = os.path.join(MAP_DIR, 'migration_milestones.md')
    stats = result['component_stats']
    risk = result['risk_scores']
    in_deg = result['in_deg']
    out_deg = result['out_deg']
    milestones = build_milestone_map(result)

    lines = []
    lines.append('# 里程碑排程草案')
    lines.append('')
    lines.append(f'產出時間: {datetime.now().isoformat(timespec="seconds")}')
    lines.append('')
    lines.append('| 元件 | 建議階段 | 主要理由 | 前置條件 |')
    lines.append('| --- | --- | --- | --- |')
    for comp in sorted(stats.keys()):
        phase = milestones.get(comp, 'Phase-TBD')
        dep = in_deg.get(comp, 0) + out_deg.get(comp, 0)
        reason = '低耦合' if dep <= 120 else '中耦合' if dep <= 300 else '高耦合'
        prereq = '完成平台基座' if phase != 'Phase 1' else '可直接啟動'
        lines.append(f'| {comp} | {phase} | {reason} | {prereq} |')
    lines.append('')
    with open(path, 'w', encoding='utf-8') as f:
        f.write('\n'.join(lines))


def write_monthly_template():
    path = os.path.join(MAP_DIR, 'migration_monthly_report_template.md')
    lines = []
    lines.append('# 月度遷移報告模板')
    lines.append('')
    lines.append('## 本月摘要')
    lines.append('- 本月完成元件數：')
    lines.append('- 遷移完成率：')
    lines.append('- 主要風險與阻礙：')
    lines.append('')
    lines.append('## KR5-1 覆蓋率')
    lines.append('- planned_components / total_components_in_scope：')
    lines.append('- 覆蓋率：')
    lines.append('- 本月新增/調整元件：')
    lines.append('')
    lines.append('## KR5-2 完成率')
    lines.append('- done_components / planned_components：')
    lines.append('- 完成率：')
    lines.append('- 本月完成元件清單：')
    lines.append('')
    lines.append('## KR5-3 舊環境降載/下線')
    lines.append('- Decommission Rate 或 Legacy Workload Reduction：')
    lines.append('- 本月切換/回復紀錄：')
    lines.append('- 環境資源/成本摘要：')
    lines.append('')
    lines.append('## DoD 驗收狀態')
    lines.append('- GKE 部署：')
    lines.append('- 可觀測性（儀表板/告警）：')
    lines.append('- Runbook/演練：')
    lines.append('- 可審計（Tag/PR/部署紀錄）：')
    lines.append('')
    with open(path, 'w', encoding='utf-8') as f:
        f.write('\n'.join(lines))


def main():
    result = analyze()
    write_heatmap(result)
    write_migration_inventory(result)
    write_candidates(result)
    write_roadmap(result)
    write_milestones(result)
    write_monthly_template()


if __name__ == '__main__':
    main()
