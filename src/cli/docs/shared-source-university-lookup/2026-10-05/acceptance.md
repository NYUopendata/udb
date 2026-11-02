# 共用來源學校查詢3.0驗證

使用者核准「其他CLI也一併調整」，root review範圍：只取消匯入端SBRD CURRENT资格，保留master ACTIVE／IS_OLD、原four-character匹配、DISTINCT key/name候選、ambiguity拒絕與各表原missing策略。校務評鑑／研5exact-ID SQL不變，原Excel未修改，正式DB未連線。

契約：[shared-university-lookup.contract.yaml](../../contracts/shared-university-lookup.contract.yaml)；業務與BDD：[narrative](../../contracts/narratives/shared-source-university-lookup.md)。39個已提交入口＋既有dirty AcademicExchange自然受共用服務影響，不把後者混入本批完成範圍。

## RED與GREEN

- 原baseline .NET8、Python7 PASS。
- 改期望、未改runtime時：`.NET1FAIL/7PASS`（SQL仍依賴SBRD）、`Python3FAIL/5PASS`（無狀態／不同狀態來源被排除）；`/tmp/source-university-red-dotnet.log`、`/tmp/source-university-red-python.log`。
- 會計oracle原本只看key忽略name，補同key不同name候選RED：2FAIL/1PASS，`/tmp/source-university-oracle-tuple-red.log`。已對齊runtime key/name DISTINCT候選，無效格式仍拒絕。
- 完整.NET **1727 PASS／0SKIP**，含unit1269、functional221、integration62、analyzer9、architecture37、研4 38、研5 45、既有dirty AcademicExchange46。`/tmp/source-university-full-dotnet.log`。既有nullable／xUnit warnings保留。
- 完整Python **360 PASS**，`/tmp/source-university-full-python-final2.log`。學校snapshot只讀master；四學生verifier、共用會計map、研1／研4長期schema gate同步。舊檔名current_university.py僅保留路徑相容，active API為select_source_universities／snapshot_source_universities。

0SKIP是lookup測試使用本次模擬隔離庫，不是正式環境驗收通過。本次没有重放所有報表Excel，不能將共享lookup測試說成所有CLI完整source-to-DB驗收。

## 隔離SQL

全新 `udb-acceptance-source-lookup-20261005`，端點 `127.0.0.1,14356`，庫 `IPWEB_SOURCE_LOOKUP_20261005`。共享renderer需一target，故附ERD現金流空表作baseline readiness；未向報表表寫入。沒有套identity overlay。主檔1筆UT-0007及state1筆均為明示fixture，非正式參照。

原始bundle第一輪因缺target被renderer拒絕（建庫前），加明示空target後成功，未reset任何資料库。`core/operations/import-acceptance-db/run.py` 套用審查bundle成功，驗證PASS；`/tmp/source-lookup-bootstrap.json`，本地bundle `src/cli/.local/source-lookup-bundle-20261005/`。

長期 `CurrentUniversityLookupSqlTests` 經顯式 `IPWEB_SOURCE_UNIVERSITY_TEST_CONNECTION` 消費新fixture；保留原historical-formal入口但不啟用。嚴格限定兩種已知loopback/database-prefix，測試在交易內：

1. 同碼new與old master選new。
2. Current、Closed、Reorganized＋successor group、無state均選來源key，不改映射。
3. inactive／old-only無結果、IS_OLD null合法；兩有效候選拒絕，resolver維持原錯誤。
4. master短碼91、來源0091匹配；exact-ID91成功／0091不匹配，原差異保留。
5. 英數1R03成功、SQL注入字串不匹配。
6. finally rollback，確認TEST主檔及state無殘留；庫保留master1／state1／target0／SEQ0。

完整DDL由既有ERD與bootstrap提供，只有lookup行為聲稱驗證；今日正式metadata／reference與歷史全workbook replay **NOT_VERIFIED／NOT_RUN**。

## 架構審查

核准預期：只改查詢predicate與誤導常數名稱，IUniversityQueryService兩方法、DTO、resolver、pipeline types／接線全部不變。

fresh Roslyn `/tmp/source-university-roslyn.json` 對照既有 `/tmp/research5-filled-roslyn.json`，移除source file/line座標後以完整多重集合比對：1829 types、4930 methods、17838 calls、294 stageBindings，四類各0新增／0移除，semantic diagnostics 0。SQL字串內部差異由SQL/BDD測試驗證，不誤稱Roslyn解析SQL。既有Expected圖未覆蓋，constant rename未改圖表示的節點或邊。

## 歷史影響觀察

10/2正式snapshot唯讀重算：CURRENT政策149候選→來源政策168候選；新增1058、1066、1067、1068、1077、1081、1148、1159、1188、1195、1R04、M001、M002、M003、M009、M066、M104、M108、M209。這只是歷史快照差異，不能說今日正式19校或既有報表一定新增多少資料。

## 保留界線

未修改各表missing／numeric／mapping／writer；沒有新executor、策略字典或kernal變更。研2／研3／AcademicExchange既有dirty完整保留。上述驗收結束時間點尚未stage、commit或push；後續使用者授權提交之快照證據見 [commit-closeout](commit-closeout.md)。
