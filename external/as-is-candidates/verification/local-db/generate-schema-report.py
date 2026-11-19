"""Render the guarded local verification schema as a self-contained HTML review report."""

from collections import defaultdict
from contextlib import closing
from datetime import datetime, timezone
import html
import importlib.util
from pathlib import Path
import sys

HERE = Path(__file__).resolve().parent
OUTPUT = HERE.parent / "implementation-evidence" / "WI-06-0010" / "schema-report.html"
sys.path.insert(0, str(HERE))
spec = importlib.util.spec_from_file_location("legacy_enhanced", HERE / "legacy-enhanced.py")
legacy = importlib.util.module_from_spec(spec)
spec.loader.exec_module(legacy)


def esc(value):
    return html.escape("" if value is None else str(value), quote=True)


def metadata(cursor):
    cursor.execute("""
        SELECT s.name,t.name,c.column_id,c.name,ty.name,c.max_length,c.precision,c.scale,
               c.is_nullable,c.is_identity,dc.definition
        FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id
        JOIN sys.columns c ON c.object_id=t.object_id
        JOIN sys.types ty ON ty.user_type_id=c.user_type_id
        LEFT JOIN sys.default_constraints dc ON dc.object_id=c.default_object_id
        WHERE s.name IN ('dbo','verification_ext')
        ORDER BY s.name,t.name,c.column_id
    """)
    columns = defaultdict(list)
    for row in cursor.fetchall():
        columns[(row[0], row[1])].append(row[2:])
    cursor.execute("""
        SELECT s.name,t.name,i.name,i.is_primary_key,i.is_unique,i.has_filter,i.filter_definition,
               ic.key_ordinal,c.name
        FROM sys.indexes i JOIN sys.tables t ON t.object_id=i.object_id
        JOIN sys.schemas s ON s.schema_id=t.schema_id
        JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id
        JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
        WHERE s.name IN ('dbo','verification_ext') AND i.is_unique=1 AND ic.key_ordinal>0
        ORDER BY s.name,t.name,i.name,ic.key_ordinal
    """)
    keys = defaultdict(lambda: defaultdict(lambda: {"columns": [], "pk": False, "filter": None}))
    for schema, table, name, is_pk, _, has_filter, filter_def, _, column in cursor.fetchall():
        key = keys[(schema, table)][name]
        key["columns"].append(column)
        key["pk"] = bool(is_pk)
        key["filter"] = filter_def if has_filter else None
    cursor.execute("""
        SELECT ps.name,pt.name,fk.name,rs.name,rt.name,pc.name,rc.name,
               fk.is_disabled,fk.is_not_trusted,fkc.constraint_column_id
        FROM sys.foreign_keys fk
        JOIN sys.tables pt ON pt.object_id=fk.parent_object_id
        JOIN sys.schemas ps ON ps.schema_id=pt.schema_id
        JOIN sys.tables rt ON rt.object_id=fk.referenced_object_id
        JOIN sys.schemas rs ON rs.schema_id=rt.schema_id
        JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id=fk.object_id
        JOIN sys.columns pc ON pc.object_id=pt.object_id AND pc.column_id=fkc.parent_column_id
        JOIN sys.columns rc ON rc.object_id=rt.object_id AND rc.column_id=fkc.referenced_column_id
        WHERE ps.name IN ('dbo','verification_ext')
        ORDER BY ps.name,pt.name,fk.name,fkc.constraint_column_id
    """)
    fks = defaultdict(lambda: {"from": [], "to": [], "disabled": False, "untrusted": False})
    for ps, pt, name, rs, rt, pc, rc, disabled, untrusted, _ in cursor.fetchall():
        fk = fks[(ps, pt, name, rs, rt)]
        fk["from"].append(pc)
        fk["to"].append(rc)
        fk["disabled"] = bool(disabled)
        fk["untrusted"] = bool(untrusted)
    return columns, keys, fks


def sql_type(row):
    _, name, typ, length, precision, scale, _, _, _ = row
    if typ in ("varchar", "char", "varbinary", "binary", "nvarchar", "nchar"):
        size = "MAX" if length == -1 else str(length // 2 if typ.startswith("n") else length)
        return f"{typ.upper()}({size})"
    if typ in ("decimal", "numeric"):
        return f"{typ.upper()}({precision},{scale})"
    if typ in ("datetime2", "datetimeoffset", "time"):
        return f"{typ.upper()}({scale})"
    return typ.upper()


def node(label, x, y, kind, details=""):
    color = "#d8e7ff" if kind == "legacy" else "#d8f2df"
    title = esc(label)
    subtitle = esc(details)
    return (f'<g><rect x="{x}" y="{y}" width="300" height="66" rx="8" fill="{color}" '
            f'stroke="#53718f"/><text x="{x+12}" y="{y+28}" class="node">{title}</text>'
            f'<text x="{x+12}" y="{y+49}" class="sub">{subtitle}</text></g>')


def diagram(show_applicability):
    # Small, reviewable capability map. Full physical keys are listed below.
    legacy_nodes = [
        ("SYS_B_PERIOD", "期別"),
        ("QA_OPENDATA_STAT_AUDIT_FORM", "表冊設定"),
        ("SBRD_UNIVERSITY_MTL", "學校參照"),
        ("QA_OPENDATA_STAT_AUDIT_RESULT", "學校檢核結果"),
        ("QA_OPENDATA_STAT_AUDIT_SIGNATURE", "核章主檔"),
        ("SYS_B_FILE", "檔案 metadata"),
    ]
    new_nodes = [
        ("PeriodBinding", "期別 ID 對照"),
        ("ReportBinding", "表冊 ID 對照"),
        ("SchoolBinding", "學校 ID 對照"),
        ("CheckCurrent", "當前檢核指標"),
        ("ResponseHistory", "檢核歷史"),
        ("StageWindow", "階段期程"),
        ("SchoolState", "學校要求版本"),
        ("QA_…_APPLICABILITY_REVISION", "適用集合版本"),
        ("QA_…_APPLICABILITY_MEMBER", "適用表冊成員"),
        ("AuditEvent", "操作稽核"),
        ("IdempotencyRecord", "冪等回執"),
    ]
    if not show_applicability:
        new_nodes = [item for item in new_nodes if "APPLICABILITY" not in item[0]]
    positions = {}
    svg = ['<svg viewBox="0 0 1100 1150" role="img" aria-label="資訊公開檢核表冊 ERD 關聯圖">',
           '<style>.node{font:600 13px sans-serif;fill:#14273b}.sub{font:12px sans-serif;fill:#38536a}'
           '.edge{fill:none;stroke:#61829a;stroke-width:1.6;stroke-dasharray:5 4}</style>',
           '<defs><marker id="arrow" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="6" '
           'markerHeight="6" orient="auto"><path d="M0 0 L10 5 L0 10 Z" fill="#61829a"/></marker></defs>']
    for idx, (name, description) in enumerate(legacy_nodes):
        positions[name] = (20, 80 + idx * 160)
    for idx, (name, description) in enumerate(new_nodes):
        positions[name] = (780, 35 + idx * 100)
    links = [
        ("SYS_B_PERIOD", "PeriodBinding"), ("QA_OPENDATA_STAT_AUDIT_FORM", "ReportBinding"),
        ("SBRD_UNIVERSITY_MTL", "SchoolBinding"),
        ("QA_OPENDATA_STAT_AUDIT_RESULT", "ResponseHistory"),
        ("PeriodBinding", "StageWindow"), ("SchoolBinding", "SchoolState"),
        ("ReportBinding", "CheckCurrent"), ("CheckCurrent", "ResponseHistory"),
        ("SchoolState", "QA_…_APPLICABILITY_REVISION"),
        ("CheckCurrent", "QA_…_APPLICABILITY_MEMBER"),
        ("QA_…_APPLICABILITY_REVISION", "QA_…_APPLICABILITY_MEMBER"),
    ]
    if not show_applicability:
        links = [(source, target) for source, target in links
                 if "APPLICABILITY" not in source and "APPLICABILITY" not in target]
    for source, target in links:
        x1, y1 = positions[source]
        x2, y2 = positions[target]
        if x1 == x2:
            x1 += 290; x2 += 290
        else:
            x1 += 300
        y1 += 33; y2 += 33
        mid = (x1 + x2) / 2
        svg.append(f'<path class="edge" marker-end="url(#arrow)" d="M{x1},{y1} C{mid},{y1} {mid},{y2} {x2},{y2}"/>')
    for name, description in legacy_nodes:
        x, y = positions[name]
        svg.append(node(name, x, y, "legacy", description))
    for name, description in new_nodes:
        x, y = positions[name]
        svg.append(node(name, x, y, "new", description))
    svg.append('</svg>')
    return ''.join(svg)


def render(columns, keys, fks):
    cards = []
    counts = defaultdict(int)
    for (schema, table), rows in columns.items():
        counts[schema] += 1
        anchor = f"{schema}-{table}"
        key_map = defaultdict(list)
        for name, key in keys[(schema, table)].items():
            for col in key["columns"]:
                key_map[col].append("PK" if key["pk"] else "UK")
        body = []
        for row in rows:
            _, name, _, _, _, _, nullable, identity, default = row
            body.append('<tr><td><code>' + esc(name) + '</code></td><td><code>' + esc(sql_type(row)) +
                        '</code></td><td>' + ('是' if nullable else '否') + '</td><td>' +
                        esc(', '.join(key_map[name])) + '</td><td>' + ('是' if identity else '') +
                        '</td><td><code>' + esc(default) + '</code></td></tr>')
        key_rows = []
        for name, key in keys[(schema, table)].items():
            filt = f" WHERE {esc(key['filter'])}" if key['filter'] else ""
            key_rows.append(f"<li><b>{'PK' if key['pk'] else 'UK'}</b> <code>{esc(name)}</code> "
                            f"({esc(', '.join(key['columns']))}){filt}</li>")
        cards.append(f'<section class="table-card" id="{esc(anchor)}" data-search="{esc(schema+" "+table+" "+" ".join(r[1] for r in rows))}">'
                     f'<h3><span class="badge {"legacy" if schema=="dbo" else "new"}">{"現有" if schema=="dbo" else "新增"}</span> '
                     f'<code>{esc(schema)}.{esc(table)}</code> <small>{len(rows)} 欄</small></h3>'
                     '<div class="scroll"><table><thead><tr><th>欄位</th><th>SQL 型別</th><th>可空</th><th>鍵</th><th>IDENTITY</th><th>預設值</th></tr></thead><tbody>'
                     + ''.join(body) + '</tbody></table></div><p>唯一鍵／主鍵：</p><ul>' + ''.join(key_rows) + '</ul></section>')
    fk_rows = []
    for (ps, pt, name, rs, rt), fk in fks.items():
        if ps != 'verification_ext':
            continue
        fk_rows.append('<tr><td><code>' + esc(ps+'.'+pt) + '</code></td><td><code>' + esc(name) +
                       '</code></td><td><code>' + esc(', '.join(fk['from'])) + '</code></td><td><code>' +
                       esc(rs+'.'+rt+' ('+', '.join(fk['to'])+')') + '</code></td></tr>')
    review = [
        ('SchemaMigration', '保留，非業務', '升版腳本／schema 雜湊帳本'),
        ('PeriodBinding', '條件式移除候選', '可用舊 PERIOD RPT_SEQ；先確認 API 名稱穩定'),
        ('SchoolBinding', '移除候選', '現行 196 校鍵轉小寫後仍唯一且符合 API ID；依舊表 UK 查找'),
        ('ReportBinding', '暫保留', '舊 FORM 有 2 組有效鍵重複，邏輯表冊需去歧義'),
        ('CheckCurrent', '保留、縮欄', '每校每表目前狀態；可去掉純為 FK 複製的 3 欄'),
        ('ResponseHistory', '保留', '不可變回報及撤回歷史，舊 RESULT_LOG 不足'),
        ('StageWindow', '保留', '兩階段期程及提前 Close；共用 PERIOD 無此欄'),
        ('SchoolState', '保留', '校期要求版本與適用集合指標，零適用亦須表示'),
        ('QA_…_APPLICABILITY_REVISION', '保留', '完整集合版本與合法空集合 header'),
        ('QA_…_APPLICABILITY_MEMBER', '保留', '集合成員、進度計算及局部重驗'),
        ('AuditEvent', '保留', '跨操作實際主體與 request 稽核'),
        ('IdempotencyRecord', '保留', '重送回執與 payload 衝突；生命週期不同於稽核'),
    ]
    review_rows = ''.join('<tr><td><code>' + esc(name) + '</code></td><td>' + esc(decision) +
                          '</td><td>' + esc(reason) + '</td></tr>'
                          for name, decision, reason in review)
    stamp = datetime.now(timezone.utc).strftime('%Y-%m-%d %H:%M UTC')
    has_applicability = ('verification_ext', 'QA_OPENDATA_STAT_AUDIT_APPLICABILITY_REVISION') in columns
    return f'''<!doctype html><html lang="zh-Hant"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>資訊公開表冊檢核｜資料表 ERD 與 Schema</title>
<style>body{{margin:0;font:15px/1.5 system-ui,sans-serif;color:#1c2d3d;background:#f5f8fb}}header{{background:#163650;color:white;padding:30px 4vw}}header h1{{margin:0 0 8px}}main{{max-width:1440px;margin:auto;padding:24px 4vw}}.notice{{background:#fff3d4;border-left:5px solid #d89200;padding:14px 18px}}.stats{{display:flex;gap:12px;flex-wrap:wrap}}.stats span{{background:white;border:1px solid #d4e1ed;padding:12px 18px;border-radius:8px}}.panel,.table-card{{background:white;border:1px solid #d8e3ed;border-radius:10px;padding:16px;margin:18px 0}}.diagram{{overflow:auto}}svg{{min-width:1000px;max-width:1100px;width:100%;height:auto}}.badge{{font-size:12px;padding:3px 8px;border-radius:5px;margin-right:8px}}.badge.legacy{{background:#d8e7ff}}.badge.new{{background:#d8f2df}}input{{width:min(700px,95%);padding:12px;border:1px solid #9bb3c5;border-radius:6px;font:inherit}}table{{border-collapse:collapse;width:100%}}th,td{{border-bottom:1px solid #e3eaf0;padding:7px 10px;text-align:left;vertical-align:top}}th{{background:#edf3f8;position:sticky;top:0}}.scroll{{overflow:auto}}code{{font:13px ui-monospace,monospace;word-break:break-word}}small{{font-weight:normal;color:#58718a}}a{{color:#1268a2}}.muted{{color:#5d7182}}</style></head><body>
<header><h1>資訊公開表冊檢核：ERD 與詳細 Table Schema</h1><div>隔離 SQL Server 即時 schema 快照 · {esc(stamp)} · 來源：VerificationLegacyEnhanced</div></header><main>
<div class="notice"><b>設計裁定：</b>新表之間及與舊表之間以 UK 與應用層交易驗證維持關聯，不使用實體外鍵。本報表同時揭露目前隔離庫的 {len(fk_rows)} 條側表 FK；這些是待移除的現況差距，圖上的虛線表示目標邏輯關聯，不代表已移除 FK。正式資料庫仍唯讀，未套用此設計。</div>
<div class="stats"><span>現有 dbo 表：<b>{counts['dbo']}</b></span><span>新增 verification_ext 表：<b>{counts['verification_ext']}</b></span><span>側表現存 FK：<b>{len(fk_rows)}</b></span><span>目標 FK：<b>0</b></span></div>
<section class="panel"><h2>核心關聯 ERD</h2><p class="muted">藍色為既有主表，綠色為新增側表。虛線表示按唯一鍵與業務鍵對應；圖只呈現目前隔離庫的核心路徑，逐表完整欄位與所有現存 FK 見下方。核章與檔案主表目前尚未建立新側表映射。</p><div class="diagram">{diagram(has_applicability)}</div></section>
<section class="panel"><h2>新增表必要性與收斂（候選）</h2><p>欄位少不是保留理由。下表盤點前一版 12 張側表試作，含已從隔離庫回復的兩張適用集合表；其歷史快照見 <code>schema-prototype-v7.html</code>，詳細證據見 <code>schema-consolidation-review.md</code>。現行庫聚合唯讀查證確認 196 個學校鍵轉小寫後無碰撞且符合 API ID；因此學校對照表可從目標設計移除，候選為 11 張（含 1 張升版帳本）。期別對照表仍待名稱穩定性核對，若可移除則為 10 張。核章、批次與通知後續需求仍須另盤點。</p><div class="scroll"><table><thead><tr><th>試作側表</th><th>判斷</th><th>理由／前置</th></tr></thead><tbody>{review_rows}</tbody></table></div></section>
<section class="panel"><h2>目前隔離庫需移除的 FK</h2><p>保留或新增相應 UK，並於同一交易內檢查對照鍵、版本及稽核。移除 FK 前須證明所有寫入路徑及並行情境的完整性。</p><div class="scroll"><table><thead><tr><th>側表</th><th>FK 名稱</th><th>欄位</th><th>目前參照</th></tr></thead><tbody>{''.join(fk_rows)}</tbody></table></div></section>
<section class="panel"><h2>完整資料表 Schema</h2><p>包含現有 29 表及新增 12 表；LOG、管理與版本表均保留在明細中。欄位型別、NULL、IDENTITY、預設值、PK／UK 由本地 SQL Server catalog 查得。這是隔離庫結構，不代表正式庫已核對一致。</p><label for="search">搜尋表名或欄位：</label> <input id="search" type="search" placeholder="例如 QA_OPENDATA_STAT_AUDIT_RESULT、PERIOD_KEY"></section>
<div id="table-list">{''.join(cards)}</div><p id="empty" hidden>沒有符合的資料表。</p></main>
<script>const input=document.querySelector('#search');const cards=[...document.querySelectorAll('.table-card')];input.addEventListener('input',()=>{{const q=input.value.trim().toLowerCase();let n=0;for(const card of cards){{const show=card.dataset.search.toLowerCase().includes(q);card.hidden=!show;n+=show?1:0}}document.querySelector('#empty').hidden=n>0}})</script></body></html>'''


def main():
    legacy.verify_extension()
    with closing(legacy.connect()) as connection:
        columns, keys, fks = metadata(connection.cursor())
    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    OUTPUT.write_text(render(columns, keys, fks), encoding="utf-8")
    print(f"{OUTPUT}: {sum(s=='dbo' for s,_ in columns)} legacy, "
          f"{sum(s=='verification_ext' for s,_ in columns)} new, "
          f"{sum(s=='verification_ext' for s,_,_,_,_ in fks)} extension FK")


if __name__ == "__main__":
    main()
