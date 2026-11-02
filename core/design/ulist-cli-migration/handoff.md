# Handoff

## 當前邊界

P1調查、P2架構／契約、P3驗收／執行計畫均完成。本輪交付為規劃文件；產品程式、DDL、Docker回放尚未實作或驗收。P1 commit為`4bd52f98f`，P2為`cef6d4060`，P3為`31f048b1e`，P4補足OpenInfo格式與下載原檔，最新commit查 `git log -1 -- core/design/ulist-cli-migration`。從 [index.md](index.md) 開始。

## 下一步

1. 先讀 [format-reference.md](format-reference.md) 及其4份下載原檔，再讀 [decisions.md](decisions.md)。115檔名內容仍為114.09.24，與114檔案hash相同。WI00保留真正的版本／規格矛盾；不再詢問已明文的主管必要性、0學分特例或小數是否允許。
2. 依 [execution-plan.md](execution-plan.md) 建置獨立solution、Python轉換及Docker schema；四命令名稱固定為import、expertise-diff、create-material-view、creat-book。
3. 先以兩來源各一校完成WI04端到端，再擴大WI05全量；先固定[acceptance-plan.md](acceptance-plan.md)的expected，不從新實作反推。
4. 教師專長另作WI06；查詢資料WI07；書冊WI08。不可在import後隱式觸發。
5. 每批更新worklog／handoff並selective stage＋atomic coding commit，不使用plan skill。

## 可重現的本輪檢查

```sh
python3 core/design/ulist-cli-migration/scripts/validate_documents.py --repo . --verify-input-hashes
git log --oneline -3 -- core/design/ulist-cli-migration
```

驗證範圍：77筆來源hash（含4份下載原檔）、19表metadata、180個格式欄位映射、標準欄位、文件與59個planned CaseId。`evidence/document-validation.json`明示product_implementation_tested=false、docker_acceptance_executed=false。

## 優先補足的資源

- 受控實體DDL與reference seeds；學制小數precision、專長450→250欄位差異。
- 技專缺分類需補權威對照；人員ID格式為必填，缺值回違規，來源列身份僅供追蹤。跨批身份及例外政策仍待鎖定。
- 格式中的Null／regex／郵遞區號與35中文字計數衝突；115年度清單內容未更新。
- 正常／WRONG教師不同期間模型與QC重跑政策。
- ULISTBOOK_UNIVERSITY_LIST定義、校序字典、GemBox版本／授權及中文字型環境。
- 不能自動核定以上事項；列為相依WI的Blocked，不阻擋其他已明確的設計或合成測試。

## 保留與限制

- 本分支基於已推送的 `docs/architecture-analysis`；只提交 `core/design/ulist-cli-migration/`。
- 既有 `stash@{0}`、其他未追蹤測試、三份規格及 `external/import/` 均不屬本任務。
- 下載原檔在 `references/openinfo/`；網路來源路徑與hash在 `evidence/format-definition.json`，不修改網路原件。
- 外部來源根目錄：`/home/cys/external/plan-work`；不能將教師資料列或憑證加入 Git。
- 來源 collector 需要 Python openpyxl／xlrd；本次 xlrd 安裝在 `/tmp/ulist-planning-python`，不是修改使用者環境。
- Header detection 只是盤點候選；正式 converter 必須用明確 profile，不能沿用 heuristic。
- 缺 `ULISTBOOK_UNIVERSITY_LIST` DDL；EDMX 不等於正式庫 schema。這些會阻擋後續完整 DB／書冊驗收，不阻擋本輪規劃交付。
