# 第二階段內部任務進度投影（WI-14 子成果）

## 已確認規則

- 第二階段由作業小組檢核；學校不參與，也不建立核章附件義務。第一階段的學校表冊完成數與第二階段內部任務完成數分開計算。
- 完整且一致的內部任務集合中，只要尚有未完成任務，進度為未開始或進行中。最後一項任務完成後，狀態為 `ReadyForPublication`。這表示檢核完成並準備公開，**不表示已發布**。
- 已完成任務必須保存實際操作者與完成時間；無法取得完整母體、混入第一階段或其他期別、版本不一致、任務重複、操作者／時間證據缺漏時，回報 `DataUnavailable`，不能以已讀到的部分列推定全部完成。已知零任務回報 `NoTasks`，不自行放行公開。

目前實作為純投影，輸入只接受可信讀取端提供的完整快照：第二階段資源名稱、任務集合版本、預期任務數、觀測時間及每筆任務版本／狀態／完成者。`RequiresSignature=false` 只適用於有效的第二階段快照。投影不建立任務、不授權操作、不寫入資料、不呼叫發布系統；作業小組身分與任務指派必須在實際寫入入口重新驗證。

## Legacy 與未決邊界

- `QaOpenDataStatFormController.Initial` 只對學校強制 `SECTION=First`；非學校分支按 `GetProcessingAuditForm(User.GetUserKey())` 顯示。`QaOpenDataStatFormAuditService.GetProcessingAuditForm` 依 `USER_KEY` 讀表冊並組合舊結果，沒有證明作業小組任務來源或專屬權限。
- `QaOpenDataStatAuditResultController.ServiceAddNewCommit` 寫入舊結果；`AfterConfirm` 的去重及校別處理主要針對學校。這些是現行處理證據，不作為第二階段任務粒度、組內分派或新 API 寫入政策。
- X08 仍缺可核對的任務粒度、指派來源、可操作期程、資料版本及發布交接證據；K10 的內部多選逐筆結果與重試語意尚未核定。取得證據前不建具體 Second 任務資料表或對外寫入入口，也不把本投影標為 WI-14 驗收通過。
- [按期別唯讀彙總](../../../external/as-is-candidates/verification/read-only/second-stage-period-profile.md)顯示舊 Processing 集中於一個期別，而 160 筆結果來自另一歷史期別的一張表冊。這縮小來源對帳範圍，仍不指定遷移目標期別、任務粒度或組內分派；不能以舊結果數作新任務分母。
- [期別與舊結果校別粒度查證](../../../external/as-is-candidates/verification/read-only/second-stage-grain-profile.md)確認 Processing 的舊鍵為 115/1，160 筆結果屬 107/2 且其中 7 筆缺校別鍵。舊 period 的 ACTIVE 全為 Y，不能因此判定當期；舊結果校別與操作者數均不是已核定的 Second 任務識別。
