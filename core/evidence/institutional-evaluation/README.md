# 校務評鑑作業證據

## Metadata

- item_type: `evidence-index`
- status: `implemented`
- owner: `OpenData`
- source_chain:
  - [`core/evidence/README.md`](../README.md)
  - [`core/operations/institutional-evaluation-import/README.md`](../../operations/institutional-evaluation-import/README.md)

本目錄按作業識別保存校務評鑑匯入、資料庫異動、驗收與稽核證據。每次作業必須使用獨立子目錄，不得覆寫既有批次。

## 命名規則

```text
core/evidence/institutional-evaluation/<evidence-id>/
```

`evidence-id` 建議格式為 `IE-YYYYMMDD-<來源版本>-<序號>`。若屬事後重建，目錄名稱須保留實際作業日期，並在內容中明示重建日期與缺失項目。

## Current Artifacts

- [`IE-20260831-1150626-TVEDB-CYCLE2-01`](IE-20260831-1150626-TVEDB-CYCLE2-01/README.md)：115.08.28 提供之技專校務評鑑第二週期新資料作業；目前為 `in-progress / G6-evidence-review-required`。G1、View 安全修正、G2、production rollback preview 與 G3／G4 正式切換均已通過；新版 100 筆已有效、舊版 100 筆已失效、audit 新增 200 筆，live View 維持 73 列並已由獨立新連線驗證。
- [`2026-07-13-14-institutional-evaluation-operation/`](2026-07-13-14-institutional-evaluation-operation/README.md)：由 Codex session 重建之 2026-07-13 至 2026-07-14 匯入與後續資料修正證據；尚待人工確認，且不是目前資料庫狀態證明。

## 完整證據最低內容

- 來源檔名、大小、雜湊與取得來源。
- Git commit、執行環境識別及不含機密的設定摘要。
- JSON 預寫入、G1 Docker Test MSSQL 兩輪實寫／rollback／清場／teardown、測試與 build receipts。
- 寫入前後的筆數、業務鍵、序號範圍、狀態與稽核筆數。
- 人工核准、回滾或提交決定。
- 任何缺失、重建或無法再驗證的限制。

證據欄位與操作順序以[校務評鑑匯入 Workflow](../../operations/institutional-evaluation-import/README.md)為準。
