# SirdGraudatedMasterAndDoctorateThesis 驗收證據

文件中繼資料：
- 版本：0.1.0
- 狀態：production-equivalent acceptance DB 簽核完成
- 最後更新：2026-05-27

## 來源證據

| Source | 結果 |
| --- | --- |
| HEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/雙方校庫/114.12.01第3次提供/校庫/114【校庫】學生類.xlsx` |
| HEDB SHA-256 | `07ec7a0c0cba902812dd1e959b02874f606ca4ad7c229c76385cc66ce0119a29` |
| HEDB worksheet / rows | `學20-3` / `3667` |
| HEDB source sums | `畢業總人數(A)=47768` |
| HEDB blank percentage cells | `B=2`, `D=2`, `H=2` |
| TVEDB raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/雙方校庫/114.12.01第3次提供/技專/學生類.xlsx` |
| TVEDB SHA-256 | `0eee1831652639480ed9cfe57beb218639e4b38a8b12a419f6e0a154938ae519` |
| TVEDB worksheet / rows | `學2-4` / `949` |
| TVEDB source sums | `畢業總人數(A)=13104` |

註：

- HEDB raw workbook 的 grouped header block 是 row `1..4`，data start row = `5`。
- TVEDB raw workbook 是 flat-header workbook，header row = `1`，data start row = `2`。
- TVEDB raw `學2-4` 沒有 `學籍分組`；normalizer 會在輸出尾端補一個 blank canonical 欄位。
- 這張 slice 的 acceptance 固定以 **HEDB + TVEDB 同一張 slice** 驗證，不可拆成兩次獨立 closeout。

## Normalized workbook 證據

| Source | Result |
| --- | --- |
| HEDB normalized workbook | `/tmp/ipweb-student-thesis-normalized/高教司-學生類-學2-4-畢業碩博士學位論文資料-系所統計-學20-3-student-sird-graudated-master-and-doctorate-thesis-hedb-e5c77f0ce4b1.normalized.xlsx` |
| HEDB normalized SHA-256 | `164270d254bff31ec447df910e4fa7dc38d8332e2b0a8425ceed84cf17b399f2` |
| HEDB data checksum | `e5c77f0ce4b174c96b1a4fb38f934e0f6b63889f1a29462bcd23804740bc762c` |
| HEDB manifest | `sourceHeaderRows=[1,2,3,4]`, `sourceDataStartRow=5`, `dataRowCount=3667` |
| TVEDB normalized workbook | `/tmp/ipweb-student-thesis-normalized/技職司-學生類-學2-4-畢業碩博士學位論文資料-系所統計-學2-4-student-sird-graudated-master-and-doctorate-thesis-tvedb-e371878f9ba5.normalized.xlsx` |
| TVEDB normalized SHA-256 | `2184408b6efe6bb4e7118aba64233780cae377ce9eae5e4d282e83af2c9306db` |
| TVEDB data checksum | `e371878f9ba58a56c89a7c639ba0206d6637aa346405431ad77c816eb1ab8bef` |
| TVEDB manifest | `sourceHeaderRows=[1]`, `sourceDataStartRow=2`, `dataRowCount=949` |

## 自動化驗證

| 關卡 | 命令 | 結果 |
| --- | --- | --- |
| Python normalization tests | `python3 -m pytest -q src/cli/tests/python/test_normalize_student_excel.py -k 'graudated_thesis'` | 通過；`2 passed` |
| Bootstrap tests | `python3 -m pytest -q src/cli/tests/python/test_bootstrap_acceptance_db.py` | 通過；`4 passed` |
| 聚焦單元測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --no-restore --filter SirdGraudatedMasterAndDoctorateThesisTests --verbosity quiet` | 通過 |
| 聚焦功能測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --no-restore --filter SirdGraudatedMasterAndDoctorateThesis --verbosity quiet` | 通過 |
| Bootstrap renderer | `python3 src/cli/tools/bootstrap_acceptance_db.py render --slice-contract src/cli/docs/contracts/student-sird-graudated-master-and-doctorate-thesis.contract.yaml --output-dir /tmp/ipweb-student-thesis-bootstrap --database IPWEB_STUDENT_THESIS_IT --university-source-dir /tmp/ipweb-student-thesis-university-source --period 113/2=PERIOD-113-2 --mssql-port 14334 --connection-string-output /tmp/ipweb-student-thesis-run/appsettings.local.json` | 通過；`selected_row_count=149` |
| Bootstrap smoke | `90-verify-bootstrap.sql` | 通過；`active_university_count=149`、`active_period_count=1`、`seq_rpt_now_value=0` |
| HEDB JSON replay | `dotnet ... student-sird-graudated-master-and-doctorate-thesis import --file <hedb.normalized.xlsx> --sheet 學20-3 --target json --output /tmp/ipweb-student-thesis-artifacts/hedb.persistence.json --university-lookup dapper` | 通過；`sourceRowCount=3667`、`preparedRowCount=51338`、`issues=0` |
| TVEDB JSON replay | `dotnet ... student-sird-graudated-master-and-doctorate-thesis import --file <tvedb.normalized.xlsx> --sheet 學2-4 --target json --output /tmp/ipweb-student-thesis-artifacts/tvedb.persistence.json --university-lookup dapper` | 通過；`sourceRowCount=949`、`preparedRowCount=13286`、`issues=0` |
| Sequential MSSQL acceptance | `04-reset-target-tables.sql` 後依序執行 HEDB `--target mssql`、TVEDB `--target mssql` | 通過；HEDB `51338` prepared/committed、TVEDB `13286` prepared/committed |

## 驗收摘要

| 檢查項目 | 結果 |
| --- | --- |
| Evidence tier | `B`（source replay artifact -> DB verification） |
| Combined master rows | `4616` |
| Combined detail rows | `60008` |
| Master `RptSeq` range | `0..4615` |
| Detail `RptSeq` range | `0..60007` |
| `SEQ_RPT.NOW_VALUE` | `64624` |
| Master by source | `HEDB: 3667`, `TVEDB: 949` |
| Detail by source | `HEDB: 47671`, `TVEDB: 12337` |

## By-source parity

| Source | Master rows | Master `RptSeq` range | Detail rows | Detail `RptSeq` range | JSON prepared rows |
| --- | ---: | --- | ---: | --- | ---: |
| HEDB | 3667 | `0..3666` | 47671 | `0..47670` | 51338 |
| TVEDB | 949 | `3667..4615` | 12337 | `47671..60007` | 13286 |

## Legacy 等價性檢視

### 已確認等價的行為

| 項目 | Legacy | CLI / 驗收結果 |
| --- | --- | --- |
| 單列展開 | 每筆來源列對 `1 master + 13 detail` | `3667 + 949 = 4616` masters；`60008` details |
| 學校 lookup | `SYS_B_UNIVERSITY` by padded school id | HEDB / TVEDB JSON replay `issues=0` |
| 學制 lookup | 最終效果為 `學制名稱` 優先，否則 `學制代碼` | acceptance DB `SYS_SYSTEM_DET` seeds 只需 `RD1`, `RM1`, `RNM2` 三組 row 即可覆蓋雙來源 |
| `DATA_SOURCE` | 依 raw/normalized 檔名推 `HEDB` / `TVEDB` | master/detail by-source row counts 完全對齊 |
| `B/D/H` 百分比規則 | `%` literal 直接 parse；fraction literal 乘 `100`；blank -> `0` | HEDB blank-rate 與 TVEDB percent-literal spot checks 均與 DB 相符 |
| Serial keys | `GraudatedThesisMasterSerialKey=1`、`GraudatedThesisDetailSerialKey=1` | JSON/MSSQL persistence 全數固定為 `1` |
| `SEQ_RPT` 配號 | master/detail 共用同一批 `SEQ_RPT` | `SEQ_RPT.NOW_VALUE=64624`，等於 `4616 + 60008` |
| `RptSeq` offset | master/detail 各表各自從 `MAX(RptSeq)+1` 起算 | master `0..4615`；detail `0..60007` |

### 刻意差異與驗收邊界

1. legacy `Console.WriteLine()` 的 `A1+A2+A3 != A` / `C1+C2+C3 != A` warning 不影響 imported rows，CLI 不把它升級成 blocking failure。
2. TVEDB raw `學2-4` 沒有 `學籍分組`；normalized workbook 會補一欄 blank canonical header，後續 importer 再 fallback 成 `"-"`。
3. HEDB normalized workbook 的 fraction literal 可能變成 scientific notation（例如 `3.85E-2`）；CLI 以 float-style parse 保留 legacy 百分比語義。

### Ordered spot checks

- HEDB blank-rate spot：
  - source row `2275` / `學校代碼=0048` / `單位代碼=02311004` / `學制代碼=RM1`
  - raw source `B/D/H` 皆為 blank
  - JSON detail values：`B=0`, `D=0`, `H=0`
  - DB detail values（master `RptSeq=2273`）：`B=0.000`, `D=0.000`, `H=0.000`
- TVEDB percent-literal spot：
  - source row `2` / `學校代碼=0022` / `單位代碼=01116002`
  - raw source `B=100%`, `D=33.33%`, `H=0%`
  - JSON detail values：`B=100`, `D=33.33`, `H=0`
  - DB detail values（master `RptSeq=3667`）：`B=100.000`, `D=33.330`, `H=0.000`
