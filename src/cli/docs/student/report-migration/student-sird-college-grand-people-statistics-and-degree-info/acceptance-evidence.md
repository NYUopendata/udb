# SirdCollegeGrandPeopleStatisticsAndDegreeInfo 驗收證據

文件中繼資料：
- 版本：0.1.0
- 狀態：production-equivalent acceptance DB 簽核完成
- 最後更新：2026-05-27

## 來源證據

| Source | 結果 |
| --- | --- |
| HEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/雙方校庫/114.12.01第3次提供/校庫/114【校庫】學生類.xlsx` |
| HEDB SHA-256 | `07ec7a0c0cba902812dd1e959b02874f606ca4ad7c229c76385cc66ce0119a29` |
| HEDB worksheet / rows | `學20-2(含停辦)` / `5720` |
| HEDB source sums | `小計=149405`、`男=72648`、`女=76757` |
| TVEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/雙方校庫/114.12.01第3次提供/技專/學生類.xlsx` |
| TVEDB SHA-256 | `0eee1831652639480ed9cfe57beb218639e4b38a8b12a419f6e0a154938ae519` |
| TVEDB worksheet / rows | `學2-3(大漢也要匯)` / `3381` |
| TVEDB source sums | `小計=109275`、`男=51534`、`女=57741` |

註：

- HEDB raw workbook 的 grouped header block 是 row `1..5`，data start row = `6`。
- TVEDB raw workbook 是 flat-header workbook，header row = `1`，data start row = `2`。
- 這張 slice 的 acceptance 固定以 **HEDB + TVEDB 同一張 slice** 驗證，不可拆成兩次獨立 closeout。

## Normalized workbook 證據

| Source | Result |
| --- | --- |
| HEDB normalized workbook | `/tmp/ipweb-student-college-grand-normalized/hedb/高教司-學生類-學2-3-畢業授予學位之中英文名稱及人數-系所統計-學20-2_含停辦_-student-sird-college-grand-people-statistics-and-degree-info-hedb-e040b4b05ba8.normalized.xlsx` |
| HEDB normalized SHA-256 | `be56acf49f42a867a8692a0b5d10aa5587d1f67abd486c2a7baf31f778a1a739` |
| HEDB data checksum | `e040b4b05ba8a086909b6d6ce53319d11ba73bb65ef29890ea47bd96dab121f7` |
| HEDB manifest | `sourceHeaderRows=[1,2,3,4,5]`, `sourceDataStartRow=6`, `dataRowCount=5720` |
| TVEDB normalized workbook | `/tmp/ipweb-student-college-grand-normalized/tvedb/技職司-學生類-學2-3-畢業授予學位之中英文名稱及人數-系所統計-學2-3_大漢也要匯_-student-sird-college-grand-people-statistics-and-degree-info-tvedb-fe7effe66ee2.normalized.xlsx` |
| TVEDB normalized SHA-256 | `974dae4825a7d8708ca5832fccdfd3ee435a26f43d5db73de25ab49089b63992` |
| TVEDB data checksum | `fe7effe66ee271a4224ad128daaebe579eadbe11c6026ff65959e92324aa3337` |
| TVEDB manifest | `sourceHeaderRows=[1]`, `sourceDataStartRow=2`, `dataRowCount=3381` |

## 自動化驗證

| 關卡 | 命令 | 結果 |
| --- | --- | --- |
| Python normalization tests | `python3 -m pytest -q src/cli/tests/python/test_normalize_student_excel.py -k 'college_grand'` | 通過；`2 passed` |
| Bootstrap tests | `python3 -m pytest -q src/cli/tests/python/test_bootstrap_acceptance_db.py` | 通過；`4 passed` |
| 聚焦單元測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --no-restore --filter SirdCollegeGrandPeopleStatisticsAndDegreeInfoTests --verbosity quiet` | 通過 |
| 聚焦功能測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --no-restore --filter SirdCollegeGrandPeopleStatisticsAndDegreeInfo --verbosity quiet` | 通過 |
| Bootstrap renderer | `python3 src/cli/tools/bootstrap_acceptance_db.py render --slice-contract src/cli/docs/contracts/student-sird-college-grand-people-statistics-and-degree-info.contract.yaml --output-dir /tmp/ipweb-student-college-grand-bootstrap --database IPWEB_STUDENT_COLLEGE_GRAND_IT --university-source-dir /tmp/ipweb-student-college-grand-university-source --period 113/2=PERIOD-113-2 --mssql-port 14334 --connection-string-output /tmp/ipweb-student-college-grand-run/appsettings.local.json` | 通過；`selected_row_count=149` |
| Bootstrap smoke | `90-verify-bootstrap.sql` | 通過；`active_university_count=149`、`active_period_count=1`、`seq_rpt_now_value=0` |
| HEDB JSON replay | `dotnet ... student-sird-college-grand-people-statistics-and-degree-info import --file <hedb.normalized.xlsx> --sheet 學20-2(含停辦) --target json --output /tmp/ipweb-student-college-grand-artifacts/import/hedb.persistence.json --university-lookup dapper` | 通過；`sourceRowCount=5720`、`preparedRowCount=5720`、`issues=0` |
| TVEDB JSON replay | `dotnet ... student-sird-college-grand-people-statistics-and-degree-info import --file <tvedb.normalized.xlsx> --sheet 學2-3(大漢也要匯) --target json --output /tmp/ipweb-student-college-grand-artifacts/import/tvedb.persistence.json --university-lookup dapper` | 通過；`sourceRowCount=3381`、`preparedRowCount=3381`、`issues=0` |
| Sequential MSSQL acceptance | `04-reset-target-tables.sql` 後依序執行 HEDB `--target mssql`、TVEDB `--target mssql` | 通過；HEDB `5720` rows、TVEDB `3381` rows |

## 驗收摘要

| 檢查項目 | 結果 |
| --- | --- |
| Evidence tier | `B`（source replay artifact -> DB verification） |
| Combined target rows | `9101` |
| Distinct `RPT_SEQ` count | `9101` |
| `RPT_SEQ` range | `0..9100` |
| `short_name_with_space` in DB | `0` |
| Combined male sum | `124182` |
| Combined female sum | `134498` |
| Combined total sum (`男+女`) | `258680` |
| DB by source | `HEDB: 5720 / 149405`, `TVEDB: 3381 / 109275` |

## By-source parity

| Source | Row count | `RPT_SEQ` range | Male sum | Female sum | `Male+Female` |
| --- | ---: | --- | ---: | ---: | ---: |
| HEDB | 5720 | `0..5719` | 72648 | 76757 | 149405 |
| TVEDB | 3381 | `5720..9100` | 51534 | 57741 | 109275 |

## Legacy 等價性檢視

### 已確認等價的行為

| 項目 | Legacy | CLI / 驗收結果 |
| --- | --- | --- |
| 單列對單列寫入 | 每筆來源列對 1 筆 target raw row | `5720 + 3381 = 9101` |
| 學校 lookup | `SYS_B_UNIVERSITY` by padded school id | HEDB / TVEDB JSON replay `issues=0` |
| 學制 lookup | `學制代碼 -> SCHOOL_SYSTEM`，否則 `學制名稱 -> SYSTEM_NAME` | acceptance DB `SYS_SYSTEM_DET` seeds 同時涵蓋 code + name 路徑 |
| `DATA_SOURCE` | 依 raw/normalized 檔名推 `HEDB` / `TVEDB` | DB `RPT_SEQ` 範圍與 by-source row count 完全對齊 |
| short name 去空白 | legacy `Replace(\" \", \"\")` | DB `short_name_with_space=0`；`M.S. in TIM -> M.S.inTIM`、`B. S. -> B.S.` |
| Audit defaults | `HAVE_DATA='Y'`, `ACTIVE='N'`, `TRX_USER_KEY='Robot'` | acceptance DB rows 全數符合 |

### 刻意差異與驗收邊界

1. `education_degree_list` 驗證與 `CreateExcelFile()` debug workbook 不影響 imported rows，CLI 不保留這兩個 side-channel。
2. HEDB normalized workbook 會保留 `備註` / `單位類別` 供 provenance 與 acceptance 檢查，但 target raw table 不寫入這兩欄。
3. `university-source-dir` 採用 `/tmp/ipweb-student-college-grand-university-source`，內容是 114 學校清單 + 只補 `1148` / `1R04` 的最小 `extra-school-list.xlsx`，避免 acceptance DB 因停辦/宗教研修學院代碼缺漏而失去 dual-source coverage。

### Ordered spot checks

- `RPT_SEQ=0`：`HEDB / UNI-0001 / 文學院 / 02322008 / SYSDET230001 / B.A. / 20 / 48`
- `RPT_SEQ=9100`：`TVEDB / UNI-1293 / 崇仁院群 / 09131002 / SYSDET230013 / A.S. / 41 / 348`
- `DEGREE_ENGLISH_SHORT_NAME` examples in DB：
  - HEDB `M.S.inTIM` = `1`
  - HEDB `M.S.inIP` = `1`
  - HEDB `B.S.inEngineering` = `9`
  - TVEDB `B.S.` = `846`
