# 教21-1 Gate 5 收尾紀錄

狀態：**114_UNICODE_ISOLATED_RAW_PASS_FORMAL_SCHEMA_PENDING**。Gate 4 只在本機 `nvarchar(150)` 隔離庫通過；正式 `HEIP_114_PRODUCTION` 只執行 SELECT，正式 DDL、既存 48 筆字形修復與 raw 匯入均未執行。[Gate 4 逐案結果](gate4-unicode-acceptance.md)及其[原始彙總](evidence/gate4-unicode-summary-original.json)保留審查前 `candidate_pending_parent_review` 原貌；主 agent 隨後獨立核對 14 情境證據 SHA，並放行本 Gate 5。

## 收尾檢查

在 `/home/cys/core/projects/udb-teacher21` 執行的最終命令、exit、結果與 log 路徑記於下方；提交前另查 `git diff --check`、`git diff --cached --check`、暫存路徑及 JSON 語法。僅提交教21專屬 CLI、測試、契約／證據與此遷移所需的共用 Python/report schema 變更；不觸碰原 `/home/cys/core/projects/udb-teacher` 的教20-1 dirty 內容。原件保持唯讀。

| 驗證 | 結果 | 證據 |
| --- | --- | --- |
| Release solution build | 初次 `--no-restore` exit 1：三個測試專案缺 `project.assets.json`；`dotnet restore src/cli/IPWeb.AccountingImport.slnx -v quiet` exit 0；重跑 `dotnet build src/cli/IPWeb.AccountingImport.slnx -c Release --no-restore -v quiet` exit 0、13 warnings、0 errors | [初次失敗](evidence/gate5-build.log)、[restore](evidence/gate5-restore.log)、[成功建置](evidence/gate5-build-restored.log) |
| 教21 targeted unit | `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj -c Release --no-build --filter FullyQualifiedName~TeacherReducingTeachingHoursContractTests --logger 'trx;LogFileName=teacher21-gate5-unit.trx' -v quiet`：exit 0，25/25 | [log](evidence/gate5-unit.log)、[TRX](evidence/teacher21-gate5-unit.trx) |
| 教21 Python normalization | `/home/cys/core/projects/AssistiveDevice-Management-System/.venv/bin/python -m pytest src/cli/tests/python/test_teacher21_normalization.py -q`：exit 0，2/2；預設 `pytest` 指令及系統 Python 無 pytest，改用 Gate 2 已使用的既有 venv | [log](evidence/gate5-python-venv.log) |
| CLI architecture | `dotnet test src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/IPWeb.AccountingImport.ArchitectureTests.csproj -c Release --no-build --logger 'trx;LogFileName=teacher21-gate5-architecture.trx' -v quiet`：exit 0，37/37 | [log](evidence/gate5-architecture.log)、[TRX](evidence/teacher21-gate5-architecture.trx) |
| diff／inventory JSON／暫存路徑 | `git diff --check`、`git diff --cached --check`、兩份 JSON 的 `python3 -m json.tool` 均 exit 0；97 個暫存檔路徑逐一落在教21專屬目錄／檔案或必要共用變更白名單，無越界路徑 | 提交前本地檢查 |

`gate4-unicode-summary-original.json` SHA-256 為 `380a12ba4891f41780f320e63f4d3f872c0f9d05b69a98a25033416e5d322d87`。Gate 5 log/TRX 均複製至專屬 `evidence/` 目錄，原始 `/tmp/udb-teacher21-gate3/` 保留。測試僅驗證本地程式與隔離證據，不涵蓋正式 schema 或 view 驗收。

## 正式邊界

[正式 Unicode schema 草案](formal-unicode-schema-plan.md)只供審查，未執行。正式導入前須另案核准並驗收 `department_name` Unicode 轉型、唯一鍵與兩個 view metadata、六組 48 筆既存字形修復、正式 raw 匯入及教21-2 校級 view 輸出。跨年度來源亦未驗收。
