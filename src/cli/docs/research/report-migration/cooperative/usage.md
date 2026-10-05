# 研7CLI與驗收入口

研7公開command為 `cooperative`。CLI只接受shared normalizer產生的workbook與manifest；資料模型的verified original path維持來源身分，DATA_SOURCE按原始完整路徑推導。

```sh
dotnet src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll \
  cooperative import --file /absolute/normalized.xlsx --manifest /absolute/normalized.manifest.json \
  --sheet 工作表1 --target json --output /absolute/new-artifact.json --format json
```

JSON也需要唯讀school snapshot設定。MSSQL須明示`--target mssql`且環境允許；`--dry-run --target mssql`在source/query前拒絕。設定使用新隔離operation產出的.local檔案，從該目錄執行；驗收runner另外顯式檢核loopback endpoint/database/container port，不從repo正式設定猜測連線。

## 來源正規化

追蹤中的政策入口為 `src/cli/tools/acceptance/research_cooperative_acceptance.py normalize`，它依鎖定Contract profiles與bundle provenance產生mapping，再呼叫共用 `src/cli/tools/excel/normalize_excel.py`。因14份來源有相同檔名卻不同sheet，不可把多sheet mappings一次套每個來源。每profile的`pNN-config.json`只含該fileNamePattern+sheetName的一個mapping；彙總`config.json`只作mapping inventory。

每份mapping的sourceHeaders/header均為九欄，無data-row transform；檔名由prefix「研究」、reportName「研7-學校合作企業新事業部門」及shared normalizer的deterministic sheet/config/checksum suffix決定。原Excel不變。

重現範例（使用最終bundle；再次重跑需新的output目錄，既有驗收庫不可reset）：

```sh
PYTHONPATH=/home/cys/.local/lib/python3.10/site-packages \
/home/cys/core/projects/Agent/.venv/bin/python \
  src/cli/tools/acceptance/research_cooperative_acceptance.py normalize \
  --bundle src/cli/.local/research7-bundle-20261005 \
  --output src/cli/.local/research7-normalized-20261005
```

每profile輸出normalized.xlsx、manifest、validation-report與batch結果；原檔不修改。

## 隔離資料庫與完整重播

先render新的bundle，審核DDL/reference fixture與SQL SHA，再以 `core/operations/import-acceptance-db/run.py` 建立全新container/database。`render`不建庫、不連正式資料庫。範例為本輪最終bundle參數：

```sh
PYTHONPATH=/home/cys/.local/lib/python3.10/site-packages \
/home/cys/core/projects/Agent/.venv/bin/python \
  src/cli/tools/acceptance/research_cooperative_acceptance.py render \
  --contract src/cli/docs/research/report-migration/cooperative/contract.yaml \
  --output src/cli/.local/research7-bundle-20261005 \
  --endpoint 127.0.0.1,14359 --database IPWEB_RESEARCH7_20261005
```

完整replay僅接受初始空的本slice兩表，先核schema/reference，再在空表做可逆schema負向並恢復，放入sentinel，執行14份JSON、兩輪不reset SQL、從表CHECK rollback與retry。它不是對既有完成庫的resume或reset工具。既有14359已完成验收，勿再次執行replay；重驗需新庫及新output並重新審核。

```sh
PYTHONPATH=/home/cys/.local/lib/python3.10/site-packages \
/home/cys/core/projects/Agent/.venv/bin/python \
  src/cli/tools/acceptance/research_cooperative_acceptance.py replay \
  --contract src/cli/docs/research/report-migration/cooperative/contract.yaml \
  --bundle src/cli/.local/research7-bundle-20261005 \
  --normalized src/cli/.local/research7-normalized-20261005 \
  --settings src/cli/.local/udb-acceptance-research7-20261005/appsettings.local.json \
  --cli src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll \
  --container udb-acceptance-research7-20261005 \
  --endpoint 127.0.0.1,14359 --database IPWEB_RESEARCH7_20261005 \
  --output src/cli/.local/research7-replay-20261005
```

可移植環境需Python openpyxl/PyYAML/pytest及.NET10；上述Python路徑是本輪已驗工具環境。密碼不出現在命令列或追蹤文件；local settings與SQL snapshots不提交。正式與模擬限制、失敗recovery與實際收據見acceptance.md與dependency-inventory.md。
