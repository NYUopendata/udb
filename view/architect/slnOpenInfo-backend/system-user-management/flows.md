# System User Management Flows

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示清單頁 | `Index` | 來自 `FilterFormBaseController` |
| 讀取分頁清單 | `Read`, `Filter` | 來自 `FilterFormBaseController` |
| 新增使用者 | `GET/POST AddNew` | 來自 `EditFormBaseController` |
| 編輯使用者 | `GET/POST Edit` | 來自 `EditFormBaseController` |
| 刪除使用者 | `GET/POST Delete` | 來自 `EditFormBaseController` |
| 重置啟用權限 | `POST PermissionReset` | 切換 `ACTIVE` |
| 寄送密碼通知 | `POST SendMail` | 重設密碼並寄信 |
| 寄送警示通知 | `POST SendAlarmNotify` | 送出警示信 |

## 業務流程

```mermaid
flowchart TD
  A[進入 User/Index] --> B[Initial 載入群組清單與權限選項]
  B --> C[載入使用者分頁]
  C --> D[顯示 _UserList]
  D --> E{使用者操作}
  E -- 篩選 --> F[FilterExecuting]
  F --> G[使用者主檔 join 群組對應]
  G --> D
  E -- 新增/修改/刪除 --> H[AfterConfirm / SetSystemValue]
  H --> I[Service Add / Update / Delete]
  I --> J{是否成功}
  J -- 是 --> D
  J -- 否 --> K[回原表單]
  E -- 權限重置/寄信 --> L[呼叫 SysUserService 特定方法]
  L --> M[TempData + _MessageBox 或回清單]
```

## 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / Filter / AddNew / Edit / Delete / PermissionReset / SendMail / SendAlarmNotify` |
| `N2` | Request Validation | JSON 分頁格式、主鍵存在性、表單驗證 |
| `N3` | Service Execution | 使用者查詢、群組 join、密碼初始化、啟用切換、寄信 |
| `N4` | Projection | View、PartialView、Json、RedirectToAction |
| `N5` | Follow-up | 回清單、留在表單、前端載入訊息框 |

*最後更新：2026-07-09*
