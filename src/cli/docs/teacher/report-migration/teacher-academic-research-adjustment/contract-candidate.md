# 教17 raw 匯入契約候選

狀態：**LOCKED，2026-10-12 主 agent Gate 1 放行**。依[唯讀盤點](gate1-source-assessment.md)、[決策紀錄](decision-record.md)及[共用 SOP](../../../shared-workbook-normalization/migration-sop.md)執行。本契約只涵蓋教17 raw 的指定來源與隔離驗收；不代表 Gate 2、CLI、正式匯入或發布完成。

## 核定來源與範圍

原件為 `/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室/教17.私立學校調整學術研究加給情形.xlsx`，`工作表1`，SHA-256 `797f3eb2b172044d58103fb6ddaaaed8e54e3eb69b67fef5ecf22c80b9ef0149`。第 1 列為九欄表頭，第 2–201 列 200 筆：113 年下學期 100 筆、114 年上學期 100 筆，同一 100 校各兩期。不得因來源放在 `11410` 目錄而把 113 下改寫為 114 年。11210、11310 的獨立來源、衍生 view、正式資料更正與發布均不在本批。`1141208` 整包公告 `11410公開教17` 只作版本對照：200 鍵相同，但 69 筆「是」有括號說明，131 筆「否」的支給／協議欄是真空白；平面原件相應為 `是`、`-`、`-`。公告不得悄悄替換核定原值。

目標 `dbo.sird_payment_of_academic_research`。來源九欄依序為 `學年度, 學期, 設立別, 學校類別, 學校代碼, 學校名稱, 是否調整, 支給數額調整情形, 經教師協議同意調整`。一來源列產一 raw 列。前六欄中的設立別、學校類別與學校名稱保留在來源追溯，不寫目標表；不得用校名猜測校鍵。兩個期間依 `SYS_RPT_MST` 的有效唯一參照取得 `period_key`（正式唯讀快照：113/2 `00001F02B421`、114/1 `00002090C5F2`），不可硬編快照鍵。學校代碼查 `SYS_B_UNIVERSITY` 唯一 `ACTIVE=Y, IS_OLD=N` 現行鍵；無參照或多個現行鍵拒絕。原件 100 校均有唯一現行鍵，正式兩期既存列也都使用現行鍵。

## 欄位與業務規則

正式目標 12 欄全 NOT NULL：`rpt_seq int identity` PK；`serial_number int`、`period_key varchar(12)`、`data_source varchar(12)`、`university_key varchar(12)`、`adjustment varchar(1)`、`payment varchar(1)`、`agreement varchar(25)`、`active varchar(1)`、`trx_date varchar(19)`、`trx_user varchar(12)`、`trx_user_serial_key int`。唯一鍵 `(serial_number, period_key, data_source, university_key, adjustment)`，無 default、FK。新列固定 `serial_number=1`、`data_source=MOE`、`active=N`、`trx_user=Robot`、`trx_user_serial_key=1`；`trx_date` 由 CLI 匯入交易時鐘提供且符合 19 字元格式；`rpt_seq` 交由 SQL identity。使用正式欄名 `trx_user`，不照抄舊 DataTable 的 `TRX_USER_KEY`。

| 來源欄 | 允許原值與目標映射 | 拒絕條件 |
| --- | --- | --- |
| 學年度、學期 | 僅 `(113,下)` 或 `(114,上)`；學期轉 `2` 或 `1` 查期間鍵 | 空白、其他年份／學期組合、期間參照缺漏或歧義 |
| 學校代碼 | 四位校碼查唯一現行校鍵 | 空白、無效校碼、無參照或多個現行鍵；同校同期來源重列 |
| 是否調整 | `是→Y`、`否→N` | 空白、公告擴充文字或其他未列值；不截短至 `varchar(1)` |
| 支給數額調整情形 | `調高→h`、`調低→l`、`-→-` | 空白或未列值；與「是否調整」不一致：`Y` 必為調高／調低，`N` 必為 `-` |
| 經教師協議同意調整 | `全部完成→finished`、`部分完成→partially_finished`、`-→-` | 空白或未列值；`Y` 必有完成狀態，`N` 必為 `-` |

原件三欄分布：`是` 69、`否` 131；`調高` 68、`調低` 1、`-` 131；`全部完成` 68、`部分完成` 1、`-` 131。三欄無真空白。`部分完成→partially_finished` 是本次核准的新映射，與舊程式 `part` 不同；不得把兩者視為相等。舊程式尚支援 `全部同意／部分同意／全部不同意` 等舊年度值，本批核定原件沒有這些值，CLI 對本批拒絕而不自動轉換。來源校名保留原值與原列號，不對照現行校名做資料變更。

## 格式、重匯及錯誤輸出

每個核定來源都須有 JSON mapping，明列工作表、第 1 列九欄表頭、資料列 2–201、欄位位置、輸出表頭及原列追溯。原件唯讀，經共用 Python 正規化為約定平面 Excel、轉換報告及 manifest，保留原件、mapping、產物雜湊；Python 只做格式轉換，不把 `是／否`、`部分完成`、`-` 轉成業務代碼。CLI 僅讀平面產物與 manifest，核對 SHA、來源工作表、列數／列號、表頭及約定欄型；不讀公告或回退解析原始 Excel。任何來源、mapping、report、manifest、產物互相不符皆整批拒絕。

業務鍵為 `(period_key, data_source, university_key)`；來源以 `(學年度, 學期, 學校代碼)` 判重。來源重鍵整批拒絕，即使三個值相同也不取首列。正式唯一鍵含 `adjustment`，不能代替業務鍵：若同校同期既存異旗標，依業務鍵視為異值衝突，不得另插一列。匯入準備階段在同一交易中按業務鍵檢查既存：三個業務欄 `adjustment/payment/agreement` 全同則忽略，既存 `ACTIVE`、稽核欄與 identity 保持；任一不同則整批拒絕。若既存同業務鍵多列，亦整批拒絕，不能挑一筆。來源沒有任何舊校鍵，但若同校碼／期間／來源在目標已使用舊校鍵，應拒絕，避免舊鍵與現行鍵兩列並存。缺少的列可在單一交易補入，新增 `ACTIVE=N`；真 SQL 錯誤完整 rollback，既存資料不變，可重試。正式庫只有 SELECT 權限範圍；所有寫入驗收只在隔離庫進行。

CLI `import` 與 JSON 預覽均要求 `--error-output` 指向可寫的本機 UTF-8 CSV 路徑；開始資料庫寫入前先驗證清單可建立。固定欄位順序：`source_row,university_id,column_name,raw_value,reason,conflict_key,existing_value`。一個問題一列，按來源列、原件欄順序、原因及衝突鍵穩定排序。`source_row` 是原始 Excel 列號；無法歸屬特定原列的檔案完整性或 SQL 錯誤可留空，`column_name` 寫 `source/manifest/config/database`。`raw_value` 保留來源原字面，`conflict_key` 記期間／來源／現行或舊校鍵；`existing_value` 記既存三欄及必要的 `ACTIVE`／校鍵，無既存值留空。問題 CSV 留本機核准位置，不提交逐校原值到 git；提交證據只記必要摘要、規則與索引。

CLI 語法本身錯誤（未知／重複／未配值選項、`--target` 缺漏或非 `json|mssql`、`--error-output` 缺漏或副檔名非 `.csv`）回 usage exit **64**；尚無可用清單位置時無法匯出 CSV。只要已提供語法正確的 `--error-output`，`--file`／`--manifest`／`--config` 缺漏、錯副檔名或檔案不存在都屬來源契約拒絕，先完成清單可寫 preflight，再匯出固定七欄問題 CSV、exit **2**，不進資料庫。來源列缺期間或校參照時，仍須檢查並收集該列所有可判定的業務格錯誤，不因缺參照而漏列。

以下全部屬整批拒絕且不得留下新列，凡可判定的問題都須輸出清單：

1. 來源契約不符：原件／mapping／產物／報告／manifest SHA 不符、工作表／表頭／原列範圍／列數錯、重排或缺列、額外來源列、非核定來源；問題需指出失敗的檔案／欄位與實際值。無法建立問題清單時仍拒絕，於 stderr 報明輸出失敗，零寫入。
2. 列值不合法：學年度／學期組合錯、校碼空白或無效、三個業務欄空白／未列值、旗標與後兩欄矛盾。每個有問題的來源格獨立輸出原始列號、欄名、原值與原因；不以舊程式預設 `-` 掩蓋錯值。
3. 來源／參照錯誤：同一 `(學年度,學期,學校代碼)` 來源重複、期間參照缺漏／多筆、學校現行參照缺漏／多筆、同校碼舊鍵既存；清單列出涉及來源列與衝突鍵／既存值。
4. 既存資料衝突：同業務鍵多列、同鍵三個業務欄任一異值，包含正式唯一鍵未涵蓋的異 `adjustment`；清單逐欄列原值、目標值／既存值及業務鍵，整批 rollback。
5. SQL 約束或寫入故障：交易 rollback 後輸出 `database` 問題（可附可安全呈現的約束與錯誤代碼），零新增且既存不變；不得將資料庫故障誤報為來源同值忽略。

預覽只核來源、manifest、參照及轉換，零寫入；不查既存衝突時須明示 `existingConflictCheck=not_run`、`committable=false`、`written=0`，不得宣稱可提交。預覽可拒絕來源／參照錯誤並匯出 CSV。匯入結果區分來源 200 筆、目標 200 筆、新增、忽略及拒絕；拒絕時新增為零。

## 七階段職責與驗收

1. `ReadSource`：共用 Python 取得原件及 JSON mapping，保留來源位置與原始九欄。
2. `Validate`：Python 核對工作表／結構並產平面、轉換報告、manifest；CLI 驗證雜湊、原列、表頭和指定版本，來源不符拒絕。
3. `ApplyBusinessRules`：CLI 驗兩期、校碼、三個枚舉、三欄一致性及來源重鍵，查唯一現行參照，累積問題清單。
4. `ShapeTarget`：逐原列生成一目標 raw 列與可追溯 JSON 預覽；`部分完成` 轉 `partially_finished`。
5. `PrepareWrite`：單一交易內檢查舊鍵、既存業務鍵及三欄同值／異值，異常整批拒絕。
6. `Commit`：只插入缺少的現行鍵列，新增 `ACTIVE=N`；故障完整 rollback。
7. `ProjectResult`：輸出來源／目標／新增／忽略／拒絕計數，拒絕時寫固定欄位問題 CSV；紀錄零正式寫入的環境界線。

Gate 2 應建立可編譯 stub、Expected Graph 及逐案例 Behavior RED，主 agent 審查後才實作。Gate 4 由原始 Excel 獨立建立 200 筆預期值，逐來源列／九欄比對 Python 平面、CLI JSON 及隔離 SQL；公告 200 鍵及差異另行對照。驗收包括期間查詢、現行與舊校鍵、`部分完成` 精確值、重複來源、錯枚舉／空白／矛盾欄、manifest 篡改、既存同值忽略與 `ACTIVE=Y` 保留、部分補列、異值衝突、舊鍵衝突、問題 CSV 欄位與穩定排序、實際 SQL 故障的 rollback／retry。隔離庫 schema、參照、唯一鍵、identity 需與正式快照比對；正式資料庫只作唯讀參照。完成 Gate 2–4 並經主 agent 審查後才更新清單與範圍內 commit。
