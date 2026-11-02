# 研2 建庫與唯讀 gate

狀態：READONLY_BOOTSTRAP_PASS_ROOT_REVIEW_PENDING。Root 已核 attempt2 六 SQL、14契約/DDL來源 hash、162 mapping 與 SQL triples、5 combo updates，核准僅建立新庫及唯讀核查。未授權表冊 import 或故障注入。

成功建立 `udb-acceptance-research-derived-20261003`，`127.0.0.1:14348`，資料庫 `IPWEB_RESEARCH_DERIVED_20261003`。僅 operations 執行00/01/02/03/90，未04；manifest SHA仍 `9e35250276edc7fa222b795777b593c8d376b37ff3906fd54c193d394fe9bf88`。既有研1及其他containers未操作。

證據（皆相對repo）：

|產物|路徑|SHA256|
|---|---|---|
|operations receipt|src/cli/.local/udb-acceptance-research-derived-20261003/result.json|2688030c8ea8735370282d257e37d41bb04a83b200e3f0a4d0761e740e6c5d7e|
|獨立唯讀核查腳本|src/cli/.local/research-2-acceptance/bootstrap-readonly-audit.py|94f80cd994f478177700bd6790c3bb84093b75e206d41f8ef8ccaabbc9a51ae0|
|核查結果|src/cli/.local/research-2-acceptance/bootstrap-readonly-audit.json|d6849b3d1c871c44b857a8be63168cee23b5b93267c6302ed5fa4207b4e7d056|

腳本是本次 evidence orchestration，不放進長期 unit tests。SQL 僅 SELECT；設定由受保護本地檔讀取，不輸出密碼。可在repo root執行 `python3 src/cli/.local/research-2-acceptance/bootstrap-readonly-audit.py` 複驗。

核查結果：

- 實DB名稱正確、Chinese_Taiwan_Stroke_CI_AS/codepage950；guard驗明loopback14348及專屬設定。
- 全11 dbo表逐欄比對已審DDL的order/name/type/length/precision/scale/nullability/identity；唯一dbo identity為raw RPT_SEQ(101,3)。另完整15欄view投影型別及nullable比對，SUM為decimal38,0、平均decimal20,2。
- 原112 workbook重新hash核查，162校原校碼/校名/分類、MTL9欄完整逐值相同；SYS_B_UNIVERSITY其餘固定fixture欄位亦核對，clock按timestamp格式而非虛構原始值。
- 5 combo canonical ID各唯一、原中文DATA_NAME逐值不變；PUBLIC/PRIVATE、Reg/Rel/Tech皆存在。這不取代帶資料的consumer驗收。
- 從原raw112校碼集合選78校，重新從59742教師真資料獨立Counter聚合156組；教師表22欄逐值相同，Full16188、Part16177。兩舊教師表為空。
- raw與原view皆0列，snapshot及view空JSON reader可讀，尚未執行import。

核查初次腳本缺BIGINT型別及未排除sys.internal identity，先後在assert前停止；補齊本次觀察範圍後重跑成功，無SQL寫入，不修改DB來迎合核查。正式reference NOT_RUN、identity/collation仍offline fixture、四校名稱版本差異與105–111缺教師分母均保留。等待root複驗及下一步授權。
