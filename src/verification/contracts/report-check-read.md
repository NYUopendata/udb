# 第一階段個別表冊 Get 用例

狀態：WI-07-0024／0025／0026 candidate。Application 用例、[隔離 SQL adapter](report-check-sql.md)與[產品 Get HTTP／DI](report-check-http.md)已接合；List、正式來源與業務驗收尚未完成。

依據：[API 資源與不可變回報歷史](../../../external/as-is-candidates/verification/review/03-api-contract.md)、[學校進度狀態](school-progress.md)、[完整適用集合 SQL 契約](school-progress-sql.md)。採用目前已確認「移除表冊保留歷史、不計入目前分母」及「只有異動學校的表冊重驗」；不新增重新納入舊表冊時是否沿用完成的規則。

## 讀取邊界

`ReportCheckReadService.GetAsync` 接受伺服器 actor 與完整 ReportCheck name。只接受 `verificationPeriods/{period}/schoolVerifications/{school}/reportChecks/{check}`；其他資源型別為 InvalidRequest。沿用 `ReadReportCheck` 精確能力與既有角色／學校映射，ReadSchoolProgress 或 Respond 能力不自動授予個別表冊讀權。

授權先於存在性查詢，讀取後再次驗權，包含查無實體的情況。讀取中被撤權回 Denied，權限來源不可用回 AccessUnavailable，不傳回資源或存在性結果。取消請求優先於回傳讀取成功或已知儲存失敗；未分類例外向外傳遞，由既有產品例外邊界處理，不偽裝成 NotFound。

## 可信快照責任

`IReportCheckReadRepository` 必須在同一一致讀取邊界取得以下事實；它不是 HTTP 請求模型：

- ReportCheck 的目前列版本、資料版本、回報序號、目前回報指標、儲存狀態及校期要求版本。
- 同期第一階段期程，以及同 ReportId 的第一階段 ReportConfig。
- **全校目前**適用集合的 revision、預期筆數、實際筆數、目標表冊是否為成員、來源版本與建立時間。實際筆數不可先依個人可見範圍過濾；個人僅有一張讀權，不將十張集合縮為一張。
- 目前指標所指向的不可變回報歷史之 check name、回報序號、資料版本及記錄時間。不查詢或輸出備註／actor。
- 單一快照觀測時間。

Repository 回 null 僅代表已知實體不存在。缺少集合來源、目前集合指標、完整性證據、設定或歷史時，保留未知／不一致事實，由用例回 DataUnavailable；不能合成空集合或目前完成。WI-07-0024 以替身驗證消費規則，WI-07-0025 再以隔離 SQL adapter 驗證同交易取值。

集合 revision 與校期 RequirementRevision 各有用途，不要求兩者數字相等。全校集合完整性先於單筆是否適用的判定。若完整目前集合已不包含該表冊，Get 回 NotFound，不刪除原資料或歷史；獨立歷史查詢仍待 WI-08。這不是宣告歷史不存在。

## 有效回報與輸出

| 持久化事實 | 用例狀態 | currentResponse |
|---|---|---|
| PENDING、非負回報序號、目前指標與目前歷史皆無 | Pending | null |
| COMPLETED、正回報序號等於目前指標與歷史序號，歷史屬於同表冊且資料版本相同 | Completed | `name/responses/{responseRevision}` |
| 上述完整歷史有效，但資料版本與目前表冊不同 | RecheckRequired | null |
| 其他矛盾或缺證 | DataUnavailable，無資源 | 不輸出 |

撤回後回報序號可大於零；歷史保留而目前指標解除，仍顯示 Pending。資料版本是不透明非空字串，使用 ordinal 比較，不轉數字、不 trim、不擅自變更。新資料版本造成 RecheckRequired 僅投影於該表冊，讀取不更新其他學校／表冊、核章、稽核或要求版本。

Close 與期程截止不抹除既有完成，也不將未完成自動補完成。有效 Close 時間、First 期程範圍與快照必須一致；尚未開始、已截止、已 Close 均可依讀權查閱。是否可以回報、撤回或核章由命令用例重新驗證，不從此 Get 推導寫入能力。

回傳 name、reportConfig、dataRevision、responseRevision、有效 state、currentResponse 參照、原 ReportCheck row ETag。此投影不包含全校分母、核章有效性、其他表冊、備註／actor 或可寫入提示。ETag 保留單筆 row version，供未來條件命令另行核對全部前置條件；它不是整份校級快照版本。

[OpenAPI](first-stage-read.openapi.json) v0.4.0 已將 GetReportCheck 標為 IMPLEMENTED_CANDIDATE，ListReportChecks 仍為 NOT_IMPLEMENTED。WI-07-0026 使用明確 HTTP DTO，currentResponse 依既有審查契約回歷史資源參照；section 沿用 Config.Stage／first 映射，並非報表群組。allowedActions 只回目前已實作的 GetReportCheck 提示；List 群組／表冊排序及寫入能力仍待後續接合。

## 時效、失敗與證據

重用明確正值的 `SchoolProgressReadPolicy.MaximumSnapshotAge`；在讀取及第二次驗權後檢查快照時效。未來快照或超過上限均 DataUnavailable，上限恰好相等可接受。測試的 100 ticks 是邊界案例，不是 X09 正式時效設定。集合來源與歷史的記錄時間不得晚於快照。

區分 InvalidRequest、Denied、AccessUnavailable、NotFound、PersistenceUnavailable 與 DataUnavailable；失敗不附資源。只有既有 `VerificationPersistenceUnavailableException` 轉為儲存不可用，來源或程式未分類錯誤不吞掉。

[本輪證據](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0024.json) 記錄有效 RED、一般建置／測試及既有 SQL 回歸。個別查詢的 SQL 一致性另見 [WI-07-0025](report-check-sql.md)；產品 Get 路由另見 [WI-07-0026](report-check-http.md)；正式 IdentityServer／資料來源、獨立複核及業務驗收均未完成。
