# SirdParticipationStatistics narrative

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-10-02
- Contract binding: `../student-sird-participation-statistics.contract.yaml`
- Changelog:
  - 1.0.0 / 2026-05-27: Added the student participation CLI slice contract for `學15 -> SIRD_PARTICIPATION_STATISTICS`.

## Version 1.0.0

`SirdParticipationStatisticscs` 是 student 線從 assistant family 切回一般學生 open data 的第一張。Legacy `FrmSirdParticipation` 將每筆來源列展開成 4 筆 participation 明細，分別對應 `Competition`、`Thesis/ARTICLES`、`Thesis/PUBLISHING`、`InternationalConference`。SOP 主路徑仍是 `raw workbook -> src/cli/tools/normalize_student_excel.py -> normalized workbook -> student-sird-participation-statistics import`。

## Context Bindings

Legacy entry point 是 `ImportExcel/OpenData/Student/FrmSirdParticipation.cs`，它直接讀 header literal、依 `學制代碼` 或 `學制名稱` 查 `SYS_SYSTEM_DET`，再用 `Public.GetRptMstKey(year, "2")` 取 `SYS_RPT_MST`。CLI 沿用這個 dependency graph，但將 lookup 與 persistence 拆成可測的 resolver / write-plan / persistence pipeline。

有兩個 legacy quirks 必須明記：

1. `SYSTEM_ID` 寫入的是 `SYSTEM_DET_KEY`，不是 `SCHOOL_SYSTEM`。因此 HEDB `學制代碼` 只作為 resolver query token，不能直接持久化。
2. legacy bulk insert 會把 `DataTable.TableName` 設成 `SIRD_PARTICIPATION_STATISTICS\t`；CLI 不複製這個 trailing-tab artifact，而是直接用真實 target table name。

## Source Bindings

本 slice 綁定兩份權威來源：

| Source ID | Workbook | Worksheet | Observed data rows |
| --- | --- | --- | --- |
| `SRC-HEDB-STUDENT-1141201` | `114【校庫】學生類.xlsx` | `學19` | `451` |
| `SRC-TVEDB-STUDENT-1141201` | `學生類.xlsx` | `學15` | `408` |

實際 workbook shape：

1. TVEDB `學15` 是 flat-header workbook，row 1 直接是 headers，row 2 起就是 data rows。
2. HEDB `學19` 是 title + grouped-header workbook；normalizer 讀取時會 materialize merged cells，所以 row 1 title 會重複到 10 欄，row 2 / row 3 也會展開群組標題。
3. HEDB workbook title 寫 `學15`，但 worksheet name 是 `學19`。這個命名落差只存在於來源 artifact，CLI 與 packet 文件都把它視為「學15 報表、學19 工作表」的固定來源錨點。

TVEDB 真實 header 與 legacy literal 不完全一致：

- `學校代碼(統計處)` vs legacy `學校代碼`
- `參與競賽獲獎人次` vs legacy `參與競獲獎人次`
- `學生論文出版及展演活動-篇數(場數)` vs legacy `學生論文出版及展演活動篇數(場數)`
- `學生論文出版及展演活動-人次` vs legacy `學生論文出版及展演活動人次`

因此 CLI 將 legacy typo 降級成 alias，真正 SSOT 以 workbook 實際 headers 為準。

## Normalization Bindings

Python preprocessor 使用兩個 mappings：

- `student-sird-participation-statistics-hedb`
- `student-sird-participation-statistics-tvedb`

Normalization 決策：

1. HEDB 產出 canonical 10 欄，保留 `學制代碼` 給 downstream dual lookup。
2. TVEDB 產出 canonical 9 欄，只保留 `學制名稱`；學制代碼在 TVEDB 並不存在。
3. `學校代碼(統計處)` 正規化成 `學校代碼`。
4. `學制班別` 正規化成 `學制名稱`。
5. grouped-header raw workbook 仍保留 reader 內 compatibility path，但簽核主路徑一律以 Python normalized workbook 為準。

## Pipeline Bindings

Pipeline 固定走：

`ReadSource -> Validate -> ApplyBusinessRules -> ShapeTarget -> PrepareWrite -> Commit -> ProjectResult`

核心 business rules：

- `data_source` 由完整檔案路徑或 normalized artifact prefix 推成 `HEDB` / `TVEDB`
- `university_key` 由 padded `UNIVERSITY_ID` lookup `SYS_B_UNIVERSITY`
- `RPT_MST_KEY` lookup `SYS_RPT_MST.YEAR = year AND SEMESTER = 2 AND ACTIVE = 'Y'`
- `SYSTEM_ID` resolver 先試 `學制代碼 -> SCHOOL_SYSTEM`，查不到再 fallback `學制名稱 -> SYSTEM_NAME`
- `學生在學情況` canonicalize：
  - `在學學生 -> INSTUDY`
  - `當學年度畢業生 -> GRADUATE`
  - 已是 `INSTUDY/GRADUATE` 則直接沿用
- `ISCED_ID` / `DEPARTMENT_NAME` 在此 slice 沒有來源欄位，因此 CLI 固定寫 `-`
- 每筆來源列固定展開 4 筆 target rows，順序與 legacy `ParticipationList` 一致

## Persistence Bindings

Target raw table 是 `SIRD_PARTICIPATION_STATISTICS`。JSON artifact 先保留 deterministic temporary keys；MSSQL commit 再用 `SEQ_RPT` 配發正式 `STUDENT_PARTICIPATE_KEY`。

`RPT_SEQ` 由 write-plan row order 先給 zero-based placeholder，MSSQL persistence 會查 `MAX(rpt_seq)+1` 作 offset，讓 HEDB / TVEDB 可 sequential 匯入同一 acceptance DB。

## Acceptance DB Bindings

此 slice 真正逼 shared bootstrap 擴充了 `SYS_RPT_MST`。沒有這張表時，即使 JSON dry-run 也會在 reference lookup 階段失敗，因為 importer 會直接 query `SYS_RPT_MST`。

另一個 acceptance 關鍵是 `SYS_SYSTEM_DET` seed：

1. HEDB 需要真實 `SCHOOL_SYSTEM` codes（例如 `RD1`, `RNM2`, `RB1`）
2. TVEDB 只有 `學制名稱`，需要 deterministic local rows 支援 `SYSTEM_NAME` lookup
3. 對於名稱重疊的學制（如 `博士班`, `碩士班`），acceptance DB 直接重用 HEDB code rows，讓 HEDB code lookup 與 TVEDB name lookup 收斂到同一 `SYSTEM_DET_KEY`

## Quality Bindings

最低測試集合包括：

- Python normalization 能 flatten HEDB `學19` grouped headers
- Python normalization 能 canonicalize TVEDB `學15` flat headers
- shared bootstrap renderer 能 seed / smoke `SYS_RPT_MST`
- flat-header import 會展開 4 筆 participation rows
- raw grouped-header compatibility path 可讀 HEDB workbook
- missing required header 會在 `Validate` 前終止
- invalid lookup mode 與 dry-run target conflict 會回 structured failure
- `學生在學情況` canonicalization 與 `校庫/技專` data source inference 受測
- JSON persistence 與 MSSQL persistence 都能正確寫入 `SIRD_PARTICIPATION_STATISTICS`

## 2026-10-01 Stage effect amendment 1.0.1

ApplyBusinessRules依既有query ports讀取校／學制／period／master為Effect；ShapeTarget與PrepareWrite維持Pure。既有Seed泛型設計可以承接，無新增編排/helper/lookup。這次效果宣告修正不改數值、filter、source order、schema或Commit。完整role審查與後續Shape分工修正見student-stage-role-conformance.contract.yaml及stage-role-audit packet。

## 2026-10-01 職責 amendment 1.1.0

Rules 保留來源粒度、型別轉換與既有lookup；四項目展列移至Shape，院系學位保持原1:1 identity Shape。單一owner parser收回stage private；reader及Validate共用HeaderMap保留必要性。學制／master SQL從resolver移入report-owned readonly QueryService，SQL、排序、code優先與錯誤順序保持。Prepare只技術plan；Commit沿用原MAXoffset、同transaction及原SEQ策略，補checked防止晚列整數溢位。Nullable model按原DDL對齊；business來源要求不放寬。合作數值原向零截斷保持，上界改在原row／field回InvalidCount，不留Unexpected。現在來源hash另保manifest，舊provenance不覆寫；全欄、兩輪DB與實際Bulk回滾後才finalreview。正式reference NOT_RUN。
