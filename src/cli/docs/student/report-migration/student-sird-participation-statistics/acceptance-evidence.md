# Acceptance Evidence

Document metadata:
- Version: 1.0.0
- Status: accepted
- Last updated: 2026-05-27

## Source provenance

| Source | Workbook | Worksheet | SHA-256 | Effective data rows |
| --- | --- | --- | --- | ---: |
| HEDB | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/雙方校庫/114.12.01第3次提供/校庫/114【校庫】學生類.xlsx` | `學19` | `07ec7a0c0cba902812dd1e959b02874f606ca4ad7c229c76385cc66ce0119a29` | 451 |
| TVEDB | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/雙方校庫/114.12.01第3次提供/技專/學生類.xlsx` | `學15` | `0eee1831652639480ed9cfe57beb218639e4b38a8b12a419f6e0a154938ae519` | 408 |

註：

- HEDB raw workbook 的 worksheet 名稱是 `學19`，但 title row `A1` 仍寫 `學15-在學學生參與競賽、論文出版等成效-校學制統計`；本 slice 以 worksheet 綁定與 contract provenance 為準。
- HEDB `451` 筆資料列來自 row `4..454`；TVEDB `408` 筆資料列來自 flat-header workbook 的 row `2..409`。

## Normalized workbook artifacts

為了方便審查，acceptance 產物已從原始暫存工作目錄複製到固定 `/tmp/ipweb-student-sird-participation-*` 路徑；複製後內容 hash 與原始輸出一致。

| Source | Normalized workbook | Output SHA-256 | Data checksum | Source rows | Prepared rows |
| --- | --- | --- | --- | ---: | ---: |
| HEDB | `/tmp/ipweb-student-sird-participation-normalized/hedb/高教司-學生類-學15-在學學生參與競賽_論文出版等成效-校學制統計-學19-student-sird-participation-statistics-hedb-817199322e9f.normalized.xlsx` | `7195879255a2f930a8f397765e551cc516da980d3aaa244453afbcbf30676d6c` | `817199322e9f05437881f6f7eaab861401dd8ad0887b8ffea997d9953f582a2b` | 451 | 1804 |
| TVEDB | `/tmp/ipweb-student-sird-participation-normalized/tvedb/技職司-學生類-學15-在學學生參與競賽_論文出版等成效-校學制統計-學15-student-sird-participation-statistics-tvedb-79e21fc08623.normalized.xlsx` | `a5f66ea77bef520c2a7c9a4678b1ab559478ee7298200b36a18c15ba7eb6a0d1` | `79e21fc08623c9036ae5633b231ce0505089e3d668c23542df07235d8b5cb851` | 408 | 1632 |

## JSON replay artifacts

| Source | Persistence artifact | JSON replay result |
| --- | --- | --- |
| HEDB | `/tmp/ipweb-student-sird-participation-artifacts/import/hedb.persistence.json` | `sourceRowCount=451`, `preparedRowCount=1804`, `issues=0` |
| TVEDB | `/tmp/ipweb-student-sird-participation-artifacts/import/tvedb.persistence.json` | `sourceRowCount=408`, `preparedRowCount=1632`, `issues=0` |

## Automated verification

| Command | Result |
| --- | --- |
| `python3 -m unittest src/cli/tests/python/test_normalize_student_excel.py -v` | `12/12` passed |
| `python3 -m unittest src/cli/tests/python/test_bootstrap_acceptance_db.py -v` | `3/3` passed |
| `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --filter SirdParticipationStatistics --verbosity quiet` | `12/12` passed |
| `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter SirdParticipationStatistics --verbosity quiet` | `6/6` passed |
| `python3 src/cli/tools/bootstrap_acceptance_db.py render --slice-contract src/cli/docs/contracts/student-sird-participation-statistics.contract.yaml --output-dir /tmp/ipweb-student-sird-participation-bootstrap --database IPWEB_STUDENT_SIRD_PARTICIPATION_IT --university-source-dir "<dir containing source XLSX files with 學校清單 sheet>" --period 113/2=RPTMST1132 --connection-string-output "<temp run dir>/appsettings.local.json"` | passed; `selected_row_count=147`, baseline tables include `SYS_RPT_MST` |

## Acceptance run shape

Acceptance DB bootstrap contract:

```bash
python3 src/cli/tools/bootstrap_acceptance_db.py render \
  --slice-contract src/cli/docs/contracts/student-sird-participation-statistics.contract.yaml \
  --output-dir /tmp/ipweb-student-sird-participation-bootstrap \
  --database IPWEB_STUDENT_SIRD_PARTICIPATION_IT \
  --university-source-dir "<dir containing source XLSX files with 學校清單 sheet>" \
  --period 113/2=RPTMST1132
```

CLI commands were executed from a temporary run directory containing the renderer-generated `appsettings.local.json`, so `CliSettings.LoadDefault()` resolved the acceptance DB override without modifying the repo-local settings.

Sequential acceptance results:

| Source | JSON replay | MSSQL committed rows |
| --- | --- | ---: |
| HEDB | `451 -> 1804` | 1804 |
| TVEDB | `408 -> 1632` | 1632 |

## Database totals

| Metric | Value |
| --- | ---: |
| Evidence tier | `B` |
| Bootstrapped `RPT_MST_KEY` | `RPTMST1132` |
| Combined target rows | 3436 |
| Combined `COUNT` sum | 132544 |
| `RPT_SEQ` max | 3435 |
| `SEQ_RPT.NOW_VALUE` | 3436 |
| Distinct `RPT_MST_KEY` count | 1 |
| Audit default mismatches | 0 |
| `expectedGroupedSums == dbGroupedSums` | `true` |

## Grouped-sum parity

`expectedGroupedSums == dbGroupedSums`：

| Source | In-school | Item | Articles | Row count | `COUNT` sum |
| --- | --- | --- | --- | ---: | ---: |
| HEDB | `GRADUATE` | `Competition` | `-` | 187 | 3668 |
| HEDB | `GRADUATE` | `InternationalConference` | `-` | 187 | 0 |
| HEDB | `GRADUATE` | `Thesis` | `ARTICLES` | 187 | 4085 |
| HEDB | `GRADUATE` | `Thesis` | `PUBLISHING` | 187 | 5278 |
| HEDB | `INSTUDY` | `Competition` | `-` | 264 | 21787 |
| HEDB | `INSTUDY` | `InternationalConference` | `-` | 264 | 14809 |
| HEDB | `INSTUDY` | `Thesis` | `ARTICLES` | 264 | 14545 |
| HEDB | `INSTUDY` | `Thesis` | `PUBLISHING` | 264 | 22453 |
| TVEDB | `GRADUATE` | `Competition` | `-` | 149 | 2336 |
| TVEDB | `GRADUATE` | `InternationalConference` | `-` | 149 | 0 |
| TVEDB | `GRADUATE` | `Thesis` | `ARTICLES` | 149 | 929 |
| TVEDB | `GRADUATE` | `Thesis` | `PUBLISHING` | 149 | 1383 |
| TVEDB | `INSTUDY` | `Competition` | `-` | 259 | 23449 |
| TVEDB | `INSTUDY` | `InternationalConference` | `-` | 259 | 4463 |
| TVEDB | `INSTUDY` | `Thesis` | `ARTICLES` | 259 | 4627 |
| TVEDB | `INSTUDY` | `Thesis` | `PUBLISHING` | 259 | 8732 |

## Legacy equivalence notes

Confirmed parity:

- source row expansion is exactly `1 -> 4`
- `學制代碼` / `學制名稱` dual lookup both converge without issues
- `RPT_MST_KEY` is resolved through seeded `SYS_RPT_MST` and converges to `RPTMST1132`
- HEDB / TVEDB `DATA_SOURCE` values remain stable through normalized-workbook replay
- sequential MSSQL import preserves monotonic `RPT_SEQ`
- target-table audit defaults match CLI contract (`HAVE_DATA=Y`, `ACTIVE=N`, `TRX_USER_KEY=Robot`, `TRX_USER_SERIAL_KEY=1`)

Intentional CLI decisions:

1. HEDB raw workbook keeps the historical title text `學15...` on worksheet `學19`; CLI binds to worksheet + contract provenance instead of title text.
2. `SYS_RPT_MST` is an explicit shared bootstrap dependency for this slice. Acceptance DB bootstrap now seeds and verifies the `113/2` active row before replay.
3. `學制代碼` exists only on HEDB normalized rows, so CLI resolves `SYS_SYSTEM_DET` by `SCHOOL_SYSTEM` first and falls back to `SYSTEM_NAME` for TVEDB compatibility.
4. `ISCED_ID` and `DEPARTMENT_NAME` are absent in both source shapes; CLI writes `"-"` explicitly instead of silently leaving them null.
5. legacy `DataTable.TableName` carried a trailing tab (`SIRD_PARTICIPATION_STATISTICS\t`); CLI persists to the exact physical target table name without reproducing that artifact.
