# SirdStudySituationStatistics 驗收證據

文件中繼資料：
- 版本：1.0.0
- 狀態：production-equivalent acceptance DB 簽核完成
- 最後更新：2026-05-29

## 來源證據

| Source | 結果 |
| --- | --- |
| HEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/雙方校庫/114.12.01第3次提供/校庫/114【校庫】學生類.xlsx` |
| HEDB SHA-256 | `07ec7a0c0cba902812dd1e959b02874f606ca4ad7c229c76385cc66ce0119a29` |
| HEDB worksheet / rows | `學9(上下)` / `11538` |
| TVEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/雙方校庫/114.12.01第3次提供/技專/學生類.xlsx` |
| TVEDB SHA-256 | `0eee1831652639480ed9cfe57beb218639e4b38a8b12a419f6e0a154938ae519` |
| TVEDB worksheet / rows | `學6、7、8` / `4473` |

註：

- HEDB raw workbook 的 header block 是 row `1..3`，data start row = `4`。
- HEDB row 2 真實 title 是 `學6、7 、8.校際選課、輔系、雙主修、學分學程人次`，不是 sheet 名對應的 `學9...`。
- TVEDB raw workbook 是 flat-header workbook，header row = `1`，data start row = `2`。
- 這張 slice 依使用者規則，以 **HEDB + TVEDB 同一張 slice** 驗證，不可拆成兩次獨立 closeout。

## Normalized workbook 證據

| Source | Result |
| --- | --- |
| HEDB normalized workbook | `/tmp/ipweb-student-study-situation-normalized.bQymun/hedb/高教司-學生類-學9-在學學生修讀校際選課_輔系_雙主修_學分學程人次統計-學9_上下_-student-sird-study-situation-statistics-hedb-65d4bc22e6ab.normalized.xlsx` |
| HEDB normalized SHA-256 | `0931fc20de6fe905eb00133873cfb8d5cbee473fea144dbc4269c64d5aa2052e` |
| HEDB data checksum | `65d4bc22e6abda5f3443a7a0e117e475180af93b7e105859c087f68d94963e5a` |
| HEDB manifest | `sourceHeaderRows=[1,2,3]`, `sourceDataStartRow=4`, `dataRowCount=11538` |
| TVEDB normalized workbook | `/tmp/ipweb-student-study-situation-normalized.bQymun/tvedb/技職司-學生類-學6-8-在學學生修讀校際選課_輔系_雙主修_學分學程人次統計-學6_7_8-student-sird-study-situation-statistics-tvedb-006fd2f21c78.normalized.xlsx` |
| TVEDB normalized SHA-256 | `6b5ba44eec6bd456b4d49f037660e2e210f03dc0504bc9babab1070a5da98800` |
| TVEDB data checksum | `006fd2f21c7844e9515f7197bde1a23cbe5927a9b8b74f9d205f62d6939b5209` |
| TVEDB manifest | `sourceHeaderRows=[1]`, `sourceDataStartRow=2`, `dataRowCount=4473` |

## 自動化驗證

| 關卡 | 命令 | 結果 |
| --- | --- | --- |
| Python normalization tests | `python3 -m pytest -q src/cli/tests/python/test_normalize_student_excel.py -k 'study_situation'` | 通過 |
| 聚焦單元測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --no-restore --filter SirdStudySituationStatisticsTests --verbosity quiet` | 通過 |
| 聚焦功能測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --no-restore --filter SirdStudySituationStatistics --verbosity quiet` | 通過；含 TVEDB tail synthetic columns regression |
| HEDB JSON replay | `dotnet ... student-sird-study-situation-statistics import --file <hedb.normalized.xlsx> --sheet '學9(上下)' --target json --output <hedb.outcome.json> --university-lookup dapper` | 通過；`sourceRowCount=11538`、`preparedRowCount=46152`、`issues=0` |
| TVEDB JSON replay | `dotnet ... student-sird-study-situation-statistics import --file <tvedb.normalized.xlsx> --sheet '學6、7、8' --target json --output <tvedb.outcome.json> --university-lookup dapper` | 通過；`sourceRowCount=4473`、`preparedRowCount=17892`、`issues=0` |
| Sequential MSSQL acceptance | 依序執行 HEDB `--target mssql`、`04-reset-target-tables.sql` 之後再跑 TVEDB `--target mssql` | 通過；HEDB `46152` prepared/committed、TVEDB `17892` prepared/committed |

## Bootstrap / acceptance DB 摘要

| 項目 | 結果 |
| --- | --- |
| Acceptance DB | `IPWEB_STUDENT_STUDY_SITUATION_IT` |
| Active university rows | `150` |
| Active period rows | `2` |
| `SYS_SEQ(ID='SEQ_RPT')` at bootstrap | `0` |
| Shared bootstrap artifacts | `/tmp/ipweb-student-study-situation-acceptance.TIHPOK/bootstrap` |
| CLI run dir override | `/tmp/ipweb-student-study-situation-acceptance.TIHPOK/run/.local/appsettings.local.json` |
| Extra university seed | `extra-school-list-1195.xlsx` 補 `1195 / 馬偕學校財團法人馬偕醫學院` |

## 驗收摘要

| 檢查項目 | 結果 |
| --- | --- |
| Evidence tier | `B`（source replay artifact -> DB verification） |
| Total target rows | `64044` |
| `RPT_SEQ` range | `0..64043` |
| `SEQ_RPT.NOW_VALUE` | `64044` |
| By source row count | `HEDB: 46152`, `TVEDB: 17892` |
| By study kind row count | `Interscholastic=16011`, `Minor=16011`, `DoubleMajor=16011`, `Coures=16011` |
| Gender domain | 只有 `Male` / `Female` |
| Write-plan parity | `grouped_sum_match = true` for `(DATA_SOURCE, STUDEY_KIND, GENDER)` grouped `SUM(COUNT)` |
| Constant defaults | `STUDY_SITUATION_SERIAL_KEY=1`、`EXTERNAL_DEPARTMENT_ID='-'` 皆為 `64044` rows |

## Slice-specific seed hits

| Seed / lookup | Target rows hit |
| --- | ---: |
| `RNB1 / 二年制在職專班` | `108` |
| `RB6 / 學士後第二專長學位學程(日間)` | `4` |
| `TB2 / 五年制專科班` | `16` |
| `S090014 / 二專(日)` | `16` |
| `S090015 / 二專進修部` | `4` |
| `S090016 / 二技進修部` | `512` |
| `S090017 / 進修學院(二技)` | `8` |
| `1195 / 馬偕學校財團法人馬偕醫學院` | `24` |

## Legacy 等價性檢視

### 已確認等價的行為

| 項目 | Legacy | CLI / 驗收結果 |
| --- | --- | --- |
| 單列展開 | 每筆來源列固定寫 4 筆 `STUDEY_KIND` rows | combined rows `64044 = 16011 x 4` |
| 學校 lookup | `SYS_B_UNIVERSITY` by padded school id | HEDB / TVEDB JSON replay `issues=0` |
| 學制 lookup | `學制代碼` 優先，否則 fallback `學制名稱` | acceptance seeds 已補齊 `RNB1` / `RB6` / `TB2` 與 `S090014..017` |
| `RPT_MST_KEY` lookup | `YEAR + SEMESTER + ACTIVE='Y'` | bootstrap `RPTMST1131` / `RPTMST1132` 皆可命中 |
| blank `DepartmentId` | `AcademicDepartment.FromString("", name) -> N/A` | 功能測試已鎖住；真實 acceptance `DEPARTMENT_ID='N/A'` 命中 `0` rows |
| TVEDB synthetic blanks | raw 無 `學制代碼` / `單位類別` | normalized workbook 把兩欄 append 在尾端，re-read 不會 left-shift |
| `SEQ_RPT` 配號 | exact allocation per prepared rows | `SEQ_RPT.NOW_VALUE=64044` |
| `RPT_SEQ` offset | target table `MAX(RPT_SEQ)+1` | HEDB `0..46151`；TVEDB `46152..64043` |
