# MoePartTimeStudentAssistant 驗收證據

文件中繼資料：
- 版本：0.1.0
- 狀態：production-equivalent acceptance DB 簽核完成
- 最後更新：2026-05-26

## 來源證據

| Source | 結果 |
| --- | --- |
| HEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/高教司/(1階)【學17】兼任助理-4.xlsx` |
| HEDB SHA-256 | `6aee741e95b567f6b9532c0fc2297569fe0f8c93a44c2b5562dbdef8c5324c82` |
| HEDB worksheet / rows | `學17` / `74` |
| HEDB source sums | `AWARD=81701`、`LABOR=108603` |
| TVEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/技職司/(1階)原始資料(不用匯)/(1階)學17、學18、學19.兼任助理(技職沛妤)-回填.xlsx` |
| TVEDB SHA-256 | `f9361e803002d6f552930307e8015e1bd0bc9c67f719140ff9084d679835437f` |
| TVEDB worksheet / rows | `學17` / `73` |
| TVEDB source sums | `AWARD=22109`、`LABOR=45597` |

Normalized workbook evidence：

| Source | Result |
| --- | --- |
| HEDB normalized workbook | `/tmp/ipweb-student-moe-assistant-normalized/高教司-學生類-學17-獎助生及勞僱型學生兼任助理人數-校統計-學17-student-moe-part-time-student-assistant-hedb-3ba622068dac.normalized.xlsx` |
| HEDB normalized SHA-256 | `457d0bccd753afc6b5bb30b159a9140fb2a72dfbc23a52f504e9f81bcee85d2a` |
| HEDB data checksum | `3ba622068dacec1d6bdbdb1362b12783346be372d9e0d09a253780e5c9693e43` |
| TVEDB normalized workbook | `/tmp/ipweb-student-moe-assistant-normalized/技職司-學生類-學17-獎助生及勞僱型學生兼任助理人數-校統計-學17-student-moe-part-time-student-assistant-tvedb-97fb53843420.normalized.xlsx` |
| TVEDB normalized SHA-256 | `dd72b406523b7eae2613eb2facc934b77f023448418d82f172513bde0612c7a9` |
| TVEDB data checksum | `97fb53843420b1acc30cdf516845f132733fca2e9dfdd58f59c95bbfa7f76261` |

## 自動化驗證

| 關卡 | 命令 | 結果 |
| --- | --- | --- |
| Python normalization / bootstrap tests | `python3 -m unittest src/cli/tests/python/test_normalize_student_excel.py src/cli/tests/python/test_bootstrap_acceptance_db.py -v` | 通過 |
| 聚焦單元測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --filter MoePartTimeStudentAssistant` | 通過 |
| 聚焦功能測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter MoePartTimeStudentAssistant` | 通過 |
| Bootstrap renderer | `python3 src/cli/tools/bootstrap_acceptance_db.py render --slice-contract src/cli/docs/contracts/student-moe-part-time-student-assistant.contract.yaml --output-dir /tmp/ipweb-student-moe-assistant-bootstrap --database IPWEB_STUDENT_MOE_ASSISTANT_IT --university-source-dir /tmp/ipweb-student-internship-university-source --period 113/1=PERIOD-113-1 --mssql-port 14339 --connection-string-output src/cli/src/IPWeb.AccountingImport.Cli/appsettings.local.json` | 通過；`selected_row_count=147` |
| Bootstrap smoke | `90-verify-bootstrap.sql` | 通過；`active_university_count=147`、`active_period_count=1`、`seq_rpt_now_value=0` |
| HEDB JSON replay | `dotnet ... student-moe-part-time-student-assistant import --file <hedb.normalized.xlsx> --sheet 學17 --target json --output /tmp/ipweb-student-moe-assistant-json/hedb.json --university-lookup dapper` | 通過；`sourceRowCount=74`、`preparedRowCount=148`、`issues=0` |
| TVEDB JSON replay | `dotnet ... student-moe-part-time-student-assistant import --file <tvedb.normalized.xlsx> --sheet 學17 --target json --output /tmp/ipweb-student-moe-assistant-json/tvedb.json --university-lookup dapper` | 通過；`sourceRowCount=73`、`preparedRowCount=146`、`issues=0` |
| HEDB MSSQL acceptance | `dotnet ... student-moe-part-time-student-assistant import --file <hedb.normalized.xlsx> --sheet 學17 --target mssql --university-lookup dapper` | 通過；`committedRowCount=148` |
| TVEDB MSSQL acceptance | `dotnet ... student-moe-part-time-student-assistant import --file <tvedb.normalized.xlsx> --sheet 學17 --target mssql --university-lookup dapper` | 通過；`committedRowCount=146` |

## 驗收摘要

| 檢查項目 | 結果 |
| --- | --- |
| Evidence tier | `B`（source replay artifact -> DB verification） |
| Combined target rows | `294` |
| Combined count sum | `258010` |
| `RPT_SEQ` max | `293` |
| `SEQ_RPT.NOW_VALUE` | `294` |
| DB distribution | `HEDB/AWARD: 74 / 81701`, `HEDB/LABOR: 74 / 108603`, `TVEDB/AWARD: 73 / 22109`, `TVEDB/LABOR: 73 / 45597` |

## Legacy 等價性檢視

### 已確認等價的行為

| 項目 | Legacy | CLI / 驗收結果 |
| --- | --- | --- |
| 來源列展開 | 每列 2 筆 detail rows | `147 source rows -> 294 target rows` |
| Assistant type | `AWARD` / `LABOR` | DB distribution 與 JSON artifacts 完全一致 |
| 學校 lookup | `SYS_B_UNIVERSITY` by padded school id | dual-source replay `issues=0` |
| 資料來源 | 依來源路徑判定 HEDB / TVEDB | DB `data_source` distribution 符合 `74/74` 與 `73/73` |
| Audit defaults | `serial=1`, `have_data='Y'`, `active='N'`, `trx_user='Robot'` | acceptance DB rows 全數符合 |
| 雙來源連續匯入 | 第二次匯入不能撞 PK | `RPT_SEQ` offset 後兩次 import 皆成功寫入同一 table |

### 刻意差異與驗收邊界

1. 原始 header 的 `學校統計處代碼` 與長 count captions 先在 normalization / header alias 階段 canonicalize；target persisted values 不受影響。
2. `data_source` 改用完整檔案路徑或 normalized artifact prefix 推斷，這是為了補強高教司檔名本身不含 `高教` 的情況。
3. Acceptance DB 的 `SYS_B_UNIVERSITY` 來自 deterministic local school-list seed，而不是 production reference dump；本 slice 只驗 lookup readiness 與 row/numeric parity，不把 local seed 視為 production data snapshot。

### 等價性結論

對本次 HEDB / TVEDB `學17` 來源，CLI 經 Python normalized-workbook 路徑產出的 row counts、assistant-type distribution、numeric sums、sequence progress 與 legacy 寫入 shape 等價。已知邊界是 acceptance DB 的 `SYS_B_UNIVERSITY` 使用 deterministic local seeds；本 slice 的 sign-off 仍可建立 source replay artifact -> DB verification 的 Tier B 證據。
