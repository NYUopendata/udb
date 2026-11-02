# Handoff

## 當前邊界

P1 調查完成，P2 設計尚未完成；產品程式、DDL、Docker 回放尚未實作或驗收。從 [index.md](index.md) 開始。

## 下一步

1. 固定一列中文標準欄名、工作表名稱、來源 mapping、可追溯 sidecar。
2. 規劃獨立 `src/ulist-cli/` solution 與 Python 轉換器；不依賴資訊公開 CLI。
3. 定義四命令邊界與具名規則；將舊版可疑行為列成決策，不照抄。
4. 規劃隔離 SQL Server、完整來源回放及逐值驗證，最後完成執行計畫。

## 保留與限制

- 本分支基於已推送的 `docs/architecture-analysis`；只提交 `core/design/ulist-cli-migration/`。
- 既有 `stash@{0}`、其他未追蹤測試、三份規格及 `external/import/` 均不屬本任務。
- 外部來源根目錄：`/home/cys/external/plan-work`；不能將教師資料列或憑證加入 Git。
- 來源 collector 需要 Python openpyxl／xlrd；本次 xlrd 安裝在 `/tmp/ulist-planning-python`，不是修改使用者環境。
- Header detection 只是盤點候選；正式 converter 必須用明確 profile，不能沿用 heuristic。
- 缺 `ULISTBOOK_UNIVERSITY_LIST` DDL；EDMX 不等於正式庫 schema。這些會阻擋後續完整 DB／書冊驗收，不阻擋本輪規劃交付。
