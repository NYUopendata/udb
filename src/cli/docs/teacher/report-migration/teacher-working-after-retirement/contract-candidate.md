# 教14 114 學年度匯入契約

狀態：**LOCKED**。使用者規則已核定，2026-10-12 主 agent Gate 1 審查通過。來源證據見 [Gate 1 盤點](gate1-source-assessment.md)；共通流程依 [migration SOP](../../../shared-workbook-normalization/migration-sop.md)。本契約不代表前處理、RED、CLI 或隔離 SQL 已通過。

## 範圍與來源

- 本批只處理 **114 學年度**教育部人事室教14 raw，目標 `dbo.SIRD_WORKING_AFTER_RETIREMENT`。112／113 年、衍生 view、正式庫匯入及發布另案。
- 核定原件：本機 `/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室/教14.公立學校、政府機關(構)退休再任私立學校人數.xlsx`；`工作表1`、表頭第 1 列、資料第 2–101 列，100 校、9 欄；SHA-256 `bc5b6389e6fdc025fc1ae8ad8b37d70a80593b6a71d1e305ad94f1a7319903bb`。原件唯讀。
- 1141208 人事室整包的 `教14` 僅作版本對照。兩檔 100 校×9 值逐格相同；整包第 8 欄與說明稱「專任職員」，本批依核定平面原件「再任專任職技人員人數」沿用 `position=vocational`，不擴張為公告版本的職員定義。
- 每個來源均需 JSON mapping；本批 mapping 為 [normalization-moe.json](normalization-moe.json)。平面原件仍經共用 Python 產出新平面 Excel、轉換報告及 manifest；僅複製原檔或建立雜湊不算完成前處理。
- CLI 只接受共用 Python 產物與 manifest／轉換報告，核對 `configId`、`sourceSheet`、核定 `sourceSha256`、mapping 實際 `configSha256`、實收平面 `outputSha256`、報告 `validationReportSha256`、報告成功狀態、`dataRowCount=100`，以及 `sourceRowMapping` 一對一完整覆蓋原件第 2–101 列。任何來源、雜湊、表頭、列數或追溯錯誤都拒絕，不改讀原件或公告。

## 正式 schema 與欄位語意

正式目標有 11 個 NOT NULL 欄：`rpt_seq int identity` 主鍵；`serial_number int`、`year int`、`data_source varchar(12)`、`university_key varchar(12)`、`position varchar(20)`、`count int`、`active varchar(1)`、`trx_date varchar(19)`、`trx_user varchar(12)`、`trx_user_serial_key int`。唯一鍵為 `(serial_number, year, data_source, university_key, position)`，無 default 或 FK。正式欄名是 `trx_user`；舊 DataTable 的 `TRX_USER_KEY` 不能照抄。

| 原件欄位 | 目標與規則 |
| --- | --- |
| 學年度 | 必須為 114，寫 `year=114`；仍須逐列驗證，不能從檔名代替 |
| 學校代碼 | 以 `SYS_B_UNIVERSITY.UNIVERSITY_ID` 查現行有效 `UNIVERSITY_KEY`；無對應或歧義整批拒絕，不假設 serial 1 |
| 設立別、學校類別、學校名稱 | 保留原值與列追溯；目標無相應欄，不用校名代替校碼 |
| 小計 | 非負整數，必須等於同列三分項和；只驗證，不新增第四筆 raw |
| 再任專任教師人數 | 每校一筆 `position=regular`、`count` 原值 |
| 再任專任職技人員人數 | 每校一筆 `position=vocational`、`count` 原值 |
| 再任專任研究人員人數 | 每校一筆 `position=research`、`count` 原值 |

四個計數欄只接受 int32 範圍的非負整數；空白、非整數、負數、溢位或小計不等於三分項時，指出原件列號與欄名並整批拒絕。零值合法，每校仍展開三筆。核定來源的四欄皆為整數，各校小計相符；合計為小計 504、教師 427、職技 76、研究 1。

新列固定 `serial_number=1`、`data_source=MOE`、`active=N`、`trx_user=Robot`、`trx_user_serial_key=1`；`trx_date` 由 CLI 共用交易時鐘填入且符合 `varchar(19)`，`rpt_seq` 由 SQL identity 分配。`MOE` 由核定來源 profile 決定，不從檔名猜測。正式 114 既存 `MOE` 是 100 校×3＝300 筆、`active=Y`，與原件三分項逐值同值；僅供唯讀對照。

## 既有行為與核准變更

舊 `FrmWorkingAfterRetirement` 只取年度、校碼及三分項，寫三職位、`serial_number=1`、新列 `active=N`，不驗小計。舊 `Count.FromString` 用 `int.TryParse`，錯值會變 0；bulk 寫入捕捉例外不往上拋，來源重列與既存同值重匯也無明確政策。本批核准四欄嚴格驗證、小計驗算、來源重列拒絕、同值忽略、異值拒絕與交易完整回滾。三職位標籤與新列 `N` 沿用舊行為；既存 `Y` 保持。

## 業務鍵、重匯與錯誤處理

- 業務鍵為 `(serial_number=1, year, data_source=MOE, university_key, position)`。來源同校重列會產生同業務鍵，整批拒絕，不保留首列。
- 既存同鍵、`count` 同值就忽略，不更新 `active`、identity 或稽核欄；同鍵異值則整批拒絕。允許僅補入缺失職位，新增列一律 `active=N`。
- 查核既存及新增寫入須在單一交易範圍；參照、數值、來源、衝突或 SQL 失敗不得留下本批部分寫入。保留既存資料執行重匯、回滾及重試。JSON／預覽不可寫入資料庫。
- 年度、表頭、來源列映射、參照、型別、長度、重列或雜湊不符時明確拒絕；CLI 不回退原始格式解析，也不清空驗收庫繞過重匯。

## 七階段職責與驗收

1. `ReadSource`：讀共用 Python 平面產物與 manifest，取得來源列對應。
2. `Validate`：核對來源／mapping／產物／報告雜湊及成功狀態、9 欄表頭、100 列與第 2–101 列追溯、年度及來源欄。
3. `ApplyBusinessRules`：逐列驗四個非負整數、小計、學校參照；錯誤指出原列／欄位，形成三職位計數。
4. `ShapeTarget`：100 校列展開 300 筆目標模型與可追溯 JSON 預覽。
5. `PrepareWrite`：交易內檢查來源及既存業務鍵、分類新增／同值忽略／異值拒絕、核對目標型別與長度。
6. `Commit`：原子寫入新增列；故障完整回滾，既存不變。
7. `ProjectResult`：回報來源、展開、新增、忽略、拒絕筆數與原因，不把正式唯讀對照記作匯入結果。

驗收至少涵蓋：原件 100×9 格與 Python 產物逐格逐列對帳及 manifest／報告完整性；來源與 mapping SHA 篡改拒絕；獨立原件 oracle 對 CLI JSON／隔離 SQL 300 筆逐鍵逐欄及 427／76／1 合計；零值校、含字母校碼、校鍵 serial 非 1；空白、非整數、負數、溢位、小計不符的整批拒絕與原列欄名；來源重列、保留既存同值重匯、部分補列、異值拒絕、新列 `N`／既存 `Y`；真 SQL 故障完整 rollback、既存不變及 retry；JSON／預覽零寫入。正式 schema／參照快照、隔離環境與正式庫分別標示，正式庫保持 SELECT only。

Gate 2 須建立可編譯骨架、Expected Graph 與逐案可審 Behavior RED，經主 agent 放行後才填充實作。
