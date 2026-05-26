# StudentInternshipSituation 驗收證據

文件中繼資料：
- 版本：0.1.0
- 狀態：production-equivalent acceptance DB 簽核完成
- 最後更新：2026-05-26

## 來源證據

| Source | 結果 |
| --- | --- |
| HEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/高教司/1141216更新學20數據/(1階)學20、學21.學生實習(高教)(1141215).xlsx` |
| HEDB SHA-256 | `3aaf92296512dd121a57f39ed28a893c35113e7439285325ba059ff7c2f5fdbc` |
| HEDB worksheet / rows | `學20` / `1512` |
| HEDB source sums | `實習人次總和=72790`、`總時數總和=22566533.49` |
| TVEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/技職司/(1階)原始資料(不用匯)/(1階)學20、學21.學生實習(技職冠華)-回填.xlsx` |
| TVEDB SHA-256 | `4e3e00e4251ad40d08e4fb64ace74d1d0c18f92e9ce5c5aa9a1dfc1e150002f0` |
| TVEDB worksheet / rows | `學20` / `1449` |
| TVEDB source sums | `實習人次總和=96980`、`總時數總和=55550505.80` |

Normalized workbook evidence：

| Source | Result |
| --- | --- |
| HEDB normalized workbook | `/tmp/ipweb-student-internship-situation-normalized/高教司-學生類-學20-學生實習情形-學20-student-internship-situation-hedb-85b6f3ef9f05.normalized.xlsx` |
| HEDB normalized SHA-256 | `f11e8ff3d5d116bf359ec13c923ddb224106e31ff384e399ebfb16b378077afd` |
| HEDB data checksum | `85b6f3ef9f0563c08ed97ecb95b44b06dd87503c3b65e7aece3e2975b05d4f15` |
| TVEDB normalized workbook | `/tmp/ipweb-student-internship-situation-normalized/技職司-學生類-學20-學生實習情形-學20-student-internship-situation-tvedb-6d7b2ee3ba57.normalized.xlsx` |
| TVEDB normalized SHA-256 | `7f522de0274db17e2b5cdc9d85b8b8eac58fe138ec784e0713234723dddc39df` |
| TVEDB data checksum | `6d7b2ee3ba57d5de5f1713430352309aa7304a0f79e2ff09bd1e042cad82d7f8` |

## 自動化驗證

| 關卡 | 命令 | 結果 |
| --- | --- | --- |
| Python normalization / bootstrap tests | `python3 -m unittest src/cli/tests/python/test_normalize_student_excel.py src/cli/tests/python/test_bootstrap_acceptance_db.py -v` | 通過 |
| 聚焦單元測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --filter StudentInternshipSituation` | 通過 |
| 聚焦功能測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter StudentInternshipSituation` | 通過 |
| Bootstrap renderer | `python3 src/cli/tools/bootstrap_acceptance_db.py render --slice-contract src/cli/docs/contracts/student-internship-situation.contract.yaml --output-dir /tmp/ipweb-student-internship-s20-bootstrap --database IPWEB_STUDENT_INTERNSHIP_S20_IT --university-source-dir /tmp/ipweb-student-internship-university-source --period 113/1=PERIOD-113-1 --mssql-port 14338 --connection-string-output src/cli/src/IPWeb.AccountingImport.Cli/appsettings.local.json` | 通過；`selected_row_count=147` |
| Bootstrap smoke | `90-verify-bootstrap.sql` + `SELECT COUNT(*) FROM SYS_SYSTEM_DET WHERE SYSTEM_NAME = N'學士班'` | 通過；`count=1` |
| HEDB JSON replay | `dotnet ... student-internship-situation import --file <hedb.normalized.xlsx> --sheet 學20 --target json --output /tmp/ipweb-student-internship-s20-json/hedb.json --university-lookup dapper` | 通過；`sourceRowCount=1512`、`preparedRowCount=24192`、`issues=0` |
| TVEDB JSON replay | `dotnet ... student-internship-situation import --file <tvedb.normalized.xlsx> --sheet 學20 --target json --output /tmp/ipweb-student-internship-s20-json/tvedb.json --university-lookup dapper` | 通過；`sourceRowCount=1449`、`preparedRowCount=23184`、`issues=0` |
| HEDB MSSQL acceptance | `dotnet ... student-internship-situation import --file <hedb.normalized.xlsx> --sheet 學20 --target mssql --university-lookup dapper` | 通過；`committedRowCount=24192` |
| TVEDB MSSQL acceptance | `dotnet ... student-internship-situation import --file <tvedb.normalized.xlsx> --sheet 學20 --target mssql --university-lookup dapper` | 通過；`committedRowCount=23184` |

## 驗收摘要

| 檢查項目 | 結果 |
| --- | --- |
| Evidence tier | `B`（source replay artifact -> DB verification） |
| Combined situation rows | `2961` |
| Combined stats rows | `29610` |
| Combined hours rows | `14805` |
| Distinct `situation_id` in stats table | `2961` |
| Distinct `situation_id` in hours table | `2961` |
| Combined stats sum | `169770` |
| Combined hours sum | `78117039.29` |
| Situation `rpt_seq` max | `2960` |
| Stats `rpt_seq` max | `29609` |
| Hours `rpt_seq` max | `14804` |
| DB primary distribution | `HEDB: 1512`, `TVEDB: 1449` |
| DB stats distribution | `HEDB: 15120 / 72790`, `TVEDB: 14490 / 96980` |
| DB hours distribution | `HEDB: 7560 / 22566533.49`, `TVEDB: 7245 / 55550505.80` |

## Legacy 等價性檢視

### 已確認等價的行為

| 項目 | Legacy | CLI / 驗收結果 |
| --- | --- | --- |
| 來源列展開 | 每列 1 筆 situation + 10 筆 stats + 5 筆 hours | `2961 -> 29610 + 14805` |
| 學校 lookup | `SYS_B_UNIVERSITY` by padded school id | dual-source replay `issues=0` |
| 學制 lookup | `SYS_SYSTEM_DET` by `SYSTEM_NAME` | bootstrap smoke + replay `issues=0` |
| 資料來源 | 依檔名推 HEDB / TVEDB | DB `data_source` distribution 符合 `1512 / 1449` |
| Audit defaults | `serial_number=1`, `active='N'`, `trx_user='Robot'` | acceptance DB rows 全數符合 |
| 雙來源連續匯入 | 第二次匯入不能撞 PK | 三張表 `rpt_seq` offset 後連續成功寫入 |

### 刻意差異與驗收邊界

1. Legacy `Id` 使用 `GetHashCode()`；CLI 改用 source-intrinsic SHA-256 token，避免跨 process / runtime 漂移。
2. Acceptance DB 的 `school_system_id` 來自 deterministic local `SYS_SYSTEM_DET` seeds，而不是 production reference dump；repo 只追蹤 schema，不追蹤 production rows。為避免 local seed 影響 parent/detail linkage，contract 已將 deterministic business key 改成不依賴 `school_system_id`。
3. Raw workbook 使用 `暑期實習`，CLI canonical header 使用 `暑假實習`；preprocessor 與 CLI alias guard 已明確將此視為等價欄位。
4. Raw workbook 的 `全學年實習` 計數欄標示為 `人數`；target table 只有 generic `count` 欄位，因此 normalized/CLI canonical 欄名仍記為 `全學年實習人次男/女`，這是已記錄的語意折疊。

### 等價性結論

對本次 HEDB / TVEDB `學20` 來源，CLI 經 Python normalized-workbook 路徑產出的 parent/detail row counts、source-derived numeric sums、data-source distribution 與 legacy 寫入 shape 等價。已知邊界是 acceptance DB 的 `school_system_id` 使用 local deterministic seeds；本 slice 已明確將 business key 與 row/numeric parity 驗證從這個 local reference value 解耦。
