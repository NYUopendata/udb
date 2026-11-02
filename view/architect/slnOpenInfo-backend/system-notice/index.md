# System Notice

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/System/NoticeController.cs`

## Context

- 此功能維護後台公告內容。
- `NoticeController` 繼承 `EditFormBaseController`，具備篩選、分頁、完整新增 / 編輯 / 刪除與表單初始化能力。
- 公告可依 `WEB_SITE` 分成資訊公開、整合平台、一覽表等站台。

## 責任

- 顯示公告清單。
- 依網站平台篩選公告。
- 建立、修改、刪除公告內容。
- 提供站台選單供 UI 使用。

## 邊界

- controller 只維護公告主體文字與附檔欄位，不處理實際檔案上傳流程。
- 不處理公告發布時機或通知寄送。
- `ISysNoticeService` 雖有 `GetSysNoticeList` 能力，但此 controller 目前只使用 `Service.GetAll()`。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示清單頁 | `Index` | 載入公告清單與 filter form |
| 讀取分頁清單 | `Read` | 回 `_NoticeList` |
| 依站台篩選 | `Filter` | 以 `NoticeParameterRequest.WebSite` 過濾 |
| 新增公告 | `GET/POST AddNew` | 顯示 `NoticeAddNew` |
| 編輯公告 | `GET/POST Edit` | 顯示 `_NoticeEdit` |
| 刪除公告 | `GET/POST Delete` | 顯示 `_NoticeDelete` |

## 業務流程

```mermaid
flowchart TD
  A[進入 Notice/Index] --> B[Initial 建立 WebsiteList]
  B --> C[載入公告分頁]
  C --> D[顯示 _NoticeList]
  D --> E{使用者操作}
  E -- 篩選 --> F[FilterExecuting]
  F --> G[依 WEB_SITE 過濾]
  G --> D
  E -- 新增/編輯 --> H[顯示公告表單]
  H --> I[AfterConfirm]
  I --> J[SetSystemValue]
  J --> K[Service Add / Update]
  E -- 刪除 --> L[Delete 確認]
  L --> M[Service Delete]
  K --> N{是否成功}
  M --> N
  N -- 是 --> D
  N -- 否 --> O[回原表單]
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / Filter / AddNew / Edit / Delete` |
| `N2` | Request Validation | 分頁、篩選 JSON、主鍵、anti-forgery |
| `N3` | Service Execution | `Service.GetAll / Add / Update / Delete` |
| `N4` | Projection | View、PartialView、RedirectToAction |
| `N5` | Follow-up | 成功回清單，失敗留表單 |

## Outcome

### 成功

- 可依網站平台維護不同公告內容。
- 畫面會提供固定三種站台選項加上「請選擇」。

### 失敗

- 篩選參數無法反序列化時，行為取決於基底 `FilterFormBaseController` 的驗證與例外處理。
- `Edit/Delete` 缺主鍵回 `400`，找不到資料回 `404`。
- service 失敗時回原表單或 partial。

### 例外

- `ViewBag.WebsiteList` 使用硬編碼站台選項：`OPENDATA / HEIP / QUERY`，不是從資料表讀取。
- `FILE_NAME` 欄位存在於 view model，但 controller 沒有任何檔案處理邏輯。

## Constraints

- `BaseLayoutPage` 為空字串，沿用預設頁面。
- `Initial` 會建立 `WebsiteList` 並在 `FormModel.DataList == null` 時補分頁資料。
- 篩選僅支援 `WEB_SITE` 一個欄位。

## 業務邏輯

- `FilterExecuting` 會反序列化 `NoticeParameterRequest`，再依 `WEB_SITE` 精準相等過濾。
- `Initial` 以固定 `SelectList` 建立站台選單，供新增、編輯與篩選畫面共用。
- `SysNoticeViewModel` 包含 `NOTICE_TITLE / CONTENT_TITLE / NOTICE_CONTENT / REGARDS / UNIT` 等完整公告文案欄位。

## 禁止

- 不可把 `FILE_NAME` 視為已完成上傳檔案；這裡只有資料欄位，沒有檔案流程。
- 不可假設站台清單會自動隨系統配置變動；目前是 controller 內硬編碼。

## 條件

- `ISysNoticeService`、`ISysSequenceService` 必須可注入。
- 篩選需提供可反序列化的 `NoticeParameterRequest`。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageNumber)` | HTTP GET | `FilterFormBaseController` |
| `Read(FormDataRequest Parameter)` | HTTP POST | `FilterFormBaseController` |
| `Filter(string parameters)` | HTTP POST | `FilterFormBaseController` |
| `AddNew(FormDataRequest Parameter)` / `AddNew(TViewModel model)` | HTTP GET/POST | `EditFormBaseController` |
| `Edit(FormDataRequest Parameter)` / `Edit(FormModel<TViewModel> model)` | HTTP GET/POST | `EditFormBaseController` |
| `Delete(FormDataRequest Parameter)` / `DeleteConfirmed(FormModel<TViewModel> model)` | HTTP GET/POST | `EditFormBaseController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `SysNoticeViewModel` | 公告資料 | `IP_Web.Service.System/Viewmodel/SysNoticeViewModel.cs` |
| `NoticeParameterRequest` | 篩選條件 | `IP_Web.Service.System/PageParameter/NoticeParameterRequest.cs` |
| `ISysNoticeService.GetSysNoticeList(...)` | service 公開能力 | `IP_Web.Service.System/Interface/ISysNoticeService.cs` |

*最後更新：2026-07-08*
