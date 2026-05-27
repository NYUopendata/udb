# MoePartTimeStudentAssistantImplementation 驗收證據

文件中繼資料：
- 版本：0.1.0
- 狀態：production-equivalent acceptance DB 簽核完成
- 最後更新：2026-05-27

## 來源證據

| Source | 結果 |
| --- | --- |
| HEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/高教司/(1階)【學18、學19】兼任助理-3.xlsx` |
| HEDB SHA-256 | `7e872a4c76bce507200fccae0e90f652ac5a436a776a986a58524cae3142a0fe` |
| HEDB worksheet / rows | `學18` / `74` |
| HEDB source sums | `工讀純助學=101 / 19772 / 7`、`工讀勞僱=50695 / 321537 / 1681`、`工讀附服務=9899 / 92149 / 346`、`生活純助學=1825 / 89444 / 0`、`生活附服務=7461 / 333092 / 1434` |
| TVEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/技職司/(1階)原始資料(不用匯)/(1階)學17、學18、學19.兼任助理(技職沛妤)-回填.xlsx` |
| TVEDB SHA-256 | `f9361e803002d6f552930307e8015e1bd0bc9c67f719140ff9084d679835437f` |
| TVEDB worksheet / rows | `學18` / `74` data rows（其中 `73` 筆 school rows + `1` 筆 year-only aggregate total row） |
| TVEDB source sums | `工讀純助學=10 / 2840 / 0`、`工讀勞僱=16559 / 514251 / 2560`、`工讀附服務=1460 / 45201 / 219`、`生活純助學=2253 / 58419 / 0`、`生活附服務=5687 / 388365 / 1738` |

Normalized workbook evidence：

| Source | Result |
| --- | --- |
| HEDB normalized workbook | `/tmp/ipweb-student-moe-assistant-implementation-normalized/hedb/高教司-學生類-學18-學校執行工讀及生活助學金情形-校統計-學18-student-moe-part-time-student-assistant-implementation-hedb-67a4c733334f.normalized.xlsx` |
| HEDB normalized SHA-256 | `aceedadc50d7ed81967846c71158e2f934aa2219909faa70c18ac8da61552187` |
| HEDB data checksum | `67a4c733334f801fc28c4e389ce95b4d27a24ec3e498d43bf20ff6d74427e891` |
| TVEDB normalized workbook | `/tmp/ipweb-student-moe-assistant-implementation-normalized/tvedb/技職司-學生類-學18-學校執行工讀及生活助學金情形-校統計-學18-student-moe-part-time-student-assistant-implementation-tvedb-f42843e5a96c.normalized.xlsx` |
| TVEDB normalized SHA-256 | `acfe94e9bfe094a03e5b186706851ab01e341671f9257e049a9740456d7b5436` |
| TVEDB data checksum | `f42843e5a96cfe77645c1b3a1c3efeef959ff1f5efa0cb8ecc87c3823444a76a` |

## 自動化驗證

| 關卡 | 命令 | 結果 |
| --- | --- | --- |
| Python normalization / bootstrap tests | `python3 -m unittest src/cli/tests/python/test_normalize_student_excel.py src/cli/tests/python/test_bootstrap_acceptance_db.py -v` | 通過 |
| 聚焦單元測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --filter MoePartTimeStudentAssistantImplementation` | 通過 |
| 聚焦功能測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter MoePartTimeStudentAssistantImplementation` | 通過 |
| Bootstrap renderer | `python3 src/cli/tools/bootstrap_acceptance_db.py render --slice-contract src/cli/docs/contracts/student-moe-part-time-student-assistant-implementation.contract.yaml --output-dir /tmp/ipweb-student-moe-assistant-implementation-bootstrap --database IPWEB_STUDENT_MOE_ASSISTANT_IMPLEMENTATION_IT --university-source-dir /tmp/ipweb-student-moe-assistant-implementation-university-source --period 113/1=PERIOD-113-1 --mssql-port 14340 --connection-string-output src/cli/src/IPWeb.AccountingImport.Cli/appsettings.local.json` | 通過；`selected_row_count=147` |
| Bootstrap smoke | `90-verify-bootstrap.sql` | 通過；`active_university_count=147`、`active_period_count=1`、`seq_rpt_now_value=0` |
| HEDB JSON replay | `dotnet ... student-moe-part-time-student-assistant-implementation import --file <hedb.normalized.xlsx> --sheet 學18 --target json --output /tmp/ipweb-student-moe-assistant-implementation-json/hedb.json --university-lookup dapper` | 通過；`sourceRowCount=74`、`preparedRowCount=370`、`issues=0` |
| TVEDB JSON replay | `dotnet ... student-moe-part-time-student-assistant-implementation import --file <tvedb.normalized.xlsx> --sheet 學18 --target json --output /tmp/ipweb-student-moe-assistant-implementation-json/tvedb.json --university-lookup dapper` | 通過；`sourceRowCount=73`、`preparedRowCount=365`、`issues=0` |
| HEDB MSSQL acceptance | `dotnet ... student-moe-part-time-student-assistant-implementation import --file <hedb.normalized.xlsx> --sheet 學18 --target mssql --university-lookup dapper` | 通過；`committedRowCount=370` |
| TVEDB MSSQL acceptance | `dotnet ... student-moe-part-time-student-assistant-implementation import --file <tvedb.normalized.xlsx> --sheet 學18 --target mssql --university-lookup dapper` | 通過；`committedRowCount=365` |

## 驗收摘要

| 檢查項目 | 結果 |
| --- | --- |
| Evidence tier | `B`（source replay artifact -> DB verification） |
| Combined target rows | `735` |
| Combined count sum | `95950` |
| Combined `NT` sum | `1865070` |
| Combined `HOUR` sum | `7985.00` |
| `RPT_SEQ` max | `734` |
| `SEQ_RPT.NOW_VALUE` | `735` |
| Audit defaults | `ACTIVE=N`、`HAVE_DATA=Y`、`TRX_USER_KEY=Robot` for all `735` rows |

DB distribution：

| Data source | Category | Type | Row count | Count sum | NT sum | Hour sum |
| --- | --- | --- | --- | --- | --- | --- |
| `HEDB` | `工讀助學金` | `純助學型` | `74` | `101` | `19772` | `7.00` |
| `HEDB` | `工讀助學金` | `勞僱型` | `74` | `50695` | `321537` | `1681.00` |
| `HEDB` | `工讀助學金` | `附服務負擔型` | `74` | `9899` | `92149` | `346.00` |
| `HEDB` | `生活助學金` | `純助學型` | `74` | `1825` | `89444` | `0.00` |
| `HEDB` | `生活助學金` | `附服務負擔型` | `74` | `7461` | `333092` | `1434.00` |
| `TVEDB` | `工讀助學金` | `純助學型` | `73` | `10` | `2840` | `0.00` |
| `TVEDB` | `工讀助學金` | `勞僱型` | `73` | `16559` | `514251` | `2560.00` |
| `TVEDB` | `工讀助學金` | `附服務負擔型` | `73` | `1460` | `45201` | `219.00` |
| `TVEDB` | `生活助學金` | `純助學型` | `73` | `2253` | `58419` | `0.00` |
| `TVEDB` | `生活助學金` | `附服務負擔型` | `73` | `5687` | `388365` | `1738.00` |

## Legacy 等價性檢視

### 已確認等價的行為

| 項目 | Legacy | CLI / 驗收結果 |
| --- | --- | --- |
| 來源列展開 | 每列固定展開 5 筆 detail rows | `147 school rows -> 735 target rows` |
| Category / type 順序 | `純助學型 -> 勞僱型 -> 附服務負擔型 -> 生活純助學 -> 生活附服務` | DB distribution 與 JSON artifacts 完全一致 |
| 學校 lookup | 依 padded school id 解析 `UNIVERSITY_KEY` | dual-source replay `issues=0` |
| 資料來源 | 依來源路徑判定 `HEDB` / `TVEDB` | DB `data_source` distribution 符合 `370/365` |
| Audit defaults | `serial=1`, `have_data='Y'`, `active='N'`, `trx_user_key='Robot'` | acceptance DB rows 全數符合 |
| 雙來源連續匯入 | 第二次匯入不能撞 PK | `RPT_SEQ` offset 後兩次 import 皆成功寫入同一 table |

### 刻意差異與驗收邊界

1. HEDB normalized workbook 仍保留 merged-cell 造成的 blank `學年度`；CLI 只對 year 欄位做 carry-forward，不對 `學校代碼` / `學校名稱` 等欄位做 fill-forward。
2. TVEDB normalized workbook 保留一筆 year-only aggregate total row；CLI 在 reader 階段跳過該 row，避免被誤展開成上一間學校的 5 筆 ghost rows。
3. `NULL` / blank numeric cells 在 CLI 契約中明確 canonicalize 為 `0`；本 slice 不再依賴 legacy 以 outer catch 吞掉 parse failure 的隱性行為。
4. Acceptance DB 的 `SYS_B_UNIVERSITY` 來自 deterministic local school-list seed，而不是 production reference dump；本 slice 只驗 lookup readiness 與 row/numeric parity，不把 local seed 視為 production data snapshot。

### 等價性結論

對本次 HEDB / TVEDB `學18` 來源，CLI 經 Python normalized-workbook 路徑產出的 row counts、五組 category/type numeric sums、sequence progress 與 legacy 寫入 shape 等價。已知邊界是 acceptance DB 的 `SYS_B_UNIVERSITY` 使用 deterministic local seeds，且 TVEDB 會先跳過 workbook 中的 year-only total row；整體仍可建立 source replay artifact -> DB verification 的 Tier B 證據。
