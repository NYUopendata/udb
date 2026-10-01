# STUDB 在學生 Contract／QA 獨立審查

日期：2026-10-01。範圍：contract、narrative、source-facts、reverse-and-gates、test-design 與尚待 valid-red 的測試草稿；不代表 production 或完整 SOP 驗收。

## 已修正 findings

- **P2 — normalization 缺少實際 header mapping。** `student-studb-student-statistics.contract.yaml:18` 只宣告保留 12 cells；真實 source 的第 3 欄是「學校統計處代碼」，但既有 command 與新測試使用「學校代碼」。應明載唯一 header rename，保留其餘 header 與全部 147×12 data cells，並由 source→normalized oracle 驗證。否則 normalized workbook 的契約不能由 raw source 直接推得。
- **P2 — school-major unit 的校序觀察不足。** `StudbStudentStatisticsTests.cs:44` 兩組均使用校碼 0001，只檢查 degree code 順序，無法識別學校次序倒置。應使用不同校碼並比較完整 `(UniversityKey, EducationSystemId, Count)` 序列。integration 已有不同校碼與第二校全零，保留此互補測試。
- **P2 — quote／whitespace 次序缺少區辨案例。** shared parser 是 `raw.Trim('"').Trim()`。應測 `" 12 "` 成功與外層空白包住 `"12"` 的輸入失敗，防止實作改成先去空白再去引號；現有分開的 quoted、whitespace 案例無法區辨這項漂移。

Focused 複審確認三項均已修正：contract `source.header_rename` 明載唯一 rename；`student-normalization.headers.json` 新 mapping 保留 12 欄順序且僅改該 header。unit 使用 0001／0002 比較完整校 key、八 code、count 序列；quote 次序加入內部空白成功與外部空白失敗兩案，test-design／reverse 同步記載。上述 P2 均關閉。

**結論：Contract／QA PASS，可進實作填充。** 檢視 `/tmp/studb-student-red.log`：CLI／Contracts／各測試專案成功編譯，31 案均因尚未填充的 skeleton 失敗（Unit 25、Integration 2、Functional 4）；先前 constructor compile-error 未被採為 red。此判定僅批准 contract／QA 與 valid-red，不代表 production green 或完整 SOP 驗收。本審查不要求新增 engine、lookup 或 public helper。

## 已確認

- 直接閱讀 `FrmStudbStudentStatistics`、Create／Batch handlers、domain、shared `ExcelToCommandParserService`、`UniversityInfo` 與 production ERD。八項固定代碼依序 D／MR／MT／4R／4T／2R／2T／5；零值也必須形成八列。無 GIVE_GEGREE 或 SYS_HEIP_EDU_SYSTEM lookup。
- 實讀 workbook：SHA256 與 source-facts 相符，literal sheet「114在學生」，147 校、每列 12 cells、147 個不同校碼；八欄總數為 23117／115301／51091／607661／97631／408／5264／64743，與 facts 相符。YEAR=114 是明示 metadata；不新增來源 data column。
- shared parser 缺 header／缺 cell／null 不 bind，int 保持 0；trim 後空字串回 default(int)。其餘經 TypeDescriptor Int32Converter，包括 signed／hex；invalid／overflow fail-stop。不能移用休退學的 blank-failure 規則。
- Apply 保留校級 DTO 與八 details，Shape 只展列；Prepare 一個 plan，Commit 經既有 persistence transaction。固定 code 是 legacy 業務值，無需 degree fixture。
- 13 欄 DDL 的 RPT_SEQ 是非 identity 的 int PK；既有 batch 每次 DataTable AutoIncrement 從 0 起，第二輪衝突。contract 事前明載沿用 SEQ_RPT business hex key 並取得 continuous RPT_SEQ，修正具依據，不新增 allocator。
- QA 已涵蓋 missing count／zero expansion、八代碼、invalid 最後欄的 row／field、unknown school、year／headers／empty、late-row failure zero commit、single plan／commit／七 traces，以及 CLI 提前拒絕。完整驗收尚需真實來源 1176→2352、13 欄 schema／numeric buckets、actual reference keys、sequence 與真實 Bulk 失敗 target＋SEQ 共同 rollback；目前不宣稱完成。
