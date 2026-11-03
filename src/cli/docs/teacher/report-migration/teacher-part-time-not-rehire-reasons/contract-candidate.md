# 教16 114 學年度匯入契約候選

狀態：**LOCKED，2026-10-12 主 agent Gate 1 放行**。來源事實見[Gate 1 盤點](gate1-source-assessment.md)，使用者裁定及既存舊鍵安全守衛見[決策紀錄](decision-record.md)，共通關卡依[migration SOP](../../../shared-workbook-normalization/migration-sop.md)。本契約不代表前處理、RED、CLI 或隔離 SQL 已通過。

## 範圍、來源與輸出

本批**已核定只處理 114 學年度**教育部人事室「教16.兼任教師不予再聘理由」，目標 `dbo.sird_part_time_teacher_not_rehire_reasons`。**核定原件**是獨立平面檔 `教16.兼任教師不予再聘理由.xlsx` 的 `工作表1`，147 校，來源第 2–148 列，SHA-256 `b7ff9ca17cad678b7268f5c42666fe54524cad7a7972960cfc9a536ae05cf8b9`；公告 `114-教16` 只供版本比對，兩版扣除公告獨有學期欄後 147×24 格同值。公告學期 `1` 僅記來源事實；目標與舊匯入都無學期欄。112／113、衍生 view、正式寫入及發布不在本批範圍。

每個核定來源都必須有 JSON mapping，經共用 Python 產出約定平面 Excel、轉換報告與 manifest。Python 只處理表頭與來源列追溯，不替 CLI 代判數值或總計。CLI 只接收核定 mapping 產物，核對原件／mapping／平面／報告 SHA、來源工作表、原列範圍、表頭及列數，不回讀原始 Excel 或公告。正式目標無學期欄；公告學期不形成額外 raw 欄或資料列。

## 欄位與目標模型候選

正式目標 11 個 NOT NULL 欄：`rpt_seq int identity` 主鍵；`serial_number int`、`year int`、`data_source varchar(12)`、`university_key varchar(12)`、`reasons varchar(20)`、`count int`、`active varchar(1)`、`trx_date varchar(19)`、`trx_user varchar(12)`、`trx_user_serial_key int`。唯一鍵為 `(serial_number, year, data_source, university_key, reasons)`；沒有 default、FK 或 semester。新 CLI 應映射正式 `trx_user`，不照抄舊 DataTable 的 `TRX_USER_KEY`。

| 來源欄位 | 候選處理 |
| --- | --- |
| 學年度 | 逐列必須為 114，寫 `year=114` |
| 學校代碼 | 查 `SYS_B_UNIVERSITY.UNIVERSITY_ID`，明確取得唯一現行 `UNIVERSITY_KEY`；`0007` 使用現行鍵 `00001820B2E6`，舊鍵既存資料觸發整批衝突拒絕 |
| 設立別、學校類別、學校名稱 | 保留原值與原列追溯，目標無對應欄；三個法人全名差異不得默默改寫 |
| 總計 | 已核定為非負 int32，與同列 18 理由和相等；只驗證，不多生成一筆 raw |
| 18 個理由欄 | 依舊 `NotRehireReason` 順序逐欄對應 `reasons='1'`…`'18'`，每校展開 18 筆，零仍保留 |

新列固定 `serial_number=1`、`data_source=MOE`、`active=N`、`trx_user=Robot`、`trx_user_serial_key=1`；`trx_date` 符合 19 字元格式，由 CLI 交易時鐘提供；`rpt_seq` 交由 identity。來源 147 校展開 2,646 筆；18 理由合計 9,480。正式 114 既存 2,646 筆、全 `MOE` 且 `ACTIVE=Y`，與來源按校碼、理由、計數相符，僅供唯讀對照。

## 舊行為與建議變更

舊路徑展開 18 理由，不驗來源「總計」；錯數字透過 `int.TryParse` 變 0，直接 bulk insert，沒有來源重列或同值重匯判斷。核定的新規則嚴格驗證總計與理由、有問題時匯出錯誤清單並整批拒絕；來源重鍵／既存異值整批拒絕、同值忽略、交易回滾。理由代碼及新列 `ACTIVE=N` 沿用舊路徑。`0007` 使用現行鍵，既存舊鍵觸發衝突拒絕。

業務鍵依正式唯一鍵 `(serial_number=1, year=114, data_source=MOE, university_key, reasons)`；`0007` 選現行 `university_key`。來源重複學校／理由整批拒絕；既存同鍵同數值忽略且保留 `ACTIVE`、identity 與稽核欄；同鍵異值整批拒絕。允許在單一交易中補缺的理由列；SQL 失敗須完整 rollback、既存資料不變、可重試。JSON／預覽零寫入，正式庫保持 SELECT only。**既存舊鍵不構成相同業務鍵**，直接套用上述重匯規則會為 `0007` 再增 18 筆，因此須在同一交易的寫入準備階段查同校碼的舊鍵既存列；只要有任一筆，整批拒絕並匯出衝突清單。JSON 預覽只核來源、校碼、數值與展開；不查既存資料，須標 `existingConflictCheck=not_run`、`committable=false`，不得將預覽的目標列標為 ready 或宣稱可提交。正式 114 `0007` 舊鍵衝突已由 Gate 1 唯讀確認。

18 理由與總計須逐格驗證為 SQL `int` 範圍的非負整數，零有效；以不溢位的累加檢驗總計等於 18 理由和。空白、非整數、負數、超界、總計不等、無法明確解析校碼等問題須收集成清單，標出原始 Excel 列與欄名；**只要清單非空，本批零寫入**。來源重鍵及既存異值也須列為拒絕原因；拒絕時不可只輸出第一個錯誤。

**錯誤清單輸出**：本機 UTF-8 CSV，固定欄位 `source_row`（原始列號）、`university_id`（校碼，可空）、`column_name`（原始表頭或鍵名）、`raw_value`（來源原值，可空）、`reason`（明確錯誤原因）。一個問題一列，同批可多列；按來源列、欄位順序、原因穩定排序。CLI 的匯入與預覽要求明確指定本機 `--error-output` 路徑，發現來源／參照／業務錯誤時先完整寫出 CSV，再回報拒絕；無法寫出清單時也拒絕匯入。`0007` 參照衝突若成立，`reason` 須帶舊鍵、現行鍵與既存筆數以利修正。正式 DB 故障仍要在交易內 rollback，診斷須能辨識該故障，不能以成功的資料結果掩蓋。錯誤 CSV 留在核准的本機位置，不將逐校原值納入 git 證據；git 只記摘要、規則與證據索引。「有問題做清單匯出」與整批零寫入是已核定行為。

**`0007` 舊鍵守衛**：如果新 CLI 發現同校碼、同學年、同來源的任何舊鍵既存教16理由列，整批拒絕並匯出衝突清單，`reason` 明列舊鍵、現行鍵與既存筆數。此批不得刪除、改鍵、複製或失活既存列；資料更正另立受控方案，Gate 4 僅在隔離庫演練，正式執行另核准。

## 七階段職責與驗收候選

1. `ReadSource`：接收共用 Python 平面產物與 manifest，取得每列來源位置。
2. `Validate`：核對原件／mapping／產物／報告 SHA、核定工作表、24 欄表頭、147 列及第 2–148 列追溯。
3. `ApplyBusinessRules`：逐列查年度／參照、驗 19 個非負 int32、驗總計＝18 理由和；累積原列／欄名／原值／原因清單，有錯整批拒絕。
4. `ShapeTarget`：每校 18 理由展開 raw 模型與可追溯 JSON 預覽。
5. `PrepareWrite`：交易中核對來源與既存業務鍵、同值／異值、型別與長度。
6. `Commit`：原子寫入新增列；故障完整回滾。
7. `ProjectResult`：回報來源列、展開、新增、忽略與拒絕筆數及原因；有錯匯出本機清單。

驗收候選包括：原件與 Python 147×24 逐列逐欄核對；公告 147×19 版本對照；獨立原件 oracle 與 CLI JSON、隔離 SQL 2,646 筆逐鍵逐值對帳；校碼 `0007` 舊鍵／現行鍵衝突、校名三處字面差異；空白、非整數、負數、溢位、總計錯、重複來源、雜湊篡改的原列錯誤與整批拒絕；保留既存同值重匯、部分補列、異值拒絕、新列 `N`／既存 `Y`；真 SQL 故障 rollback、既存不變與 retry。正式 schema／參照快照與隔離驗收分開標示，正式庫不寫入。
