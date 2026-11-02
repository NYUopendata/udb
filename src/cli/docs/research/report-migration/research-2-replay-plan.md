# 研2 真來源 replay 與 typed SQL 驗收方案

狀態：EXECUTED_PIPELINE_AND_TYPED_SQL_PASS_PARTIAL_NOT_CLI_DONE。實際结果見research-2-acceptance.md。這是 task orchestration，不新增長期工具或 unit test；既有長期 oracle/reader/研1 CLI不改。本文件不修改 manifest 已鎖的 contract。

## 已核前置與唯讀補證

Root 獨立重跑原 audit 所有 SELECT/source/schema assertions，container ID、operations五 SQL hash、manifest均相符；结果與原 `d6849b3d1c871c44b857a8be63168cee23b5b93267c6302ed5fa4207b4e7d056` receipt相同，核准唯讀gate，不等於import核准。

另追加實 DB `OBJECT_DEFINITION` 與已審 original view block 比較，僅CRLF/CR→LF和外圍空白正規化；未把CREATE改ALTER或更改SQL token。兩側canonical SHA同為 `9eedb7ad87c7215d471babc1a0d0327abd9ce79f459ccb50967e18fe70f2aecd`。

- 原receipt保留，補證為 `src/cli/.local/research-2-acceptance/bootstrap-readonly-audit-v2.json`，SHA `d629171eb9a46f85582ae4e4c807aff5d8114150d6bf721dbdc100ad3da98547`。
- audit.py補證版SHA `dc4f7fba1e97ae32019dc33ed259ecb6c1e30d37dfc4a53111ea12b81679e899`。

## 真來源 runner 候選

`src/cli/.local/research-2-acceptance/replay-task.py`，補強版SHA `0709cc0ccc7e003114701474c0a021aa85091ce017bae6eb7ec518b022cb8061`經root核准首次執行，attempt1在derived output第11欄尾端U+0020的expected header guard停止，未CLI/DB mutation，raw/view/SEQ仍0。失敗10個artifacts之保存manifest SHA `31c243019db8ccf26cc2445486e999b085727f543b4fdc5e547eb203a65fd870`，位於replay-attempt1/preserved-artifacts.json。

Root核准兩行最小修正：out_headers str.strip配合既有reader、output改replay-attempt2；來源及長期程式不改。新exact SHA `47e0974137d633d55c20e4088688f0c28f72d73d65d795621ed15371f828ba4e`獨立審查通過、985build hashes再次PASS後執行；session46948。新attempt存在即fail，不自動resume/reset。

Root已另獨立SELECT確認實庫view本文canonical SHA相符。此次依root補強六项：先存stdout/stderr、argv、UTC起訖及實exit才parse/assert（stdout/summary同樣redact已知secret）；failure精確exit2、success精確exit0，timeout保留輸出/完整after snapshot後停止；JSON與每成功輪完整七stage順序ReadSource/Validate/ApplyBusinessRules/ShapeTarget/PrepareWrite/Commit/ProjectResult。明設TZ=Asia/Taipei，逐列TRX_DATE須落程序UTC時窗±1秒precision。每次before/after落full raw、七張reference全欄、SYS_SEQ整表、view及其SHA；rollback完整before/after亦保存。SYS_SEQ writer實讀ISysSequenceService僅SET NOW_VALUE，故其他欄位要求全等正確。Normalizer也保存stdout/stderr、exit及UTC。

Fresh build採build skill collect→execute，target明示新CLI csproj之net10.0（analyzer保持本身target），`/t:Rebuild`、0 diagnostics。成功event `/tmp/research-2-fresh-build-execute3.json`；第一次framework CLI extra switch拒絕與第二次global TargetFramework錯推analyzer均保留失敗event/log，沒有改專案解決。完整重新build成功後產 `src/cli/.local/research-2-acceptance/fresh-build-lock.json`，SHA `6bfde9ec7ce70f882f202027c6d9fd8c8a48eb3377909624646d7062825944e5`：985個CLI輸出/依賴、net10 shared runtimes/host與src/tools/config檔hash，並記source commit `682a5b88608743be94a289a894983b19423120b9`、dirty清單與tracked diff SHA。runner啟動及每次CLI前重驗所有hash及commit；source dirty只是provenance，不假稱乾淨。僅hash與路徑，沒有存設定內容或credential。

每次CLI或SQL mutation前核對固定container ID `9aa82b9efd45b008ca1ac60fb76b0384d402503fa11a3421c19c0e26645a4f2a`、operations ID、manifest SHA及IsolatedSql endpoint設定；DB僅IPWEB_RESEARCH_DERIVED_20261003/127.0.0.1:14348。CLI環境顯式覆寫最高優先connection string，不依cwd猜連線，不印credential。

1. 先讀完整667列原始經費；沿既有research normalization schema、同16headers，只以本次local config將filename selector改為原檔完整名稱，來源路徑/hash仍原始，沒有裁切subset。所有normalized cell逐值比原始667，manifest source/output hash鎖定。
2. 既有研1CLI JSON模式，8004列完整15欄對獨立raw oracle；JSON前後 raw/SEQ/八表snapshot/view完全不變。十二歷史缺碼仍'-'（23來源列→276target），不造key。
3. 插入一筆單獨sentinel，然後同一667來源round1、round2無reset各append8004。每輪核完整舊rows未改、8004新rows15欄、12桶合計、SEQ增加8004、identity101+3n獨立於SEQ。教師/其他references逐輪固定不變。
4. 每輪原view完整15欄與pure oracle multiset比對；raw已先與原始XLSX完整比對。derived只驗112全部78校，按原始raw年度校碼集合，不以expected取子集；105–111缺教師依原view無列，不能聲稱歷史完成。
5. 112輸出8數值/識別欄逐值核對；第2輪金額乘2，平均從「乘2小計÷固定真教師分母」重新SQL等價round，不以第一次四捨五入平均乘2。3metadata欄保留原名冊ownership，四校名稱差異完整輸出；不縮74校，不把known mismatch寫成all-source PASS。
6. 真CHECK constraint使bulk在Commit失敗；核ReadSource→PrepareWrite成功、issue含專用constraint、完整raw/SEQ/八表/view皆回復before-state。finally只移除本次constraint，不reset；同來源retry再成功append8004，業務SEQ從失敗前重用、identity跳號可接受，第3輪平均重新計算。失敗途中保留attempt；任何不符即停供審，不自動補救重跑。
7. 最終receipt必標PARTIAL_NOT_CLI_DONE、formal NOT_RUN、歷史分母deferred、四校metadata未決。原檔hash再核。成功只是本profile pipeline/rollback驗證成功，不替使用者選校名版本。

## 33 案 typed SQL 程序（獨立待審，不混入 raw replay runner）

原33案來源 `tests/python/test_research_derived_acceptance.py` 已重新collect33。規劃session-local typed temporary relations，僅替換原view的8個表識別名稱到temp relation；原CTE/join/filter/group/CASE/CAST/ROUND本文不改。欄型、長度、decimal來已驗sys.columns，字串explicit DATABASE_DEFAULT；為characterize既有null/multiplicity案例，temp表允許NULL且不加實表PK，必明列這是query-boundary fixture而非可匯入實表資料。每case獨立connection/session，無dbo持久化改寫；執行前後固定user tables/snapshot/SEQ比對不變。

|原case group|數量|SQL對照與界限|
|---|---:|---|
|R01 12桶/跨單位來源|1|typed temp+原query，15欄full multiset|
|R02/R05 Air/缺teacher/Part/缺combo/0/負subtotal|6|保留valid control，不是空集合即pass|
|R03/R04 多teacher來源/ACTIVE/期別、DISTINCT、raw ACTIVE|3|各case原SQL15欄含multiplicity，另標原歷史註解沒有yearfilters|
|R06 四個decimal rounding|4|原query exactdecimal文字讀取，不float|
|R05 正subtotal零分母|1|實SQL error8134，不能以client exception算SQL一致|
|R07 Current/Merged/NULL/missing、duplicateMTL|5|原query15欄，NULL/duplicate採上述query-boundary fixture|
|R08 metadata差異/duplicate loss/order|3|reader取SQL15欄後在client對照；這三案本質比較器，不冒稱三種SQL商業規則|
|R09 六ASCII CI/trailing-space|6|DATABASE_DEFAULT型別實SQL，與pure輸出逐欄比對；非全面中文collation等價|
|R10 SUM(int) overflow|1|原query error8115|
|R10 decimal兩operand cast及result overflow|3|採原division/CAST scalar表達式；值超出raw decimal12域者不偽裝raw匯入，error8115|

合計33，每案需id/型別fixture/原SQLhash/actual rows或SQL error number/比較結果；完整日志與machine receipt，不只rowcount。已render的task runner為 `src/cli/.local/research-2-acceptance/typed-sql-task.py`，exact SHA `045e25865f59950d4b0ca4b188cba23d5d7a14e24ef3a30930389f2dadd2b4bb`；27query＋3scalar＋3client。原test fixture與assertion由收集器實際呼叫，不另改Technical synthetic token成Tech。33 SQL/render.json保留，render SHA `65f023a059708042b2481d55cc3340dc50dfb44c0af8b7793d7dbea1293a3360`；追加binding.json SHA `95d41d374dec4c7cb28ae271c5d9499583c4b0ac5bac23caaa46fdfffc0e018d`鎖oracle/schema/version，未覆寫SQL。timeout保留process/log；任何失敗finally保存persistent after及hash並assert不變，不重跑。Root已核准此exact runner，但須等replay terminal且成功、先回報root後才執行，不能並行污染before/after；若replay非預期失敗先停候審。
