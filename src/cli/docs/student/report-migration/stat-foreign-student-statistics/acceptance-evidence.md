# STAT_FOREIGN_STUDENT_STATISTICS 驗收證據

文件中繼資料：
- 版本：1.2.0
- 狀態：v1.1.0 為既有 closeout 證據；v1.2.0 補充 `學3-7` `ForeignTotal` 修補後待重跑 full acceptance
- 最後更新：2026-06-10
- Changelog:
  - 1.2.0 / 2026-06-10: Added behavior-fix note that `學3-7` now persists `ForeignTotal` male/female and requires full acceptance evidence refresh.
  - 1.1.0 / 2026-05-30: Rebound the slice to the normalized-workbook SOP, closed shared bootstrap acceptance, and recorded the `RPT_SEQ` continuation fix.
  - 1.0.0 / 2026-05-30: Recorded raw-workbook JSON and local scratch MSSQL acceptance.

## 來源證據

| 檢查項目 | 結果 |
| --- | --- |
| Raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/統計處/TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx` |
| SHA-256 | `bea45b2ce8aef7b1c836d563f604c7cde383ae881da007dcd2924cc8cb45d9b1` |
| Size | `9103351` bytes |
| Worksheets | `學3-1~4`, `學3-5`, `學3-7` |
| Source rows | `學3-1~4 = 9642`, `學3-5 = 6612`, `學3-7 = 29124`, total `45378` |
| Raw source shape | `學3-1~4` = 3-row grouped / row 4 start；`學3-5` = 4-row grouped / row 5 start；`學3-7` = 4-row grouped / row 5 start |

Normalized workbook evidence：

| Worksheet | Artifact | SHA-256 | Data checksum | Data rows |
| --- | --- | --- | --- | ---: |
| `學3-1~4` | `/tmp/ipweb-stat-foreign-normalized-official/統計處-學生類-學3-1_4-境外學位生數-學3-1_4-student-stat-foreign-student-statistics-current-f6a2e65901b8.normalized.xlsx` | `597c3e9c4a23d12c52050107bf6b7b5419e4e890ad70e3b89775723f521fe1b6` | `f6a2e65901b84903326c07ba104c791d467180130390338c3ddce374eaed12ca` | `9642` |
| `學3-5` | `/tmp/ipweb-stat-foreign-normalized-official/統計處-學生類-學3-5-畢業境外生數-按國別分-學3-5-student-stat-foreign-student-statistics-graduate-92b3e2b329e6.normalized.xlsx` | `4cfcfed0edb7d2e63f87ab88c3ddba948b6e675d4a439b09234768f64321cbd9` | `92b3e2b329e6cdd30f0ca6bd336e76470e5f51a391f7cc7c6c135d9d4e6fffd6` | `6612` |
| `學3-7` | `/tmp/ipweb-stat-foreign-normalized-official/統計處-學生類-學3-7-境外學位生數-按國別及年級別分-學3-7-student-stat-foreign-student-statistics-by-grade-6ef060cb40e3.normalized.xlsx` | `80bffa1fe11446b3f135492572b5def84746c78127ef4c90ada5a468eb873988` | `6ef060cb40e37932b278cec22dff7bff889f0542af51e6efa280b762a22b63d9` | `29124` |

## 自動化驗證

| 關卡 | 命令 / artifact | 結果 |
| --- | --- | --- |
| 聚焦單元測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --filter FullyQualifiedName~StatForeignStudentStatisticsTests --verbosity quiet` | 通過；`13` tests |
| 聚焦 integration tests | `dotnet test src/cli/tests/IPWeb.AccountingImport.IntegrationTests/IPWeb.AccountingImport.IntegrationTests.csproj --filter FullyQualifiedName~StatForeignStudentStatistics --verbosity quiet` | 通過；`5` tests |
| Python normalization tests | `python3 -m pytest src/cli/tests/python/test_normalize_student_excel.py -k 'stat_foreign or stat_student' -q` | 通過；`2` passed |
| CLI build | `dotnet build src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj --no-restore -v minimal` | 通過 |
| Normalization batch | `python3 src/cli/tools/normalize_student_excel.py --source <SRC-STAT-P3 workbook> --config src/cli/config/student-normalization.headers.json --out /tmp/ipweb-stat-foreign-normalized-official` | 通過；三份 normalized workbook 產出完成 |
| Bootstrap DB render | `python3 src/cli/tools/bootstrap_acceptance_db.py render --slice-contract src/cli/docs/contracts/student-stat-foreign-student-statistics.contract.yaml --output-dir /tmp/ipweb-stat-foreign-acceptance --database IPWEB_STAT_FOREIGN_STUDENT_IT --university-source-dir /tmp/ipweb-student-thesis-university-source --period 114/1=RPTMST1141 --connection-string-output /tmp/ipweb-stat-foreign-acceptance/run/appsettings.local.json` | 通過；`selected_row_count=149`、`conflict_count=0`、`universityKeyPrefix=UNI-` |
| Current JSON replay | `/tmp/ipweb-stat-foreign-acceptance/current-json-outcome.json` + `/tmp/ipweb-stat-foreign-acceptance/current-write-plan.json` | 通過；`9642 -> 144630` |
| Graduate JSON replay | `/tmp/ipweb-stat-foreign-acceptance/graduate-json-outcome.json` + `/tmp/ipweb-stat-foreign-acceptance/graduate-write-plan.json` | 通過；`6612 -> 52896` |
| By-grade JSON replay | `/tmp/ipweb-stat-foreign-acceptance/by-grade-json-outcome.json` + `/tmp/ipweb-stat-foreign-acceptance/by-grade-write-plan.json` | 通過；`29124 -> 232992` |
| Current MSSQL replay | `/tmp/ipweb-stat-foreign-acceptance/current-mssql-outcome.json` | 通過；`RPT_SEQ=0..144629` |
| Graduate MSSQL replay | `/tmp/ipweb-stat-foreign-acceptance/graduate-mssql-outcome.json` | 通過；`RPT_SEQ=144630..197525` |
| By-grade MSSQL replay | `/tmp/ipweb-stat-foreign-acceptance/by-grade-mssql-outcome.json` | 通過；`RPT_SEQ=197526..430517` |
| Grouped parity | `/tmp/ipweb-stat-foreign-acceptance/db-grouped.tsv` vs three JSON write plans | 通過；`95` grouped buckets 完全一致 |

## Sequential import ledger

| Run | Before `SEQ_RPT` | After `SEQ_RPT` | Before row count | After row count | Before max `RPT_SEQ` | After max `RPT_SEQ` |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| `學3-1~4` | `0` | `144630` | `0` | `144630` | `-1` | `144629` |
| `學3-5` | `144630` | `197526` | `144630` | `197526` | `144629` | `197525` |
| `學3-7` | `197526` | `430518` | `197526` | `430518` | `197525` | `430517` |

## 驗收摘要

| 檢查項目 | 結果 |
| --- | --- |
| Evidence tier | `B`（normalized artifact replay -> shared bootstrap DB verification） |
| Acceptance DB | `IPWEB_STAT_FOREIGN_STUDENT_IT` |
| Total prepared / committed rows | `430518` |
| `RPT_SEQ` range | `0..430517` |
| `SYS_SEQ.SEQ_RPT.NOW_VALUE` | `430518` |
| Distinct `UNIVERSITY_KEY` count | `147` |
| Distinct `RPT_MST_KEY` count | `1` |
| `RPT_MST_KEY != 'RPTMST1141'` rows | `0` |
| `DATA_SOURCE != 'STAT'` rows | `0` |
| `ACTIVE != 'N'` rows | `0` |
| `DATA_TYPE=PERCENTAGE` rows | `144630` |
| `DATA_TYPE=NATION` rows | `285888` |
| `GRADE` domains | `-`, `G`, `1`, `191`, `2`, `3`, `4`, `5`, `6`, `7`, `8` |
| Grouped parity buckets | `95 / 95` matched |

## Legacy 等價性與 closeout 備註

1. `學3-1~4` 仍維持 legacy 1 row -> 15 rows 的 identity expansion。
2. `學3-5` 與 `學3-7` 仍只持久化身份別男/女列；`合計` 只作 invariant 檢查。
3. `DapperUniversityQueryService` 仍要求 `SYS_B_UNIVERSITY.UNIVERSITY_ID` 保留字串型 `0001`, `1R02..1R10`。
4. shared bootstrap closeout 額外揭露 production-DDL 真實約束：`RPT_SEQ` 是 PK，因此 sequential imports 必須從配置到的 `SEQ_RPT` key range 回推 persisted `RPT_SEQ`，不可沿用每次 write plan 的零起點。

## 最終 gate 狀態

| 關卡 | 狀態 | 原因 |
| --- | --- | --- |
| Production-equivalent acceptance DB sign-off | 已完成 | 本 slice 已以 shared bootstrap renderer 建立 deterministic acceptance DB，完成三份 normalized workbook 的 sequential JSON/MSSQL replay、`RPT_SEQ` / `SEQ_RPT` continuity、grouped parity 與 legacy equivalence review。真實 production database 不在本 SOP 驗收邊界內。 |
