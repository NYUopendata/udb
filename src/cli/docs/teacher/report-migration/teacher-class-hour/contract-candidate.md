# 教4-1 逐人明細匯入：已核定契約與來源證據

狀態：`ISOLATED_ACCEPTANCE_PASS_CLOSEOUT_PENDING`。114 兩來源逐人明細已在正式 schema／參照快照的隔離庫完成 81,682 列驗收；共用 SOP 限定範圍 closeout 待最後複核，歷史 `historical_sequence_gap` 保留。本輪涵蓋教4-1兩來源的**逐人明細匯入與共用 SOP 資料驗收**；報表 view 衍生平均另案。使用者已核定下列來源、欄位、`ACTIVE=N` 與交易政策；正式 schema 唯讀 metadata 已確認 `RPT_SEQ` 為 identity。JSON mapping 為[本表規格](normalization.json)；依[共用遷移 SOP](../../../shared-workbook-normalization/migration-sop.md)執行 Python 前處理、Behavior RED／Expected 與 CLI 實作。來源／目標欄位詳見[欄位盤點](source-target-matrix.md)，案例見[測試案例](test-candidates.md)；[Expected Graph](expected-graph.md)、[Observed Graph](observed-graph.json)、[實作驗證](implementation-verification.md)、[前處理功能紀錄](preprocessing-functional-check.json)、[CLI 隔離功能跑測](cli-functional-smoke.json)及[正式 schema 唯讀查證](formal-schema-readonly-check.json)分別記設計與執行事實。

## 114 學年度來源版本

來源根目錄：`/home/cys/external/plan-work/匯入資料`。原件只讀。下列 SHA-256 是原檔雜湊；資料比對是工作表值的預覽，不能取代正式逐列驗收。

| 來源 | 第二次 | 第三次 | 工作表與資料 |
| --- | --- | --- | --- |
| 技專校庫 | `11410/資訊公開/技專/第二次/教職類.xlsx`；`d4afe107a26f03c0eb273507f3ef0cd0daf4a58f8d51b3a218dde06efaa9bbb6` | `11410/資訊公開/技專/第三次/教職類.xlsx`；`c5d49c4dc9ffeba7b7b81780bff2454b4f3635338ef532433a20480697300b53` | `教4-1`；20 欄、表頭第 1 列、30,429 筆資料 |
| 高教校庫 | `11410/資訊公開/高教/第二次/114【校庫】教職類.xls`；`f76fe679e4c6a0e9716abc0a6bbc7b38380b849c5972f7dbbcf05e3a83c735e2` | `11410/資訊公開/高教/第三次/114【校庫】教職類.xls`；`2e29dc732ae903d5cce1d2cca4d2a803c6a71a95ba6ddc607734e31ed9453dad` | `教1`，第 2 列標題「教4-1.教師每週授課時數(10月)」；表頭第 3 列、有效 21 欄、51,253 筆資料 |

比對結果：技專第二次與第三次表頭相同，逐列位置有 9,323 列不同；按第 20 欄「資料庫教師識別碼」比對，30,429 個識別碼集合及每個識別碼的 20 欄值完全相同。高教兩版原檔雜湊不同；以 LibreOffice 唯讀轉至暫存 XLSX 後，`教1` 的 51,256 列、42 個工作表格式欄位及每列值完全相同，第 22–42 欄均無資料。此為轉檔後的值比對，尚非直接解析 XLS 原件的正式驗收。第一次版本另存，但尚未做逐列比對；其 SHA-256 分別為技專 `649b47313da55a3c49714de71ba588f874e63d62c47a9e012ba9a342b29f8c37`、高教 `fe62571eed7c31d278214bab0e5bc7aff6631dbdc16699b6ef0e639197f1aefb`。

**已核定版本**：本批只處理 114 學年度技專與高教「第三次」原件，SHA-256 如上。第二次與第三次在教4-1資料值一致，技專僅列序不同；這項觀察不擴張核定範圍。112、113 學年度及第一次、第二次均不屬本批。

## 來源與既有行為邊界

兩來源都是**教師逐人明細**，不是系所級平均成品。技專 `學期=上`、`專兼任=專任/兼任`、`編制內/編制外`；高教 `學期=1`、`專兼任=Full/Part`、`編制內/外`，另有「主聘單位類別」。兩者均含兼任、零時數及借調資料。第二次來源觀察值：技專專任 14,764／兼任 15,665，時數 `0.00` 369 筆；高教 Full 27,054／Part 24,199，時數 `0` 2,419 筆。已核定逐人匯入保留全部原件列。

逐人明細的已核定目標是 `SIRD_TEACHER_STATISTICS`。舊 `FrmSirdTeacherStatistics` 會寫此表，但它假定單列表頭且大量補入 `N`／`-`；兩份114來源的實際表頭有別名，不能直接認定舊程式等價。`SIRD_REGULAR_TEACHER_TEACHING_HOURS` 的另一舊 WinForms 匯入寫校級四職級長表，不是此逐人目標。既有 `OPENDATA_SIRD_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW` 會再對逐人表篩選與算平均；本輪不核定其納入範圍、分母、平均或與正式 view 的一致性。

技專第三次原件的 30,429 個「資料庫教師識別碼」均非空且互不重複；高教第三次沒有此欄，51,253 筆中有 11 組逐欄完全相同的兩列，均有不同原列號可追溯。高教沒有足以從原件證明唯一教師身分的自然鍵；重複匯入不能預設「年度＋學期＋來源＋教師」。`EXTERNAL_TECH_TEACHER` 的內連結只存在於後續 view，本輪逐人匯入不以該連結篩掉原件列。[教師正式參照快照](../teacher-integration/formal-reference-bootstrap-2026-10-07.json)及隔離庫均無該表資料，連結失配量留待報表工作查證。

既存 ERD 列 `SIRD_TEACHER_STATISTICS` 45 欄、39 欄非空，`ACTIVE NVARCHAR(1) NOT NULL`，但未記 identity 與索引。依使用者要求，以可用本地連線**只讀**正式 `HEIP_114_PRODUCTION` 的 `sys.columns`、`sys.identity_columns`、`sys.indexes`、`sys.key_constraints`，確認 45 欄型別／長度／nullability 與 ERD 相符，`RPT_SEQ int NOT NULL IDENTITY(1,1)`，且該表目前無索引、PK 或 unique constraint；完整欄位 metadata 見[查證紀錄](formal-schema-readonly-check.json)。未查正式表資料或寫正式庫。初次正式 schema 唯讀查證時，隔離庫尚無此目標表；本輪後續已依 metadata 建立隔離表，並完成 81,682 列原件驗收，詳見[驗收紀錄](acceptance-evidence.md)。舊 `FrmSirdTeacherStatistics.Execute` 對每列寫 `ACTIVE = Public.YN.N.ToString()`，與核定的 `ACTIVE=N` 相符，不代表發布。舊 bulk 以 `TransactionScopeOption.Suppress` 執行；新 CLI 必須另以單一交易實現核定的批次拒絕與回滾。

**RPT_SEQ 與 BulkCopy**：舊 DataTable 的 `RPT_SEQ` 設 `AutoIncrement=true`，每批在記憶體由預設 0 起；正式表其實是 `IDENTITY(1,1)`。新 CLI 的 BulkCopy 僅映射其餘 44 欄、不啟用 `KeepIdentity`，交由資料庫產生 `RPT_SEQ`；`TEACHER_KEY` 仍在同一交易由 `SEQ_RPT` 配號。新 CLI 不把 `SEQ_RPT` 鍵轉成 `RPT_SEQ`。[Microsoft.Data.SqlClient 文件](https://learn.microsoft.com/en-us/dotnet/api/microsoft.data.sqlclient.sqlbulkcopyoptions?view=sqlclient-dotnet-core-7.0)明示未指定 `KeepIdentity` 時由目的表配置 identity。正式 schema 僅以唯讀 metadata 查證；本輪另在隔離庫驗收資料寫入，不寫正式庫。

## 已核定逐人匯入政策

1. **逐人目標及欄位政策**：寫 `SIRD_TEACHER_STATISTICS`、兩來源全部原件列各一筆，保留零時數及高教同值列，每列 `ACTIVE=N`。採「舊程式預設＋114表頭明示別名」：高教缺教師 ID 寫 `N`、缺外部系所 ID 寫 `N`；缺出生日期、學科分類、聘書字號、證書職級、最高學位等非空欄寫 `-`，合聘等可空欄保留空；使用舊程式的學期、性別、專兼任、編制內外、任職狀態轉碼及序號／稽核欄。114 兩原件的「學校代碼(統計處)」「國籍/地區代碼」「主聘單位代碼(統計處)」及技專「編制內/編制外」不是舊程式辨認的精確表頭，明示對應：學校碼查 `UNIVERSITY_KEY`、國籍碼入 `NATION`、主聘碼入 `ISCED_ID`，`HOST_HIRES_ID` 留空、`EXTERNAL_DEPARTMENT_ID` 用舊預設 `N`。這是對114來源的契約適配，**不是舊程式對這兩原件逐欄等價**。高教「教師聘任情形」映至 `ADJUNT_TEACHER_APPOINTMENT_STATUS`。
2. **匯入交易政策**：同一學年度／學期／資料來源已有批次時，整批拒絕並完整回滾。高教沒有穩定教師鍵，來源列號只能識別該版原件中的一列，不能當跨版本教師身分。以年度、學期、資料來源作批次範圍，記錄來源檔 SHA-256 與工作表；已有批次即拒絕，跨版替換不屬本批。同版原件中的 11 組相同值列仍分別保留。正式 schema 的 identity 與無索引／約束狀態已唯讀查證；實際寫入及交易保證本輪未以正式資料驗證。

高教 XLS 由共用 Python 執行可追溯轉檔，manifest 記原檔、轉檔工具與版本、中間檔路徑與雜湊、輸出雜湊及原列號；轉檔只處理結構，不補業務值。CLI 只讀正規化產物並驗證 manifest，以核定 config ID 和固定表頭區分兩來源。

本輪依共用 SOP 對兩來源逐人資料做原件獨立 oracle、平面產物、CLI JSON 與隔離庫逐列逐欄驗收；報表 view 衍生平均、正式資料寫入及正式資料驗收另案。`inventory.json` 的 profile 原為 `CANDIDATE_NOT_APPROVED`，本批來源已核定，不據此宣稱完整 migration 完成。
