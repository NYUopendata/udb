# 教18 raw 匯入契約候選

狀態：**LOCKED／Gate 1 主 agent 放行**。依[唯讀盤點](gate1-source-assessment.md)、[決策紀錄](decision-record.md)與[共用 SOP](../../../shared-workbook-normalization/migration-sop.md)。本文件只定義核定的 114 年教18校級 raw；Gate 2 證據另見[紀錄](gate2-red-record.md)。

## 已核定的範圍與目標

原件是 `/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室/教18.私立學校積欠教師薪資情形.xlsx` 的 `工作表1`，整檔 SHA-256 `0a38f364ac6e83b8f8113654a192d4a4c5786fa7ddb073c12670db21349a4203`。第 1 列十欄表頭，第 2–101 列為 114 學年度 100 校，每校一列；無重鍵、缺鍵或公式。1141208 公告僅版本對照：相同 100 鍵的欠薪旗標是換行 `■否`，核定平面檔則是 `否`。112／113 年其他來源、衍生 view、正式資料更正及發布另案。

目標表為正式 `dbo.sird_private_university_back_pay`。來源十欄為學年度、設立別、學校類別、學校代碼、學校名稱、是否積欠專任教師薪資情形、開始積欠時間、最後積欠時間、完成改善時間、欠薪理由。一來源列對應一目標 raw 列。設立別、學校類別及學校名稱保留追溯，不寫 raw；不得由校名猜測校鍵。

目標 14 欄全 NOT NULL：`rpt_seq int identity` PK；唯一鍵 `(serial_number int, year int, data_source varchar(12), university_key varchar(12))`；`back_pay varchar(1)`；`start_date/last_date/improvement_date varchar(19)`；`reason varchar(400)`；`active varchar(1)`、`trx_date varchar(19)`、`trx_user varchar(12)`、`trx_user_serial_key int`。無 default 或 FK。CLI 使用來源年度整數 `114`、`data_source=MOE`，查 `SYS_B_UNIVERSITY` 唯一 `ACTIVE=Y, IS_OLD=N` 現行鍵；不能硬編唯讀快照鍵。新列 `serial_number=1`、`active=N`、`trx_user=Robot`、`trx_user_serial_key=1`，由交易時鐘產 `trx_date`，SQL 產 identity。正式 114 `MOE` 已有 100 列，皆 `active=Y`，同來源按現行校鍵對應；來源校碼 `1036` 同時有舊校鍵，正式教18既存使用現行鍵。

## 業務值與既存資料

學年度須為 `114`，校碼為非空四位有效英數代碼（原件含 `1R02` 等宗教研修學院校碼）；無現行參照或多個有效現行參照均拒絕。欠薪旗標只接受 `是→Y`、`否→N`，真空白及其他字面整批拒絕；公告的 `■否` 不是核定輸入。核定來源 100 格均為字面 `否`。來源其餘四欄 400 格均為字面 `-`，正式 114 既存四欄亦均為 `-`；必須保留 `-`，不得改為 NULL 或空字串。三個時間欄與理由真空白、非字串或超過正式欄位長度時整批拒絕，不截短、不填造預設值；正式 `Chinese_Taiwan_Stroke_CI_AS` 的 `varchar` 以 CP950 編碼位元組長度核對 19／400。這些是依核定原件、正式 schema 及資料完整性推定的實作規則；使用者未逐欄另作裁定。

業務鍵 `(year,data_source,university_key)`。來源 `(學年度,學校代碼)` 重複時整批拒絕，即使各值相同也不取首列。單交易內檢查既存：同鍵五個業務欄 `back_pay/start_date/last_date/improvement_date/reason` 全同則忽略，既存 `ACTIVE`、稽核值與 identity 均不動；任一異值或同業務鍵多列則整批拒絕。若同年度、`MOE`、同校碼的任何 `IS_OLD=Y` 校鍵已有目標列，整批拒絕，問題 Excel 附該校來源原列、現行與舊校鍵及既存值；不得以現行鍵另建重複業務列。正式 114 校碼 `1036` 的舊鍵目前沒有教18既存列。缺少的現行鍵列於單一交易補入，新列 `ACTIVE=N`；SQL 失敗完整 rollback，既存不變，可重試。正式資料庫只允許 SELECT；本批寫入驗收限隔離資料庫。

## 正規化、問題 Excel 與輸出

本來源須有 JSON mapping，明列 `工作表1`、第 1 列十欄表頭、資料列 2–101、各欄位置、輸出表頭與原列號。共用 Python 從唯讀原件產生約定平面 Excel、轉換報告及 manifest，保留原件、mapping、產物 SHA；只做格式整理，不轉換 `否` 或四個 `-` 的業務值。CLI 僅接收平面產物及 manifest，檢查來源與產物 SHA、工作表、表頭、列號、列數及格式；不得另讀公告或提供原表相容解析路徑。JSON 預覽零寫入；如未查既存，明示不具備可提交判定。

拒絕時必須匯出 **Excel 問題資料列**，不使用 CSV。CLI `--error-output` 必填且路徑為 `.xlsx`，輸出一問題一列：原始 Excel 列號、完整來源十欄原字面，另附問題欄位、原因、衝突鍵及既存值；同來源列多個問題可輸出多列，每列仍附完整原列。結構或 SQL 問題若無特定來源列，原始 Excel 列號與十個原始欄均留空，檔案／資料庫定位資訊寫入問題欄位與原因。`.xlsx` 格式是使用者明示要求；固定欄位與一問題一列是為滿足完整問題資料列追溯而定的實作規則，並非使用者逐項明示。輸出路徑必須在可能寫 DB 前完成可寫性驗證；無法寫問題 Excel 時整批拒絕且零寫入，stderr 說明錯誤。問題活頁簿留本機核准位置，版控只存摘要和雜湊，不提交逐校原值。

來源重鍵、既存異值、來源或 manifest 篡改、參照缺漏或歧義、欄位錯誤與 SQL 故障都不得留下部分新增列。值欄真空白、非法旗標與欄位過長整批拒絕，逐個可判定錯格記問題 Excel；不得藉舊程式的弱驗證默許。問題檔須指出原始列號與所有可判定的錯格；既存衝突附業務鍵及既存值。預覽／匯入結果應分列來源 100、目標 100、新增、忽略、拒絕計數。

## 七階段與驗收案例

1. `ReadSource`：共用 Python 讀核定來源與 JSON mapping，保留十欄原值和原列。
2. `Validate`：Python 驗格式、產平面與追溯報告；CLI 驗雜湊、表頭、原列、欄值及年度。
3. `ApplyBusinessRules`：CLI 映射旗標、驗四個業務欄、來源重鍵及唯一現行學校參照。
4. `ShapeTarget`：逐來源列形成一個 raw 目標模型和 JSON 預覽。
5. `PrepareWrite`：單交易內檢查舊鍵與既存業務鍵，判定同值忽略、異值拒絕、新列待寫。
6. `Commit`：只新增缺少的列，故障全回滾。
7. `ProjectResult`：輸出各計數、Excel 問題資料列及環境界線。

Gate 2 須建立可編譯 stub、Expected Graph 及全部新行為的真實 assertion RED，主 agent 審查後才填實作。Gate 4 從原始 Excel 獨立建立 100 筆預期值，逐原列／十欄比對 Python、CLI JSON 和隔離 SQL；以 1141208 公告做版本差異對照。隔離 schema、唯一鍵、identity、現行／舊鍵，及初次匯入、保留 `ACTIVE=Y` 同值重匯、部分補列、異值拒絕、來源重鍵、問題 Excel 完整原列、真 SQL 故障 rollback／retry 均須驗證。正式庫僅 SELECT。
