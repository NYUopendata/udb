# SirdDelayGraduationStatistics 驗收證據

文件中繼資料：
- 版本：1.0.0
- 狀態：production-equivalent acceptance DB 簽核完成
- 最後更新：2026-05-30

## 來源證據

| Source | 結果 |
| --- | --- |
| HEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/雙方校庫/114.12.01第3次提供/校庫/114【校庫】學生類.xlsx` |
| HEDB SHA-256 | `07ec7a0c0cba902812dd1e959b02874f606ca4ad7c229c76385cc66ce0119a29` |
| HEDB worksheet / rows | `學26` / `6730` |
| TVEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/雙方校庫/114.12.01第3次提供/技專/學生類.xlsx` |
| TVEDB SHA-256 | `0eee1831652639480ed9cfe57beb218639e4b38a8b12a419f6e0a154938ae519` |
| TVEDB worksheet / rows | `學4` / `6051` |

註：

- HEDB raw workbook 的 header block 是 row `1..5`，data start row = `6`。
- HEDB row 2 真實 title 是 `學4.日間學士班以下申請延長修業年限之延修生數-以「系(所)」統計` 換行補充，且 normalizer 必須對齊 OpenXML `fill_merged_cells` 後的 materialized 23-cell title。
- TVEDB raw workbook 是 flat-header workbook，header row = `1`，data start row = `2`，`因未通過畢業門檻(修件)因素` 需 alias 到 HEDB 的 `條件` spelling。
- 這張 slice 依使用者規則，以 **HEDB + TVEDB 同一張 slice** 驗證，不可拆成兩次獨立 closeout。

## Normalized workbook 證據

| Source | Result |
| --- | --- |
| HEDB normalized workbook | `/tmp/ipweb-delay-graduation-normalized-hedb/高教司-學生類-學26-申請延長修業年限學生數-學26-student-sird-delay-graduation-statistics-hedb-38033fe969f8.normalized.xlsx` |
| HEDB normalized SHA-256 | `8d6949b83f2b44e172118b07750f4eb697db00ef6c1dad7afaa5bfdaac0202ed` |
| HEDB data checksum | `38033fe969f8e674b48b491fc54c5903d39a55e6e89d879b686789f03de4d9be` |
| HEDB manifest | `sourceHeaderRows=[1,2,3,4,5]`, `sourceDataStartRow=6`, `dataRowCount=6730` |
| TVEDB normalized workbook | `/tmp/ipweb-delay-graduation-normalized-tvedb/技職司-學生類-學4-申請延長修業年限學生數-學4-student-sird-delay-graduation-statistics-tvedb-cfe050120c6c.normalized.xlsx` |
| TVEDB normalized SHA-256 | `97c2402b3f20baa64858f3d802013e67bc52b1ee5e176ff8b960bcf2624c4ae6` |
| TVEDB data checksum | `cfe050120c6cf76caec8c315ff605e6b764885b3b1b9773689bb82dc0ddef3c8` |
| TVEDB manifest | `sourceHeaderRows=[1]`, `sourceDataStartRow=2`, `dataRowCount=6051` |

## 自動化驗證

| 關卡 | 命令 | 結果 |
| --- | --- | --- |
| Python normalization tests | `python3 -m pytest -q src/cli/tests/python/test_normalize_student_excel.py -k 'delay_graduation'` | 通過 |
| 聚焦單元測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --filter FullyQualifiedName~SirdDelayGraduationStatistics` | 通過 |
| 聚焦功能測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter FullyQualifiedName~SirdDelayGraduationStatistics` | 通過 |
| HEDB JSON replay | `dotnet ... student-sird-delay-graduation-statistics import --file <hedb.normalized.xlsx> --sheet '學26' --target json --output hedb.delay.json --university-lookup dapper` | 通過；`sourceRowCount=6730`、`preparedRowCount=67300`、`issues=0` |
| TVEDB JSON replay | `dotnet ... student-sird-delay-graduation-statistics import --file <tvedb.normalized.xlsx> --sheet '學4' --target json --output tvedb.delay.json --university-lookup dapper` | 通過；`sourceRowCount=6051`、`preparedRowCount=60510`、`issues=0` |
| Sequential MSSQL acceptance | 依序執行 HEDB `--target mssql`、TVEDB `--target mssql` | 通過；HEDB `67300` prepared/committed、TVEDB `60510` prepared/committed |

## Bootstrap / acceptance DB 摘要

| 項目 | 結果 |
| --- | --- |
| Acceptance DB | `IPWEB_STUDENT_DELAY_GRADUATION_IT` |
| Active university rows | `148` |
| Active period rows | `1` |
| `SYS_SEQ(ID='SEQ_RPT')` at bootstrap | `0` |
| `SYS_RPT_MST` active row | `114/1 -> RPTMST1141` |
| Shared bootstrap artifacts | `/tmp/ipweb-delay-acceptance.d9CmAC/bootstrap` |
| CLI run dir override | `/tmp/ipweb-delay-acceptance.d9CmAC/run/.local/appsettings.local.json` |
| Slice-specific local seed | shared bootstrap baseline + `12` deterministic `SYS_SYSTEM_DET` rows + `UNI-` university key prefix override |

## 驗收摘要

| 檢查項目 | 結果 |
| --- | --- |
| Evidence tier | `B`（source replay artifact -> DB verification） |
| Total target rows | `127810` |
| `RPT_SEQ` range | `0..127809` |
| `SEQ_RPT.NOW_VALUE` | `127810` |
| By source row count | `HEDB: 67300`, `TVEDB: 60510` |
| `COUNT` sum by source | `HEDB: 26770`, `TVEDB: 21785` |
| Gender domain | 只有 `Male` / `Female` |
| Status domain | 只有 `Y` / `N` |
| Write-plan parity | `grouped_sum_match = true` for `(DATA_SOURCE, FACTOR)` grouped `SUM(COUNT)` |
| Constant defaults | `DELAY_GRADUATION_SERIAL_KEY=1`、`HAVE_DATA='Y'`、`ACTIVE='N'` 皆為 `127810` rows |

## Slice-specific seed hits

| Seed / lookup | Target rows hit |
| --- | ---: |
| `RB6 / 學士後第二專長學位學程(日間)` | `10` |
| `TNB2 / 二專在職專班` | `210` |
| `S040011 / 四技在職專班` | `120` |

## Artifact / DB sample parity

- `RPT_SEQ=0`：`DATA_SOURCE=HEDB`、`UNIVERSITY_KEY=UNI-0001`、`SYSTEM_ID=SYSDET040001`、`DEPARTMENT_ID=01111001`、`STATUS=N`、`GENDER=Female`、`DELAY_TIME=1`、`FACTOR=1`
- `RPT_SEQ=67299`：`DATA_SOURCE=HEDB`、`UNIVERSITY_KEY=UNI-3002`、`SYSTEM_ID=SYSDET040001`、`DEPARTMENT_ID=10152050`、`STATUS=Y`、`GENDER=Male`、`DELAY_TIME=3`、`FACTOR=10`
- `RPT_SEQ=67300`：`DATA_SOURCE=TVEDB`、`UNIVERSITY_KEY=UNI-0022`、`SYSTEM_ID=SYSDET040007`、`DEPARTMENT_ID=02311003`、`STATUS=N`、`GENDER=Female`、`DELAY_TIME=1`、`FACTOR=1`
- `RPT_SEQ=127809`：`DATA_SOURCE=TVEDB`、`UNIVERSITY_KEY=UNI-1293`、`SYSTEM_ID=SYSDET040009`、`DEPARTMENT_ID=09131002`、`STATUS=Y`、`GENDER=Male`、`DELAY_TIME=1`、`FACTOR=10`
