# 校1-1 匯入候選設計與 QA 審查包

版本：0.1.0；狀態：draft，未核准，不是已實作 contract。

綁定：[machine-readable proposal](school-fees-charges-standards-proposal.yaml)。正式 contract YAML／narrative／中央 changelog 必須在 baseline 及 review 後、red 前落定。

## 首張範圍

高教及技專「本國籍日間學士班以下學費、雜費收費基準」共用一個匯入器、單一 SIRD_SCHOOL_FEES_CHARGES_STANDARDS_STATISTICS 寫入邊界。校1-2 學院別是另一張表，不在本批。

盤點來源的 exact path、SHA-256、literal sheet、完整單列表頭見 inventory-2026-10-03.json 的校1-1；高教 10 欄、技專 9 欄。兩檔皆為工作表1。來源原檔不變，shared normalization 輸出另外存放。

## 現有行為與不能直接套用的地方

- Legacy 入口 AgentMain → SirdSchoolFeesChargesStandardsProcessor → FrmSirdSchoolFeesChargesStandards。
- 高教用「學制代碼」查 SYS_SYSTEM_DET.SCHOOL_SYSTEM；技專用「學制名稱」查 SYSTEM_NAME。「學制班別」不能代換成 legacy 未使用的名稱查詢。
- 學費及雜費為 varchar(100) 文字；不得當成金額 decimal 或 NULL 值。字串「NULL」legacy 只警告，仍保留；備註 nullable，實际空字串與 NULL 必須先建立等價規則。
- 同年度、學校 key、ISCED、系名、學制 key 重複時保留首列。第一個全空白 row 結束讀取，不能默默變成跳過後繼續讀。
- DATA_SOURCE 是檔名 Contains 的有序判定，預設空字串；不能照會計的 N/A/Regex 複製。
- Legacy Public.GetUniversityKey 無 ACTIVE／IS_OLD／CURRENT filter；現代 IUniversityQueryService 有。需明列既有共用契約適用的授權依據，不把新增 filter 冒称 legacy 等價。查不到時舊程式存空 key，新 pipeline 是否跳過不能自行決定。
- YEAR 在 repository DDL 是 varchar(12)，legacy DataTable 是 int；需在 DTO／business／persistence 邊界記錄可觀測轉換，而不是改 DDL。
- repository DDL 無 identity 屬性，不代表正式表非 identity。正式設定未查核；如採離線 identity overlay，必須明列假設，獨立起點／增量驗證，不從 SEQ_RPT 算 RPT_SEQ。

## 缺口 → contract action → test action

| 缺口 | Contract action | Observable test |
| --- | --- | --- |
| 尚無校1-1 CLI | 七階段、兩 source profiles、JSON/MSSQL port | missing command baseline，核准後 red → summary/artifact |
| 高教／技專學制欄不同 | 各 profile mapping、唯讀 lookup 語意 | 同一學制以碼／名稱得到核准 key；不存在／歧義另測 |
| 字串收費誤轉風險 | 不轉 numeric；保留 NULL literal | 文字收費／數字格式／NULL 的逐欄 parity |
| 重複與空白列 | 首列保留／全空白終止 | 重複 row 與空白後資料各一個單目標 case |
| 參照語意落差 | 共用 current query 與 legacy 差異明列 | current、old、inactive、missing、ambiguous 分開驗 |
| 配號與重複匯入 | 獨立 DB identity／business key，單交易 | 兩輪不 reset、舊列不變、bulk 失敗回滾及重試 |
| schema YEAR/text/nullability | DDL／DataModel／DataTable 三方 | 真 SQL varchar、中文、長度、nullable guard |

## QA 案例草稿

業務 case 一個情境只驗一個目標：高教碼查詢、技專名稱查詢、學費文字保存、NULL literal 保存、首個重複保留、全空列終止、檔名來源優先序、未知來源空字串、missing-school 待決。

Technical guards：七階段泛型接線與 fail-stop、DTO/business/model 分離、dry-run+mssql 在讀檔前拒絕、JSON/stdout 分離、明示 DB override、資料表欄序型別長度、SYS_SEQ/bulk 單交易、identity獨立。

Acceptance：兩個來源 profile 逐欄、筆數及真正 numeric 欄位總和；fee 欄是文字，不使用 numeric sum 取代 exact comparison。兩輪追加不 reset，驗舊列全欄保持；強制 bulk failure 後驗 target/SYS_SEQ 回滾並重試，允許 identity gap。資料庫只用專屬本機 test DB，建立前需 root 協調，正式 DB 零存取。

目前 baseline／contract review／QA／red／runtime／Roslyn／SQL acceptance 均尚未執行；不以本提案當成 gate PASS。
