# 研2 112年來源與隔離 SQL 驗收

> 本文為2026-10-03跨表衍生驗收的歷史證據。2026-10-05使用者已核准本次migration只驗各年度原件至raw匯入一致；教師分母與四校名稱差異不再是匯入阻礙。現行範圍見 [驗收修訂](research-2-import-scope-amendment.yaml)，新證據見 [逐年度驗收](research-2-annual-import-acceptance.md)。下列歷史狀態與原收據保留，不代表目前匯入判定。

狀態：ROOT_INDEPENDENT_REVIEW_PASS_PARTIAL；**PARTIAL_NOT_CLI_DONE**，來源metadata決策及最終SOP closeout尚未完成。正式 reference NOT_RUN。原view及既有研1 CLI未更改商業規則，沒有另建研2 importer。

Root獨立重讀667原檔/原112輸出與所有snapshot/process/hash：三輪全8004×15、既有raw/reference不變、78校×三輪8數值/識別及公私立/類別labels逐格相符，名稱差異每輪exact1042/1052/1084/1185。另不使用subject.compare_rows，直接以Decimal正規化＋Counter比typed25正常SQL輸出完整欄值及duplicates通過；5個實SQL錯誤及3client標示分開核對。

最新root獨立full Python回歸：320passed/4.14s，真runner0，event_id `4e1cde3a-caca-40bd-8022-24ad995aaf10`，`/tmp/research-2-root-post-replay-fullgreen-20261003/events/root/2026-10-03/events.jsonl`；git diff --check PASS。此不取代最終scope/stage/hooks/commit gate。

Root又完成本slice完整新CLI.NET regression：Unit1269＋Functional221＋Integration61＋Analyzer9＋Architecture37＝1597PASS，1formal-reference SKIP、0fail，runner exit0；event `20fbbd47-a73d-44ef-a412-2685f79099d8`，`/tmp/research-2-root-dotnet-regression-20261003/events/root/2026-10-03/events.jsonl`。SQL環境未設定，正式DB未連線。既有tests nullable/xUnit warnings保留，不將這次suite說成0warning；先前freshCLI build0warning是獨立證據。尚未fresh Roslyn及最終stage/hooks/commit，亦未重跑或修改已驗DB。

## 實際執行範圍

Root核准exact replay runner `47e0974137d633d55c20e4088688f0c28f72d73d65d795621ed15371f828ba4e`，獨立重驗985 build/runtime/source hashes後，session46948 exit0。只操作`udb-acceptance-research-derived-20261003`固定container ID `9aa82b9efd45b008ca1ac60fb76b0384d402503fa11a3421c19c0e26645a4f2a`、loopback14348、IPWEB_RESEARCH_DERIVED_20261003；沒有reset或其他DB連線。

原667列來源經既有normalizer完整保留16欄、原路徑/hash manifest、逐cell對照成功；全量每次形成8004筆raw（不是裁切112 subset）。12個歷史缺校碼維持'-'，沒有fixture假key補洞。僅112年真教師來源充足，衍生驗收全部78校；105–111未冒稱完成。

## JSON、雙輪與 rollback/retry

JSON8004筆15欄與原檔oracle一致，前後raw/完整SYS_SEQ/七張reference全欄/view不變。JSON及成功SQL匯入都核完整七stage順序；CLI exit0。每列TRX_DATE以Asia/Taipei換UTC、落實際process window±1秒。程序保存argv（無密碼）、stdout/stderr、UTC起訖與exit，明示secret redaction。

|輪次|raw列數前→後|SEQ_RPT前→後|新增列|
|---|---|---|---:|
|round1|1→8005|0→8004|8004|
|round2|8005→16009|8004→16008|8004|
|bulk失敗|16009→16009|16008→16008|0|
|retry|16009→24013|16008→24012|8004|

1筆sentinel為獨立technical fixture。每成功輪核8004新rows完整15欄、12桶合計、所有既有rows逐值未動及reference全欄不變；SYS_SEQ除NOW_VALUE預期增量以外整列不變。identity以101/3驗證，與業務SEQ分開。

真 `CK_RESEARCH2_ACCEPTANCE_ROLLBACK` 造成Commit bulk失敗，CLI精確exit2、前五stage成功且issue含constraint名稱；完整raw/SEQ/reference/view回復before-state。finally僅移除自己constraint，再retry成功，業務SEQ復用16008起算，identity因失敗產生gap允许，無reset。

每轮原view完整15欄multiset與已驗raw snapshot→pure oracle一致；112原輸出78校數值/識別8欄一致，subtotal/G/E/O按重複次數增加、教師分母固定。第2/3輪平均重算aggregate subtotal÷原教師數再round，沒有乘第一次rounded平均。3metadata欄中類別/設立別一致，四校名稱版本差異原樣保存；未縮小成74校或反填expected名稱。

Replay證據目錄：`src/cli/.local/research-2-acceptance/replay-attempt2/`。

- `receipt.json` SHA `2a09cbda77a77121cf2336939a9ff0d708e9b7c1d3c7737c2a7af9ca9e1af2a6`。
- `*.process.json` / `*.stdout.log` / `*.stderr.log`：JSON、兩round、bulkfailure、retry實際診斷。
- `*.snapshot.json` / `*.snapshot-hash.json`：各步before/after完整raw、SYS_SEQ、七reference、view。
- `round-1/round-2/rollback-retry.rows.json` 與 `.view.json`、`.metadata-differences.json`：逐值結果。

前次attempt1只在output header尾空格guard停止，未CLI/SQL mutation；原產物hash/processfailure/traceback保留，詳見replay-plan，不把失敗刪掉。

## 33案 typed SQL characterization

Root核准exact typed runner `045e25865f59950d4b0ca4b188cba23d5d7a14e24ef3a30930389f2dadd2b4bb`，在replay terminal且資料穩定後才執行，session31999 exit0：27原query＋3scalar＋3client共33案通過。query只將八表識別名稱替換成session temp table，業務表達式保留；欄型來實schema/Chinese_Taiwan_Stroke_CI_AS，temp允許NULL且不設PK是已揭露query-boundary fixture，不宣稱可匯入正式schema。Technical synthetic token未偷換為來源Tech。

正subtotal/零分母真SQL8134一案；SUM(int)及三scalar cast/result overflow真SQL8115四案。各案實exit/stdout/stderr/SQL hash與錯誤號保留，不把任意SQL error判PASS；其餘25 SQL成功。3個比較器案例明列CLIENT_COMPARATOR_PASS_NOT_SQL_RULE。

證據目錄：`src/cli/.local/research-2-acceptance/typed-sql-attempt1/`。

|產物|SHA256|
|---|---|
|receipt.json|655a2ba4c9f433938ea3a9bfbf86c6bf58da085b3ab87decc5f4f5d5ebb341f6|
|persistent-check.json|1a3ef01fa0027afab2ac4ff9c5771186dec99aec0b419e3594f621263627cfa8|
|before.json及after.json（相同）|4aceb3c1bdd347082f232ecdb15ea5c4a0480038b0e8656cb883b8f71ba90d53|

完整八表+SYS_SEQ前後位元hash相同；沒有dbo mutation。33案是已界定ASCII CI/尾空格與數值域characterization，不宣称所有中文collation/SUM decimal38溢位/SQL錯誤優先序全面等價。

## 尚待決定，不以測試通過代替

- 112/78校中1042、1052、1084、1185的研2輸出名称與單一112獨立名冊不同，詳source-coverage完整字串表。需取得相同metadata時點的獨立權威名冊，或由使用者明確決定本profile採112名冊名稱基準；不能自行採較新名稱或刪除四校。
- 105–111真教師分母缺失；全667 raw可驗持久化不代表歷史derived已驗。
- IDENTITY(101,3)、UT-key、Current及中文collation為離線profile假設；正式reference仍NOT_RUN。
- 本次尚未commit/push；研2不能標CLI_DONE，研3亦尚未開始。
