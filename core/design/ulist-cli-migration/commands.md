# 一覽表命令的行為契約

本頁包含原四命令及I41新增export-errors契約；I9已實作import validate／commit、expertise-diff report／commit及create-material-view preview／commit、結果Excel、重送與恢復；creat-book入口與查詢／內容已接通，完整DOCX與渲染尚待驗收。規則依 [程式碼優先與使用者決定](code-priority-decisions.md)，Excel／Word僅參考。

## 共通

獨立可執行檔`ulist`；命令明示`--year`、`--source`、`--section first|second|third`。section對應IMPORT_TYPE；`--batch`識別同section內的修訂批次，不能把section與BatchId混用。scope／manifest／Excel「匯入版本」不一致就回結構錯誤，不從檔名或目前時間猜值。

直接選指定section的資料，不另要求使用者選「校稿／正式」模式或取得ACTIVE發布資格才能產查詢／書冊。只有比較baseline依需求必須是上一期已公開資料。寫入仍不自動發布。

`--connection-env`接收環境變數名稱；stdout結構化結果，stderr診斷，不印連線secret或教師個資。所有結果記錄scope、section、BatchId、輸入及規則hash、程式SHA、寫入狀態及來源列數。

| Exit code | 語意 |
|---:|---|
| 0 | 完成或重送且無待修正issue |
| 2 | 有拒絕列／品質問題；JSON明示是否已提交 |
| 3 | 結構／參數／參照契約錯誤，零寫入 |
| 4 | 技術失敗；已確認未提交／回滾為false，無法確認時Committed=null |
| 5 | 已提交但必要產物尚未完成，可恢復報告 |
| 6 | 未明示替換、批次或並行版本衝突，未寫入 |

## import

```text
ulist import --input standard.xlsx --manifest manifest.json
  --year 114 --semester 1 --source HEDB --section third
  --mode validate|commit --connection-env ULIST_TEST_CONNECTION
  --result-dir <new-run-directory>
```

- 接受兩來源合併workbook時`--source all`，仍依各列來源隔離身份；section必須與manifest一致。
- 結構錯誤全批拒絕；身份／父關聯無效拒絕該列與無法掛接子列；一般品質issue保留候選資料及結果。SQL所有本批表同一交易。
- 每個教師／主管來源列建立獨立內部記錄；相同姓名、外部ID或內容不合併、不去重。SourceRowId只是來源追蹤與重送保護，不是跨期人員ID。
- `validate`已實作，只讀參照不取號；`commit`寫候選、WRONG／issue及receipt。保持ACTIVE=N，不呼叫其他命令。
- `import-result.xlsx`含Summary、Accepted、Excluded、Rejected、Issues、UrlChecks；Excluded僅用於程式碼或使用者明定的排除，不因Excel說明自行排除。完整Issues保留，另記舊錯誤輸出是否呈現及理由，不刪除不分系原有issue。
- 相同batch重跑回receipt、不重插；不同內容為新BatchId。同來源／年度／學期／section修訂須明示`--replace-batch <old-id>`，原子更新選定批次對應，保留舊資料及人工紀錄。first、second、third可並存，不互相替換。
- 替換只是本CLI批次選擇及候選版本替換，不包含網站發布或人工檢核狀態轉移。未明示替換時回Conflict。

全部網址欄位在validate／首次commit執行可達性檢查，結果含成功與失敗，詳[網址檢查](url-accessibility.md)。

詳細交易與重送證據見[匯入交易與恢復](import-commit.md)。同批有issue時重送仍回exit2，避免將原有問題當作已消失。報告發布失敗回exit5／Committed=true，使用同一命令及可用結果目錄恢復。

## expertise-diff

```text
ulist expertise-diff --year 114 --source TVEDB --section third --batch <current-id>
  --baseline-year 113 --baseline-section second
  [--baseline-snapshot <expected-baseline-sha256>]
  --mode report|commit --connection-env ULIST_TEST_CONNECTION
  --result-dir <new-run-directory>
```

依FrmRptUlistTeacherExpertiseDifferent，直接比較正常教師三路及WRONG來源；**不要求先執行create-material-view**。本期以指定section／BatchId選取，baseline以指定上一期公開快照選取，不擅自以year-1／SECOND／目前View硬編碼代替。

行政路徑以學校統計碼＋姓名join；院／系再加單位名稱，來源／路徑範圍隔離。它只是資料比較，沒有穩定人員ID優先配對、改名追蹤、長期身份或去重。多筆歷史命中保留比較組合與兩側列鍵，不取第一筆、不改成身份審核流程。

比較選入條件以legacy為主，見程式碼優先文件的NULL真值表。非NULL不同或歷史NULL選入；本期NULL／歷史非NULL依舊SQL不選入並明示原因。若要修正該SQL語意，另列行為變更，不能以測試期望偷偷改掉。WRONG使用同一明示公開baseline，不沿用其錯誤硬編碼期間；不單憑格式改成所有WRONG無條件寫QC。

`report`輸出比較結果，不寫QC；`commit`將選中差異寫`QC_TEACHER_EXPERTISE`，欄位映射沿用SqlExecute（HIS_EXPERTISE、TEACHER_KEY、DATA_SOURCE等），與receipt同一交易。每個被選中的本期列／歷史列組合有可追溯結果，報表分開列來源筆數、比較組合數及QC寫入筆數。

不管理既有QC的重新審核、停用、重新啟用或人工狀態；不以既有QC狀態決定新的業務流程。只對同次比較操作以current hash＋baseline hash＋rules hash及receipt防止重送。超出DB長度時報錯，不截字；技術冪等不代表教師去重。

詳細實作與證據見[教師專長差異](expertise-diff.md)。`--baseline-snapshot`是可選的實際比較快照SHA-256 pin，不是任意版本名稱或匯出檔hash。提交後報告無法發布時，以相同scope加`--operation <OperationId>`恢復已提交報告，不重讀現在的歷史基準。

## create-material-view

```text
ulist create-material-view --year 114 --source all --section third --batch <id>
  --mode preview|commit --connection-env ULIST_TEST_CONNECTION
  --result-dir <new-run-directory>
```

依FrmTeacherQuery，從系／院／行政三路整理到`SYS_RPT_TEACHER_QUERY`，不是CREATE VIEW。支援third，不沿用舊enum只有First／Second的限制。

每個來源教師列獨立投影，保留TEACHER_KEY與RowMap；多學制join造成的額外展開須從查詢設計避免，不能用全欄DISTINCT把真實來源重複列消掉。原職級、學制與字典篩選依程式保留並提供未投影原因，不直接用文件放寬條件。

`preview`只產預期結果；`commit`依指定批次產資料，同次操作重跑不append。需要重建時明示替換對應產製批次，保留歷史與範圍外資料。初始CHECK_STATUS=N／ACTIVE=N沿用程式，不新增已發布資料才能執行的gate，也不代替網站發布。

實作細節見[教師查詢資料](teacher-material.md)。`--snapshot <ContentHash>`可鎖定preview內容，`--replace-operation <old-operation-id>`明示替換選定操作；不同來源選定不同操作時須分來源替換。報告發布失敗以相同scope加`--operation <OperationId>`恢復。下游須以selection及row map讀取本批資料，不能直接掃描所有歷史查詢列。

## creat-book

```text
ulist creat-book --year 114 --source all --section third --batch <id>
  --layout book-layout-v1.json --universities-per-file 10
  --connection-env ULIST_TEST_CONNECTION --output-dir <new-book-directory>
```

保留使用者拼字；遷移FrmQueryBookByGemBox＋ExportDoc。依指定section產製，不硬編碼SECOND，不增加校稿／正式二選一流程。書冊內容、選校及排序依程式；DOCX說明作對照，不能自動加入新排版業務規則。

BookModel明示學校、校區、沿革、簡史、行政／院系主管與學制。代理旗標為是時，以本列姓名顯示代理。預設10校一DOCX，校序及實際包含學校寫manifest；0校回EmptyScope。只讀DB、不發布網站、不觸發其他命令。

實際介面及資源限制見[書冊設計](book.md)。I25改用既有OpenXML套件；沒有商業授權或本機字型載入要求，未提供版型時仍宣告PMingLiU。`--license-env`與`--font-dir`已移除，傳入時明確拒絕，不接受無作用參數。

固定OpenXML版本與版型資產，先完整產製暫存目錄再發布輸出目錄；任何產檔失敗不得回Created。Created只表示整套檔案已發布，manifest明示FontRenderingVerified=false。整體驗收仍需內容、OOXML及實際字型／頁面檢查，缺字或截頁不得通過最終驗收，不能只比較DOCX二進位hash。

## export-errors

```text
ulist export-errors --year 114 --semester 1 --section third --source all --batch <id>
  --input standard.xlsx --manifest manifest.json
  --connection-env ULIST_TEST_CONNECTION --output-dir <new-error-directory>
  [--snapshot <SnapshotHash>]
```

唯讀指定匯入批次，一次批次查詢；兩來源各產分校／彙總／內部報表。保留舊16種欄位，另加來源問題、拒絕原值及封存網址補充報表。不更動QC、不寄信、不重測網址。來源與套件不符、無網址封存或批次被替換時拒絕，不退回其他批次。

成功匯出回exit0／Committed=false（即使報表有待修正資料）；參數／套件契約問題回3、技術失敗回4、快照／selection衝突回6。全部檔案完成後才發布新目錄，既有目錄不覆寫；檔案清單及hash寫error-export.json。詳細[格式及驗收](error-export.md)。

## 命令範圍

CLI涵蓋匯入、資料整理、比較選差異寫入、書冊產製及行政錯誤報表；不處理人工審核、發布、通知或QC生命週期。命令可獨立呼叫，批次腳本依明示scope與receipt串接，不忽略失敗。
