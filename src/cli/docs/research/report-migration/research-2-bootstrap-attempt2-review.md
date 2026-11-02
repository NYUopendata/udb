# 研2 bootstrap attempt2 審查包

狀態：ROOT_SQL_REVIEW_PENDING；未建 DB、未執行 SQL。attempt1 目錄與 hash 完整保留，見 research-2-bootstrap-review.md。R16 十二案及 school-code 一案 RED 均獨立核准後填充；完整 Python **320 passed**，`/tmp/research-2-school-code-fullgreen.log`。此為工具 green，不是 consumer/SQL 驗收。

目錄：`src/cli/.local/research-2-acceptance/bootstrap-attempt2`。DB/container/endpoint 仍為 IPWEB_RESEARCH_DERIVED_20261003 / udb-acceptance-research-derived-20261003 / 127.0.0.1:14348；沒有建立或 reset。

首次 append 因宗教校碼 guard 在 write 前停止，六檔 base SHA 仍全等 manifest、無 derivedExtension。核准角色分離後，重跑既有 renderer **只為刷新契約 hash 綁定**（包含新 guard 規範及核准紀錄），並非偷偷修改原證據；base refresh receipt `/tmp/research-2-attempt2-base-refresh.json`。本次綁定 contract SHA `94075d1c750ef1aa205dd2d5c2311a45e3f6e55d734be42e6316bad40ee65d42`。

|產物|SHA256|
|---|---|
|00-create-database.sql|5513daa27bbeb9c488cd244050aae0b96033dc3dfe20c7f7603afd20190ea15d|
|01-shared-reference-schema.sql|756706544d853e6f9dedfb14303d27137437b0771163a8cbfc824d49492727f2|
|02-slice-target-schema.sql|debd81a553f52a312dc31354cb07c5a021dd229f6ef62e0c5bbbeb00a955d10e|
|03-reference-seed.sql|ce61ba6889aacd124e497c6d4b9bdde0861577371027994cfc64c705dba40efe|
|04-reset-target-tables.sql|f40d55ddbc6c03174f161f95573d8921f984e0ce94cfdebd8c1451a3c357c746|
|90-verify-bootstrap.sql|61b26f18edafd0d7b50d5a87e5ec3df8eb6413f26a5ece442eb90d1379f09073|
|bootstrap-summary.json|9e35250276edc7fa222b795777b593c8d376b37ff3906fd54c193d394fe9bf88|

六 SQL SHA 實核全符合 manifest。相對 attempt1，只有03內容及manifest改變；其餘五 SQL 位元相同。完整三teacher ERD及原view SQL未改。manifest保存162校原名稱/分類labels和canonical ID mapping，只有既有5筆 COMBO.DATA_ID更新，無 COMBO INSERT；SYS_B_UNIVERSITY/MTL按校碼各須恰好一筆，否則 transaction throw。中文名稱與 DATA_NAME 完全不更新。宗教1R02–1R09保持字面；來源沒有 Air。

原檔重新 SHA 檢查讀取：667 raw、112年78校集合、59742 teacher→156 Full/Part groups、162 school list→162 mappings。未从 expected 輸出選樣或填校名。教師16188/16177、單一112名冊及四校名稱差異保持。

建庫後、import前還須獨立實 DB gate：identity/schema完整15欄/中文collation、162校與MTL全欄、156教師完整fixture、COMBO canonical ID各唯一且原中文DATA_NAME未變。90現有count檢查不取代此gate；CI/decimal特例及兩輪/rollback尚未執行。正式 reference NOT_RUN、105–111教師缺資料、4校metadata mismatch仍未完成。待 root 六 SQL＋manifest 審核後才可run。
