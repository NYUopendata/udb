# 核章前回報與撤回的應用層命令

WI-08-0004。`ReportCheckCommandService` 接合[原子 SQL 交易](pre-upload-command-persistence.md)與[精確資源授權](resource-authorization.md)。本輪交付 Application 命令及其直接隔離 SQL 驗證；HTTP 路由、DI 與 OpenAPI 在後續輪次接合，目前不能從既有 API 呼叫此命令。

## 操作責任與次序

- 只接受 canonical 第一階段 ReportCheck 名稱與 Respond／Withdraw 操作。Second 內部檢核不是本用例。
- 每次呼叫均由可信 actor 查目前授權，要求同一有效指派同時符合 School 角色、精確資源與對應操作，且帳號只對應一間有效學校並與目標一致。Respond 不能代替 Withdraw，Read 也不授予修改能力；管理者、作業小組及資料提供者不得代校回報／撤回。
- 先驗權，再檢查內容或呼叫 Repository。即使已有成功 requestId，也必須重新驗權；權限失效時不查 receipt、不披露資源存在性、不修改資料。
- 成功回報 Repository 的 actor 來自授權結果。命令本身沒有可由客戶端覆寫的角色、校籍或稽核操作者欄位。
- 已知提交成功後直接回提交結果，不再驗權或以晚到取消改稱失敗。下一次呼叫重新驗權；取消發生在提交期間而結果不明時仍須用原 requestId 對帳，不宣稱必然回滾。

## 請求與結果

ETag 必須是八位元組 rowversion 的 canonical base64 引號字串。requestId 可省略；提供時須為 UUIDv4 且符合 RFC variant。真正版本、期程、集合、未曾核章事實與重送保存期限仍在 SQL 交易內驗證，應用層不先讀 GET 或以快取推定可寫。

Respond 的 dataRevision 為必填、不全空白的 opaque 字串；不 trim、不正規化。comment 可省略或 null，兩者與空字串一致，代表本次沒有問題備註。其他文字與空白、換行均原樣保留，不因有問題就阻擋完成。依[候選 API 契約](../../../external/as-is-candidates/verification/review/03-api-contract.md)限制為最多 200 個 Unicode scalar values；補充平面字元計一個，組合字元逐 scalar 計數，並非視覺字素數或 UTF-16 code unit 數。拒絕未配對 surrogate，避免序列化替換字元使不同輸入得到同一冪等內容。這是既有候選上限的技術實作，不代表業務已正式驗收。隔離 schema 的 nvarchar(max) 可原樣保存，未對舊 DB 寫入或截斷。

**意見禁止 emoji**（使用者裁定 2026-11-24）：含 emoji 的意見回 400 REQUEST_INVALID，不寫入。判定依 Unicode UTS #51，由 `EmojiTextPolicy` 統一實作：

- **拒絕**：`Emoji_Presentation=Yes` 的字元；U+FE0F（把一般符號轉成 emoji 樣式）；U+20E3（按鍵）；旗幟標籤字元 U+E0020–U+E007F。
- **允許**：星號、勾號、©、™ 這類一般文字符號，後面沒有接 U+FE0F 時都允許。

範圍表由 `tools/generate_emoji_presentation.py` 從官方 `emoji-data.txt`（Emoji 16.0）產生。規則只在新文字進入系統時檢查，已儲存的意見不會被重新判定。舊表路徑的 RESULT.COMMENT 為 nvarchar(200)，以 UTF-16 計算；補充平面字元算 2 個單位，超過即拒絕，不截斷。使用者已裁定接受這個差異（等價對照 D2）。

Withdraw 不接受 dataRevision 或 comment；只透過操作清除目前有效參照，歷史與舊備註由交易保留。撤回不提供更改來源資料或代填能力。

成功結果只回 ReportCheckView。內部 receipt 的 actor、校期要求版本及稽核時間不外洩為新增可寫欄位，也不因寫入成功推定具有額外 Get 或其他操作權。重送回原歷史結果，不重新讀取或覆寫目前狀態。

應用層驗證 Repository 成功回應的格式版本、操作、主體、目標、同期期別設定、資料版本、序號、狀態、目前歷史參照與新 ETag。新提交須為本次實際 actor；歷史重送允許原 legacy key 保留，但 issuer／subject 必須一致。不相容或不完整成功結果屬內部契約錯誤，不能變成成功或再次寫入。

交易失敗保留各自語意：不存在、資料不可判定、ETag／資料版本衝突、requestId 重用、尚未開始／截止／表冊關閉、需要上傳後流程及未完成不能撤回。授權來源不可用與儲存不可用分開；預期取消與程式錯誤不吞掉。HTTP 狀態及 ErrorInfo 映射待入口實作，本輪不宣稱已驗證。

## 證據與界線

[本輪證據](../../../external/as-is-candidates/verification/implementation-evidence/WI-08-0004.json)保存有效 RED、一般測試及 Application → 真實隔離 SQL 測試結果。直接 SQL 測試涵蓋問題備註／200 個補充平面字元原樣保存、撤回保留歷史、要求版本遞增、實際 actor、重送撤權與恢復權限、跨校／管理者／過長備註拒絕後資料不變。

授權來源為合成替身；正式 IdentityServer／授權 adapter、HTTP／DI、原生未曾核章事實的校級進度整合、不可變歷史查詢、真正核章上傳／解鎖競爭及獨立複核均未完成。WI-08 維持 PARTIAL。現行資料庫未存取，未 push。
