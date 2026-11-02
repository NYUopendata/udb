# 研3 CLI

命令為 `research-authorization import`，需正規化xlsx及manifest，且原Excel仍存在且SHA一致。學校lookup是readonly完整SYS_B_UNIVERSITY snapshot，使用明確隔離Opendata連線；JSON也需要lookup。

```sh
dotnet src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll research-authorization import \
  --file /absolute/normalized.xlsx --manifest /absolute/source.manifest.json \
  --sheet 工作表1 --target json --output /absolute/new-artifact.json --format json
```

改用 `--target mssql` 時省略 `--output`，只可在已設定且授權的隔離Test目標操作。`--dry-run --target mssql` 必須exit2，無建立persistence。成功exit0、結構化錯誤exit2、CLI語法錯誤64。InvalidCount的issue公開來源原檔、實際Excel列、一基欄ordinal、header及未trim raw；整批零写入，不產生JSON artifact也不耗序號。此刻意取代legacy失敗轉0。

本輪精確來源由contract兩profile限定驗收，不是runtime SHA allowlist；同十一欄來源仍需自有manifest/provenance。原numeric經normalizer轉文字僅逐字相同才接受，判讀沿用原始numeric type。版本1.0.1與latest Observed見amendment.md／observed-graph-amended2.json；舊圖及失敗圖僅歷史。
