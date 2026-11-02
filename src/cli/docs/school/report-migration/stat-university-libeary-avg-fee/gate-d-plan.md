# 校6隔離資料驗收計畫

Root核准並建置新container `udb-acceptance-school6-20261005`、database `IPWEB_SCHOOL6_20261005`、loopback `127.0.0.1:14372`。port-before.txt確認未占用；校5已stop保留資料，不操作其他container。

SQL包 `/tmp/udb-school6-evidence/bootstrap-reviewed`，manifest SHA `fdd94a1062bc29a0c67f8034fa068d936e762d07f9d729b6485fe52b286c1a2f`。原件147校合成SYS_B_UNIVERSITY與bootstrap基本表，全部synthetic；前两school分別ACTIVE=N與IS_OLD=Y，非來源9988新增duplicate key兩筆並保key padding，9999missing。query probes允許duplicate兩者之一且Trim，不固定首筆。

Target21欄依ERD：7numeric(18,0) nullable、3學生數int NOT NULL、YEAR int、PK RPT_SEQ；僅RPT_SEQ identity(101,3)離線overlay。無collation覆寫，source keys/data source皆ASCII。正式schema／identity與references未驗。

用`core/operations/import-acceptance-db/run.py --artifacts /tmp/udb-school6-evidence/bootstrap-reviewed --name udb-acceptance-school6-20261005 --port 14372`套00/01/02/03/90，不04。只允許new DB；SQL DROP條件只在new empty庫，不轉用舊庫、無reset。

先保存schema/PK/identity/reference及query probes；插既存sentinel／SEQ1。原件byte-copy，JSON逐21欄與10numeric sums，唯讀query而DB/SEQ前後不變。兩輪147列append，SEQ1→148→295；真CHECK拒STAT令bulk失敗，既存295列與SEQ回滾、identity空號允許，撤此constraint retry再147列，final442含sentinel／SEQ442。

所有比較以獨立XML oracle從原件動態year mapping、decimal round及source supplied averages重算；原件/copy SHA不變，clock process window、keys/identity独立，schema/reference前後不變。保留raw SQL/argv/exit/log/JSON/snapshots，供root原件独立重算；不宣稱正式發布。
