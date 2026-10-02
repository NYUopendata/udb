# SirdInternationalUniversityCooperation 驗收證據

文件中繼資料：
- 版本：1.0.0
- 狀態：production-equivalent acceptance DB 簽核完成
- 最後更新：2026-05-28

## 來源證據

| Source | 結果 |
| --- | --- |
| HEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/雙方校庫/114.12.01第3次提供/校庫/114【校庫】學生類.xlsx` |
| HEDB SHA-256 | `07ec7a0c0cba902812dd1e959b02874f606ca4ad7c229c76385cc66ce0119a29` |
| HEDB worksheet / rows | `研8` / `1858` |
| TVEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/雙方校庫/114.12.01第3次提供/技專/學生類.xlsx` |
| TVEDB SHA-256 | `0eee1831652639480ed9cfe57beb218639e4b38a8b12a419f6e0a154938ae519` |
| TVEDB worksheet / rows | `學11` / `348` |

註：

- HEDB raw workbook 的 grouped header block 是 row `1..3`，data start row = `4`。
- HEDB row 2 的 `與國外及兩岸學校進行學術合作交流計畫` merged header 在 raw/OpenXML materialization 後只會出現 **一次**；reader detector 只能要求 `>= 1`，不能假設會重複兩次。
- TVEDB raw workbook 是 flat-header workbook，header row = `1`，data start row = `2`。
- 這張 slice 依使用者規則，以 **HEDB + TVEDB 同一張 slice** 驗證，不可拆成兩次獨立 closeout。

## Normalized workbook 證據

| Source | Result |
| --- | --- |
| HEDB normalized workbook | `/tmp/ipweb-student-intlcoop-acceptance.nEKOiq/normalized/hedb/高教司-學生類-學11-學校辦理國際合作與交流資料表-校統計-研8-student-sird-international-university-cooperation-hedb-f58d46b25eb9.normalized.xlsx` |
| HEDB normalized SHA-256 | `cdf386ba4cbc07fb035d22482f3d29a0b907f8499a8682f26c9c355738ba9fdc` |
| HEDB data checksum | `f58d46b25eb9af307f05e7dd088daf15cbc6c98cee76e653862cd622d45194db` |
| HEDB manifest | `sourceHeaderRows=[1,2,3]`, `sourceDataStartRow=4`, `dataRowCount=1858` |
| TVEDB normalized workbook | `/tmp/ipweb-student-intlcoop-acceptance.nEKOiq/normalized/tvedb/技職司-學生類-學11-學校辦理國際合作與交流資料表-校統計-學11-student-sird-international-university-cooperation-tvedb-9b380e793ca8.normalized.xlsx` |
| TVEDB normalized SHA-256 | `30a75aea2545b7516c6b295548bcddf2a2c689d80823b0d96f7f7763915577c1` |
| TVEDB data checksum | `9b380e793ca855c061ecce203084720d0c6ee77fcba75d7130f6517542750835` |
| TVEDB manifest | `sourceHeaderRows=[1]`, `sourceDataStartRow=2`, `dataRowCount=348` |

## 自動化驗證

| 關卡 | 命令 | 結果 |
| --- | --- | --- |
| Python normalization tests | `python3 -m pytest -q src/cli/tests/python/test_normalize_student_excel.py -k 'international_university_cooperation'` | 通過 |
| Bootstrap tests | `python3 -m pytest -q src/cli/tests/python/test_bootstrap_acceptance_db.py` | 通過；`4 passed` |
| 聚焦單元測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --no-restore --filter SirdInternationalUniversityCooperationTests --verbosity quiet` | 通過 |
| 聚焦功能測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --no-restore --filter SirdInternationalUniversityCooperation --verbosity quiet` | 通過；含 raw HEDB grouped-header / TVEDB flat path 與 missing-header fail-stop |
| HEDB JSON replay | `dotnet ... student-sird-international-university-cooperation import --file <hedb.normalized.xlsx> --sheet '研8' --target json --output <hedb.result.json> --university-lookup dapper` | 通過；`sourceRowCount=1858`、`preparedRowCount=7432`、`issues=0` |
| TVEDB JSON replay | `dotnet ... student-sird-international-university-cooperation import --file <tvedb.normalized.xlsx> --sheet '學11' --target json --output <tvedb.result.json> --university-lookup dapper` | 通過；`sourceRowCount=348`、`preparedRowCount=1392`、`issues=0` |
| Sequential MSSQL acceptance | 依序執行 HEDB `--target mssql`、TVEDB `--target mssql` | 通過；HEDB `7432` prepared/committed、TVEDB `1392` prepared/committed |

## Bootstrap / acceptance DB 摘要

| 項目 | 結果 |
| --- | --- |
| Acceptance DB | `IPWEB_STUDENT_INTLCOOP_IT` |
| Active university rows | `149` |
| Active period rows | `1` |
| `SYS_SEQ(ID='SEQ_RPT')` at bootstrap | `0` |
| Shared bootstrap artifacts | `/tmp/ipweb-student-intlcoop-bootstrap.ECRLjJ` |
| CLI run dir override | `/tmp/ipweb-student-intlcoop-acceptance.nEKOiq/run/appsettings.local.json` |

## 驗收摘要

| 檢查項目 | 結果 |
| --- | --- |
| Evidence tier | `B`（source replay artifact -> DB verification） |
| Total target rows | `8824` |
| `RPT_SEQ` range | `0..8823` |
| `RPT_SEQ` gap count | `0` |
| `SEQ_RPT.NOW_VALUE` | `8824` |
| `unique_cooperation_keys` | `8824` |
| `negative_count_rows` | `0` |
| By source row count | `HEDB: 7432`, `TVEDB: 1392` |
| By item type row count | `Partner=2206`, `DualDegree=2206`, `ExchangeProgrammeCount=2206`, `ExchangeProgrammeAmount=2206` |

## By-source parity

| Source | JSON prepared rows | MSSQL rows | `RPT_SEQ` range |
| --- | ---: | ---: | --- |
| HEDB | 7432 | 7432 | `0..7431` |
| TVEDB | 1392 | 1392 | `7432..8823` |

## By-source/item totals

| Source | Item type | Row count | `COUNT` sum |
| --- | --- | ---: | ---: |
| HEDB | `Partner` | 1858 | 13892 |
| HEDB | `DualDegree` | 1858 | 977 |
| HEDB | `ExchangeProgrammeCount` | 1858 | 729 |
| HEDB | `ExchangeProgrammeAmount` | 1858 | 1323503190 |
| TVEDB | `Partner` | 348 | 1047 |
| TVEDB | `DualDegree` | 348 | 220 |
| TVEDB | `ExchangeProgrammeCount` | 348 | 168 |
| TVEDB | `ExchangeProgrammeAmount` | 348 | 161559946 |

## Legacy 等價性檢視

### 已確認等價的行為

| 項目 | Legacy | CLI / 驗收結果 |
| --- | --- | --- |
| 單列展開 | 每筆來源列固定寫 `Partner` / `DualDegree` / `ExchangeProgrammeAmount` / `ExchangeProgrammeCount` 四筆 | combined rows `8824 = 2206 x 4` |
| 學校 lookup | `SYS_B_UNIVERSITY` by padded school id | HEDB / TVEDB JSON replay `issues=0` |
| `交流計畫金額` parse | source cell 可能是 decimal-like string | `2940000.000` 類型會先做 invariant decimal parse，再向零截斷成整數 |
| `COOPERATION_KEY` 配號 | legacy `GetsysKey(dataList.Count())` 少配；CLI 改 exact allocation | `SEQ_RPT.NOW_VALUE=8824`，與 prepared rows 完整對齊 |
| `RPT_SEQ` offset | target table `MAX(RPT_SEQ)+1` | HEDB `0..7431`；TVEDB `7432..8823` |
| HEDB raw grouped-header 相容路徑 | row 2 merged header 在 raw 路徑只 materialize 一次 | raw workbook direct import 與 normalized path 同樣得到 `7432` rows |
| persistence shape | target 只寫單表 `SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION` | acceptance DB 不需 `SYS_SYSTEM_DET` / `SYS_RPT_MST` lookup，即可完成 replay |

### Ordered spot checks

- HEDB first-row spot：
  - DB `RPT_SEQ=0`：`DATA_SOURCE=HEDB`、`UNIVERSITY_KEY=UNI-0001`、`NATION_ID=101`、`ITEM_TYPE=Partner`、`COUNT=11`
- TVEDB first-row spot：
  - DB `RPT_SEQ=7432`：`DATA_SOURCE=TVEDB`、`UNIVERSITY_KEY=UNI-0022`、`NATION_ID=008`、`ITEM_TYPE=Partner`、`COUNT=2`
