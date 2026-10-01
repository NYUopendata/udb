# 境外學生 SOP 完整驗收：2026-10-01

文件中繼資料：版本 1.3.0；狀態：本輪架構修正與完整資料驗收 PASS。

## 本輪來源與執行邊界

- 使用 repository `temp/student-report-114-sources/stat-source/TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx` 的真實來源副本；SHA-256 `bea45b2ce8aef7b1c836d563f604c7cde383ae881da007dcd2924cc8cb45d9b1`，9103351 bytes，與歷史來源一致。
- 重新執行既有 normalize_student_excel.py 與 student-normalization.headers.json；三個 data checksum 與舊紀錄一致，來源本體未改動、不提交。
- 新建本地隔離 container `foreign-sop-20261001-mssql`，127.0.0.1:14336；DB `IPWEB_FOREIGN_SOP_20261001`。沒有操作 production DB，也未清除既有 container／DB。
- 以 shared bootstrap renderer 及本地真實來源的學校清單建立 reference／target／seed／reset／smoke；本輪 school seed 147、conflict 0，與舊輪 149 不同，兩者不可混用。實際來源 lookup 及完整重播均通過。
- 從 isolated run dir `/tmp/ipweb-foreign-sop-20261001/run` 執行乾淨 build 的 CLI，以 renderer 產生 local settings；credential 只存 /tmp，未進 evidence／git。

## 實際 sequential ledger

| 表型 | source rows | JSON／DB rows | RPT_SEQ | SEQ_RPT after |
| --- | ---: | ---: | --- | ---: |
| 學3-1~4 | 9642 | 144630 | 0..144629 | 144630 |
| 學3-5 | 6612 | 52896 | 144630..197525 | 197526 |
| 學3-7 | 29124 | 291240 | 197526..488765 | 488766 |
| 合計 | 45378 | 488766 | 0..488765 | 488766 |

## 完整資料與 schema 驗證

- `verify_stat_foreign_student_statistics_mssql_acceptance.py` 從 normalized workbook **獨立展開**來源值，不呼叫 CLI stages；488766 筆來源→JSON→DB 逐列一致。JSON 與 DB 逐欄比較包含業務欄位、nullable 值與 audit defaults；實際 key／RPT_SEQ 依全局配置檢查，TRX_DATE 檢查 runtime 格式。
- `(DATA_TYPE, IDENTITY_STATUS, GENDER, GRADE)` 的 **113／113** 分組，筆數、COUNT 加總、FOREIGN_PERCENT 加總三方一致。各桶數值保存於 facts.numericTotals，並非只驗 row count。
- `RPT_SEQ` 全序列 0..488765、實際 hex key、`SYS_SEQ.SEQ_RPT=488766` 均通過，無遺漏／重複。
- production HEIP DDL 與 SQL sys.columns 的 25 欄順序、SQL type、length、nullable、decimal precision/scale 一致；schema probe 從實際 DataTable／DataModel reflection 核對 CLR type、max length、nullable 與順序一致。TRX_DATE 為 varchar(19)、非 null，runtime 格式通過。
- CLI 561／561、Python normalization/bootstrap 39／39、build、Roslyn／架構 gate 通過。主線會計未改，使用先前只讀 Roslyn snapshot 作編排對照。

[完整機器事實](acceptance-facts-2026-10-01.json)、[bootstrap provenance／DDL inventory](bootstrap-summary-2026-10-01.json)、[架構審查](architecture-review.md)。巨大 JSON plans／DB export／source workbook 留在 /tmp 或 temp，不提交。

## 重現命令

1. `python src/cli/tools/normalize_student_excel.py --source <真實來源副本> --config src/cli/config/student-normalization.headers.json --out <run-root>/normalized`
2. `python src/cli/tools/bootstrap_acceptance_db.py render --slice-contract src/cli/docs/contracts/student-stat-foreign-student-statistics.contract.yaml --output-dir <run-root>/bootstrap --database <isolated-db> --university-source-dir <真實學校清單來源目錄> --period 114/1=RPTMST1141 --mssql-port <isolated-port> --connection-string-output <run-root>/run/appsettings.local.json`
3. 按 00／01／02／03／04／90 順序，以 sqlcmd `-b -v DB_NAME=<isolated-db>` 執行 bootstrap SQL；僅操作隔離驗收 DB。
4. 從 run dir 依序執行三份 `student-stat-foreign-student-statistics import --file <normalized> --sheet <sheet> --target json --output <run-root>/<kind>-write-plan.json` 與 `--target mssql`，每次保存 outcome 與前後 ledger。
5. 以安全環境注入 SQLCMDPASSWORD，執行 `python src/cli/tools/verify_stat_foreign_student_statistics_mssql_acceptance.py --run-dir <run-root> --server <host,port> --database <isolated-db> --ddl Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_FOREIGN_STUDENT_STATISTICS.md --output <facts.json>`。
6. 以 `reproduce/schema-probe/SchemaProbe.csproj -p:AuditCliProject=<clean CLI project>` 核對 DataTable／model 與 sys.columns。每份 source／normalized／plan 的 checksum 與 manifest 已保存在 facts。

## 歷史 1→8 驗收（2026-05-30；不是目前結果）

以下保留舊 430518 筆、95 buckets 與舊 DB／路徑的歷史證據；學3-7 已改為 1→10，本輪實績為上述 488766／113。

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
