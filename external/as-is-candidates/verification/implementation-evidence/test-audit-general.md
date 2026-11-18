# 一般測試盤點與精簡次序

本輪回應使用者「一般測試1839個我覺得數量太誇張，有問題」。來源基線為 `2f7b9e012f521818b744ea7e19c3ca339f7b61e3`，對照前輪實際 TRX 與目前測試宣告。這是 WI-10 新增 HTTP 前的測試品質盤點，沒有新增工作項目、修改業務規則或宣告驗收完成。

## 已確認的數字與限制

[機讀清冊](test-audit-general.json) 將全部 **1,839 個展開案例**對回 **517 個方法、38 個類別、38 個來源檔案**。每個方法都唯一定位到來源與行號，並保存來源雜湊。不同參數列各計一次執行；同一方法的參數列不是獨立業務功能，也不等於一條驗收條件。沒有以合併迴圈、改測試發現方式或改報表數字降低計數。

數量最多的三類是 InitialSchoolAssignmentTests（121）、CheckResponseReadTests（106）、ReportCheckReadTests（85）。單一快照完整性方法展開 41 案；這顯示參數矩陣是數量來源之一，尚不能單憑數字判定 41 案應刪除。清冊不將含 HTTP 與 Application 的混合類別硬算成單一層級。

本輪完成全部方法的**數量與來源盤點**，語意審查集中在共用授權、單筆檢核讀取／HTTP、總表、資源名稱與期程邊界。未宣稱已逐一審查 517 個方法、得到全套重複率或完成獨立複核。SQL 的 873 案另屬資料庫／程序整合證據，本清冊沒有將它們算進一般測試。

## 測試應負責的邊界

依 [BR 與流程](../review/02-requirements-and-flow.md)、[API 契約](../review/03-api-contract.md)、[資料驗收](../review/04-data-and-acceptance.md) 及各已實作契約保留責任：

| 邊界 | 保留的主要證明 | 依賴與限制 |
| --- | --- | --- |
| 共用規則／授權 | 精確角色、操作、範圍；日期邊界；名稱解析等完整等價類與邊界 | 使用規則本體；合成身分／指派不能代替正式來源 |
| Application | 全校分母、目前回報、核章門檻、前後驗權、失敗不寫入等用例規則 | Repository／外部來源可替身；替身成功不證明 SQL 正確 |
| HTTP | 路由與操作接合、輸入解析、狀態碼／錯誤、序列化、不洩漏資料、取消傳遞 | 真正測試 Host／Controller；每入口保留必要正反案例，不重跑所有底層角色矩陣 |
| SQL／程序整合 | 完整集合、交易與鎖、回滾、競爭、持久化重播／程序恢復 | 使用受控真實 SQL／程序；不是正式 IdentityServer、實際檔案或業務驗收 |
| 驗收 | BR／AC 對應的使用者成果與真實依賴 | 未取得正式來源、檔案／版面與獨立複核時保持 PARTIAL／NOT_RUN |

重疊不一定是重複：例如 Application 的完成狀態與 HTTP 的狀態字串／欄位省略，保護不同缺陷；取消的用例傳遞與 SQL 鎖／連線回收也必須分別證明。

## 已定位的精簡候選

方法、展開案例數與行號以機讀清冊為準。下列是具體後續處置，不代表本輪已刪除或已證明刪除後風險不增加。

| ID | 來源與目前問題 | 保留責任與處置 | 驗證／停止條件 |
| --- | --- | --- | --- |
| T01 | [ReportCheckApiTests](../../../../src/verification/tests/IP.Verification.Api.Tests/ReportCheckApiTests.cs) `Explicit_role_read_does_not_add_write_actions` 展開四個角色；[ReportCheckReadTests](../../../../src/verification/tests/IP.Verification.Api.Tests/ReportCheckReadTests.cs) `Existing_role_rules_allow_explicit_read_grants_without_granting_write` 已驗四角色的用例授權 | Application 四角色先保留。HTTP 已有學校成功回應，這個方法可改為一個非學校授權讀取且不增加寫入提示的代表案例；去掉其餘三個重複角色列 | 保留跨 HTTP 的非學校成功、allowedActions 不增加寫入、學校成功序列化。若角色造成不同 HTTP 資源或流程，不得合併 |
| T02 | 同一 HTTP 類別的 `Read_grant_required_before_storage_and_query_validation` 六種權限變體，與 Application 的 `Exact_read_scope_is_required_before_existence_lookup` 九變體及共用授權矩陣部分重疊 | HTTP 優先保留沒有授權、跨校兩種拒絕與非法 query 的優先序，確認路由範圍接合與拒絕先於查詢／資料讀取；其餘四種留在 Application 規則層 | 不刪未登入401、filter後撤權、資料讀取後撤權與已知不存在不洩漏。移除前核對保留下層案例真的覆蓋相同操作與條件 |
| T03 | [ReportCheckApiTests](../../../../src/verification/tests/IP.Verification.Api.Tests/ReportCheckApiTests.cs) 正向流程 `Source.Calls == 3`；[ReportCheckReadTests](../../../../src/verification/tests/IP.Verification.Api.Tests/ReportCheckReadTests.cs) 與[總表測試](../../../../src/verification/tests/IP.Verification.Api.Tests/VerificationSummaryReadTests.cs) `Access.Calls == 2` | 固定次數不是「讀取前後重新驗權」的充分證明。已有在讀取中撤權的案例應保留；將必要斷言改為拒絕／不洩漏的可觀察結果。移除無獨立契約的正向次數斷言 | **授權失敗時 Repo.Calls／Reads／Writes 為0必須保留**，它證明沒有越權讀寫。重播／批次「只寫一次」亦不可用此項理由移除 |
| T04 | ReportCheck HTTP 成功案例以 `EnumerateObject().Count()` 固定為8或9；總表成功案例先比完整 Name 又拆字串比固定片段 | 欄位總數無法精確指出洩漏欄位，也會擋住相容新增欄位；保留必要欄位型別／值、currentResponse省略及敏感欄位不輸出。完整Name相等後的固定片段比對可移除 | 先核對輸出契約是否明訂封閉欄位集合；若是封閉契約，應比較允許欄位集合而非只比數量，不自行放寬契約 |
| T05 | ReportCheck 完整性41變體、總表完整性19變體看起來同屬「資料不一致」 | **目前保留**。總表新增整校與逐列版本一致、完整分母、回報全文；單筆規則保護不同輸入邊界。後續只能對回相同拒絕原因、相同邊界且無新增保護的項目逐一合併 | 不按名稱或行數批次刪除，不將多種拒絕條件同時塞入一案以假裝覆蓋全部 |
| T06 | 多個入口各自測資源名稱、JSON／query錯誤 | 名稱解析的字元／長度完整矩陣集中在共用規則；HTTP仍保留實際路由、解碼、重複query、JSON未知欄位等傳輸差異 | 只有同一解析器、同一解碼時點才可去重；不同入口的body／query binding不可直接合併 |

T01／T02 可先形成一批具體精簡：預計減少七個 HTTP 參數列，並處理 T03／T04 在同一入口的斷言。**七不是全專案目標，也不是已刪除數量**；它是目前已定位且可逐項驗證的第一批。不能把1,839包成較少方法，卻維持相同重複行為而宣稱精簡。

## 明確保留的成果驗證

- BR12／BR15：全校10表完成9表，即使個人3表完成仍不能取得核章總表；撤回後舊總表失效。
- BR02／BR04：問題備註保留、資料版本改變後重新檢核及總表版本改變。
- BR16：批次部分成功保留、單筆資料與稽核原子性、重播不重寫。
- BR17：零適用、未開始、進行中與有效核章完成的區分。
- 權限：跨校／跨期／錯誤操作、未登入、讀取期間撤權不洩漏存在性。
- 真實 SQL：完整集合、同交易快照、競爭、取消與逾時釋放資源。

以上是保留風險，不是宣稱相關完整業務流程已驗收。尤其正式核章檔、上傳、第二階段及UI尚未全部交付。

## 下一批執行與回報方式

下一輪仍屬 WI-10 的測試品質修正，先完成 T01–T04 在單筆檢核讀取 HTTP 的精簡；更新候選到具體存續測試的對照，再接續 summary HTTP。不要一次刪除全專案授權矩陣。

每一項刪除／合併須記原案例、保留案例、共同契約、差異與未增加風險的理由；必要時用針對性錯誤注入確認保留測試仍會失敗。不能以精簡後綠燈本身證明覆蓋沒有下降。若發現尚無存續覆蓋，保留原測試並先修正缺口；不為湊數新增無意義案例。

後續進度以「本輪交付哪些能力、哪個業務情境驗過、正式接合／驗收還缺什麼」為主。執行案例數只留作回歸證據，不當成完成率、品質分數或功能數。這不變更既有M01–M20、BR／AC、WI順序及獨立複核門檻。

## 重現及本輪範圍

清冊來自上一輪 `/tmp/verification-wi10-0002-green/api.trx`，輸入雜湊與所有測試來源雜湊保存在 JSON；生成程式保存於[本輪證據](WI-10-0003.json)，重現時須使用相同TRX／來源，不能把不同版本的結果合併。本輪重跑一般 build/test核對原案例集合未變；SQL產品與測試來源未變，沿用前輪受控容器回歸，明確標示為沿用而非本輪重跑。

未修改任何測試或產品程式、未降低驗收門檻、未宣稱正式身分接合、獨立複核或業務驗收通過。
