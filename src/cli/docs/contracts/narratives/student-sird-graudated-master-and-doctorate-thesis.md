# SirdGraudatedMasterAndDoctorateThesis narrative

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-10-02
- Contract binding: `../student-sird-graudated-master-and-doctorate-thesis.contract.yaml`
- Changelog:
  - 1.1.0 / 2026-10-02: source-grain rules, Shape parent/detail collections, private conversion, readonly query boundary and explicit numeric/offset capacity failures.
  - 1.0.0 / 2026-05-27: Added the student thesis CLI slice contract for `學2-4` + `學20-3`.

## Version 1.0.0

`SirdGraudatedMasterAndDoctorateThesis` 是非統計處 student family 的雙來源雙表 slice。SOP 主路徑是 `raw workbook -> src/cli/tools/normalize_student_excel.py -> normalized workbook -> student-sird-graudated-master-and-doctorate-thesis import`，且高教司 HEDB `學20-3` 與技職司 TVEDB `學2-4` 必須作為同一個 migration slice 一起驗收。

Legacy `FrmSirdGraudatedMasterAndDoctorateThesis` 會查 `SYS_B_UNIVERSITY`、`SYS_SYSTEM_DET`、`SYS_SEQ(SEQRPT)`，再把每筆來源列寫成 **1 筆 master + 13 筆 detail**。CLI 保留這個 persisted-row model，但只保留會改變 imported rows 的規則；legacy `Console.WriteLine()` parity warnings 不再升級成 blocking behavior。

## Context Bindings

Legacy entry point 是 `ImportExcel/OpenData/Student/FrmSirdGraudatedMasterAndDoctorateThesis.cs`，aggregate 在 `ImportExcel/OpenDataInputModel/Student/SirdGraudatedMasterAndDoctorateThesis.cs`。真正影響 imported rows 的 legacy rule 有：

1. `學校代碼` 必須先補成標準 code，再 lookup `UNIVERSITY_KEY`
2. `EDU_SYSTEM_ID` persisted value 是 `SYSTEM_DET_KEY`
3. `學制` lookup 的最終效果是 **學制名稱優先**，查不到才 fallback `學制代碼`
4. `GraudatedThesisMasterSerialKey = 1`、`GraudatedThesisDetailSerialKey = 1`
5. blank `學籍分組` 要 fallback `"-"`
6. `B/D/H` 百分比欄要保留 legacy 的 `% literal / decimal fraction` 雙語義解析

CLI 刻意不保留 legacy 只會寫 console 的 side-channel：

1. `A1+A2+A3 != A` warning
2. `C1+C2+C3 != A` warning

## Source Bindings

本 slice 綁定兩份權威來源：

| Source ID | Workbook | Worksheet | Observed data rows |
| --- | --- | --- | --- |
| `SRC-HEDB-STUDENT-1141201` | `114【校庫】學生類.xlsx` | `學20-3` | `3667` |
| `SRC-TVEDB-STUDENT-1141201` | `學生類.xlsx` | `學2-4` | `949` |

實際 workbook shape：

1. TVEDB `學2-4` 是 flat-header workbook，row 1 直接是 headers，row 2 起就是 data rows。
2. HEDB `學20-3` 有 row 1 note、row 2 title、row 3-4 grouped headers，row 5 起才是 data rows。
3. TVEDB raw `學2-4` **沒有** `學籍分組` header；normalizer 會在輸出 workbook 尾端補一欄 blank `學籍分組`，讓 CLI importer 繼續使用 HEDB/TVEDB 共用 required-header contract。
4. HEDB raw source 額外帶 `學校名稱`、`學制代碼`、`單位類別`；這三欄只保留在 normalized workbook 供 provenance/acceptance 使用，不直接寫入 target tables。

真實 source profiling 顯示：

- HEDB `學制代碼` 只有 `RD1`, `RM1`, `RNM2`
- HEDB / TVEDB `學制名稱` 都只有 `博士班`, `碩士班`, `碩士在職專班`
- HEDB `B/D/H` 各有 `2` 個 blank，共 `6` 格；都必須對齊 legacy `decimal.TryParse` 行為寫成 `0`
- HEDB `畢業總人數(A)` 合計 `47768`；TVEDB `畢業總人數(A)` 合計 `13104`

## Normalization Bindings

Python preprocessor 使用兩個 mappings：

- `student-sird-graudated-master-and-doctorate-thesis-hedb`
- `student-sird-graudated-master-and-doctorate-thesis-tvedb`

Normalization 決策：

1. HEDB 產出 23 欄 canonical workbook，保留 `學校名稱`、`學制代碼`、`單位類別`
2. TVEDB 產出 21 欄 canonical workbook，不補 HEDB-only `學制代碼` / `單位類別`
3. TVEDB 因 raw workbook 缺 `學籍分組`，所以 preprocessor 會在輸出尾端補一個 blank canonical `學籍分組`
4. `學校代碼(統計處)` 正規化成 `學校代碼`
5. `單位代碼(統計處)` / `單位代碼(統計處代碼)` 正規化成 `單位代碼`
6. `學制班別` 正規化成 `學制名稱`
7. `畢業生修讀學術倫理教育課程人數及比率-*` 與 `學位論文-*` / `學位論文考試委員人次-*` 一律 canonicalize 成 CLI headers
8. grouped-header raw workbook 仍保留 reader compatibility path，但正式 acceptance 以 Python normalized workbook 為準

## Pipeline Bindings

Pipeline 固定走：

`ReadSource -> Validate -> ApplyBusinessRules -> ShapeTarget -> PrepareWrite -> Commit -> ProjectResult`

核心 business rules：

- `data_source` 由完整檔案路徑或 normalized artifact prefix 推成 `HEDB` / `TVEDB`
- `university_key` 由 padded `UNIVERSITY_ID` lookup `SYS_B_UNIVERSITY`
- `EDU_SYSTEM_ID` 先試 `學制名稱 -> SYSTEM_NAME`，查不到再 fallback `學制代碼 -> SCHOOL_SYSTEM`
- blank `學籍分組` 一律 canonicalize 成 `"-"`
- 每筆 source row 產生 **1 master + 13 detail**
- `B/D/H` 百分比欄若帶 `%` 就去 `%` 後直接存 numeric；若不帶 `%` 則先乘 100 再 round 到 3 位；blank 直接存 `0`
- HEDB normalized workbook 的 fraction cell 可能經 OpenXML numeric round-trip 變成 scientific notation（例如 `3.85E-2`）；parser 仍必須把它視為 fraction literal 再乘 100

## Persistence Bindings

Target raw tables 是 `GRAUDATEDMASTERANDDOCTORATETHESISMASTER` 與 `GRAUDATEDMASTERANDDOCTORATETHESISDETAIL`。此 slice 會消耗 `SYS_SEQ.SEQ_RPT`：

1. master / detail keys 共用同一批 `SEQ_RPT` key allocation，分配量 = `prepared master rows + prepared detail rows`
2. master table `RptSeq` 與 detail table `RptSeq` 各自從 `MAX(rpt_seq)+1` 起算
3. audit defaults 固定 `HAVE_DATA='Y'`, `ACTIVE='N'`, `TRX_USER_KEY='Robot'`, `TRX_USER_SERIAL_KEY=1`

CLI target 寫入對應：

- master：`Year`, `DataSource`, `UniversityKey`, `CollegeName`, `DepartmentId`, `DepartmentName`, `EduSystemId`, `Grouping`
- detail：`GraudatedThesisMasterKey`, `DataType`, `DataItem`, `Value`

## Acceptance DB Bindings

此 slice 的真實 call-site dependency inventory 為：

- `SYS_B_UNIVERSITY`
- `SYS_SYSTEM_DET`
- `SYS_SEQ`
- `GRAUDATEDMASTERANDDOCTORATETHESISMASTER`
- `GRAUDATEDMASTERANDDOCTORATETHESISDETAIL`

Acceptance DB 需要保留真實 HEDB codes `RD1`, `RM1`, `RNM2`，讓：

1. HEDB 可以驗證 code fallback 路徑
2. TVEDB 可以驗證同一批 `SYSTEM_NAME` row 也能 resolve 到相同 `SYSTEM_DET_KEY`
3. `SEQ_RPT NOW_VALUE` 能反映 `master + detail` 實際 key 消耗量

## Quality Bindings

最低測試集合包括：

- Python normalization 能 flatten HEDB `學20-3` 二列 grouped header block
- Python normalization 能 canonicalize TVEDB `學2-4` flat headers，並補一個 blank `學籍分組`
- alias headers 可接受 `學校代碼(統計處)` / `單位代碼(統計處代碼)` / `學制班別`
- flat-header TVEDB import 會展開 1 master + 13 detail，且 `%` 字串正確轉 numeric
- raw grouped-header HEDB compatibility path 可讀並優先用 `學制名稱` lookup；查不到時 fallback `學制代碼`
- HEDB blank `B/D/H` 會 canonicalize 成 `0`
- HEDB scientific-notation fraction literals 會 canonicalize 成正確百分比值
- missing required header 會在 `Validate` 階段 fail-stop
- invalid lookup mode 與 dry-run target conflict 會回 structured failure
- JSON persistence 與 MSSQL persistence 都能正確寫入 master/detail tables，且 `SEQ_RPT` / `RptSeq` 行為正確

## 2026-10-01 Stage effect amendment 1.0.1

ApplyBusinessRules依既有query ports讀取校／學制／period／master為Effect；ShapeTarget與PrepareWrite維持Pure。既有Seed泛型設計可以承接，無新增編排/helper/lookup。這次效果宣告修正不改數值、filter、source order、schema或Commit。完整role審查與後續Shape分工修正見student-stage-role-conformance.contract.yaml及stage-role-audit packet。

## Version 1.1.0

七階段Seed與泛型接線保留。Rules每來源一個ruled row，十三個具名decimal metrics保留原欄位、順序、blank/percent/fraction/scientific與round3規則；不建立DataType/DataItem或父子target。Shape產一個master及十三個平坦detail，detail帶零基ParentIndex連到同批master；source-major且zeros保留。Prepare只為已有兩集合配置各自索引、temporarykeys、serial/audit，按ParentIndex取master placeholder；沒有SelectMany展detail或metric分類。現有Row成master target，Batch含Rows及DetailRows，屬既有stage型別組合空間，artifact外部writePlan不變。

公開report-only parser無必要額外入口，轉為Rules private。學制lookup使用報表owned readonlyQueryDTO，保留原同connection name-first／blank或missingkey後code-fallback、原SQL及row/field錯誤。HeaderMapBuilder為Reader/Validate共同純結構仍保留，不依static修飾詞判錯。

已觀測數值失敗路徑：合法非負decimal可能在百分比乘100時Overflow漏Unexpected，或round後超DECIMAL(10,3)到Commit才失敗。限定在原round3後0..9999999.999，原合法值與大於100的百分比不新設限制；超界回原row/field InvalidMetricValue。SQL原MAX(RptSeq)+1、序號key分配及兩Bulk transaction不變，只將兩offset加法checked在所有模型建立前攔overflow。

本輪source為core第三次HEDB／TVEDB原xlsx，3667／949、23／21欄，raw與normalizedhash、slice範圍、blank synthetic grouping在thesis source-manifests固定。歷史07ec／0eee來源紀錄保留。原完整JSON與DBbaseline先保留；之後fresh Roslyn獨立架構gate才完整green／schema／兩輪DB及实际第二Bulk共同回滾。正式reference仍NOT_RUN，授權source-derived150校／既有SYSDET fixture，未加入runtime mock。

兩DataTable完整materialize後才進任何Bulk；對合法source寫入與原transaction相同，technical detail錯誤提早於寫入。原A/Csubtotal consolewarning不升為validation。13metrics互異與zero、各percentage格式與上界、兩parentassociation及實際第二Bulk共同回滾納入QA。
