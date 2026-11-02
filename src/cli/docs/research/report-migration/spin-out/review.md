# 研6 Contract 審查包（候選）

範圍為研6「學校衍生企業」category 1，一次匯入同一組主表與四種員工明細。研7、學術交流與其他 dirty 成果不在本輪。候選版本 1.0.0；本文件尚非核准或鎖版依據。

## 現行證據與差異

- `ImportExcel/OpenData/Research/FrmSirdSpinOutAndCooperativeInfo.cs`：Execute 逐列建 entity，再 FillInWithZero，再 Bulk；未呼叫 report.Validate。補零固定 113 年；HEDB 選 EducationSystem 非「技專校院」（含 null），其他資料源選「技專校院」。依 University.Id 判斷 report 中是否已有校別，不按年度查；按 UniversityList 原順序新增，重複 snapshot ID 因新增後存在而不再補。
- `ImportExcel/Queries/UniversityQueryService.cs`：ACTIVE='Y'，left join 兩種 combobox 與 SBRD；按 UNIVERSITY_ID 排序。Find(false) 為 exact ID 第一列，包括 old／非 CURRENT；同 ID 多列在 SQL 中沒有額外 tie-break，必須揭露原語意沒有穩定 tie-order，不能擅改為拒絕或新 filter。
- `UniversityInfo.FromString`：字串 PadLeft(4,'0')；查無傳 NoUniversity，key/id 為 null。BaseForm 解析後直接 Execute，沒有使用 Columns 中的驗證；因此不是合法 unknown-skip，後续 NOT NULL 寫入會失敗。提案提前以來源座標錯誤終止整批，不造 key、不寫部分主表。
- `Count.FromString`：Int32.TryParse 失敗變 0；負值可留存，Validate 未被呼叫。提案等值保留加非阻斷警告，不將無效 counts 擅改為硬失敗。
- `Currency.Parse`：decimal grammar；負值可留存。來源 17 檔數值皆整數，無 investment 空白、公式、error、boolean、date；完整 audit 在 `source-audit.json`。Decimal(15,2) 提案超範圍或非零第三位小數 fail-before-write，不容許 SQL 隱含捨入；正規化不得改原值。
- `SirdSpinOutAndCooperativeInfo.Id`：`year-MOE-r6-school-category`，不依 DATA_SOURCE 變化。parent serial_number=1；children 依 part-time、secondment、undergraduate、graduate 順序，全數含 0 保留。無 SYS_SEQ 配號；兩輪 append 允許相同 business id，驗收不得誤用 id 唯一假設。
- `SpinOutAndCooperativeRepository` 兩張 DataTable 均寫 `TRX_USER_KEY`；HEIP ERD 兩表均為 `trx_user` VARCHAR(12)。歷史高教／技專 SQL 僅 SELECT/UPDATE/DELETE，無建表權威；EF 無對應 raw entity。提案以現有 ERD `trx_user` 為目標欄，值保持 Robot，明列修正。正式資料庫未連線，不能宣稱正式 schema 已核實。
- ERD 未記錄 identity；SOP 1.20 說明不可把這種缺漏當正式非identity證據。提案離線明示 parent IDENTITY(101,3)、child IDENTITY(1001,7)，runtime 檢查 DB-owned identity 後 bulk 不 KeepIdentity。驗收 SYS_SEQ 可保留 baseline 但全程不讀寫。

## 來源範圍

納入 inventory 的全部 17 份研6 flat workbook，111／112／113 年，首張 sheet。相同內容但不同路徑仍逐 profile 驗收（DataSource 可受完整路徑影響）。十個 header 未做 presentation transform；shared normalizer 固定「研究-研6-學校衍生企業」prefix/report，deterministic checksum/sheet suffix。支持 General 與 @ 的字串／numeric 儲存形式；number 欄 numeric 轉 exact decimal 文字，text 不任意 coercion，識別碼保留 leading zero。source audit 已核全部 SHA256。

## 七階段責任與擴充

ReadSource 驗 manifest 的原始與normalized SHA/cells，讀取全校 snapshot 為 readonly DTO；Validate 驗十欄與 category 1 profile；ApplyBusinessRules 只用已物化 snapshot 做 lookup、數值轉換、固定113補零與警告；ShapeTarget 轉主從 business facts；PrepareWrite 投影兩個精確 schema model 與批次時間；Commit 僅呼叫 persistence port；ProjectResult summary/trace/warnings。

使用既有 Seed TrackedPipelineDefinition/Executor/context/error mapping，不另造executor。新增 slice 專用 ISpinOutUniversityQueryService.LoadSnapshot + Dapper 實作，理由是現有 IUniversityQueryService 只查單校且排除 old，無 cohort，無法保留 legacy；不修改既有 QueryService 以免影響已驗 slice。新增 ISpinOutPersistence 的 JSON／SQL adapter；SQL adapter 以同一 transaction 執行兩個 bulk，不用 sequence。

## 需 Gate 裁定的精確提案

1. 接受 ERD 兩表 `trx_user` 作候選 target authority，正式 schema 仍未核實；離線 identity/collation overlay 明示且驗收實際 sys.columns。
2. 接受「查無學校」及超 decimal(15,2) 精度的來源定位 fail-before-write；這不影響已盤點17來源數值，但比 legacy 的低階 bulk 失敗更明確。
3. 接受合法 legacy Count fallback/negative 的非阻斷警告，warning 不改數值且下游失敗保留。
4. 接受全17份來源的離線模擬 cohort：來源學校聯集加每系統至少一個缺校 sentinel，加入 old／非 CURRENT／同ID重複join case；key 均明示 SIM 字首。它驗證補零演算法與來源數值，不證明正式完整校群；formalReferenceAcceptance NOT_RUN。所有新增fixture與來源hash可重現。

## Root cause matrix / baseline

| 缺口 | Contract action | Test action |
| --- | --- | --- |
| CLI 無研6入口／七階段 | 鎖定上列順序、型別與 ports | 新骨架可編譯，行為測試因 NotImplementedException 有效 RED |
| 研6補零與查校不同既有研5 | 專用原 SQL snapshot，fixed113/source-ID存在判斷 | old/nonCURRENT/duplicate/null group、跨年來源及 missing cohort |
| parent/children兩次bulk非原子風險 | 一交易兩表 | 第二表真CHECK錯誤回滾及retry，兩表sentinel逐欄不變 |
| audit欄衝突、identity未明示 | ERD trx_user＋明示overlay | 14/9欄schema與DataTable type/order/length/nullability/precision、identity guard |
| source數值與格式可能變動 | 原值保真與decimal gate | text/numeric、overflow/scale、公式及manifest tamper拒絕 |

現況的不存在基線由 `rg --files src/cli | rg 'SpinOut|spin-out'` 僅本審查文件、無 runtime/tests 確認；下一 gate 的測試執行必須 fresh，有效 RED 不採缺project/編譯失敗。

## 條件式高風險守則

| 守則 | 判定與理由 |
| --- | --- |
| Materialized header matrix | skip：17份flat單列十欄、無merged，header仍做exact比對 |
| Verification-only totals | skip：企業數/金額均目標真欄，無額外subtotal |
| Same-pipeline companion | apply：主表與四種從表是同次業務實體，一pipeline一transaction；不獨立importer |
| Identifier/text parity | apply：trim及PadLeft4與legacy parser一致，varchar容量/codepage明驗 |
| Run-dir config precedence | apply：獨立新庫、rendered override、執行前核DB_NAME與空表、target明示 |

正式／模擬證據、根據DDL／identity假設、source原列／補零列均分開標示。Expected Graph 必須在fill之前独立鎖定；Observed semantic graph 完成後不得回寫Expected掩蓋漂移。
