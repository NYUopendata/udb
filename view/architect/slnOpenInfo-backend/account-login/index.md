# Account Login

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/Account/AccountController.cs`

## Context

- 此功能負責後台帳號登入、登出與變更密碼。
- 真正帳密驗證由 `HeipSignInManager.FindAsync()` 與 `ISysUserService` 協作完成。
- 成功登入後會建立 OWIN Cookie，並把群組與使用者主鍵放進 claims。

## 責任

- 接收登入表單並判斷是否能登入。
- 清除成功登入者的錯誤次數，或在失敗時顯示鎖定訊息。
- 提供已登入使用者變更密碼與登出能力。

## 邊界

- 不負責帳號建立與權限配置。
- 不自行查詢授權功能選單；該責任在 `HeipSignInManager.FindAsync()` 與後續 menu 建立流程。
- 只處理後台 area 的登入，不處理外部 SSO。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示登入頁 | `GET Login` | 帶入 `returnUrl` 後回傳登入 view |
| 執行登入 | `POST Login` | 檢查 `ModelState`、驗證帳密、建立 claims cookie |
| 顯示改密碼頁 | `GET ChangePassWord` | 依 `UserKey` 讀取使用者資料 |
| 送出改密碼 | `POST ChangePassWord` | 呼叫 `ISysUserService.ChangePassword` |
| 顯示訊息框 | `_MessageBox` | 讀取 `TempData["Restult"]` |
| 登出 | `POST LogOff` | 清除 application cookie |

## 業務流程

```mermaid
flowchart TD
  A[開啟登入頁] --> B[輸入帳號密碼]
  B --> C{ModelState 是否有效}
  C -- 否 --> Z1[回登入頁]
  C -- 是 --> D[HeipSignInManager.FindAsync]
  D --> E{是否找到合法使用者}
  E -- 否 --> F[查詢使用者錯誤次數]
  F --> G{是否已累計 3 次}
  G -- 是 --> Z2[顯示鎖定訊息]
  G -- 否 --> Z3[顯示帳密錯誤]
  E -- 是 --> H[ClearErrorTimes]
  H --> I[SignInAsync 建立 claims cookie]
  I --> J{returnUrl 是否為本機位址}
  J -- 是 --> Z4[Redirect returnUrl]
  J -- 否 --> Z5[Redirect Home/Index]
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Login`, `ChangePassWord`, `LogOff` 為公開 HTTP 入口 |
| `N2` | Request Validation | `ModelState.IsValid`、`Url.IsLocalUrl`、已登入身份 |
| `N3` | Service Execution | `FindAsync`, `ClearErrorTimes`, `ChangePassword` |
| `N4` | Projection | `View`, `Json`, `RedirectToAction`, `Redirect` |
| `N5` | Follow-up | 失敗停留頁面，成功導向首頁或原始頁面 |

## Outcome

### 成功

- 成功登入後建立 `ApplicationCookie`，claims 至少包含 `GroupSid` 與 `PrimarySid`。
- 成功改密碼後回傳 `_ChangePassWord` view 與最新使用者資料。
- 成功登出後導回 `Backend/Account/Login`。

### 失敗

- `ModelState` 無效時直接回原登入頁。
- 找不到合法使用者時顯示「帳密錯誤」或「已鎖定」訊息。
- 變更密碼驗證失敗時回傳 JSON，前端再載入 `_MessageBox`。

### 例外

- `ChangePassWord` 仰賴 `TempData["Restult"]` 傳遞訊息，若前端未依約處理，錯誤只會留在伺服器端結果物件。
- `FindAsync` 依賴 `SysUserService.IsExistUser`；若使用者已被停用，不會建立登入身份。

## Constraints

- 登入成功前必須先 `SignOut(DefaultAuthenticationTypes.ExternalCookie)`。
- `returnUrl` 只允許本機 URL，避免 open redirect。
- 錯誤次數累計到 3 時，`SysUserService.UpdateErrorTimes` 會把帳號 `ACTIVE` 改成 `N`。

## 業務邏輯

- `HeipSignInManager.FindAsync(id, password)` 先用 `IsExistUser` 驗證 PBKDF2 密碼，再查出使用者功能與群組資料組成 `HeipUser`。
- `SignInAsync` 以 `_userManager.CreateIdentityAsync` 建立 identity，附加群組與使用者識別 claim。
- `ChangePassword` 會檢查舊密碼、新密碼格式、確認密碼一致性，再重設雜湊密碼與 audit 欄位。

## 禁止

- 不可接受非 local `returnUrl` 直接 redirect。
- 不可略過 `ValidateAntiForgeryToken` 的登入、改密碼、登出 POST。
- 不可把登入失敗視為純前端錯誤；它會改動 `ERROR_TIMES` 與帳號啟用狀態。

## 條件

- `POST Login` 需提供 `LoginViewModel.Email` 與 `Password`。
- `ChangePassWord` 需有有效登入身份與 `User.GetUserKey()`。
- OWIN `IAuthenticationManager`、`HeipUserManager`、`ISysUserService` 需可由 DI 建立。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Login(string returnUrl)` | HTTP GET | `AccountController` |
| `Login(LoginViewModel model, string returnUrl)` | HTTP POST | `AccountController` |
| `ChangePassWord()` | HTTP GET | `AccountController` |
| `ChangePassWord(string UserId, string OldPassword, string NewPassword, string ConfirmPassWord)` | HTTP POST | `AccountController` |
| `_MessageBox(IResult Result)` | PartialView | `AccountController` |
| `LogOff()` | HTTP POST | `AccountController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `LoginViewModel` | 登入輸入模型 | `slnOpenInfo/Models/AccountViewModels.cs` |
| `SysUserViewModel` | 變更密碼時的使用者資料 | `IP_Web.Service.System/Viewmodel/SysUserViewModel.cs` |
| `ClearLoginLockCommand` | 清除登入錯誤次數 | `IP_Web.Service.System.Commands` |
| `HeipUser` | OWIN identity 載體 | `slnOpenInfo/App_Start/IdentityConfig.cs` |

*最後更新：2026-07-08*
