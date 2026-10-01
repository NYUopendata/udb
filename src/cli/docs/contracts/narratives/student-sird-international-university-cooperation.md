# SirdInternationalUniversityCooperation narrative

Document metadata:
- Version: 0.2.0
- Status: acceptance-complete
- Last updated: 2026-10-02
- Contract binding: `../student-sird-international-university-cooperation.contract.yaml`
- Changelog:
  - 0.1.0 / 2026-05-28: Added the student international university cooperation dual-source CLI slice contract for TVEDB `學11` + HEDB `研8`, including 4-row item expansion, decimal-string amount parsing, and exact `SEQ_RPT` allocation.

## Version 0.1.0

`SirdInternationalUniversityCooperation` 是非統計處 student family 的雙來源單表 slice。SOP 主路徑是 `raw workbook -> src/cli/tools/normalize_student_excel.py -> normalized workbook -> student-sird-international-university-cooperation import`，而且高教司 HEDB `研8` 與技職司 TVEDB `學11` 必須作為同一張 migration slice 一起 replay / acceptance。

這張 slice 的 legacy 要點很單純：target `SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION` 只存 `YEAR / DATA_SOURCE / UNIVERSITY_KEY / NATION_ID / COUNT / ITEM_TYPE`，每筆來源列固定展成 4 筆 item rows，所以不能把 source row 先彙總或只保留非零項目。

## Context Bindings

Legacy entry point 是 `ImportExcel/OpenData/Student/FrmSirdInterNationalUniversityCooperation.cs`，其對應 aggregate model 在 `ImportExcel/OpenDataInputModel/Student/SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION.cs`。真正會改變 persisted rows 的 legacy 規則有：

1. `學校代碼` 必須先補成標準 code，再 lookup `UNIVERSITY_KEY`
2. `NATION_ID` 直接使用 `合作國別(地區)代碼`
3. 每筆來源列固定展成 `Partner` / `DualDegree` / `ExchangeProgrammeAmount` / `ExchangeProgrammeCount` 四筆
4. `COOPERATION_SERIAL_KEY = 1`
5. audit defaults 固定 `HAVE_DATA='Y'`, `ACTIVE='N'`, `TRX_USER_KEY='Robot'`, `TRX_USER_SERIAL_KEY=1`
6. legacy `GetsysKey(dataList.Count())` 明顯少配 key；CLI 故意改成 **exact prepared-row-count allocation**

## Source Bindings

本 slice 綁定兩份權威來源：

| Source ID | Workbook | Worksheet | Observed data rows |
| --- | --- | --- | --- |
| `SRC-HEDB-STUDENT-1141201` | `114【校庫】學生類.xlsx` | `研8` | `1858` |
| `SRC-TVEDB-STUDENT-1141201` | `學生類.xlsx` | `學11` | `348` |

實際 workbook shape：

1. TVEDB `學11` 是 flat-header workbook，row 1 headers、row 2 起 data rows。
2. HEDB `研8` 有 row 1 title、row 2 main headers、row 3 subgroup headers（`件數` / `金額`）、row 4 起 data rows。
3. TVEDB `交流計畫金額` 真實 cell 以字串形式出現，例如 `2940000.000`。
4. profiling 未觀測到 blank `學校代碼` / `國別代碼` / 四個 count columns。

## Normalization Bindings

Python preprocessor 使用兩個 mappings：

- `student-sird-international-university-cooperation-hedb`
- `student-sird-international-university-cooperation-tvedb`

Normalization 決策：

1. HEDB 產出 9 欄 canonical workbook，攤平 title + grouped-header block 成 `學年度 / 學校代碼 / 學校名稱 / 國別代碼 / 國別名稱 / 姊妹校數 / 雙聯學制學校數 / 交流計畫件數 / 交流計畫金額`
2. TVEDB flat headers 同樣 canonicalize 成相同 9 欄
3. `學校代碼(統計處)` 正規化成 `學校代碼`
4. `合作國別(地區)代碼` / `合作國別(地區)` 正規化成 `國別代碼` / `國別名稱`
5. HEDB grouped-header raw workbook reader compatibility path 保留，但正式 replay 以 Python normalized workbook 為準

## Pipeline Bindings

Pipeline 固定走：

`ReadSource -> Validate -> ApplyBusinessRules -> ShapeTarget -> PrepareWrite -> Commit -> ProjectResult`

核心 business rules：

- `data_source` 由完整檔案路徑推成 `HEDB` / `TVEDB`
- `university_key` 由 padded `UNIVERSITY_ID` lookup `SYS_B_UNIVERSITY`
- `NATION_ID` persisted value 固定用 `合作國別(地區)代碼`
- 每筆 source row 產生 **4 筆 item rows**
- `ITEM_TYPE` persisted token 固定是 `Partner` / `DualDegree` / `ExchangeProgrammeAmount` / `ExchangeProgrammeCount`
- `交流計畫金額` 同時接受 integer string 與 decimal-like string，CLI 會先做 invariant decimal parse，再向零截斷成 `int`

## Persistence Bindings

Target raw table 是 `SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION`。此 slice 會消耗 `SYS_SEQ.SEQ_RPT`：

1. `COOPERATION_KEY` 由 `SEQ_RPT` 依 prepared row count exact allocation
2. `RPT_SEQ` 從 target table `MAX(RPT_SEQ)+1` 起算
3. 此表 **沒有** `RPT_MST_KEY`
4. 此表 **沒有** `SYSTEM_ID`
5. 此表 **沒有** `SEMESTER` persistence

## Acceptance DB Bindings

此 slice 的真實 call-site dependency inventory 為：

- `SYS_B_UNIVERSITY`
- `SYS_SEQ`
- `SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION`

此 slice **不需要** `SYS_SYSTEM_DET` 或 `SYS_RPT_MST` lookup；acceptance DB `IPWEB_STUDENT_INTLCOOP_IT` 已完成 dual-source bootstrap 與 sequential MSSQL acceptance，驗收事實為：

- bootstrap `SYS_B_UNIVERSITY ACTIVE=149`、`SYS_B_PERIOD ACTIVE=1`、`SEQ_RPT=0`
- HEDB `1858 -> 7432`
- TVEDB `348 -> 1392`
- total `8824`
- `RPT_SEQ=0..8823`、gap count `0`、`SEQ_RPT.NOW_VALUE=8824`
- 兩個來源都維持 `1 source row -> 4 item rows`，因此 `Partner` / `DualDegree` / `ExchangeProgrammeCount` / `ExchangeProgrammeAmount` 四種 `ITEM_TYPE` 各自都有 `2206` rows

## Quality Bindings

最低測試集合包括：

- Python normalization 能 flatten HEDB `研8` title + 2-row grouped-header block
- Python normalization 能 canonicalize TVEDB `學11` flat headers
- alias headers 可接受 `學校代碼(統計處)`
- decimal-like amount string（如 `2940000.000`）可 parse 成整數
- flat-header TVEDB import 會展開 4 種 `ITEM_TYPE`
- raw grouped-header HEDB compatibility path 可讀
- missing required header 會在 `Validate` 階段 fail-stop
- invalid lookup mode 與 dry-run target conflict 會回 structured failure

## 2026-10-01 Stage effect amendment 0.1.1

ApplyBusinessRules依既有query ports讀取校／學制／period／master為Effect；ShapeTarget與PrepareWrite維持Pure。既有Seed泛型設計可以承接，無新增編排/helper/lookup。這次效果宣告修正不改數值、filter、source order、schema或Commit。完整role審查與後續Shape分工修正見student-stage-role-conformance.contract.yaml及stage-role-audit packet。

## 2026-10-01 職責 amendment 0.2.0

Rules 保留來源粒度、型別轉換與既有lookup；四項目展列移至Shape，院系學位保持原1:1 identity Shape。單一owner parser收回stage private；reader及Validate共用HeaderMap保留必要性。學制／master SQL從resolver移入report-owned readonly QueryService，SQL、排序、code優先與錯誤順序保持。Prepare只技術plan；Commit沿用原MAXoffset、同transaction及原SEQ策略，補checked防止晚列整數溢位。Nullable model按原DDL對齊；business來源要求不放寬。合作數值原向零截斷保持，上界改在原row／field回InvalidCount，不留Unexpected。現在來源hash另保manifest，舊provenance不覆寫；全欄、兩輪DB與實際Bulk回滾後才finalreview。正式reference NOT_RUN。
