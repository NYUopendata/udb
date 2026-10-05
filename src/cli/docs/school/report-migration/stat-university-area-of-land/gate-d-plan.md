# 校7隔離資料驗收計畫

待root核准新container `udb-acceptance-school7-20261005`、DB `IPWEB_SCHOOL7_20261005`、loopback `127.0.0.1:14373`。port-before與container-before見本slice evidence。

SQL包 `/tmp/udb-school7-evidence/bootstrap-reviewed`，bootstrap-summary SHA `946a021b9d8f99811109a6dce92ec0b54ec27440d3c8c31533d76b52b4ab9bcd`。原件147校、22縣市全部synthetic。首校inactive、次校old、9988duplicate及9999missing；首縣市inactive、重複縣市兩筆保留padded ID，missing空。Queryprobe檢查allowed set、不固定首筆、不呼叫reportmaster。

目標14欄採2026-02-12歷史ERD：AREA decimal10,2 nullable、其餘notnull、PK RPT_SEQ；只RPT_SEQ identity(101,3) overlay。bootstrap既有Chinese_Taiwan_Stroke_CI_AS支援縣市中文，此collation為離線fixture不是正式權威。無production連線。

`core/operations/import-acceptance-db/run.py --artifacts /tmp/udb-school7-evidence/bootstrap-reviewed --name udb-acceptance-school7-20261005 --port 14373`只套00/01/02/03/90，不04。new DB嚴格precondition，不reset既有庫。

插sentinel/SEQ1，JSON1302列逐14欄與六sum且DB/SEQ不變；連續雙輪各1302，SEQ1→1303→2605；真CHECK拒STAT使bulk失敗，既存2605列/SEQ不變、identitygap可；撤驗收constraint retry1302，final3907/SEQ3907。來源及copy SHA、schema/reference前後不變，clock在process window，identity與業務key獨立檢查。root獨立原件oracle審查後才交付。
