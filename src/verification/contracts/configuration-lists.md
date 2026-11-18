# 期程與表冊設定清單候選

WI-07-0010 完成 Application 用例、共同授權判斷與隔離 SQL 讀取。**尚無 List HTTP 路由、DI 設定或清單 OpenAPI**；既有 Create/Get/Close 入口不變。依據為[API 契約](../../../external/as-is-candidates/verification/review/03-api-contract.md)，正式來源、業務驗收及獨立複核仍為 NOT_RUN。

## 集合權限與可讀資料

操作者必須具有該期精確的 List 能力。服務以一次目前授權快照判斷集合能力，再由同一快照取得各筆精確 Read 能力；List 不推導任何逐筆讀權，也不接受父路徑繼承。只有 List 沒有 Read 時成功回空集合。無 List、停用帳號、操作者不符或權限撤銷均拒絕；授權來源不可用與拒絕分開表示。

表冊設定沿用管理角色邊界；學校不得列出設定。階段清單允許具有精確能力且具唯一合法學校身分的學校，但其可讀階段僅 first；作業小組等非學校角色仍須逐筆授權。跨期、其他資源種類、無效角色及非有效指派不列入。這是個人的設定可讀範圍，**不是全校應檢核集合或進度分母**。

[Google AIP-132](https://google.aip.dev/132) 的標準 List 原則期望成功呼叫者看見同一集合；目前本地契約另要求依個人讀權過濾，因此此候選明列差異，不宣稱完全符合 AIP 或由指引推導額外授權。沒有另行新增 Search 業務能力。

## 分頁、篩選與排序

呼叫者提供 parent、pageSize、pageToken、filter、orderBy。負 pageSize 無效；0 使用明確注入的預設值，超過最大值時縮至最大值。預設值、最大值及 token 壽命都必須明確提供，尚未指定正式部署值；測試採用的 2/3 或 50/200 與五分鐘不是業務裁定。

| 集合 | filter 子集 | orderBy 子集及預設 |
|---|---|---|
| stages | 僅空白／空字串 | name（預設）、name desc |
| reportConfigs | section = "first" 或 "second"；state = "OPEN" 或 "CLOSED"；兩欄可用大寫 AND 連接 | displayOrder,name（預設）、displayOrder desc,name、name、name desc；displayOrder 與 displayOrder desc 可省略隱含的 name |

不接受重複篩選欄位、未知欄位、未知值、OR 或任意運算式。filter 上限 256 字元，orderBy 上限 64 字元；這些是候選解析器界線。displayOrder 未知值不補造，升降序皆置尾；同值以 name 升序決定順序。name 使用 ordinal 比較。

依 [AIP-158](https://google.aip.dev/158) 使用不透明的 nextPageToken；末頁回空字串。token 以 AES-256-GCM 加密及驗證完整性，綁定操作者、集合、期別、正規化篩選／排序與目前有效可讀名稱集合，包含續頁位置與到期時間。pageSize 可以在續頁時調整。每頁重新驗權；權限範圍變動、跨人／跨期／跨集合／改查詢、到期或竄改均拒絕舊 token；集合能力撤銷直接拒絕存取。token 本身不授予權限。

部署必須提供共同 256-bit 金鑰，程式沒有內建金鑰。金鑰持久保存、輪替與頁面設定的正式配置仍待 HTTP/DI 接合；不得把測試隨機金鑰用作正式環境策略。以上官方指引查閱於 2026-11-18。

## 讀取一致性與限制

SQL Repository 先驗證 parent 及完整可讀名稱，僅以參數化 JSON 名稱集合查詢該期固定表；不拼接使用者 SQL，不讀取未授權設定。空範圍不連資料庫。每頁在 Serializable 唯讀交易讀取當前可讀設定，再由 Application 篩選、排序及選頁；沒有寫入、核章或稽核異動。

此版本每頁讀入全部已授權設定，尚未量測正式規模效能。單頁 SQL 一致性不代表授權服務與 SQL 之間存在分散式交易，也不代表跨頁固定快照。頁間資料或排序欄位變動時，續頁依最後位置查目前資料，可能移動、略過或再次出現項目；不能用逐頁相加計算全校分母或保證完整匯出。

## 驗證範圍

35 項用例先以未實作形成有效 RED，再驗證集合權限、跨期隔離、排序、篩選、大小、續頁及失效。另加入 7 項真實 codec 測試與 6 項隔離 SQL 案例；後兩組沒有個別 RED。完整回歸結果與逐案證據見 [WI-07-0010](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0010.json)。

SQL 測試使用專用容器的合成設定與權限來源，驗證精確讀取、唯讀前後資料及稽核不變、實際加密 token 與權限變更；不代表清單產品 HTTP、正式 IdentityServer 或正式授權來源已驗收。schema 維持 v4。
