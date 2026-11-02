# 校1-1 學雜費收費基準 CLI 契約

版本 0.7.0，2026-10-06；固定正規化入口與 mapping 追溯補齊中。0.6 指定真實來源於隔離庫驗收完成，正式schema／reference未驗。結果見[驗收紀錄](../../school/report-migration/school11-acceptance-2026-10-05.md)。

0.6 核准修訂：校1-1 九個業務文字欄位中的 U+00A0（NBSP）在 ShapeTarget 轉為 U+0020（一般空白），適用 JSON 及 SQL 共用計畫。轉換位於既有 reader Trim 與 Rules 去重之後、容量檢查之前；不改原始檔、正規化檔、來源 hash 或去重 grain。相容字 U+F9E4／U+F969 在 CLI、JSON 及送入 SQL 的字串保留原碼位，承接既有 SQL CP950 分別存成 U+7406／U+6578 的行為。容量檢查僅依這兩個已查證的儲存投影計算 byte 數，不改寫計畫值；其他不可編碼字元仍拒絕，不啟用任意 bestfit。驗收器分別檢查 JSON 原碼位與 SQL 既有存值，不宣稱資料庫逐碼位保真。

綁定 [YAML](../school-fees-charges-standards.contract.yaml)。本張高教及技專來源共用單表 append boundary，不包含校1-2，也不更改舊 WinForms。

## 核准行為

學校使用主線既有 IUniversityQueryService.GetUniversityKey 的 CURRENT／ACTIVE／non-old 與 DISTINCT/ambiguity fail 契約，並保留無對應時空 key。這是既有共用基線，不宣稱與舊 Public 未篩選 SQL 完全等價，也不用評鑑專用 normalized-ID API。學校碼按文字 trim/padleft(4)，保留1R03。

學制依固定來源 profile 欄位查詢：高教的學制代碼查 SCHOOL_SYSTEM，技專的學制名稱查 SYSTEM_NAME；CLI 不再接受任意兩欄併存或重新排序。新 readonly Dapper adapter 可使用現有 IDbConnectionFactory；first-row 與 empty 保留，無排序自行補入。

費用為字串，包含範圍、空白及 NULL literal，不轉 decimal。remark 空字串保持空。YEAR 在去重 grain 先保留原字串，寫入前按 legacy Int32 語意解析後使用 invariant 字串存 VARCHAR(12)。非法值失敗、不跳過。批內依 raw year、學校 key、ISCED、系名、學制 key 首列保留；重複執行為追加，不做來源未定義的 upsert。

DATA_SOURCE 依 legacy 完整來源路徑（包含父目錄）的高教→技專→統計處順序覆寫為 HEDB／TVEDB／STAT，無匹配空字串；不能以 normalized 檔名或 prefix 猜測。必須提供既有 `--manifest`／ImportRequest.SourceManifestPath，ReadSource 在任何 lookup 前核 sourcePath 原檔可讀、sourceSha256 與原檔一致、outputSha256 與輸入 normalized workbook 一致，才用原完整 sourcePath 分類。原始檔不可讀或任一 hash 不符直接失敗；不新增 metadata-only 原始路徑選項。

## 預期架構

```text
Command → Importer → Seed Definition → ReadSource → Validate → Rules → Shape → Prepare → Commit → Project
                                       ↓ readonly XLSX + reference DTO                  ↓ port
                               UniversityQueryService / SystemQueryService         JSON / MSSQL
```

ReadSource 擁有來源 IO、固定正規化契約驗證、純解碼和只讀參照 snapshot；Validate 保留已物化資料的欄位前置檢查。Rules 在 materialized snapshot 上做業務解釋與 first-wins，不能連 DB。Shape 擁有單列 target representation／容量；Prepare 僅包 write plan 與 ordinal placeholder，不分配 DB identity。Commit 委派 provider，SQL adapter 在單一 context transaction 配 business key 及 bulk。七階段各自直接實作 Seed 介面；不新增替代 executor 或公共 bypass。

錯誤優先序差異：ReadSource 先拒絕固定格式或追溯不符，再完成所有列的 readonly lookup snapshot，故 lookup 失敗可能早於 Rules 的非法年度；這是效果邊界拆分的明示差異，不宣稱與legacy逐列交錯lookup／parse的第一錯誤一致。

`RPT_SEQ` 與業務 key 獨立；本機若需 identity overlay，列為離線假設。正式 identity、seed/increment 尚未查證。所有資料庫操作僅在專属 school test DB；正式資料庫禁止存取。

## Gate

0.5.0 僅鎖定長期驗收器，不更動 runtime 業務規則。獨立 openpyxl 原檔及唯讀 reference snapshot 是 expected；JSON／SQL 均為 actual。驗證17欄、原／normalized hash與逐格表頭／值、blank型態不可逆時 fail closed。run manifest 必須綁實際 process exit、完整 stdout/stderr／outcome hash、執行時間窗與每次前後全部列／SEQ，不接受自行宣告 PASS。兩 profile 各兩輪依 manifest 順序、原檔導出列數；bulk constraint failure 必須已至 Prepare/Commit，全部既存列與SEQ精確不變，再試成功。時戳須符合格式、實際時間窗且同批一致。

驗收器只透過本機 Docker unix socket 及 container 內 sqlcmd 執行固定唯讀 SQL；先 inspect 容器 loopback port／指定資料庫與實際 endpoint。密碼僅 SQLCMDPASSWORD 環境繼承，不放 argv 或輸出。匯入／constraint 操作仍屬獨立驗收執行步驟，不由 oracle 寫 DB。先可 import stub、compile／collect 與指定案例 assertion RED，獨立 review 後才 fill。

失敗證據的精確定義：stageTraces 僅紀錄成功階段，因此需 PrepareWrite 成功、沒有 Commit success、process exit2，且 UnexpectedImportError 包含本次唯一 CHECK constraint 名；配合所有列及 SYS_SEQ 前後不變，證明真正 bulk rollback。不能要求失敗時出現 Commit success，也不為驗收新增 runtime trace。

SQL JSON傳輸：固定readonly查詢以`SELECT COALESCE((<fixed SELECT ... FOR JSON PATH>),N'[]') AS json_payload`產生單一scalar，前置session-only `SET NOCOUNT ON`。sqlcmd使用`-y 0`且不帶互斥的`-h`；空集合的明確`[]`由SQL framing產生，parser仍拒絕任意空stdout／headers／rowcount。只移除transport CRLF/LF，不strip各行、不移除Unicode文字分隔符；空schema／endpoint仍由其內容驗證拒絕，不能因array格式合法放行。

以下僅保留歷史 0.4.0 原表 reader 行為，不適用 0.7 正規化入口：只在全列儲存格是 physical Blank 時終止。明確的空字串、空白文字、formula 即使顯示空白都仍是資料列，不能吞掉後續列；它們的無效年度仍由Rules失敗。驗收候選原始檔已觀察無任何blank row；shared preprocessor的既有stop policy不藉此放寬為任意新raw profile可等價。

Shared normalizer materialize文字值，不保留原始physical blank儲存格型態。此次兩個指定來源必須由獨立oracle核定資料區沒有blank列才可驗收；不能把reader的physical blank regression擴張為任何raw workbook經normalizer都完全等價。

0.3.0 review 修訂：ReadSource 在 effect 邊界以可注入 clock 取得一次 audit timestamp，隨不可變 stage DTO 傳遞。Prepare 產完整17欄計畫與固定 serial/HAVE_DATA/ACTIVE/Robot 等值；JSON保存同一計畫，SQL僅替換實際 business key，再作DataTable materialization，不另擁有business defaults。

JSON output只能新檔。ReadSource先拒絕已存在的file／directory／symlink（含dangling link），不能把raw、normalized、manifest或其hardlink別名覆寫；provider用FileMode.CreateNew原子開檔，競態失敗也不能fallback overwrite或刪除既有目標。Shape CP950 byte-capacity只代表本slice離線Chinese_Taiwan_Stroke_CI_AS/codepage950假設，bootstrap必查實際collation/codepage，正式仍未驗。

Functional baseline 205 通過（/tmp/udb-school-baseline/events/root/2026-10-03/events.json）。Root reviewer 已核准候選 scope／QA 及 missing lookup、header-order、YEAR、remark 等限定；這不表示 implementation／Roslyn／SQL 已通過。

QA／guardrails 與 source hashes 綁定 school/report-migration 提案及觀察 JSON。後續各自保存 red、Roslyn graph/對照、green、bootstrap、兩輪真來源／全欄與數值總和、bulk 失敗回滾再試證據；費用文字欄不以數值加總替代。

## 0.7 固定正規化入口

兩個 profile 的固定表頭列於 YAML normalized_input_boundary；不得增欄、換序或猜測表頭。資料列必須連續、欄寬一致且無重複儲存格參照，表頭位於第 1 列；公式與合併儲存格拒絕。空白列不得使資料提前終止，讀取列數須與 manifest 一致。

校務共用 Python 的所有 JSON mapping（包含無 projection 的平面來源）均須產出 configPath、configSha256、configMapping 及 outputSheet。CLI 在參照查詢之前核對 schema、來源／mapping／產物雜湊、完整選定 mapping、profile id、工作表、固定表頭及資料列數。高教原有學制班別、學校名稱等欄仍留於平面格式與原件對帳，不擅自丟棄。

獨立驗收器直接用原始 Excel 欄列及參照快照推導 expected，逐欄比對 Python 產物及最終 JSON／隔離 SQL。每個原始資料列記錄保留或重複首列保留的 disposition、原值及目標順序；不得只核總和。丟列、增列及跨列交換數值但總和相同的 mutation 必須能被偵測。
