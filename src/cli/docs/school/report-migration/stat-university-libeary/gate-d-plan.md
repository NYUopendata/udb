# 校5隔離資料驗收計畫

Root已核准、runner完成建置：container `udb-acceptance-school5-20261005`、database `IPWEB_SCHOOL5_20261005`、loopback `127.0.0.1:14371`。`/tmp/udb-school5-evidence/port-before.txt`證明14371未占用；既有container清單`containers-before.txt`。不碰校4或其他庫、不連正式DB。

已產候選SQL包 `/tmp/udb-school5-evidence/bootstrap-reviewed`，manifest SHA256 `846b221e762e481c8cc4e2fe255d59e202ebf5d226f37afde0e60bba9eda1092`。原件147校合成SYS_B_UNIVERSITY及bootstrap必要參照，皆synthetic。target13欄依歷史ERD，僅RPT_SEQ增加IDENTITY(101,3)離線overlay；PK(RPT_SEQ)、MIDEA/COUNT nullable。無collation覆寫；目前所有target字串ASCII。

來源前兩school分別合成ACTIVE=N、IS_OLD=Y，完整3,381列仍需接受，驗證無current/active/nonold濾除。非來源9988另兩筆duplicate keys有padding，SQL query probe返回兩者其中之一Trim、不能鎖定未定排序；9999missing應空。資料來源不會用9988或9999，所以原件oracle不受未定首筆影響。

使用operation `core/operations/import-acceptance-db/run.py --artifacts /tmp/udb-school5-evidence/bootstrap-reviewed --name udb-acceptance-school5-20261005 --port 14371`，只00/01/02/03/90，不04、不reset。生成DROP僅限runner新建空庫，不可轉用既存庫；本機既有SQL2022 image，不下載。

先查真schema/identity/PK/reference並做slice query探針；插既存sentinel與SEQ1。原件byte-copy manifest唯讀，JSON與SQL全部13欄與23個COUNT合計由獨立XML oracle驗證，clock在process窗口內，業務key與identity各自檢查。JSON只唯讀query且驗前後DB完全不變。

連續兩輪no-reset各3381列；對此STAT profile施真SQL CHECK(DATA_SOURCE <> 'STAT')令bulk失敗，before/after既存全部rows與SEQ相同、identity已消耗；撤本次constraint後retry再3381列。final應10144列含sentinel，SEQ10144。最後schema/PK/identity定義/reference及source/copy SHA不變，留原始argv/exit/log/snapshot，供root独立重算。正式schema/identity與reference仍未驗。
