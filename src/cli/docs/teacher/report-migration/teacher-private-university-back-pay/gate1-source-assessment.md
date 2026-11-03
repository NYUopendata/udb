# 教18 Gate 1 唯讀來源與目標盤點

盤點日期：2026-10-12。Worktree `/home/cys/core/projects/udb-teacher`、分支 `refactor/teacher`，起點 `54c2d5672d8affbb5f72ed7ceee94fbe7ecf37cd`，起點乾淨。原件根目錄 `/home/cys/external/plan-work/匯入資料`。原始 Excel 僅讀取，正式 `HEIP_114_PRODUCTION` 僅執行 SELECT；未修改正式資料。本文是事實盤點，尚非鎖定契約。

## 候選工作表

依 `inventory.json` 的七個候選工作表，以學年度為整數且校碼非空識別有效資料列。下表 SHA-256 為整個原檔雜湊。所有七個資料區前十欄無公式。

| 來源檔（相對於人事室所在年度目錄）／工作表 | 原檔 SHA-256 | 有效資料列 | 學年度與欠薪旗標 |
| --- | --- | --- | --- |
| 11210 `(1階)人事處-教9、教14~18.xlsx`／`公開資訊-----教18` | `c1346c8417b0d56b89833253604c2620fba1a522aef730de375580753e4866b6` | 3–108，共 106 | 112；否 102、是 4 |
| 11210 `教18.私立學校積欠教師薪資情形.xlsx`／`工作表2` | `2e66f7d9addc250b441acb7861b2989f4bc1577f26754c2f37d7b1e2368f779e` | 2–103，共 102 | 113；否 102 |
| 11310 `113年底校庫資料分析---來源是第2次修正資料_-_1131212教17新增慈濟科大.xlsx`／`公開-教18（113.2.1-113.10.15有無欠薪）` | `986fcf54354d0373d735d76ff2a9d50e2d27e17000e442b4b67ed765be097419` | 3–104，共 102 | 113；換行 `■否` 102 |
| 11310 `教18.私立學校積欠教師薪資情形.xlsx`／`工作表2` | `24c0e7bc4ad385a5bfd55eb3ccf9efa8f660074b5d736fe954d47ca938afd16c` | 2–103，共 102 | 113；否 102 |
| 11310 `教9、教14-18--來源是第2次修正資料 - 1131206帝文清稿.xlsx`／`公開-教18（113.2.1-113.10.15有無欠薪）` | `fdc281432f35d77c5ab8f2eacdf5cde31fc1a44eab8970a6274bb0ffae7a9db3` | 3–104，共 102 | 113；換行 `■否` 101、`■否` 1 |
| 11410 `1141208---提供高教司及校庫---公開教9、14、15、16、17、18計6表冊.xlsx`／`11410公開教18-1140201-1141015無` | `202417b6e6dde8fedc0d45e6697d5d8685e8d11a413c7d77ab00e91fc8914eef` | 3–102，共 100 | 114；換行 `■否` 100 |
| 11410 `教18.私立學校積欠教師薪資情形.xlsx`／`工作表1` | `0a38f364ac6e83b8f8113654a192d4a4c5786fa7ddb073c12670db21349a4203` | 2–101，共 100 | 114；否 100 |

112 第一份候選含多層表頭與行號欄；11210 獨立檔實際為 113 年 102 校。11310 兩份公告的值欄使用 `■否` 顯示，與平面檔的 `否` 表示不同。11410 獨立檔首列就是十欄表頭：學年度、設立別、學校類別、學校代碼、學校名稱、是否積欠專任教師薪資情形、開始積欠時間、最後積欠時間、完成改善時間、欠薪理由。1141208 公告首列為標題、第二列為表頭，校碼欄稱「統計處代碼」，旗標欄稱「是否有積欠專任教師薪資情形」，日期欄名稱也較長。兩份 114 來源的 100 個（年度、校碼）鍵一致；第六欄各有 100 個文字差異（`否` 對換行 `■否`），其他九欄同鍵同值。四個日期／理由欄均為字面 `-`，不是空白。

## 正確舊程式路徑

校級教18為 `ImportExcel/AgentMain.cs` 的 `button6_Click_1` → `PrivateUniversityBackPayProcessor` → `FrmPrivateUniversityBackPay` → `CreatePrivateUniversityBackPayCommandHandler` → `BatchInsertPrivateUniversityBackPayCommandHandler` → `dbo.sird_private_university_back_pay`。`FrmImportBaseForm` 讀取第一個 sheet，以首列表頭按 `Header` 屬性對應；檔名未辨識來源時預設 `MOE`。命令只用年度、校碼、欠薪旗標、三個時間、理由；校別、校類、校名不寫 raw。學校代碼查學校參照，`YesOrNo` 將 `是／否` 映射 `Y／N`，其餘字串轉大寫。每來源列寫一筆，`serial_number=1`，新列 `ACTIVE=N`、`trx_user=Robot`、`trx_user_serial_key=1`。舊路徑直接 bulk insert，無來源重鍵、同值重匯或既存異值政策。

`FrmFullTimeTeacherArrears` 寫的是另一張 `SIRD_FULL_TEACHER_ARREARS`，有教師姓名、單位與學期鍵；其 schema 不符合教18校級來源，不能作為本表冊匯入路徑。

## 正式資料庫唯讀事實

正式 `dbo.sird_private_university_back_pay` 有 14 個 NOT NULL 欄：`rpt_seq int identity` PK；`serial_number int`、`year int`、`data_source varchar(12)`、`university_key varchar(12)` 為唯一鍵；`back_pay varchar(1)`；`start_date`、`last_date`、`improvement_date` 各 `varchar(19)`；`reason varchar(400)`；`active varchar(1)`、`trx_date varchar(19)`、`trx_user varchar(12)`、`trx_user_serial_key int`。無資料庫 default 或外鍵。

正式 114 年 `MOE` 既存 100 筆、100 校，`serial_number=1`、`active=Y`、`back_pay=N`，其餘四個業務欄全為 `-`。與 114 平面來源 100 個校碼逐一對上，五個業務欄共 500 格零差。114 來源 100 校在 `SYS_B_UNIVERSITY` 各有唯一 `ACTIVE=Y`、`IS_OLD=N` 現行參照；校碼 `1036` 另有舊鍵，但教18的正式 114 既存列均綁現行鍵，無舊鍵既存衝突。正式表 111–114 年各有 109、106、102、100 筆 `MOE`／`active=Y`。

## 裁定狀態與後續

使用者已裁定本批只處理 11410 的 114 學年度 100 校，112／113 年其他來源另案；以獨立平面檔「教18.私立學校積欠教師薪資情形.xlsx／工作表1」為核定原件，1141208 公告只作版本對照。資料來源 `MOE`、唯一現行校鍵，正式庫僅 SELECT。重匯採（年度、來源、現行校鍵）業務鍵；來源重鍵拒絕，既存同值忽略且 `ACTIVE` 不變，異值整批拒絕，新列 `ACTIVE=N`。使用者要求拒絕時匯出 **Excel 問題資料列**，不得用 CSV 代替。四個 `-` 保留原值、無效值整批拒絕，以及問題活頁簿每問題一列並附完整原始十欄與原列號，是依核定原件、正式 schema 與 Excel 問題資料列要求所作的實作決定；使用者未逐項明示。完整區分見[決策紀錄](decision-record.md)。主 agent 已審核放行 Gate 1。
