# 單筆檢核 HTTP 測試精簡與存續覆蓋

本輪為 WI-10-0004，依[前輪盤點 T01–T04](test-audit-general.md)處理單筆檢核讀取 HTTP。起始提交 `6d02224a9bdf14a069aa28244d636c6a886a1185`。只變更 [ReportCheckApiTests](../../../../src/verification/tests/IP.Verification.Api.Tests/ReportCheckApiTests.cs)，產品程式、Application／共用授權矩陣與 SQL 測試在提交中保持原樣。

## 原案例到存續證明

以下引用的 Application 方法均位於 [ReportCheckReadTests](../../../../src/verification/tests/IP.Verification.Api.Tests/ReportCheckReadTests.cs)，原參數與斷言已核對，不以方法名稱相似替代內容審查。共同契約為[授權與目前回報讀取](../../../../src/verification/contracts/report-check-read.md)及[資源授權規則](../review/03-api-contract.md)。

| 原 HTTP 變體／斷言 | 存續證明 | 本輪處理與範圍差異 |
| --- | --- | --- |
| `school-only` | `Exact_read_scope_is_required_before_existence_lookup("school-progress-only")`：只有校級進度讀權，不能讀單筆表冊；拒絕且不讀Repository | 移除重複HTTP列。HTTP保留沒有授權與跨校代表，另驗錯誤操作接合會被既有成功案例抓到 |
| `respond-only` | 上述 Application 方法的 `respond-only`：完成檢核能力不能替代讀取能力 | 移除重複HTTP列；精確操作規則矩陣仍在 |
| `other-period` | 上述 Application 方法的 `wrong-period`：其他期別的精確指派不能使用 | 移除重複HTTP列；HTTP跨校代表保留路由範圍接合，未聲稱跨校等於跨期規則 |
| `inactive` | 上述 Application 方法的 `inactive-grant`：停用指派拒絕且不讀Repository | 移除重複HTTP列；未刪停用帳號或停用指派的Application案例 |
| 四角色 `Explicit_role_read_does_not_add_write_actions` | `Existing_role_rules_allow_explicit_read_grants_without_granting_write` 四角色保留；HTTP學校成功在三種回報狀態案例保留 | 改為一個 `Explicit_non_school_read_does_not_add_write_actions`，使用資料提供者的精確讀權，驗證HTTP成功但只輸出讀取提示；淨減三列 |
| 成功／撤權時 `Source.Calls == 3` | HTTP在資料讀取完成後撤權，對原本存在與不存在兩種資料都必須回403；另保留filter之後撤權且不查資料 | 移除正向固定次數，不要求授權來源的內部呼叫次數；透過真正撤權結果證明拒絕，不以呼叫次數推論授權時點 |
| 成功讀取一次、取消後累計讀取兩次 | 路由 name 送到正確Repository；取消案例等待實際進入及結束訊號，再驗同一client成功讀取 | 移除讀取次數，保留取消傳遞／完成及重用能力。沒有刪除越權情境的零讀取斷言 |
| 成功JSON欄位總數固定8／9 | 所有必要欄位值與型別、三種狀態、目前回報參照出現／省略、非學校不增加寫入提示 | 移除總數；明確禁止根層 `actor`、`actorIssuer`、`actorSubject`、`legacyUserKey`、`schoolIds`、`grants`。不是對所有未來欄位或任意巢狀資料的安全證明 |

目前 [ReportCheck OpenAPI](../../../../src/verification/contracts/first-stage-read.openapi.json) 未指定 `additionalProperties: false`，不以固定欄位數自行建立封閉輸出契約。沒有改動 API 契約，也沒有新增對外欄位。原先每個必要欄位的取值／型別斷言保留；若未來引入含敏感資料的新結構，仍需針對該資料邊界增加有意義的斷言。

本輪一般案例淨減七列，HTTP群組從32列到25列；沒有改成迴圈包裝多個原案例，也沒有Skip或刪除測試發現設定。舊四角色方法改名為單一非學校案例，因此TRX名稱集合是八個舊名稱移除、一個新名稱加入，不能把它誤報為新增功能測試。

## 針對性錯誤注入

在工作目錄逐次暫時修改指定產品來源，其他來源保持原樣；每次重新建置指定測試，確認以斷言失敗辨識錯誤，然後於finally還原原始bytes。備份、SHA與實際命令／結果保存在[本輪證據](WI-10-0004.json)。這些錯誤不進入提交，最後必須還原建置並重新回歸。

| 錯誤注入 | 必須抓到的存續HTTP案例 | 判準 |
| --- | --- | --- |
| 忽略指派的精確resource name | `Read_grant_required_before_storage_and_query_validation` 的跨校列 | 不能讓跨校指派通過授權並進到非法query的400；正常結果必須是403且零資料讀取 |
| Get路由誤綁Respond操作 | `Get_returns_resource_itself_and_only_valid_history_reference` | 只有讀權的合法學校請求應成功；錯綁操作造成403必須被抓到 |
| 略過資料讀取後驗權 | `Revocation_after_lookup_hides_success_and_absence` | 存在／不存在兩種資料都不得在撤權後回200／404洩漏結果 |
| 讀取DTO誤加完成檢核操作提示 | `Explicit_non_school_read_does_not_add_write_actions` | 精確讀取授權不得使HTTP回應宣告寫入操作 |
| DTO暴露LegacyUserKey | 三種狀態的成功讀取案例 | 明確的敏感欄位斷言必須失敗，不靠JSON總欄位數碰巧抓到 |

五種錯誤皆須實際被辨識，編譯錯誤、測試未執行或環境失敗不算成功辨識。這是針對本次精簡風險的證據，不能推論全專案具完整變異測試覆蓋。

## 保留與後續

未登入401、非法名稱、query覆寫／重複、filter之後撤權、讀取之後撤權、存在性保護、依賴不可用、未設定服務、取消傳遞、Int64序列化、目前回報狀態與零越權讀取皆保留。Application四角色／九種權限情境及快照完整性矩陣不變；真實SQL交易與恢復測試不變。

原盤點是基線快照，保留原始1,839數字與來源雜湊，不覆寫成精簡後數字。本輪TRX差異與存續方法在證據中追蹤。其他入口的T03/T04以及T05/T06沒有藉本輪宣稱處理完成。

接著回到WI-10 summary HTTP。新增入口採此責任分工：保留用例獨有規則與必要HTTP接合，避免複製全部底層矩陣；測試數量僅作回歸紀錄。正式IdentityServer、核章產檔、業務驗收與獨立複核仍未完成。
