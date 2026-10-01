# STAT_FOREIGN_STUDENT_STATISTICS Migration Slice

Document metadata:
- Version: 0.4.0
- Status: `CLI_DONE`（歷史資料驗收）；目前 architecture gate：`PASS`
- Last updated: 2026-10-01
- Changelog:
  - 0.4.0 / 2026-10-01: Implemented AR01–03 restoration and verified role ownership, QueryService boundary and regression tests.
  - 0.3.1 / 2026-10-01: Added the revised SOP architecture review; orchestration is connected but extra helper entries, role responsibility and QueryService boundary remain unresolved.
  - 0.3.0 / 2026-06-10: Restored `學3-7` legacy-equivalent `ForeignTotal` male/female persistence and refreshed contract/test bindings.
  - 0.2.0 / 2026-05-30: Closed the slice with normalized-workbook shared bootstrap acceptance and fixed sequential `RPT_SEQ` continuity under production DDL.
  - 0.1.0 / 2026-05-30: Added the initial foreign-student packet after raw-workbook JSON and local scratch acceptance.

## Scope

| Field | Value |
| --- | --- |
| Source catalog | `SRC-STAT-P3` |
| Workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/統計處/TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx` |
| Worksheets | `學3-1~4`, `學3-5`, `學3-7` |
| Legacy entry | `ImportExcel/OpenData/Student/FrmStatForeignStudentStatistics.cs` |
| Target table | `STAT_FOREIGN_STUDENT_STATISTICS` (HEIP) |
| Contract | `../../../contracts/student-stat-foreign-student-statistics.contract.yaml` |

## Slice artifacts

| Artifact | Purpose |
| --- | --- |
| `architecture-review.md` | SOP 1.17.0 架構符合性 review：PASS 項、AR01～03 漂移、標記差異圖與關閉條件。 |
| `public-helper-bypass-probe.json` | 修正前 snapshot 的獨立反例：Validate 拒絕空資料，公開 helper API 可產出成功 Outcome；未呼叫 Commit。 |
| `architecture-review-facts.json` | Roslyn symbols／caller sites／泛型接線／checksum 與修正後 PASS／歷史 FAIL 判定。 |
| `reverse-analysis.md` | Legacy behavior, source-shape decision, normalization path, and production-DDL findings. |
| `test-design.md` | Unit/integration coverage, normalization guards, and acceptance gates. |
| `acceptance-evidence.md` | Normalized artifact provenance, sequential JSON/MSSQL replay, and production-equivalent DB facts. |

## Architecture gate

[2026-10-01 架構 review](architecture-review.md) 修正後為 **PASS**：三項漂移已關閉，且保留修正前探測與 FAIL snapshot。下列 acceptance 為本輪實測；已完成隔離 MSSQL 的真實 workbook 完整重播與三方數值／逐列 parity。

## Current implementation

SOP primary path is now:

1. `python3 src/cli/tools/normalize_student_excel.py --source <SRC-STAT-P3 workbook> --config src/cli/config/student-normalization.headers.json --out /tmp/ipweb-foreign-sop-20261001/normalized`
2. 依序對三份 normalized workbook 執行 `student-stat-foreign-student-statistics import`
3. 將三次 MSSQL import 寫入同一個 shared bootstrap acceptance DB `IPWEB_FOREIGN_SOP_20261001`

CLI sample:

```bash
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj --no-build -- \
  student-stat-foreign-student-statistics import \
  --file "/tmp/ipweb-foreign-sop-20261001/normalized/統計處-學生類-學3-5-畢業境外生數-按國別分-學3-5-student-stat-foreign-student-statistics-graduate-92b3e2b329e6.normalized.xlsx" \
  --sheet 學3-5 \
  --target mssql
```

reader-side raw workbook aggregation 仍保留，但只作 compatibility / regression path；正式 closeout 已切到 normalized-workbook SOP。

## Acceptance summary（2026-10-01 本輪實際重播）

| Worksheet | Source rows | Prepared rows | MSSQL `RPT_SEQ` range | Key rules |
| --- | ---: | ---: | --- | --- |
| `學3-1~4` | `9642` | `144630` | `0..144629` | 1 row -> 15 rows；`DATA_TYPE=PERCENTAGE`；`GRADE=-` |
| `學3-5` | `6612` | `52896` | `144630..197525` | 1 row -> 8 rows；`GRADE=G`；`DATA_TYPE=NATION` |
| `學3-7` | `29124` | `291240` | `197526..488765` | 1 row -> 10 rows（含 `ForeignTotal` 男/女）；保留 raw `GRADE`；`DATA_TYPE=NATION` |
| **Total** | **`45378`** | **`488766`** | **`0..488765`** | 三份 normalized workbook sequential import into one DB |

Production-equivalent acceptance facts:

- bootstrap DB：`IPWEB_FOREIGN_SOP_20261001`
- deterministic school seed：`147` rows；實際使用 `147` 所學校
- `RPT_MST_KEY`：全部為 `RPTMST1141`
- `SEQ_RPT.NOW_VALUE = 488766`
- `DATA_TYPE` split：`PERCENTAGE=144630`、`NATION=344136`
- grouped parity：`113/113` 三方 matched；完整逐列 parity `488766/488766` matched

此 slice 已併入 student shared docs 的 `CLI_DONE` 計數；下一張新 slice 回到 `SIRD_ACCOMMODATION_STATUS` / `校8`, `校9`。
