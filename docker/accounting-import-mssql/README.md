# Accounting Import MSSQL Test Database

本資料夾提供 CLI cash-flow / accounting import 整合測試用的 SQL Server 容器資料庫。

## 使用方式

```bash
cp docker/accounting-import-mssql/.env.example docker/accounting-import-mssql/.env
docker/accounting-import-mssql/run.sh
docker/accounting-import-mssql/write-cli-appsettings-local.sh
```

`run.sh` 會先從 `SOURCE_EXCEL_DIR` 的 Excel `學校清單` 產生本機 seed SQL，再透過 docker compose 啟動 MSSQL 並初始化 schema。

CLI 可用以下連線設定：

```text
ConnectionStrings:Opendata = Server=localhost,14334;Database=IPWEB_ACCOUNTING_IT;User Id=sa;Password=<MSSQL_SA_PASSWORD>;Encrypt=True;TrustServerCertificate=True
```

## 重置

只停止容器：

```bash
docker/accounting-import-mssql/down.sh
```

停止並移除資料 volume：

```bash
docker/accounting-import-mssql/down.sh -v
```

## 初始化內容

- `SYS_B_UNIVERSITY`
- `SSYS_COMBOBOX_LIST`
- `OPENDATA_B_SBRD_UNIVERSITY_MTL`
- ImportExcel 財務匯入對應的 accounting report tables

報表資料表在每次 init 後保持空表。QueryService 支撐表會依 Excel `學校清單` 建立 fake but deterministic university seed。
