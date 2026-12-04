# DataTable schema、關聯與 Docker 資料庫

## Schema 權威分層

[datatable-schema.json](evidence/datatable-schema.json) 已擷取全部19個factory的欄位順序、CLR型別、MaxLength及EDMX SSDL。I4已由正式庫唯讀取得[26表實體metadata](../../../docker/ulist-import-mssql/full-schema-source.json)，包含19目標表及7參照表、415欄、20個IDENTITY；PK／unique、default、CHECK／FK／trigger、collation均列入查詢範圍。本次26表沒有CHECK、FK或trigger，不能將邏輯關聯誤當成資料庫會自動保護的FK。

[容器DDL](../../../docker/ulist-import-mssql/01-legacy-schema.sql)已重建並逐欄回讀驗證所擷取屬性；教師表歷史刪欄的內部column_id缺號不仿造，欄名順序保留並要求明示ColumnMappings。未複製filegroup、統計資料、壓縮或伺服器設定，不宣稱整個正式環境已複製。正式庫只SELECT，建庫及寫入測試全部在獨立容器。

| 類別 | 表 | DataTable 欄位數 | 用途 |
|---|---|---:|---|
| 主資料 | SYS_B_UNIVERSITY | 18 | 期間、學校、來源外部ID、類別、批次 |
| 主資料 | SYS_B_UNIVERSITY_DETAIL | 11 | 沿革 |
| 主資料 | SYS_B_UNIVERSITY_AREA | 21 | 校區、地址與聯絡 |
| 主資料 | SYS_B_UNIT | 20 | 行政／其他學術單位 |
| 主資料 | SYS_B_COLLEGE | 10 | 學院 |
| 主資料 | SYS_B_DEPARTMENT | 20 | 系所與ISCED |
| 主資料 | SYS_B_DEP_DET | 22 | 學制、招生狀態、學分年限 |
| 主資料 | SYS_B_TEACHER | 31 | 主管／教師、學歷、聯絡、代理 |
| 關係 | SYS_B_UNI_TEA | 10 | 校／行政聘任 |
| 關係 | SYS_B_COL_TEA | 10 | 院聘任 |
| 關係 | SYS_B_DEP_TEA | 10 | 系聘任 |
| 關係 | SYS_B_COLLEGE_GROUP | 9 | 學院與系所 |
| 錯誤 | SYS_B_COLLEGE_WRONG | 11 | 學院無法掛接 |
| 錯誤 | SYS_B_DEPARTMENT_WRONG | 20 | 系所無法掛接 |
| 錯誤 | SYS_B_DEP_DET_WRONG | 25 | 學制無法掛接 |
| 錯誤 | SYS_B_TEACHER_WRONG | 37 | 無法匯入的主管／教師及來源 |
| 問題 | SBR_IMPORT_ERROR | 13 | 業務品質問題、類型、關聯資料鍵 |
| 專長檢核 | QC_TEACHER_EXPERTISE | 14 | 待確認專長差異及歷史值 |
| 實體化資料 | SYS_RPT_TEACHER_QUERY | 28 | 教師查詢展示資料 |

17 表來自 UlistDataTable，另外兩表來自兩個 Form 的 `Data()`。`SYS_B_UNIVERSITY` DataTable 未包含 EDMX 的 RPT_SEQ；其餘18表欄名集合相符，但不表示型別、順序或實體 constraint 已驗證。

## 已觀察到的實質差異

| 項目 | 觀察 | 實作／驗收要求 |
|---|---|---|
| 教師專長長度 | SYS_B_TEACHER.EXPERTISE=nvarchar(450)，QC.HIS_EXPERTISE=nvarchar(250)，查詢表.EXPERTISE=nvarchar(250) | 分別測250／251／450／451；不得在差異或查詢產製時無聲截斷；schema調整另列變更 |
| 學分／年限 | DataTable decimal，實體numeric(18,0) | I4容器SqlBulkCopy實測1.25→1、1.50→2、-1.50→-2；保留舊型別，完整匯入須回報原值及儲存精度變化，不無聲捨入或宣稱原值已完整保存。未變更schema |
| 交易時間 | 多表 TRX_DATE 為 nvarchar(19) | 使用鎖定格式，不假設 datetime；新版 ledger 可用 datetime2但不改legacy欄位 |
| ACTIVE | 不同表長度不同，SYS_B_DEP_DET 可達100 | 語意仍依明示候選／發布政策，不以 SQL 長度推導 enum |
| RPT_SEQ | 多數 SSDL 標 Identity；DataTable 設 AutoIncrement | 不預估 identity值，不以本地列號當實際鍵；明確 ColumnMappings 排除 DB-generated 欄 |
| entity key | 多數是RPT_SEQ，WRONG表為複合鍵，查詢表為TEACHER_QUERY_KEY＋SERIAL | 不把每表第一個欄位一律當PK |
| 錯誤教師 | 沒有與正常教師同樣的IMPORT_TYPE欄 | 用新批次ledger精確篩選，不改用時間範圍猜批次 |

## 邏輯關聯圖

下圖表達程式使用的業務關係，不表示這些 FK 已存在於正式庫。

```mermaid
erDiagram
  SYS_B_PERIOD ||--o{ SYS_B_UNIVERSITY : period
  SYS_B_UNIVERSITY ||--o{ SYS_B_UNIVERSITY_DETAIL : histories
  SYS_B_UNIVERSITY ||--o{ SYS_B_UNIVERSITY_AREA : campuses
  SYS_B_UNIVERSITY ||--o{ SYS_B_UNIT : units
  SYS_B_UNIVERSITY ||--o{ SYS_B_COLLEGE : colleges
  SYS_B_COLLEGE ||--o{ SYS_B_COLLEGE_GROUP : membership
  SYS_B_COLLEGE_GROUP }o--|| SYS_B_DEPARTMENT : department
  SYS_B_DEPARTMENT ||--o{ SYS_B_DEP_DET : programs
  SYS_B_UNIVERSITY ||--o{ SYS_B_UNI_TEA : appointments
  SYS_B_COLLEGE ||--o{ SYS_B_COL_TEA : appointments
  SYS_B_DEPARTMENT ||--o{ SYS_B_DEP_TEA : appointments
  SYS_B_TEACHER ||--o{ SYS_B_UNI_TEA : person
  SYS_B_TEACHER ||--o{ SYS_B_COL_TEA : person
  SYS_B_TEACHER ||--o{ SYS_B_DEP_TEA : person
  SYS_B_TEACHER ||--o{ QC_TEACHER_EXPERTISE : review_reference
  SYS_B_TEACHER ||--o{ SYS_RPT_TEACHER_QUERY : projection
```

QC.TEACHER_KEY 也可能指向 SYS_B_TEACHER_WRONG，必須合併 DATA_SOURCE 判斷，不能直接對正常教師加單一 FK。錯誤表以外部ID保存無法掛接的列；SBR_IMPORT_ERROR 的 DATA_KEY 依 TABLE_NAME／表單語意解釋。

## 參照資產與缺口

| 資產 | 使用者 | 本次證據／缺口 |
|---|---|---|
| SYS_B_PERIOD | 全部命令 | SSDL存在；YEAR＋SEMESTER唯一結果要驗證 |
| SYS_RPT_MST | 舊錯誤教師歷史比較 | SSDL存在；不能與PERIOD_KEY混為同一種鍵 |
| SYS_SYSTEM_DET | 匯入、查詢、書冊 | 高教與技專兩種代碼欄；需要完整字典快照 |
| SSYS_COMBOBOX_LIST | 查詢資料、舊錯誤報表 | BUILD_TYPE、UNIVERSITY_TYPE、RANK、ERROR_DATA_KIND等 |
| 格式附錄縣市／職級 | 匯入 | 已下載格式含名稱及職級清單；不等於SQL內部代碼字典 |
| 縣市／行政區／郵遞區號對照 | 校區 | 追查Public.GetCountID與相關查詢；需鎖定版本 |
| ORAGAN_RELATION | 書冊 | SSDL存在；名稱拼字照舊，需排序／對照值 |
| SYS_QUERY_EDU_SYSTEM | 書冊 | SSDL存在；QUERY_EDU_SYSTEM、SORING_CODE等 |
| ULISTBOOK_UNIVERSITY_LIST | 書冊 | 既有ERD封存及I4實體定義均已取得；metadata保留原文，尚未參數化或部署驗收 |
| SEQ_RPT 配號機制 | 寫入命令 | IPEntities.GetsysKey讀寫SYS_SEQ.NOW_VALUE，Convert.ToInt32後遞增、轉12碼大寫十六進位；不是SQL SEQUENCE。I4容器已驗證呼叫端交易與並行配號 |

### I4配號等價及交易邊界

`SqlReportKeyAllocator`以一次批次SQL及UPDLOCK／HOLDLOCK配置範圍；只接受開啟的同連線交易，不自行commit。保留舊版12碼大寫十六進位與Int32容量；超出容量拒絕，不沿用溢位產生重複鍵的缺陷。原碼未使用START_VAL／MAX_VAL／ID_LEN，本批也未擅自重新詮釋。零筆不消耗鍵，缺失或NULL計數不自建；來源未讀取正式配號值，容器全部合成起始計數。

11項xUnit容器案例包含8個並行交易的800鍵無重複、配號與學院資料共同回滾、容量、跨連線拒絕及真實欄位精度／專長長度。完整import／ledger尚未整合，不能把此結果當整批19表寫入已驗收。基準字典仍需凍結快照；現有metadata不包含業務資料或字典種子。

## Docker 建置計畫

獨立 `docker/ulist-import-mssql/`，使用已確認可供應的 SQL Server image digest、獨立 project name／網路／隨機 loopback port／fresh volume，資料庫名 `UlistAcceptance_<runid>`。測試前驗證 container ID、DB name、測試標記與空基準；secret 從環境或repo外檔案供應，不寫receipt。

| 建置資產 | 責任 | 目前狀態／門檻 |
|---|---|---|
| 00-create-database.sql | 建隔離DB與必要collation | 不包含正式DB名稱／USE正式庫 |
| 01-legacy-schema.sql | 19表＋參照表的 CREATE TABLE | I4已完成26表容器重建及實體metadata回讀比對 |
| 02-reference-seed.sql | 固定年度學期與代碼／字典 | 每組查找0／1／多筆案例；字典具來源與hash |
| 03-operational-ledger.sql | 本CLI的run／row-map／artifact receipt | 唯一batch identity，保留SourceRowId→DB鍵 |
| 04-book-views.sql | 出版View及必要排序 | 定義未取得前不能宣稱書冊等價 |
| 05-fixture-history.sql | 前批教師與正常／錯誤人員fixture | 使用合成小資料，不將實人資料寫入Git |
| schema-manifest.json | 每段SQL hash、來源、缺省與刻意差異 | 再建新容器結果可重現 |

SSDL擷取可作 CREATE TABLE 草稿輸入；每表型別／長度／precision／scale／nullable／identity先逐欄比對，再補索引及約束。合成模型測試庫與相容性驗收庫明確區分；缺正式schema資料只能宣稱模型層驗證，不能作完整相容證據。

## 寫入、重跑與範圍保護

先讀取並驗證全部reference、建立ImportPlan與預期鍵數，再開單一交易。依父表→子表→關係→issue→receipt順序寫入；所有SqlBulkCopy使用同一連線與外部transaction。對RPT_SEQ讓資料庫生成，對業務鍵由可驗證的allocator配給，回傳實際RowMap。

Operational ledger 是新版必要能力：保存BatchId、SourceRowId、TargetTable、TargetKey、row disposition及產物狀態。它不能只是log，需和該次業務寫入同交易。若部署環境不允許新增ledger，需先核定同等冪等與追蹤方案；不能退回TRX_DATE範圍查找。

相同batch重跑不得重覆插入、消耗不必要鍵或新增QC；不同來源教師列不得去重。section=first／second／third對應IMPORT_TYPE，BatchId識別修訂。新的修訂批次以明示replace-batch原子更新所選版本並保留舊批資料／人工紀錄，未指定則Conflict。`create-material-view` 只能在選定範圍替換查詢資料；其餘年度、來源、批次的語意摘要必須保持不變。

SQL錯誤全交易rollback；確認資料表與ledger未改變。原生identity／sequence可能保留缺號，不宣稱rollback後計數器必然復原；應驗證無資料殘留、無鍵重用、下次配置安全。只有明訂transactional allocator才驗證其數值回復。

## 外部 SQL 的使用方式

`plan-work/語法/一覽表` 32份SQL作驗證需求參考：表1～14錯誤清單、無法匯入資料、學院／系／學制數、教師專長與出版查詢。多份固定112或114，部分使用DISTINCT掩蓋join重複；`SQLQuery1.sql` 有依時間DELETE。不得整包執行。

將有效查詢改為參數化、批次精確篩選的 acceptance queries，另外用anti-join、群組多重性與逐值期望表證明完整性。舊SQL count只作交叉檢查，不能取代獨立oracle。
