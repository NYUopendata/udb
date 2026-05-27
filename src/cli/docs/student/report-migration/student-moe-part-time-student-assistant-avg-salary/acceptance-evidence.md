# Acceptance Evidence

Document metadata:
- Version: 1.0.0
- Status: accepted
- Last updated: 2026-05-27

## Source provenance

| Source | Workbook | Worksheet | SHA-256 | Effective data rows |
| --- | --- | --- | --- | ---: |
| HEDB | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/高教司/(1階)【學18、學19】兼任助理-3.xlsx` | `學19` | `7e872a4c76bce507200fccae0e90f652ac5a436a776a986a58524cae3142a0fe` | 888 |
| TVEDB | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/技職司/(1階)原始資料(不用匯)/(1階)學17、學18、學19.兼任助理(技職沛妤)-回填.xlsx` | `學19` | `f9361e803002d6f552930307e8015e1bd0bc9c67f719140ff9084d679835437f` | 804 |

註：

- HEDB `888` 是 title + header rows 之後的有效資料列數；blank `學年度` 由 merged cells 造成，需在 CLI import 時 carry-forward。
- TVEDB `804` 已扣除 blank spacer rows，並在 `統計說明 / 備註 / 資料來源` footer 前停止。

## Normalized workbook artifacts

| Source | Normalized workbook | Output SHA-256 | Data checksum | Source rows | Prepared rows |
| --- | --- | --- | --- | ---: | ---: |
| HEDB | `/tmp/ipweb-student-moe-assistant-avg-salary-normalized/hedb/高教司-學生類-學19-兼任助理平均每月支給金額人數-校統計-學19-student-moe-part-time-student-assistant-avg-salary-hedb-944ce9b6574c.normalized.xlsx` | `8b877612247b4bacffbf59e3ec258865ca2e0007f0ee6777758e25ba2c4e3967` | `944ce9b6574cc90e7153c723738e6ef12d93ce9b5baf821b3e0c3b54fa671cdf` | 888 | 10656 |
| TVEDB | `/tmp/ipweb-student-moe-assistant-avg-salary-normalized/tvedb/技職司-學生類-學19-兼任助理平均每月支給金額人數-校統計-學19-student-moe-part-time-student-assistant-avg-salary-tvedb-5cc8340bdc7c.normalized.xlsx` | `3f4afdf491d555862e41fa37a59a6ce3ef15d089ef7fd9671e249dc71e13e3fe` | `5cc8340bdc7cb85fcf7fb3f123968a5f69311b78c3c94629bb5d7d75be59b96e` | 804 | 9648 |

## Automated verification

| Command | Result |
| --- | --- |
| `python3 -m unittest src/cli/tests/python/test_normalize_student_excel.py -v` | `10/10` passed |
| `python3 -m unittest src/cli/tests/python/test_bootstrap_acceptance_db.py -v` | `2/2` passed |
| `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --filter MoePartTimeStudentAssistantAvgSalary` | `13/13` passed |
| `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter MoePartTimeStudentAssistantAvgSalary` | `7/7` passed |

## Acceptance run shape

Acceptance DB bootstrap contract:

```bash
python3 src/cli/tools/bootstrap_acceptance_db.py render \
  --slice-contract src/cli/docs/contracts/student-moe-part-time-student-assistant-avg-salary.contract.yaml \
  --output-dir /tmp/ipweb-student-moe-assistant-avg-salary-bootstrap \
  --database IPWEB_STUDENT_MOE_ASSISTANT_AVG_SALARY_IT \
  --university-source-dir "<dir containing source XLSX files with 學校清單 sheet>" \
  --period 113/1=PERIOD-113-1
```

CLI commands were executed from `src/cli/src/IPWeb.AccountingImport.Cli/` so `appsettings.local.json` could be resolved by `CliSettings.LoadDefault()`.

JSON replay results:

| Source | JSON replay |
| --- | --- |
| HEDB | `sourceRowCount=888`, `preparedRowCount=10656`, `issues=0` |
| TVEDB | `sourceRowCount=804`, `preparedRowCount=9648`, `issues=0` |

Sequential MSSQL import results:

| Source | Committed rows |
| --- | ---: |
| HEDB | 10656 |
| TVEDB | 9648 |

## Database totals

| Metric | Value |
| --- | ---: |
| Combined target rows | 20304 |
| Combined `COUNT` sum | 266848 |
| `RPT_SEQ` max | 20303 |
| `SEQ_RPT.NOW_VALUE` | 20304 |
| Audit default mismatches | 0 |

## Assistant / salary parity

`expectedByType == dbByType`：

| Source | Assistant type | Salary type | Row count | `COUNT` sum |
| --- | --- | --- | ---: | ---: |
| HEDB | 獎助生 | `3000` | 888 | 7138 |
| HEDB | 獎助生 | `6000` | 888 | 24483 |
| HEDB | 獎助生 | `9000` | 888 | 19552 |
| HEDB | 獎助生 | `9000-half` | 888 | 17633 |
| HEDB | 獎助生 | `half-base` | 888 | 11077 |
| HEDB | 獎助生 | `base` | 888 | 3722 |
| HEDB | 勞僱型學生兼任助理 | `3000` | 888 | 32449 |
| HEDB | 勞僱型學生兼任助理 | `6000` | 888 | 33349 |
| HEDB | 勞僱型學生兼任助理 | `9000` | 888 | 21269 |
| HEDB | 勞僱型學生兼任助理 | `9000-half` | 888 | 15922 |
| HEDB | 勞僱型學生兼任助理 | `half-base` | 888 | 9104 |
| HEDB | 勞僱型學生兼任助理 | `base` | 888 | 3444 |
| TVEDB | 獎助生 | `3000` | 804 | 2452 |
| TVEDB | 獎助生 | `6000` | 804 | 7828 |
| TVEDB | 獎助生 | `9000` | 804 | 3057 |
| TVEDB | 獎助生 | `9000-half` | 804 | 3107 |
| TVEDB | 獎助生 | `half-base` | 804 | 2626 |
| TVEDB | 獎助生 | `base` | 804 | 3039 |
| TVEDB | 勞僱型學生兼任助理 | `3000` | 804 | 13056 |
| TVEDB | 勞僱型學生兼任助理 | `6000` | 804 | 12525 |
| TVEDB | 勞僱型學生兼任助理 | `9000` | 804 | 8364 |
| TVEDB | 勞僱型學生兼任助理 | `9000-half` | 804 | 5552 |
| TVEDB | 勞僱型學生兼任助理 | `half-base` | 804 | 5152 |
| TVEDB | 勞僱型學生兼任助理 | `base` | 804 | 948 |

## Working-month parity

`expectedByMonth == dbByMonth`：

| Source | Working month | Row count | `COUNT` sum |
| --- | --- | ---: | ---: |
| HEDB | `1個月` | 888 | 45031 |
| HEDB | `2個月` | 888 | 21143 |
| HEDB | `3個月` | 888 | 15997 |
| HEDB | `4個月` | 888 | 19714 |
| HEDB | `5個月` | 888 | 15797 |
| HEDB | `6個月` | 888 | 10620 |
| HEDB | `7個月` | 888 | 9256 |
| HEDB | `8個月` | 888 | 11293 |
| HEDB | `9個月` | 888 | 10831 |
| HEDB | `10個月` | 888 | 12009 |
| HEDB | `11個月` | 888 | 10257 |
| HEDB | `12個月內` | 888 | 17194 |
| TVEDB | `1個月` | 840 | 17886 |
| TVEDB | `2個月` | 864 | 9517 |
| TVEDB | `3個月` | 864 | 7949 |
| TVEDB | `4個月` | 852 | 6420 |
| TVEDB | `5個月` | 864 | 5115 |
| TVEDB | `6個月` | 840 | 4095 |
| TVEDB | `7個月` | 852 | 3185 |
| TVEDB | `8個月` | 804 | 2977 |
| TVEDB | `9個月` | 780 | 2230 |
| TVEDB | `10個月` | 732 | 2549 |
| TVEDB | `11個月` | 660 | 2430 |
| TVEDB | `12個月內` | 696 | 3353 |

## Legacy equivalence notes

Confirmed parity:

- source row expansion is exactly `1 -> 12`
- assistant type and salary type literals match legacy
- HEDB / TVEDB `data_source` values are stable
- sequential MSSQL import preserves monotonic `RPT_SEQ`
- target-table audit defaults match CLI contract (`HAVE_DATA=Y`, `ACTIVE=N`, `TRX_USER_KEY=Robot`, `TRX_USER_SERIAL_KEY=1`)

Intentional CLI decisions:

1. `NULL` / blank numeric cells are canonicalized to `0` before row expansion.
2. `WORKING_MONTH` is canonicalized to downstream-compatible literals (`1 個月 -> 1個月`, `12個月` / `12 個月 -> 12個月內`).
3. blank spacer rows and aggregate rows are skipped without overwriting the carry-forward year state.
4. legacy `GetsysKey(dataList.Count() * 12 * 2 * 6)` over-allocates `SEQ_RPT`; CLI allocates the exact prepared-row count instead. The accepted DB shows `SEQ_RPT.NOW_VALUE = 20304`, matching the committed row count and avoiding artificial gaps.
