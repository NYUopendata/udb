# WI-12 管理者建立解鎖：隔離 API 交付

建立入口為 `POST /v1/{parent=verificationPeriods/*/schoolVerifications/*}/unlockGrants`。請求 body 只接受業務輸入 `scope`、`reportCheck` 與 `reason`；`schoolVerificationEtag` 與可選 UUIDv4 `requestId` 在 query。操作者與時間由已驗證身份及 SQL 伺服器取得，body 中偽造的輸出欄位不影響結果。呼叫者須持有**該校該期精準** `CreateUnlockGrant` 能力，角色限作業小組或系統管理者；學校及表冊資料提供者不能藉其他管理能力建立解鎖。

建立前讀取可信完整校期進度，要求第一階段仍在期程內、該校目前已核章，且 ETag 為當前版本。單表範圍必須屬於該校目前適用的第一階段表冊；整校範圍不含其他學校或期別。進入序列化 SQL 交易後，再以相同的校期投影重算 ETag、檢查當前原生核章、範圍及期程。授權在寫入前與提交前再次查核。

同一交易建立 grant、將校期核章要求加一、寫入與 grant 綁定的待核章失效觀測、保留 `HasSubmittedSignature=1` 與原核章／回報歷史、寫入實際管理者稽核及可選冪等回執。交易末再次查核截止；任何失敗回滾全部效果。新版本即使未修改表冊也待重新核章，學校進度由綠轉黃。解鎖期限不固化在 grant；目前建立回應的 `expireTime` 取自 First 期程，後續讀取仍需按目前合法期程推導。

保存期內，同一主體、校期、requestId 及語意請求重送返回原結果，不增加版本；同鍵不同內容拒絕。過期識別不得再藉舊回執略過新前置條件。回應的 grant `state=ACTIVE` 只描述建立當下；本輪尚未交付 Get/List 當前狀態、解鎖後校方修改、再次核章消耗 grant、正式 IdentityServer 對接與業務驗收，WI-12 仍為部分完成。

**原因禁止 emoji**（使用者裁定 2026-11-24）：`reason` 含 emoji 時回 400 REQUEST_INVALID，不寫入；判定同 `EmojiTextPolicy`，見 [pre-upload-check-commands.md](pre-upload-check-commands.md)。
