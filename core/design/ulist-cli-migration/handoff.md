# Handoff

## 當前邊界

P1 調查與P2設計完成，P3驗收及執行計畫尚待完成；產品程式、DDL、Docker 回放尚未實作或驗收。P1 commit為`4bd52f98f`。從 [index.md](index.md) 開始。

## 下一步

1. 補齊四命令BDD及標準Excel逐格驗證矩陣。
2. 規劃獨立oracle、Docker故障／回滾／重跑與書冊視覺驗收。
3. 將規則疑義、字典、schema精度／長度與出版View缺口列入明確工作項目。
4. 完成文件一致性檢查、更新最終handoff並原子提交。

## 保留與限制

- 本分支基於已推送的 `docs/architecture-analysis`；只提交 `core/design/ulist-cli-migration/`。
- 既有 `stash@{0}`、其他未追蹤測試、三份規格及 `external/import/` 均不屬本任務。
- 外部來源根目錄：`/home/cys/external/plan-work`；不能將教師資料列或憑證加入 Git。
- 來源 collector 需要 Python openpyxl／xlrd；本次 xlrd 安裝在 `/tmp/ulist-planning-python`，不是修改使用者環境。
- Header detection 只是盤點候選；正式 converter 必須用明確 profile，不能沿用 heuristic。
- 缺 `ULISTBOOK_UNIVERSITY_LIST` DDL；EDMX 不等於正式庫 schema。這些會阻擋後續完整 DB／書冊驗收，不阻擋本輪規劃交付。
