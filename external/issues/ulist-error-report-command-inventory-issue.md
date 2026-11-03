# 一覽表：獨立行政檢核報表命令，實作前先盤點

## Metadata

- item_type: `issue`
- issue_id: `ULIST-REPORT-01`
- status: `implemented_pending_full_replay`（I41命令與合成容器驗收完成；完整來源／歷史產檔驗收未完成）
- decision_date: `2026-11-03`
- source: 使用者確認討論獨立命令後指示「先記錄下來，要先盤點 atomic coding commit」
- baseline_commit: `dd8ca2ff6`
- proposed_command: `export-errors`（I41已實作）

## 需求與已確認差異

行政檢核用Excel應由獨立命令查詢資料後輸出，與`import`當次產生的`import-result.xlsx`分開。先盤點舊輸出流程及查詢，才能確定新版命令與報表契約。

目前新版匯入報告包含Summary、Accepted、Excluded、Rejected、Issues、UrlChecks，主要提供來源座標、規則與處置。舊版按錯誤種類分工作表，帶學校、院系、教師等業務欄位，另有分校、彙總及內部報表。兩者格式尚未等價；既有測試證明的資料庫／結果一致性，不能當成舊版報表格式驗收。

I39已完成逐項盤點：[報表設計與驗收](../../core/design/ulist-cli-migration/error-export.md)、[16表214欄與原SQL](../../core/design/ulist-cli-migration/evidence/error-export-inventory-i39.json)、[唯讀schema metadata](../../core/design/ulist-cli-migration/evidence/error-export-schema-i39.json)。技專分校／彙總範圍待使用者答覆；query與CLI尚未實作。

## 必須先完成的盤點

| 範圍 | 盤點內容與預期產物 |
|---|---|
| 舊輸出入口 | 追蹤ProcessSummary、GenerateCompleteReport、CreateInternalErrorReport、CreateErrorSheet；列明實際會輸出的類別，不能只計算宣告陣列 |
| 工作表與欄位 | 逐表核對Headers、FlattenValues或對應資料投影，記錄欄名、順序、來源值、空值與文字型別；核對欄寬、樣式等實際設定 |
| 查詢與篩選 | 每張工作表對應的UlistErrorQueries方法、SQL、表／View、join、排序、錯誤條件、去重及排除條件；追查年度、來源及section硬編碼 |
| 檔案組織 | 分校、彙總、內部報表的命名、路徑、來源分類、空資料處理及各自涵蓋學校；先確認舊分支，不假定高教與技專完全一致 |
| 指定範圍 | 評估年度、來源、section及匯入批次如何參數化，建立批次隔離對照，避免查到其他批次或人工紀錄 |
| 新版拒絕來源 | 盤點ULIST_IMPORT_ISSUE、來源處置、row map、標準套件與provenance；確認如何取得未寫入正常／WRONG表的原值及業務識別，尤其HTML拒絕列 |
| 可用資料與缺口 | 列出每個輸出欄位可由DB取得、須讀來源套件或目前無法取得；不可將缺值編造為空白而宣稱等價 |
| 驗收基準 | 固定舊版樣本或可執行查詢的期望，規劃工作表、欄序、值、多重列、篩選、分檔及跨批次隔離比較，新增規則另列核定差異 |

## 邊界與後續執行

- I38只記錄需求；I39已完成原碼盤點與可審查設計。後續分界為欄位契約／writer、batch query／來源追溯、CLI／容器驗收，不把盤點完成當成命令完成。
- 舊程式及SQL為第一依據；以參數化查詢支援指定範圍。新命令預期唯讀查詢並輸出檔案，匯入當次報告維持既有責任。
- 舊流程包含寄信，寄信不因報表遷移而自動納入。未獲明確指示不得發送郵件或通知。
- 正式DB只能唯讀查schema／必要基準；資料庫功能驗收只在隔離容器。原始資料、憑證及含個資報表不得加入Git。
- 「失敗教師資料要能在報表追溯」與「全部失敗教師一律寫入QC」分開；本issue不恢復三組已擱置規則，尤其[失敗教師一律送檢](ulist-failed-teachers-mandatory-review-issue.md)。
- 每個明確邊界更新worklog、handoff並建立原子提交。缺少來源或無法確認欄位對應時，保留缺口及證據，停止受影響設計，不猜測補齊。

## 來源與導覽

- [舊報表入口](../../ImportExcel/Ulist/FrmUlistErrorExport.cs)
- [舊查詢](../../ImportExcel/Queries/ErrorExport/UlistErrorQueries.cs)
- [舊欄位與輸出模型](../../ImportExcel/Queries/ErrorExport)
- [目前匯入結果產生器](../../src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ImportResultWriter.cs)
- [遷移大綱](../../core/design/ulist-cli-migration/index.md)
- [目前交接](../../core/design/ulist-cli-migration/handoff.md)

## I40進度

16種／214欄契約與Excel writer完成，24項新增測試、總459項一般測試通過。詳[實作證據](../../core/design/ulist-cli-migration/evidence/implementation-error-workbook-i40.json)。尚未接query、補充拒絕來源、分檔及CLI；技專分校／彙總範圍仍待答覆。

## I41進度與決定

使用者核定兩來源都產生分校／彙總／內部報表。export-errors已實作，另有來源拒絕及封存網址補充報表；463一般／100容器測試通過。詳[命令設計與剩餘驗收](../../core/design/ulist-cli-migration/error-export.md)。保留此issue追蹤最新全量回放、全部舊篩選邊界及歷史Excel基準，不能以合成案例宣稱全部等價。
