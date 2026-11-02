# System User Management Context

## Context

- 此功能是後台「使用者資料設定」。
- `UserController` 繼承 `EditFormBaseController`，實際公開行為除了 controller override，還包含基底的 `Index / Read / Filter / AddNew / Edit / Delete`。
- 除了使用者主檔外，還會讀取使用者群組與群組對應資料。

## 責任

- 顯示使用者清單與分頁。
- 依帳號啟用狀態、名稱、群組篩選使用者。
- 處理新增、修改、刪除的系統欄位與密碼初始化。
- 提供權限重置、寄送密碼通知、寄送警示通知。

## 邊界

- 不在 controller 內直接操作 EF；資料都經 `ISysUserService`、`ISysUserGroupService`、`ISysUserGroupMatchService`。
- 群組與授權對應只用於查詢 / 篩選，不在此 controller 內維護群組功能。
- 實體 audit 欄位、自動 key 與序號更新由基底 `SetSystemValue` 處理。

## Outcome

### 成功

- `Initial` 會準備 `userGroupList` 與 `authorityList` 供畫面下拉選單使用。
- 新增時 `AfterConfirm` 會自動產生密碼，接著 `SetSystemValue` 補齊 key、TRX 與 host 資訊。
- `PermissionReset` 成功後切換帳號 `ACTIVE` 狀態。
- `SendMail` 成功時會重設密碼並寄出帳號通知信。

### 失敗

- 篩選參數 JSON 格式錯誤時，`Read` 直接回 `400 BadRequest`。
- `Edit/Delete` 缺少主鍵時回 `400`，找不到資料時回 `404`。
- service 回傳失敗時，CRUD 停留在原畫面；特殊動作則透過 `_MessageBox` 回報結果。

### 例外

- `PermissionReset`、`SendMail`、`SendAlarmNotify` 的判斷式使用 `result != null || result.InnerResults.Count > 0`，當 `result` 非 null 時一定進入 JSON 訊息流程。
- `FilterExecuting` 以 `parameters.Contains(x.USER_GROUP_KEY)` 篩群組，屬字串包含判斷，可能受序列化內容影響。

## Constraints

- 基底 controller 強制預設分頁 `PageNumber=1`、`PageSize=10`。
- `SetSystemValue` 會依 `FormMode` 自動寫入 `TRX_MODE / TRX_DATE / TRX_USER_KEY / LOCAL_HOST_IP / LOCAL_HOST_NAME`。
- 新增、修改、刪除流程都綁定 anti-forgery token。

*最後更新：2026-07-09*
