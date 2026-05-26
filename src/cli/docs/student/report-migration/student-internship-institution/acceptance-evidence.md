# StudentInternshipInstitution 驗收證據

文件中繼資料：
- 版本：0.1.0
- 狀態：production-equivalent acceptance DB 簽核完成
- 最後更新：2026-05-26

## 來源證據

| Source | 結果 |
| --- | --- |
| HEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/高教司/1141216更新學20數據/(1階)學20、學21.學生實習(高教)(1141215).xlsx` |
| HEDB SHA-256 | `3aaf92296512dd121a57f39ed28a893c35113e7439285325ba059ff7c2f5fdbc` |
| HEDB worksheet / rows | `學21` / `3337` |
| HEDB source sums | `實習機構數=17994`、`投保總和=72790`、`待遇總和=72790` |
| TVEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/技職司/(1階)原始資料(不用匯)/(1階)學20、學21.學生實習(技職冠華)-回填.xlsx` |
| TVEDB SHA-256 | `4e3e00e4251ad40d08e4fb64ace74d1d0c18f92e9ce5c5aa9a1dfc1e150002f0` |
| TVEDB worksheet / rows | `學21` / `3344` |
| TVEDB source sums | `實習機構數=23399`、`投保總和=113711`、`待遇總和=113711` |

Normalized workbook evidence：

| Source | Result |
| --- | --- |
| HEDB normalized workbook | `/tmp/ipweb-student-internship-institution-normalized/高教司-學生類-學21-學生實習機構及權益保障-學21-student-internship-institution-hedb-21f5de29d898.normalized.xlsx` |
| HEDB normalized SHA-256 | `21e84e75fb51e4c5fdaef7295422ccd71b47fd02b5b4797994b3cba25f35e2af` |
| HEDB data checksum | `21f5de29d898c1320ceae1f555d93ad92808572ab3d140ec15c6d0b71acb793b` |
| TVEDB normalized workbook | `/tmp/ipweb-student-internship-institution-normalized/技職司-學生類-學21-學生實習機構及權益保障-學21-student-internship-institution-tvedb-3237be23b9b3.normalized.xlsx` |
| TVEDB normalized SHA-256 | `4cf50b8cafd525737205c0913d63fc42c8f05e48f14cf8e3b0cec04787c60990` |
| TVEDB data checksum | `3237be23b9b379c5c5cb47f7fe275b1b5f9b6f5314f9aa13e59f87c35a46086d` |

## 自動化驗證

| 關卡 | 命令 | 結果 |
| --- | --- | --- |
| Python normalization / bootstrap tests | `python3 -m unittest src/cli/tests/python/test_normalize_student_excel.py src/cli/tests/python/test_bootstrap_acceptance_db.py -v` | 通過 |
| 聚焦單元測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --filter StudentInternshipInstitution` | 通過 |
| 聚焦功能測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter StudentInternshipInstitution` | 通過 |
| Bootstrap renderer | `python3 src/cli/tools/bootstrap_acceptance_db.py render --slice-contract src/cli/docs/contracts/student-internship-institution.contract.yaml --output-dir /tmp/ipweb-student-internship-bootstrap --database IPWEB_STUDENT_INTERNSHIP_IT --university-source-dir /tmp/ipweb-student-internship-university-source --period 113/1=PERIOD-113-1 --mssql-port 14337 --connection-string-output src/cli/src/IPWeb.AccountingImport.Cli/appsettings.local.json` | 通過；`selected_row_count=147` |
| Bootstrap smoke | `90-verify-bootstrap.sql` + `SELECT COUNT(*) FROM SYS_SYSTEM_DET WHERE SYSTEM_NAME = N'學士班'` | 通過；count=`1` |
| HEDB JSON replay | `dotnet ... student-internship-institution import --file <hedb.normalized.xlsx> --sheet 學21 --target json --output /tmp/ipweb-student-internship-json/hedb.json --university-lookup dapper` | 通過；`sourceRowCount=3337`、`preparedRowCount=30033`、`issues=0` |
| TVEDB JSON replay | `dotnet ... student-internship-institution import --file <tvedb.normalized.xlsx> --sheet 學21 --target json --output /tmp/ipweb-student-internship-json/tvedb.json --university-lookup dapper` | 通過；`sourceRowCount=3344`、`preparedRowCount=30096`、`issues=0` |
| HEDB MSSQL acceptance | `dotnet ... student-internship-institution import --file <hedb.normalized.xlsx> --sheet 學21 --target mssql --university-lookup dapper` | 通過；`committedRowCount=30033` |
| TVEDB MSSQL acceptance | `dotnet ... student-internship-institution import --file <tvedb.normalized.xlsx> --sheet 學21 --target mssql --university-lookup dapper` | 通過；`committedRowCount=30096` |

## 驗收摘要

| 檢查項目 | 結果 |
| --- | --- |
| Evidence tier | `B`（source replay artifact -> DB verification） |
| Combined institution rows | `6681` |
| Combined equity rows | `53448` |
| Distinct `internship_id` in detail table | `6681` |
| Combined institution sum | `41393` |
| Combined insurance sum | `186501` |
| Combined salary sum | `186501` |
| Combined detail sum | `373002` |
| Institution `rpt_seq` max | `6680` |
| Equity `rpt_seq` max | `53447` |
| DB primary distribution | `HEDB: 3337 / 17994`, `TVEDB: 3344 / 23399` |
| DB equity distribution | `insurance: 26724 / 186501`, `salary: 26724 / 186501` |

## Legacy 等價性檢視

### 已確認等價的行為

| 項目 | Legacy | CLI / 驗收結果 |
| --- | --- | --- |
| 來源列展開 | 每列 1 筆 institution + 8 筆 equity | `6681 -> 53448` detail rows |
| 學校 lookup | `SYS_B_UNIVERSITY` by padded school id | dual-source replay `issues=0` |
| 學制 lookup | `SYS_SYSTEM_DET` by `SYSTEM_NAME` | bootstrap smoke + replay `issues=0` |
| 資料來源 | 依檔名推 HEDB / TVEDB | DB `data_source` distribution 符合 `3337 / 3344` |
| Audit defaults | `serial_number=1`, `active='N'`, `trx_user='Robot'` | acceptance DB rows 全數符合 |
| 雙來源連續匯入 | 第二次匯入不能撞 PK | `rpt_seq` offset 後 parent/detail 皆連續成功寫入 |

### 刻意差異與驗收邊界

1. Legacy `Id` 使用 `GetHashCode()`；CLI 改用 source-intrinsic SHA-256 token，避免跨 process / runtime 漂移。
2. Acceptance DB 的 `school_system_id` 來自 deterministic local `SYS_SYSTEM_DET` seeds，而不是 production reference dump；repo 只追蹤 schema，不追蹤 production rows。為避免 local seed 影響 parent/detail linkage，contract 已將 deterministic business key 改成不依賴 `school_system_id`。
3. CLI 明確支援 `技職` 路徑推得 `TVEDB`，這是對 legacy 僅支援 `技專` 的補強，不改變來源資料值。

### 等價性結論

對本次 HEDB / TVEDB `學21` 來源，CLI 經 Python normalized-workbook 路徑產出的 parent/detail row counts、source-derived numeric sums、data-source distribution 與 legacy 寫入 shape 等價。已知邊界是 acceptance DB 的 `school_system_id` 使用 local deterministic seeds；本 slice 已明確將 business key 與 row/numeric parity 驗證從這個 local reference value 解耦。
