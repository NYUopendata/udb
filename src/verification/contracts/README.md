# 第一階段查詢契約候選

[OpenAPI](first-stage-read.openapi.json) 將既有 [API 提案](../../../external/as-is-candidates/verification/review/03-api-contract.md) 的四個讀取操作展開成 OpenAPI 3.0.3；依 [AIP-122](https://google.aip.dev/122)、[AIP-158](https://google.aip.dev/158) 及 [OpenAPI 3.0.3](https://spec.openapis.org/oas/v3.0.3.html)，查閱日 2026-11-18。版本 0.5.0 是候選文件版本，路徑版本為 v1。本文件尚未完成業務／架構／QA 審查或 L4/L5 promotion。WI-07-0015 已接合 [GetSchoolVerification](school-progress-http.md)；WI-07-0020 已接合 [ListSchoolVerifications](school-progress-list-http.md)；WI-07-0026 已接合 [GetReportCheck](report-check-http.md)，WI-07-0029 已接合 [ListReportChecks](report-check-list-http.md)；四個讀取入口均為隔離驗證 candidate，正式接合尚待完成。

## L4 輸入、處理及輸出

| 操作 | 輸入及輸出 | 範圍 |
|---|---|---|
| ListSchoolVerifications | 期別 parent、分頁／查詢條件 → schoolVerifications、nextPageToken | 所有有權查看的適用學校，包含未開始者 |
| GetSchoolVerification | 學校期別 name → SchoolVerification | 與清單相同的計數口徑 |
| ListReportChecks | 學校期別 parent、分頁／查詢條件 → reportChecks、nextPageToken | 該學校第一階段適用項目 |
| GetReportCheck | 表冊檢核 name → ReportCheck | 與清單相同的單筆資源 |

先驗證 IdentityServer token 及有效 session，再驗證能力與期別／學校／表冊範圍，才查詢存在性及資料。未驗證回401、無資源權限回403；Get依各自資源的已知不存在規則回404，GetReportCheck亦包含已知不在目前適用集合的情況；表冊List僅在已知學校期別實體不存在時回404。List缺完整名單／目前集合仍為未知，回503。每頁重新驗權，不能信任上一頁的成功或用戶傳入的 school。學校只見授權學校，其他三種角色依既有能力與指派映射；不是有角色名稱即可看全部學校。

SchoolVerification 是第一階段投影。Second 由作業小組執行，須使用另一個 internalChecks 契約，不能把第一階段路由當作 Second 入口。管理者亦不藉讀取權取得代理填報權。

## L5 傳輸及資源識別

- name 不含主機、前導斜線或 v1；路由含 `/v1/`。parent/name 的期別、學校與檢核範圍必須完全一致。
- 本輪選用小寫 ASCII 字母、數字及內部連字號，長度1–63，首尾為字母或數字，作為新資源 ID 的技術綁定。舊鍵由後續 adapter 映射；不修改舊資料或將舊鍵直接正規化。仍須審查映射唯一性。
- `VerificationResourceName` 只解析 name：不解碼、不修剪、不改大小寫；成功只代表結構合法，不能據此授權。四個讀取入口均已接入 route 與授權驗證；表冊 List 要求同校同期集合能力及個別讀權交集。
- pageSize 缺省或0由伺服器預設；負值400；超上限截斷。50／200仍是提案，未作為 schema default/maximum 或執行常數。pageToken 不公開內部結構；parent、filter、orderBy、權限範圍改變須拒絕，pageSize可變。
- 空集合不等於最後一頁；本候選入口皆回 nextPageToken，空字串代表結束。無效／過期 token 回400，不能靜默重回第一頁。校級List每頁重讀一致當前集合，名單變更拒絕cursor；正式時效數值仍待核定。
- 錯誤外層 error.code 為HTTP碼，status為canonical名稱；details至少包含 ErrorInfo 及 zh-TW LocalizedMessage。不得回傳敏感輸入、token、SQL或例外內容。OpenAPI details目前保留擴充物件，尚不是每種detail的完整型別契約。
- totalCount、completedCount、pendingCount須取相同適用集合；共享完成不能因不同填表人重複計數。第一階段全部檢核但未完成有效核章仍黃色；只有滿足有效核章才綠色。正分母且完成0為紅色。零適用採 NOT_REQUIRED／NOT_APPLICABLE，資料異常回安全 503，不以三色掩蓋；詳見校級 Get 契約。

## 尚未升格的部分

校級 Get 已明確定義 signatureState、freshness 與零適用傳輸；校級List已定義filter/orderBy白名單及逐頁一致讀取；表冊 state 已限定 PENDING／COMPLETED／RECHECK_REQUIRED，currentResponse 為目前有效歷史的 canonical 參照，表冊 List 的排序、篩選與分頁已接合；正式目錄、延遲門檻及業務／架構審查仍待完成，擴充物件不表示允許任意值。所有欄位為讀取輸出，沒有開放CRUD。OpenAPI僅證明可解析與結構合法；待上述契約補齊、獨立複核及HTTP驗收後才升格。

## 可重現檢查

從 repository 根目錄建立隔離 Python 環境，安裝 `src/verification/tools/requirements-contract.txt` 後執行 `python src/verification/tools/validate_contract.py`。使用 openapi-spec-validator 0.7.2 驗證文件；不是自己寫規則冒充完整 OpenAPI 驗證。

.NET 建置與測試沿用上層 README。ResourceNameTests 的合法／非法字串由 AIP 及本文件的範圍直接列舉，沒有以受測 parser 產生預期值。解析測試不涵蓋JWT、路由URL解碼、資料庫或HTTP授權。

## 初始完整集合操作

[InitializeSchoolVerifications](initial-school-assignment-http.md) 與[獨立OpenAPI](initial-school-assignment.openapi.json)提供一次整期初始化；使用伺服器來源與期別管理能力，不開放用戶填寫名單、完成或解鎖。初始化與四個讀取入口分別驗證；初始化成功不代表正式來源、後續回報／核章或業務驗收已完成。
