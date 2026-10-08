# 教11 Gate 1 來源盤點

狀態：使用者已核定本批僅 114 年兩司；技職司採下表平面單表，高教司採主檔加 6 列修正檔，按 `(學校代碼, 教師類別)` 覆蓋／新增；高教主檔 1195 三列明確排除並記完整原列與原因；`DATA_SOURCE=MOE`；比率沿舊二位 `AwayFromZero`、一般十進位字串；同鍵同值重匯忽略、異值拒絕，新列 `ACTIVE=N`。**契約候選待主 agent 審查**；未進入 RED、實作或驗收。目標 worktree 為 `/home/cys/core/projects/udb-teacher`、`refactor/teacher`。進度權威仍是 [inventory.json](../inventory.json) 與 [清單](../teacher-migration-checklist.md)：其中 profile 的 `CANDIDATE_NOT_APPROVED` 尚未同步；112／113 年與 `11210/資訊公開/教11-測試.xlsx` 不屬本批。原件根目錄 `/home/cys/external/plan-work/匯入資料`，以下僅唯讀檢查。

## 114 年候選原件

| 來源相對路徑（相對原件根目錄） | 工作表 | SHA-256 | 有效列 | 已核對事實 |
| --- | --- | --- | ---: | --- |
| `11410/資訊公開/教育部/技職司/教11. 教育部技職編制外專任教師數及其比率-以「校」統計(每年10月).xlsx` | `工作表1` | `fd04033afcfaf4a34b2c6110fb2b33e723fb3a1fa8b91c3448fddbc9635dd9e9` | 219 | 73 校 × 3 教師類別，平面表頭。 |
| `11410/資訊公開/教育部/技職司/原始資料/(1階)教1-3~教1-5及教10、教11(技職悅音)-回填.xlsx` | `教11` | `d4742f2a57929174b2b16d2dd30b7b5cf79f3e7430016a7454eb31087bbc886c` | 219 | 多列表頭；以校碼及教師類別對齊後，13 欄值與技職平面檔相同。 |
| `11410/資訊公開/教育部/高教司/教11. 教育部編制外專任教師數及其比率-以「校」統計(每年10月).xlsx` | `工作表2` | `fb1dd3f63b13a4e9641d80355c1a6342e49522606159371e33d88295805ad3cc` | 222 | 74 校 × 3 類，平面表頭；與技職主檔的校碼無交集。 |
| `11410/資訊公開/教育部/高教司/1205/(1階)【教10+教11】(校庫順序)轉資訊平台.xlsx` | `★教11(拆分人員別)-給校庫` | `0262c9abc6d79a354394fbc90c5321c4d6fd2da7a12d9057da9c21b17c67ff1e` | 222 | 多列表頭；以校碼及教師類別對齊後，13 欄值與高教主檔相同。 |
| `11410/資訊公開/教育部/高教司/1209/複本 (1階)【教11】(校庫順序)轉資訊平台1141209修.xlsx` | `★教11(拆分人員別)-給校庫` | `ec939a6db7fca510c9f006164049985ad024dca4d06253b547577e45171569a2` | 222 | 與 1205 及高教主檔 13 欄逐列同值。 |
| `11410/資訊公開/教育部/高教司/教11. 教育部編制外專任教師數及其比率-以「校」統計(每年10月) - 修正.xlsx` | `工作表1` | `67ccc74cec06ffc644b84ee0984510e17c3747bbcf1f7d50dac0ce9d84a6ca52` | 6 | 只含 1085、1125 兩校 × 3 類；不是完整主檔。 |

高教修正檔相對主檔：1085 三列為新增，1125 三列的 `專任教師數` 從 136 改為 60；其中專案教學人員的編制外總數從 2 改為 16，比率從 `1.470588...` 改為 `26.67`，職級分布亦變更。高教主檔另有 1195 三列，修正檔沒有寫出其刪除指令。`SYS_B_UNIVERSITY` 唯讀查得 1085、1125、1195 都有主檔列，`IS_OLD=N`、`ACTIVE=Y`；因此不能以參照不存在或非現行狀態推定排除 1195。

兩司主檔共 441 列、147 校。各有效來源列的編制外總數等於教授、副教授、助理教授、講師四欄合計；來源比率按 `編制外總數 ÷ 專任教師數 × 100` 四捨五入至小數二位後皆相符。來源比率的未取整表示有長小數：技職主檔 33 列、高教主檔 77 列的原始字串超過目標 `varchar(6)`。新 CLI 依核定規則以舊 `Percent` 的二位 `AwayFromZero` 轉成一般十進位字串。

## 舊程式及正式庫唯讀事實

可執行的舊路徑是 `FrmMoeNonRegularTeacherStatistics` → `ImportMoeNonRegularTeacherStatisticsHandler`，目標 `dbo.MOE_NON_REGULAR_TEACHER_STATISTICS`。舊 DTO 對應 10 個來源欄：學年度、校碼、教師類別、專任教師數、編制外總數、四職級、比率；舊 handler 以 `TeacherType` 代碼 `Project`／`Technical`／`TechnicalTeacher`，`Percent.Parse(..., false)` 取二位小數。舊表單按檔名先匹配「高教」／「技專」／「統計處」／「會計處」／「教育部」決定 `DATA_SOURCE`：若傳入完整的本機路徑，技職司檔因無「技專」而匹配「教育部」成為 `MOE`，高教司檔則先匹配「高教」成為 `HEDB`。這與正式既存 114 年全為 `MOE` 不同，不能從舊表單的檔名推導本批新 CLI 值。另有 `FrmSirdUniversityOutsideTeacherAndRate`，其 `Execute` 尚為 `NotImplementedException`，不能當成已驗的持久化路徑。當前 `src/cli/src` 未找到此目標表的字面引用。

2026-10-08 使用 `ImportExcel/App.config` 中既有 `HEIP_Conn`（連線資訊僅在記憶體解析，未記錄）對 `HEIP_114_PRODUCTION` 執行 `SELECT`，並 rollback／關閉連線，正式庫 0 寫入。`sys.columns` 顯示目標 19 欄，`RPT_SEQ int IDENTITY` 主鍵，唯一鍵 `(YEAR, DATA_SOURCE, UNIVERSITY_KEY, TeacherType)`；`NON_REGULAR_RATIO varchar(6) NOT NULL`，`TeacherType varchar(25) NULL` 且預設 `'-'`；沒有 FK 或 check constraint。114 年既存 `MOE` 共 441 列，三類各 147；固定欄皆為 serial=1、`HAVE_DATA=Y`、`ACTIVE=Y`、`TRX_USER_KEY=Robot`、`TRX_USER_SERIAL_KEY=1`。舊新增程式則設定 `ACTIVE=N`，兩者代表不同狀態。

唯讀對帳試算：兩司主檔按 `(學校代碼, 教師類別)` 合併，再以修正檔覆蓋 1125 三列、加入 1085 三列，並明確排除 1195 三列，得到 441 列。以正式 `SYS_B_UNIVERSITY` 的校碼／鍵對應，並按舊 `Percent` 二位 `AwayFromZero` 比較，與正式 114 `MOE` 的唯一鍵、6 個整數欄及比率數值逐列差異 0；比率字串表示尚未逐字比較。這只證明正式既存值與已核定來源政策一致；既存資料不能替代新匯入驗收。

契約候選見 [contract-candidate.md](contract-candidate.md)；主 agent 審查鎖定前不進 RED 或實作。
