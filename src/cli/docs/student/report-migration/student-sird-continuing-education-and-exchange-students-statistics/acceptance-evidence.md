# SirdContinuingEducationAndExchangeStudentsStatistics 驗收證據

文件中繼資料：
- 版本：0.1.0
- 狀態：production-equivalent acceptance DB 簽核完成
- 最後更新：2026-05-28

## 來源證據

| Source | 結果 |
| --- | --- |
| HEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/雙方校庫/114.12.01第3次提供/校庫/114【校庫】學生類.xlsx` |
| HEDB SHA-256 | `07ec7a0c0cba902812dd1e959b02874f606ca4ad7c229c76385cc66ce0119a29` |
| HEDB worksheet / rows | `學8(上下)` / `9878` |
| TVEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/雙方校庫/114.12.01第3次提供/技專/學生類.xlsx` |
| TVEDB SHA-256 | `0eee1831652639480ed9cfe57beb218639e4b38a8b12a419f6e0a154938ae519` |
| TVEDB worksheet / rows | `學5` / `1826` |

註：

- HEDB raw workbook 的 grouped header block 是 row `1..4`，data start row = `5`。
- TVEDB raw workbook 是 flat-header workbook，header row = `1`，data start row = `2`。
- 這張 slice 依使用者規則，以 **HEDB + TVEDB 同一張 slice** 驗證，不可拆成兩次獨立 closeout。

## Normalized workbook 證據

| Source | Result |
| --- | --- |
| HEDB normalized workbook | `/tmp/ipweb-student-contedu-normalized/高教司-學生類-學5-本國學生出國進修交流人數-系所統計-學8_上下_-student-sird-continuing-education-and-exchange-students-statistics-hedb-516c99481284.normalized.xlsx` |
| HEDB normalized SHA-256 | `f93116a7843591c071556bd5a3b68ae0ba4944d8df9be2ffb3f0f06a1c55ebd8` |
| HEDB data checksum | `516c99481284a7a9165b5600934743248a9ff227cf26bf578869fa889826d8a6` |
| HEDB manifest | `sourceHeaderRows=[1,2,3,4]`, `sourceDataStartRow=5`, `dataRowCount=9878` |
| TVEDB normalized workbook | `/tmp/ipweb-student-contedu-normalized/技職司-學生類-學5-本國學生出國進修交流人數-系所統計-學5-student-sird-continuing-education-and-exchange-students-statistics-tvedb-4d5535cae1ab.normalized.xlsx` |
| TVEDB normalized SHA-256 | `4fe7cac574b3a6fd01b23d21405c4888992ee05188882221d1ce4cfcab6bc8d9` |
| TVEDB data checksum | `4d5535cae1ab76765a4fbd2e30876816a94268eb2fd960881d1e710c2efd3a8d` |
| TVEDB manifest | `sourceHeaderRows=[1]`, `sourceDataStartRow=2`, `dataRowCount=1826` |

## 自動化驗證

| 關卡 | 命令 | 結果 |
| --- | --- | --- |
| Python normalization tests | `python3 -m pytest -q src/cli/tests/python/test_normalize_student_excel.py -k 'continuing_education'` | 通過；`2 passed` |
| Bootstrap tests | `python3 -m pytest -q src/cli/tests/python/test_bootstrap_acceptance_db.py` | 通過；`4 passed` |
| 聚焦單元測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --no-restore --filter SirdContinuingEducationAndExchangeStudentsStatisticsTests --verbosity quiet` | 通過 |
| 聚焦功能測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --no-restore --filter SirdContinuingEducationAndExchangeStudentsStatistics --verbosity quiet` | 通過；包含 normalized TVEDB trailing synthetic blank regression |
| HEDB JSON replay | `dotnet ... student-sird-continuing-education-and-exchange-students-statistics import --file <hedb.normalized.xlsx> --sheet '學8(上下)' --target json --output /tmp/ipweb-student-contedu-artifacts/hedb.persistence.json --university-lookup dapper` | 通過；`sourceRowCount=9878`、`preparedRowCount=19756`、`issues=0` |
| TVEDB JSON replay | `dotnet ... student-sird-continuing-education-and-exchange-students-statistics import --file <tvedb.normalized.xlsx> --sheet '學5' --target json --output /tmp/ipweb-student-contedu-artifacts/tvedb.persistence.json --university-lookup dapper` | 通過；`sourceRowCount=1826`、`preparedRowCount=3652`、`issues=0` |
| Sequential MSSQL acceptance | 依序執行 HEDB `--target mssql`、TVEDB `--target mssql` | 通過；HEDB `19756` prepared/committed、TVEDB `3652` prepared/committed |

## Bootstrap / acceptance DB 摘要

| 項目 | 結果 |
| --- | --- |
| Acceptance DB | `IPWEB_STUDENT_CONTEDU_IT` |
| Active university rows | `118` |
| Active period rows | `2` |
| `SYS_SEQ(ID='SEQ_RPT')` at bootstrap | `0` |
| Shared bootstrap artifacts | `/tmp/ipweb-student-contedu-bootstrap` |
| CLI run dir override | `/tmp/ipweb-student-contedu-run/appsettings.local.json` |

## 驗收摘要

| 檢查項目 | 結果 |
| --- | --- |
| Evidence tier | `B`（source replay artifact -> DB verification） |
| Total target rows | `23408` |
| `RPT_SEQ` range | `0..23407` |
| `RPT_SEQ` gap count | `0` |
| `SEQ_RPT.NOW_VALUE` | `23408` |
| By source row count | `HEDB: 19756`, `TVEDB: 3652` |
| By source/gender sums | `HEDB Male=4969`, `HEDB Female=10163`, `TVEDB Male=1215`, `TVEDB Female=2507` |

## By-source parity

| Source | JSON prepared rows | MSSQL rows | `RPT_SEQ` range |
| --- | ---: | ---: | --- |
| HEDB | 19756 | 19756 | `0..19755` |
| TVEDB | 3652 | 3652 | `19756..23407` |

## Legacy 等價性檢視

### 已確認等價的行為

| 項目 | Legacy | CLI / 驗收結果 |
| --- | --- | --- |
| 單列展開 | 每筆來源列固定寫 `Male` + `Female` 兩筆 | combined rows `23408 = 19756 + 3652` |
| 學校 lookup | `SYS_B_UNIVERSITY` by padded school id | HEDB / TVEDB JSON replay `issues=0` |
| 學制 lookup | `學制代碼` 優先，否則 fallback `學制名稱` | HEDB first row `RB1 -> SYSDET080004`；TVEDB first row `四技(日) -> SYSDET080013` |
| 類別 parsing | HEDB 用 code；TVEDB 用中文名稱 | DB `DATE_TYPE` 皆為 canonical code，例如 TVEDB first row `003` |
| `LearnChinese` 缺值 | `YesOrNo.NoValue()` | HEDB / TVEDB DB rows 都是 `"-"` |
| `SEQ_RPT` 配號 | exact allocation per prepared rows | `SEQ_RPT.NOW_VALUE=23408` |
| `RPT_SEQ` offset | target table `MAX(RPT_SEQ)+1` | HEDB `0..19755`；TVEDB `19756..23407` |
| TVEDB synthetic blank 欄位 | raw source缺 `學制代碼` / `單位類別` | normalized workbook 以尾端 blank 欄位保留 canonical contract，DB `Female` rows 不再遺失 |

### Ordered spot checks

- HEDB code-first lookup spot：
  - source row `2`：`學制代碼=RB1`、`學制名稱=學士班`、`國別代碼=31`、`中文名稱=安卡拉大學`
  - DB `RPT_SEQ=0/1`：`SYSTEM_ID=SYSDET080004`、`DATE_TYPE=001`、`LEARN_CHINESE='-'`、`Male=0`、`Female=1`
- TVEDB synthetic blank tail-order spot：
  - normalized workbook header row：`... 學制名稱, 國別代碼, 國別名稱, 中文名稱, 英文名稱, 出國進修、交流期間, 男, 女, 學制代碼, 單位類別`
  - normalized workbook data row `2`：`四技(日), 013, 日本, 九州大學, Kyushu University, 就讀一學期(含)以上未滿一學年(修讀學分者), 0, 1, '', ''`
  - DB `RPT_SEQ=19756/19757`：`SYSTEM_ID=SYSDET080013`、`DATE_TYPE=003`、`Male=0`、`Female=1`
