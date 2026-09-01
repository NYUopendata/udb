# 2026-07-13 至 2026-07-14 校務評鑑作業證據

## Metadata

- item_type: `execution-evidence`
- evidence_id: `IE-20260713-14-OPERATION`
- status: `reconstructed-partial`
- review_state: `尚待人工確認`
- owner: `OpenData`
- operation_time: `2026-07-13T15:59:38+08:00` 至 `2026-07-14T09:44:19+08:00`
- reconstructed_on: `2026-08-31`
- source_chain:
  - Codex session `019f5a24-b77f-7143-bb94-14cbc9c94b34`
  - GitHub PR `NYUopendata/udb#312`
  - [`execution-facts.json`](execution-facts.json)
  - [`external/import/高教_114年度下半年第三週期大學校院校務評鑑認可結果_ImportExcel.xlsx`](../../../../external/import/高教_114年度下半年第三週期大學校院校務評鑑認可結果_ImportExcel.xlsx)

## 證據邊界

本證據於 2026-08-31 從既有 Codex session 的工具輸出重建。它可證明該 session 當時回報的命令結果與資料庫查核結果，但不能取代：

- 當時遺失的 `/tmp` JSON 原始產物；
- 目前資料庫狀態的重新查詢；
- 對來源活頁簿版本與核准狀態的人工確認；
- 當時未產生的 audit log。

原始 session 可能包含本機操作細節，故本目錄只保存去除憑證與連線字串後的結構化事實。完整 session 的重建時 SHA-256 為 `795cfbaf1c88869b16ef5cf1d9c61bbe80ce98ec157f4fb47957fd098053ab37`。

## 來源檔案

| 用途 | 路徑 | 大小 | SHA-256 | 證據狀態 |
| --- | --- | ---: | --- | --- |
| 實際 CLI 輸入 | `external/import/高教_114年度下半年第三週期大學校院校務評鑑認可結果_ImportExcel.xlsx` | 6,194 bytes | `a7b3e34481a470374a85173d6dca8bbdecf9f32b1c44bf7ac7e47b69ef4260af` | session 證明當時使用同路徑與大小；雜湊為 2026-08-31 重算，檔案仍未追蹤，無法證明其後未被改寫 |
| 原始 PDF | `external/import/附件一、114年度下半年第三週期大學校院校務評鑑認可結果.pdf` | 293,519 bytes | `80385648bc9cc8e001e1c1aea55a063e13d910ca080a75518650fe28c4e5cd0b` | 2026-07-13 與 2026-08-31 雜湊一致；仍屬未追蹤外部輸入 |

## 執行時間線

下列 session 行號指向本機 `.codex/sessions/2026/07/13/rollout-2026-07-13T14-23-03-019f5a24-b77f-7143-bb94-14cbc9c94b34.jsonl`。

| 時間（Asia/Taipei） | 階段 | 結果 | Session 行 |
| --- | --- | --- | ---: |
| 2026-07-13 15:59 | JSON 預寫入首次執行 | 因缺少 `Opendata` 連線設定而安全失敗 | 558–559 |
| 2026-07-13 16:04 | JSON 預寫入連線 | 讀到 20 筆後因 TLS pre-login handshake 失敗，未寫入 | 658–659 |
| 2026-07-13 16:04 | JSON 預寫入 | 七階段全部成功；來源、準備與 JSON committed 均為 20 筆，無資料庫副作用 | 663–664 |
| 2026-07-13 16:05 | MSSQL 首次寫入 | 實體 schema 為區分大小寫欄名，BulkCopy 欄位對應失敗；交易未留下資料 | 683–684 |
| 2026-07-13 16:06 | MSSQL 重試 | 寫入 20 筆成功，`hasDatabaseSideEffects=true` | 698–699 |
| 2026-07-13 16:06 | 寫入後獨立查核 | `RPT_SEQ 3867–3886`、20 筆、10 校、全為 `N/HEDB/週期3/112–114`，結果分布為 9／1／10 | 704–705 |
| 2026-07-13 16:06 | CLI solution 測試 | 175 項通過：107 unit、47 functional、4 integration、9 analyzer、8 architecture | 708–709 |
| 2026-07-14 09:06 | 啟用首次嘗試 | 同連線回報提交，但新連線仍為 `N/1`，因此不算成功 | 886–893 |
| 2026-07-14 09:07 | 啟用第二次嘗試 | 發現隱含交易造成 `@@TRANCOUNT=2`，防呆回滾 | 900–901 |
| 2026-07-14 09:07 | 啟用最終嘗試 | 明確單一交易提交；同連線與新連線均確認 20 筆 `N→Y`、serial `1→2` | 907–908 |
| 2026-07-14 09:18 | 重覆資料查核 | 新批次內部無重覆；比對歷史後找到 18 筆相同學校＋項目的舊有效資料 | 958–959 |
| 2026-07-14 09:28 | 舊重覆資料停用 | 18 筆舊資料 `Y→N`、serial `1→2`；保留批次 20 筆維持 `Y/2` | 1072–1073 |
| 2026-07-14 09:36 | 報表 View 修正 | 補上 `IE.active='Y'`；修改後輸出僅剩 76 筆 `Y` | 1094–1095 |
| 2026-07-14 09:39 | 陽明交通舊資料停用 | 再停用 2 筆舊資料；View 顯示六年效期與備註 `-` | 1135–1136 |
| 2026-07-14 09:44 | audit 查核 | log 表存在、主表無 trigger；上述 20 筆停用資料在 log 表為 0 筆 | 1150–1151、1154–1155 |

## 已確認的當時結果

- CLI 匯入新增 20 筆，當時序號為 `3867–3886`。
- 新批次包含 10 校，每校一筆「評鑑認可結果」與一筆「備註」。
- 認可結果為六年 9 筆、三年 1 筆；備註 10 筆皆為 `-`。
- 新批次先以 `ACTIVE=N` 建立，後續經人工核准啟用為 `Y`，serial 由 1 增為 2。
- 共停用 20 筆舊資料：先停用 18 筆重覆資料，再停用陽明交通 2 筆過時資料。
- 報表 View 當時已增加 `ACTIVE=Y` 篩選，但此次 session 沒有將 View DDL 保存為受版控資產。
- 20 筆停用異動沒有同步寫入 `sird_institutional_evaluation_log`。

## 尚待確認／不得推論

- 未在本次重建重新連線查詢資料庫，因此不能聲稱上述資料仍是目前狀態。
- 當時 JSON 產物與 build log 位於 `/tmp`，2026-08-31 已不存在。
- session 設定名稱為 `Test`，但未保存可安全公開的資料庫 identity；不得推定是正式或驗收環境。
- `RPT_SEQ 3867–3886` 是事後使用的批次代理鍵，原始 CLI 沒有持久化唯一作業識別。
- [audit backfill 腳本](../../../operations/database/institutional-evaluation/20260714_sird_institutional_evaluation_deactivation_audit_backfill.sql)只完成準備，依現有文件仍為「僅供核准後執行」，不得視為已補登。
- View DDL 正式放置位置仍尚待治理確認。

## 後續工作入口

- 重跑或新批次作業：[校務評鑑匯入 Workflow](../../../operations/institutional-evaluation-import/README.md)
- 稽核規則：[校務評鑑認可結果稽核規格](../../../design/specs/institutional-evaluation-audit/README.md)
- 經驗整理：[2026-07 校務評鑑匯入作業經驗](../../../lessons-learned/institutional-evaluation-import-2026-07.md)
- 原 PR：[NYUopendata/udb#312](https://github.com/NYUopendata/udb/pull/312)
