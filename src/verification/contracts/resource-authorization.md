# 操作者、能力與資源授權

WI-05-0002 實作 [BR01／09／13／14](../../../external/as-is-candidates/verification/review/02-requirements-and-flow.md) 及[授權來源查證](../../../external/as-is-candidates/verification/interfaces/authorization-mapping.md)中已確認的責任界線。這是可執行的判斷與HTTP攔截；正式權限adapter、真實授權案例及獨立複核尚未完成。

## 分層與可信輸入

- API 先完成上一輪的JWT及session驗證，再由 `VerificationAccessAttribute` 取驗證後的issuer、sub、user_key，建立 `VerificationActor`。不採用body、query、header自填actor、school、role或name顯示名稱。
- Application 的 `ResourceAuthorizer` 不依賴HTTP或資料庫；接受可信actor、明確operation與解析過的target。其他入口／背景命令使用時也須先建立可信actor，不能將外部JSON直接反序列化成信任依據。
- `IAccessGrantSource` 每次讀取有效帳號、唯一學校對照與有效指派。它須回覆綁定同一issuer＋sub＋舊帳號鍵的snapshot；任一識別不同、帳號停用或無帳號均拒絕。
- `ResourceGrant` 的業務角色、操作及完整資源name是一份不可拆開混用的指派；不從不同指派各取一部分湊出權限。不做prefix、萬用字元或父資源隱含繼承。
- 業務角色enum只是內部已確認分類，不是IdentityServer role字串。讀取仍須明確資源grant，沒有「登入即能讀全部」或「Administrator即有全部權限」的設定。

## 已實作操作界線

| 操作 | 精確資源 | 附加限制 |
|---|---|---|
| CreateReportConfig | 精確VerificationPeriod parent | 獨立建立能力且不是School；重複設定須另驗實際既有資源讀權，詳見[Create API](create-report-config-api.md) |
| ReadReportConfig | 精確ReportConfig name | 獨立讀取能力且不是School；不由Close能力推導，詳見[設定Get](get-report-config.md) |
| CloseReportConfig | 精確ReportConfig name | 明確管理操作grant且不是School；角色名稱本身不授權，詳見[Close API](close-api.md) |
| ReadSchoolProgress | 校期SchoolVerification | 明確讀取grant；School指派另須唯一且同校對照 |
| ReadReportCheck | 校期ReportCheck | 明確讀取grant；School指派另須唯一且同校對照 |
| RespondReportCheck／WithdrawReportCheck | 校期ReportCheck | 這份操作grant必須為School，且唯一對照為目標學校 |
| DownloadSignatureSummary／UploadSignature | 校期SchoolVerification | 這份操作grant必須為School，且唯一對照為目標學校 |
| RespondInternalCheck | `verificationPeriods/{period}/stages/second/internalChecks/{check}` | 這份grant必須為Workgroup且精確匹配期別與任務；不帶學校完成鍵 |

管理者即使有錯誤的Respond／Withdraw／核章grant，也不能用該管理角色代填。資料提供者、作業小組亦不藉非校方身分取得First填報權。學校、僅資料提供者或僅系統管理者均不能執行Second；Workgroup仍須有對應任務grant。

多重角色不能相互拼湊權限。例如School讀權與管理者Respond權不能組成School Respond權；只有完整且有效的同一指派才可能放行。同一有效學校對照與指派重複可去重，不任選相異學校。資料來源如何核定實際兼任角色與能力仍由正式mapping處理，本輪不建立帳號、授與角色或自行推定兼任人員。

WI-07-0003已接合Close設定管理入口；WI-07-0004補獨立設定Get；WI-07-0006補設定Create；解鎖、通知、變更通知、清單授權集合及其他操作仍待實作。解鎖不產生代填權的不變式已由First角色限制保留，實際解鎖前後的完整流程仍待WI-12。批次後續須於受理時檢查parent，執行各筆時再調用授權及業務檢查，不能以其中一筆的成功代替整批。

## HTTP攔截與錯誤

MVC授權filter在模型驗證及Controller動作前執行；授權查詢只需資源識別，不先讀取表冊內容或探測目標存在性。route構成的name必須通過精確parser；query/body不能覆寫route範圍。HTTP層的name結構失敗回400；缺有效身分回401。正常無權限回403；已知授權來源故障／尚未設定adapter回503 ACCESS_SOURCE_UNAVAILABLE；未預期程式例外由既有安全500中介層處理。都不執行Controller動作，錯誤no-store且不含來源內文。

成功時把原本驗證過的actor放入伺服器端HttpContext feature，供命令及稽核使用。這不是已保存的稽核紀錄，也不是可跨資源重用的通行證。後續Application命令仍須逐操作驗權，再核對期程、鎖定、版本及交易；不能因通過filter略過業務前置條件。寫入交易內的授權與版本一致性尚待WI-06及相應命令切片驗證。

## 正式adapter的必要責任

目前註冊 `UnconfiguredAccessGrantSource`，一律回報來源不可用，防止未接合時開放資料。測試僅以DI替換合成source，沒有正式設定開關可把任意claim視為grant。

後續adapter至少須核對啟用帳號、群組及群組關聯、Group類型、表冊operator及display有效性、正確DataIdentifier／逐操作能力，以及對應期別／階段／資源。`Active=true`必須表示該條指派所有必要條件成立，不能直接沿用漏了條件的舊View或只驗選單。管理能力、核章能力與Second任務的實際來源仍待既定缺口，不能靠本介面自行補猜。

授權集合與學校適用表冊集合分離；失去指派只影響此人的操作，不改全校完成分母、完成歷史或真正回報人。清單查詢及共享完成投影在後續WI實作，此輪未驗證其資料結果。

## 驗證證據與限制

`ResourceAuthorizationTests` 使用既有合成JWT與session替身，再提供合成有效指派，經真實JwtBearer、MVC授權filter、Application判斷與錯誤封裝測試。測試專用POST路由只為觸發filter並記錄動作是否進入；讀取probe也使用POST，並非已發布的GET查詢API，也不包含表冊讀寫業務。

案例包含：允許的本校各操作、角色責任拒絕、跨校／跨期／跨表／跨任務、只讀不可填、混合角色／指派不可湊權、停用帳號或grant、歧義學校、snapshot錯主體／issuer／舊鍵、重複等價指派、來源不可用及程式故障、無token、無效／編碼路徑、指派撤銷後立即重新判斷、操作者不可由body冒用。拒絕時Controller動作計數為0；這證明目前管線未進入probe，不等於實際SQL零寫入驗收。

First與Second parser分開，後者只接受明確second/internalChecks形狀；不擴張First parser原有語意。應用層另拒絕操作／target類型不匹配及未知operation。測試預期由需求矩陣與固定案例列舉，不由授權實作產生。

執行方式沿用上層README。尚缺真實授權adapter及負向資料例、正式IdentityServer接合、實際稽核持久化／SQL零寫入驗收、各業務命令驗證與獨立複核。WI-05維持PARTIAL。

參考：[ASP.NET資源授權](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/resource-based?view=aspnetcore-10.0)、[MVC filter執行順序](https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/filters?view=aspnetcore-10.0)，查閱日期2026-11-18。上述指引支持傳輸與授權責任分開；業務角色規則仍來自已確認需求。

WI-07-0003已補[Close API隔離HTTP→SQL驗證](close-api.md)，包含無權／撤權零寫入及實際actor稽核；既有WI-05的probe證據邊界保持不變。正式權限來源仍未設定，不以測試替身宣稱已接合。
