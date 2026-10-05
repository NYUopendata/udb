# 研2提交範圍獨立審查

## 結論

研2工具、測試、來源盤點修正及驗收文件屬同一批提交範圍；未發現 C# runtime、原 view 或原始 Excel 的變更。核心工具靜態審查無阻擋 finding。測試保護修正已確認，lineage 文件由 root 收尾並驗證。

## 收尾事項

- `test_tools_layout.py` 改用必備檔名集合取代固定總數合理；HEAD 既有 `research_intellectual_property_acceptance.py` 與 `research_teacher_research_sponsor_acceptance.py` 必備檔名已補回並由 reviewer 重讀確認，不降低其他 slice 的存在性驗證。
- `closeout-lineage.json` 原 projection 雜湊屬歷史 render，應明標歷史，並另列本輪 projection 雜湊；不能以原 hash 宣稱新 handoff／worklog 一致。

## 程式與測試審查

- `research_derived_acceptance.py` 讀取 adapter 僅組裝固定 SELECT，沿用隔離 endpoint／database 檢查。snapshot 數值透過字串轉 Decimal，保留 null 與 duplicate multiplicity。
- 對照原 `OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW`，三種 A 分類、小計正值、教師 UNION ALL、整合來源 DISTINCT period、ACTIVE 分組、MTL left join 與 key 投影均有對應；ASCII CI／decimal 邊界是明示限制，不冒稱完整 SQL collation 模擬。
- `acceptance_db/research_derived_bootstrap.py` 僅產生 SQL bundle，不執行資料庫命令。先驗證全部 base artifact／view 雜湊及 fixture，再寫生成檔；identity overlay、teacher fixture、分類代碼與來源顯示名稱分離，manifest 保留原始來源 provenance。
- 四個 `test_research_derived_*.py` 涵蓋語意、overflow、null、duplicates、source hash／headers／formula／blank、teacher cohort／bounds、missing-key fallback，以及 bundle hash guard／classification。未發現刻意跳過或放寬驗收以掩蓋失敗。
- `source-inventory.json` 新增研2 raw／teacher／school 候選來源證據，將具名研2跨年輸出由 combined 更正為 report 2；未修改原件或 SHA，候選與正式來源仍區分。

## 已獨立核對的驗收

本 reviewer 已獨立重讀十個指定 profile 的原件／年度複本／normalized，重建十五欄 target expectations，比對 JSON、SQL 無重置雙輪、完整 before/after snapshots、rollback/retry 與 294 個 evidence hashes。結果 PASS_WITH_DISCLOSED_LIMITS，最終 44,857 列／SEQ_RPT 44,856。見 [逐年度獨立審查](2026-10-05-research2-annual-second-agent-review.md)。

## 範圍與限制

研2目前沿用研1 raw importer；本次完成定義為各指定年度原件依既定映射匯入一致。跨年度校名、教師分母及 derived-view 呈現不屬本次完成 gate。舊 contract、候選文件及歷史 partial 證據保留，最新 scope amendment 與清單說明其適用範圍。

正式 schema／reference 未驗證；1R10 及歷史缺碼沿用 `-` fallback。Root 回報本輪完整 .NET regression 1,918 PASS／1 formal SKIP；Python 重跑、最後 staged 清單、hook／diff 檢查由 root 執行。本 reviewer 未重跑上述 suite、未自行 stage／commit／push，亦未執行 DB mutation。

## Root提交前條件核對

- 歷史lineage已明示projectionScope，原render收據與hash保留；annualImportCloseout新增本次handoff/worklog的SHA-256，實讀檔案核對通過。
- layout修正後完整Python435 passed；完整.NET1918 passed、1 formal-reference skipped、0 failed。
- 39個研2相關檔案明確stage，git diff --cached --check通過；core.hooksPath未設定，預設hooks目錄沒有啟用的pre-commit。
- 無runtime修改、正式DB連線或push。
