# 研4隔離建庫審查

本次 bundle：`src/cli/.local/research4-bundle-20261004`。目標僅 `IPWEB_RESEARCH4_20261004`、loopback `127.0.0.1:14349`，容器 `udb-acceptance-research4-20261004`。由共用 bootstrap renderer 產生 SQL，再由研4驗收器依核准設定明示加上 IDENTITY(101,3)，manifest 保留原 DDL hash 與 overlay 後 hash。

審查 00／01／02／03／90 SQL：00 僅建立指定 database 與 Chinese_Taiwan_Stroke_CI_AS；01 建立共用参照 projection／sequence tables；02 為 16 欄目標 DDL，唯一差異是已核准 identity；03 為 90 所來源衍生模擬學校、current／non-old 對照及 SEQ_RPT=0；90 驗證必要物件、空報表、初始序號。Public／Reg 全為 fixture 值，不當成正式學校分類。

SQL 包含 DROP／DELETE 初始化敘述，因此僅允許透過 `core/operations/import-acceptance-db/run.py` 在新容器、新資料庫執行；該入口拒絕既有容器／資料庫。本次不執行 04 reset、不重用其他驗收庫，不連線正式系統。

建庫不代表驗收完成。後續須查實際 sys.columns／identity metadata、90 所學校精確對照，原檔與正規化逐格比對，JSON 無寫入、兩輪不 reset、既存 sentinel 保留、16 欄及金額、故障 rollback 與 retry。正式 identity／collation／參照保持 NOT_VERIFIED。
