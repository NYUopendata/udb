# WI-07 設定查詢與版本取得

提供 `GET /v1/verificationPeriods/{period}/reportConfigs/{config}`（GetReportConfig），回傳指定設定本身，無body、無success包裝。依[Google AIP-131](https://google.aip.dev/131)採Get資源讀取，依[AIP-154](https://google.aip.dev/154)提供opaque etag供後續Close使用；官方文件查閱日2026-11-18。HTTP的兩段route變數合成單一canonical name；不是已生成proto或完整AIP lint聲明。

沿用JWT/session管線、精確資源parser及目前帳號／指派查詢。新增ReadReportConfig能力，必須獨立授權；只有Close能力不能Get，只有讀權也不能Close。此入口是設定管理讀取，School分類不放行；其餘分類也不從角色自動給權。HTTP filter與Application各驗當前權限，撤權後不查業務存在性。無權403，授權後查無404，來源未設定503，未預期錯誤安全500；皆no-store。正式權限來源仍未接合。

回傳name、report、section、state、etag。schema v2的OPEN設定沒有保存建立／更新時間，因此未知updateTime省略，不以當下時間或0001年造值；CLOSED的updateTime取實際Close UTC時間，與Close回應相同。WI-07-0005的schema v3新增建立metadata：新建列回displayOrder、createTime，OPEN的updateTime取createTime；既有未知列仍省略。目錄完整資訊仍待接合；report仍是持久化新ID的候選參照。這是目前可實作的資源子集，不聲稱完整03規格均已交付。

Get是單次Repository讀取，不更新rowversion、歷史、核章、AuditEvent或IdempotencyRecord。後續Close必須攜帶取回的etag並重新驗權／版本；讀取不預約操作權，不承諾與之後命令間沒有並行異動。Get回目前狀態；Close冪等重送回原保存結果，兩種語意不同。

## 驗證界線

新增HTTP測試先記18案缺路由RED、2案既有安全行為PASS，再驗證兩階段OPEN／CLOSED、缺權與跨期、只讀／只Close分離、來源故障、查無、撤權、無token與安全錯誤；另補直接Application呼叫的拒絕測試。SQL測試從實際Get取得版本再Close並重新Get，比對前後資源及未變學校事實；另驗拒絕與查無零寫入。測試使用真實MVC與隔離SQL，但JWT、session與grant為合成替身。

[OpenAPI](report-config-close.openapi.json)與[Close入口](close-api.md)共用資源。作業中適用集合調整的[使用者裁定](../../../external/as-is-candidates/verification/review/decisions-applicability-changes.md)已回填，未在本輪實作集合寫入、解鎖或核章。正式Identity／目錄、完整設定Create／List、即時進度及獨立複核仍待完成。
