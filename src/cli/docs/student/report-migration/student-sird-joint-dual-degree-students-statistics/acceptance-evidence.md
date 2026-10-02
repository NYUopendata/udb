# SirdJointDualDegreeStudentsStatistics 驗收證據

文件中繼資料：
- 版本：0.1.0
- 狀態：production-equivalent acceptance DB 簽核完成
- 最後更新：2026-05-28

## 來源證據

| Source | 結果 |
| --- | --- |
| HEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/雙方校庫/114.12.01第3次提供/校庫/114【校庫】學生類.xlsx` |
| HEDB SHA-256 | `07ec7a0c0cba902812dd1e959b02874f606ca4ad7c229c76385cc66ce0119a29` |
| HEDB worksheet / rows | `學6(上下)` / `3535` |
| TVEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/雙方校庫/114.12.01第3次提供/技專/學生類.xlsx` |
| TVEDB SHA-256 | `0eee1831652639480ed9cfe57beb218639e4b38a8b12a419f6e0a154938ae519` |
| TVEDB worksheet / rows | `學9、10` / `912` |

註：

- HEDB raw workbook 的 grouped header block 是 row `1..5`，data start row = `6`。
- TVEDB raw workbook 是 flat-header workbook，header row = `1`，data start row = `2`。
- 這張 slice 依使用者規則，以 **HEDB + TVEDB 同一張 slice** 驗證，不可拆成兩次獨立 closeout。

## Normalized workbook 證據

| Source | Result |
| --- | --- |
| HEDB normalized workbook | `/tmp/ipweb-student-joint-dual-normalized/hedb/高教司-學生類-學9-10-雙聯學制學生數及合作案件數-系所統計-學6_上下_-student-sird-joint-dual-degree-students-statistics-hedb-85d234cf8086.normalized.xlsx` |
| HEDB normalized SHA-256 | `9bd42a6b712ec27443785d57bba29e043c1db7fa6c6c381e72d591cab00fe0b7` |
| HEDB data checksum | `85d234cf8086e1323a46b646c84bea0366f826f86e3e8b1e35c8f6a71647936c` |
| HEDB manifest | `sourceHeaderRows=[1,2,3,4,5]`, `sourceDataStartRow=6`, `dataRowCount=3535` |
| TVEDB normalized workbook | `/tmp/ipweb-student-joint-dual-normalized/tvedb/技職司-學生類-學9-10-雙聯學制學生數及合作案件數-系所統計-學9_10-student-sird-joint-dual-degree-students-statistics-tvedb-b479eaf16b93.normalized.xlsx` |
| TVEDB normalized SHA-256 | `a08e11e327eaaf105e3804b100d40f7efb43d6bab7ce094bf306cf897bec7375` |
| TVEDB data checksum | `b479eaf16b931ca1a9f70fccf8dbe569424ca1f527e5d7a7f63d29fb68945aaa` |
| TVEDB manifest | `sourceHeaderRows=[1]`, `sourceDataStartRow=2`, `dataRowCount=912` |

## 自動化驗證

| 關卡 | 命令 | 結果 |
| --- | --- | --- |
| Python normalization tests | `python3 -m pytest -q src/cli/tests/python/test_normalize_student_excel.py -k 'joint_dual'` | 通過 |
| Bootstrap tests | `python3 -m pytest -q src/cli/tests/python/test_bootstrap_acceptance_db.py` | 通過；`4 passed` |
| 聚焦單元測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --no-restore --filter SirdJointDualDegreeStudentsStatisticsTests --verbosity quiet` | 通過 |
| 聚焦功能測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --no-restore --filter SirdJointDualDegreeStudentsStatistics --verbosity quiet` | 通過；包含 blank `DepartmentId` / blank `CooperationName` legacy fallback regression |
| HEDB JSON replay | `dotnet ... student-sird-joint-dual-degree-students-statistics import --file <hedb.normalized.xlsx> --sheet '學6(上下)' --target json --output /tmp/ipweb-student-joint-dual-artifacts/hedb.import.result.json --university-lookup dapper` | 通過；`sourceRowCount=3535`、`preparedRowCount=7070`、`issues=0` |
| TVEDB JSON replay | `dotnet ... student-sird-joint-dual-degree-students-statistics import --file <tvedb.normalized.xlsx> --sheet '學9、10' --target json --output /tmp/ipweb-student-joint-dual-artifacts/tvedb.import.result.json --university-lookup dapper` | 通過；`sourceRowCount=912`、`preparedRowCount=1824`、`issues=0` |
| Sequential MSSQL acceptance | 依序執行 HEDB `--target mssql`、TVEDB `--target mssql` | 通過；HEDB `7070` prepared/committed、TVEDB `1824` prepared/committed |

## Bootstrap / acceptance DB 摘要

| 項目 | 結果 |
| --- | --- |
| Acceptance DB | `IPWEB_STUDENT_JOINT_DUAL_IT` |
| Active university rows | `149` |
| Active period rows | `2` |
| `SYS_SEQ(ID='SEQ_RPT')` at bootstrap | `0` |
| Shared bootstrap artifacts | `/tmp/ipweb-student-joint-dual-bootstrap` |
| CLI run dir override | `/tmp/ipweb-student-joint-dual-run/appsettings.local.json` |

## 驗收摘要

| 檢查項目 | 結果 |
| --- | --- |
| Evidence tier | `B`（source replay artifact -> DB verification） |
| Total target rows | `8894` |
| `RPT_SEQ` range | `0..8893` |
| `RPT_SEQ` gap count | `0` |
| `SEQ_RPT.NOW_VALUE` | `8894` |
| `invalid_degree_count` | `0` |
| `department_mismatch_count` | `0` |
| By source row count | `HEDB: 7070`, `TVEDB: 1824` |
| By source/gender counts | `HEDB Male=3535`, `HEDB Female=3535`, `TVEDB Male=912`, `TVEDB Female=912` |
| Legacy fallback rows | `DEPARTMENT_ID='N/A': 636`, `COOPERATION_NAME='無': 90` |

## By-source parity

| Source | JSON prepared rows | MSSQL rows | `RPT_SEQ` range |
| --- | ---: | ---: | --- |
| HEDB | 7070 | 7070 | `0..7069` |
| TVEDB | 1824 | 1824 | `7070..8893` |

## Legacy 等價性檢視

### 已確認等價的行為

| 項目 | Legacy | CLI / 驗收結果 |
| --- | --- | --- |
| 單列展開 | 每筆來源列固定寫 `Male` + `Female` 兩筆 | combined rows `8894 = 7070 + 1824` |
| 學校 lookup | `SYS_B_UNIVERSITY` by padded school id | HEDB / TVEDB JSON replay `issues=0` |
| 學制 lookup | `學制代碼` 優先，否則 fallback `學制名稱` | HEDB first row `RD1 -> SYSDET090002`；TVEDB first row `四技(日) -> SYSDET090009` |
| degree parsing | HEDB 用 code；TVEDB 用中文名稱 | `invalid_degree_count=0` |
| `AREA` persist 規則 | 寫國別代碼，不寫國別名稱 | HEDB first row `AREA=15`；TVEDB first row `AREA=009` |
| blank `DepartmentId` | `AcademicDepartment.FromString("", name) -> N/A` | `DEPARTMENT_ID='N/A'` rows `636`，且 `department_mismatch_count=0` |
| blank `CooperationName` | `CooperationUnit.FromValue("", english) -> 無` | `COOPERATION_NAME='無'` rows `90` |
| `SEQ_RPT` 配號 | exact allocation per prepared rows | `SEQ_RPT.NOW_VALUE=8894` |
| `RPT_SEQ` offset | target table `MAX(RPT_SEQ)+1` | HEDB `0..7069`；TVEDB `7070..8893` |

### Ordered spot checks

- HEDB first-row spot：
  - DB `RPT_SEQ=0`：`DATA_SOURCE=HEDB`、`SYSTEM_ID=SYSDET090002`、`DEPARTMENT_ID=02321007`、`COOPERATION_NAME=東國大學`、`AREA=15`、`DEGREE=3`
- HEDB blank-department fallback spot：
  - DB `RPT_SEQ=812`：`DATA_SOURCE=HEDB`、`SYSTEM_ID=SYSDET090006`、`DEPARTMENT_ID=N/A`、`COOPERATION_NAME=美國辛辛納提大學`、`AREA=425`、`DEGREE=2`
- HEDB blank-cooperation fallback spot：
  - DB `RPT_SEQ=1764`：`DATA_SOURCE=HEDB`、`SYSTEM_ID=SYSDET090001`、`DEPARTMENT_ID=02311001`、`COOPERATION_NAME=無`、`COOPERATION_E_NAME=The University of Michigan-Dearborn, Michigan`、`AREA=425`、`DEGREE=4`
- TVEDB first-row spot：
  - DB `RPT_SEQ=7070`：`DATA_SOURCE=TVEDB`、`SYSTEM_ID=SYSDET090009`、`DEPARTMENT_ID=07111026`、`COOPERATION_NAME=韋地雅曼達拉天主教大學`、`AREA=009`、`DEGREE=1`
