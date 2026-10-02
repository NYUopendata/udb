# 正式 reference 到位後的重播流程

目前住宿驗收使用明示SIMCITY fixture；CITY正式代碼、GIVE_GEGREE學位reference及正式資料庫建置SQL尚未提供。使用者於2026-10-01授權模擬。學位fixture須在各STUDB slice reverse後建立，不假定住宿需要學位。

正式資料不經由mock runtime模式：既有QueryService只查DB，Seed七stage不需更動；模擬僅使用bootstrap原本 `--shared-contract` seed配置輸入。

1. 保存來源xlsx／normalized檔與source-facts雜湊、原模擬庫與acceptance-facts；另建新container/database。不要把模擬目標列直接搬入正式庫，也不要就地改key。
2. 使用提供的正式SQL建立reference/schema。先將實際schema和本批ERD/DataTable/Model 21欄比較；若型別或schema不符，停在schema gate釐清。僅代碼/主檔keys不同不改importer。
3. 設定新run-dir `appsettings.local.json` 的Opendata與Ulist連線。credentials透過環境變數，不提交或寫在命令列。SYS_SEQ與目標表於新的驗收庫起始為0/空，不重設production。
4. 同樣normalized檔執行 `student-stat-accommodation-status import --all-file <校8.normalized.xlsx> --freshman-file <校9.normalized.xlsx> --target json --output <run-dir>/write-plan.json`；再兩次mssql。保留三份outcome及before/after ledger。正常應329/329/658；JSON沒有DB副作用。
5. 用 `verify_stat_accommodation_mssql_acceptance.py --reference-mode real --source <原始.xlsx> --all-normalized <校8.normalized.xlsx> --freshman-normalized <校9.normalized.xlsx> --run-dir <artifact-dir> --server <isolated-server> --database <new-db> --ddl Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_ACCOMMODATION_STATUS.md --output <facts.json>`，SQLCMDPASSWORD由安全環境提供。artifact-dir需包含三次outcome、write-plan、ledger、schema-probe（`--accommodation`）輸出。oracle自新DB取county/university/master snapshot，拒絕歧義對照，逐列驗證actualkeys，不假定SIMCITY/UNI-/RPTMST1141。
6. 對照前後groupedTotals時county使用source縣市名稱對照而非ID；七數量、百分比與Grade及sourcegrain保持一致。只有reference keys依正式資料變更。真實對照與完整parity均PASS後，更新contract/checklist `realReferenceAcceptance=PASS`，經review再commit。

這是可重播的準備；正式SQL尚未提供，正式reference驗收目前NOT_RUN。若正式CITY未涵蓋來源名稱，依legacy保留empty並列缺項；不得因正式庫可連線就自動宣稱對照完整。
