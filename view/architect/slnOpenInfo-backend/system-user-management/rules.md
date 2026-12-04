# System User Management Rules

## 業務邏輯

- `Initial` 讀取所有使用者群組，並建立「是 / 否」啟用狀態選單。
- `FilterExecuting` 先依啟用狀態與姓名過濾主檔，再與 `SysUserGroupMatch` 做 join，輸出清單 view model。
- `AfterConfirm(FormMode.AddNew)` 會用 `IPasswordGenerator.AutoCreatePassword()` 產生初始密碼。
- `SysUserService.SendPasswordMail` 先重設密碼，再寄送帳號通知信。
- `SysUserService.PermissionReset` 以 `ACTIVE` 的 `Y/N` 切換模擬啟用與停用。

## 禁止

- 不可繞過基底 `SetSystemValue` 直接送出新增 / 修改 / 刪除，否則 audit 欄位不完整。
- 不可把 `PermissionReset` 解讀成「重算功能權限」；它實際上是切換帳號啟用狀態。
- 不可假設 `SendMail` 只是寄信；它同時會重設密碼。

## 條件

- `ISysUserService`、`ISysUserGroupService`、`ISysUserGroupMatchService`、`ISysSequenceService`、`IPasswordGenerator` 需可注入。
- 前端表單需依 `FormModel` 命名約定提供 `PageNumber`、`PageSize`、`PrimaryKey` 等欄位。
- 使用者群組對應資料需存在，否則清單 join 後可能無法顯示對應帳號。

*最後更新：2026-07-09*
