# 教16 Gate 1 來源與目標盤點

狀態：2026-10-12 **唯讀盤點；契約未核定**。工作目錄 `/home/cys/core/projects/udb-teacher`、分支 `refactor/teacher`、起點 `d5fbe7f8a`。起點另有未追蹤的教15 Gate 1 文件，本批未修改。原始 Excel 唯讀；正式 `HEIP_114_PRODUCTION` 只執行 `SELECT`，沒有正式寫入。可重現的[唯讀查核程式](oracle/gate1_readonly.py)與[機器結果](gate1-readonly-summary.json)不含資料庫憑證或逐校原始數值。

## 候選來源

[inventory](../inventory.json)將教16列為 `INVENTORY_PENDING_CONTRACT`，跨 112、113、114 年有七個候選工作表，來源 profile 尚未核定。本次先盤點與相鄰教14、教15同批的 114 兩份；未擅自納入 112／113。

| 候選 | 工作表／資料範圍 | SHA-256 | 觀察 |
| --- | --- | --- | --- |
| `11410/資訊公開/教育部/人事室/教16.兼任教師不予再聘理由.xlsx` | `工作表1`，148×24；第 1 列表頭、第 2–148 列 147 校 | `b7ff9ca17cad678b7268f5c42666fe54524cad7a7972960cfc9a536ae05cf8b9` | 平面檔，一校一列；學年度、校資訊、總計及 18 理由；無學期欄 |
| `11410/資訊公開/教育部/人事室/1141208---提供高教司及校庫---公開教9、14、15、16、17、18計6表冊.xlsx` | `114-教16`，179×25；第 1–3 列標題／多層表頭、第 4–150 列 147 校，後續為說明 | `202417b6e6dde8fedc0d45e6697d5d8685e8d11a413c7d77ab00e91fc8914eef` | 較平面檔多學期欄，147 校皆為 `1` |

按學校代碼比對，兩版各 147 個不重複校碼、校碼集合一致。略過公告獨有的學期欄後，兩版對應的 **147×24＝3,528 格逐值零差**，其中「總計＋18 理由」為 147×19＝2,793 格。平面檔 2,646 個理由格無空白、非整數、負數，值域 0–340；每校總計均等於 18 理由之和，總計與理由合計同為 **9,480**。來源校名與目前有效參照的名稱有三個字面差異：`1065`、`1292`、`1R08` 是來源使用較長法人全名，參照使用學校簡稱；這是來源對參照的差異，**不是兩版原件之間的差異**。校碼及可用參照不受影響。來源核定及名稱是否僅供追溯仍需寫入契約。

## 舊匯入的真實路徑

`ImportExcel/AgentMain.cs` 教16 `button8_Click_1` → `Procedure.OpenData.Teacher.Moe.PartTimeTeacherNotRehireReason` → `PartTimeTeacherNotRehireReasonProcessor` → `FrmPartTimeTeacherNotRehireReasons` → `CreatePartTimeTeacherNotRehireReasonCommandHandler`／`NotRehireReason` → `BatchInsertPartTimeTeacherNotRehireReasonCommandHandler`。一校 18 個理由各展開一列，`reasons` 為字串化代碼 `1`–`18`，`count` 為對應原值，`serial_number=1`、新增 `ACTIVE=N`。`FrmImportBaseForm` 依檔名推來源，未命中預設 `MOE`。舊 handler 不用「總計」欄，也沒有學期欄；`Count.FromString` 的 `int.TryParse` 會將錯誤字串變為零，該路徑沒有呼叫 `Count.Validate()`。舊程式直接 bulk insert，沒有明確的來源重列或既存同值重匯政策。

舊 `UniversityInfo.FromString` 透過 `UniversityQueryService.Find(id, false)` 找校鍵；同碼多鍵時，首筆選擇不具穩定業務保證。舊 DataTable 欄名 `TRX_USER_KEY`，正式目標實為 `trx_user`，新 CLI 應依正式 schema 明確映射。

## 正式資料庫唯讀事實

`dbo.sird_part_time_teacher_not_rehire_reasons` 有 11 個 NOT NULL 欄；`rpt_seq int identity` 是 PK，唯一鍵 `(serial_number, year, data_source, university_key, reasons)`；無 default 或 FK。`reasons varchar(20)`、`count int`、`trx_user varchar(12)`；**沒有學期欄**。正式 114 年有 **2,646＝147×18 筆**，147 校、18 理由每類各 147 筆；`data_source=MOE`、`ACTIVE=Y`、`serial_number=1` 各 2,646 筆。按校碼及理由與平面原件逐值比對，無缺鍵、多鍵或異值；這是正式既存資料的唯讀對照，不是新 CLI 寫入結果。

全部 147 個來源校碼，在 `SYS_B_UNIVERSITY` 均恰有一個 `ACTIVE=Y, IS_OLD=N` 的現行鍵。例外在 `0007`：同碼同名另有 `ACTIVE=Y, IS_OLD=Y` 的舊鍵 `0000000A4983`；現行鍵為 `00001820B2E6`。正式教16 114 年該校 **18 筆全部使用舊鍵**。若新匯入直接改用現行鍵，唯一鍵容許另增 18 筆，因此重匯與參照政策須先裁定。此問題與教15 Gate 1 同型，但教15契約本身仍待核定，不能替代教16裁定。

## 裁定狀態

1. **年度與來源，已核定**：本批只做 114，以獨立平面檔 `工作表1` 為核定原件；1141208 `114-教16` 只作版本對照，112／113 另案。公告學期 `1` 只記為來源版本事實；本目標、舊匯入都無學期欄。
2. **`0007` 校鍵與舊鍵守衛，已核定**：本批新 CLI 對 `0007` 使用現行鍵 `00001820B2E6`；正式 114 既存 18 筆仍在舊鍵 `0000000A4983`。CLI 偵測同校碼、同年度、同來源的任何舊鍵既存列時整批拒絕並匯出衝突清單。既存資料更正另案，本批不改寫正式資料。
3. **理由與總計驗證，已核定**：18 理由及總計只收 SQL `int` 範圍的非負整數，零保留；總計必須等於 18 理由之和。有問題須匯出含原列、校碼、欄名、原值及原因的清單，整批拒絕且零寫入。來源校名與設立資訊只作追溯，不以名稱完全同字作必要條件。
4. **重匯與 `ACTIVE`，已核定**：`data_source=MOE`；來源同鍵重列整批拒絕。既存同鍵同 `count` 忽略且不修改原 `ACTIVE`／稽核欄，異值整批拒絕；新列 `ACTIVE=N`。正式資料只作 SELECT 對照。

裁定細節見[決策紀錄](decision-record.md)。[契約](contract-candidate.md)已由主 agent 鎖定，可進 Gate 2；本盤點本身仍只代表唯讀事實。
