# 正式學位對照／SQL到位後重播

當前referenceMode simulated、real NOT_RUN。使用者授權現階段模擬，正式SYS_HEIP_EDU_SYSTEM與建置SQL未提供；本退學slice實際只需SYS_HEIP_EDU_SYSTEM。真實key不可由source名稱猜測。

保存原raw／normalized13cells及hash／SIM資料庫／facts，在新container/DB以正式SQL重建。先比實際schema與ERD/DataModel/DataTable17欄，差異回schema gate釐清。reference及Universitykeys不同不改pipeline。

新run-dir安全連線Opendata/Ulist；target與SYS_SEQ在新驗收庫empty/0。以相同normalized檔、`student-studb-dropout-status import --file <normalized> --sheet '退學(全)' --year 113 --target json --output <artifact-dir>/write-plan.json` 及兩次mssql，保留三次outcome與before/afterledger、schema-probe `--dropout` 输出。僅在新驗收庫暫加拒絕ACTIVE=N的CHECK做failedbulk、finally移除，確認target/SEQ共同rollback；不在production做此故障注入。

以 `verify_studb_dropout_mssql_acceptance.py --source-decision src/cli/docs/student/report-migration/studb-dropout-status/source-facts.json --reference-mode real --source <原始> --normalized <samefile> --run-dir <artifact-dir> --server <isolated> --database <newdb> --ddl Docs/ERD/HEIP_114_PRODUCTION/tables/STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_DROP_UP_STUDENT.md --output <facts>` 重驗；SQLCMDPASSWORD由安全環境提供。預期633每run／1266兩run、八numeric保持source；lookupkeys依actualsnapshot，不沿用SIMDEG/UNI-假設。歧義lookup拒絕，缺degree保留runtimeempty但formalcoverage INCOMPLETE／exit2，不能誤簽PASS。

前後按source學位名稱比八數量／YEAR113與sourcegrain，reference代碼可變而numeric不可損失；fullparity/review後才把正式reference升格PASS。當前尚未執行正式SQL重播。
