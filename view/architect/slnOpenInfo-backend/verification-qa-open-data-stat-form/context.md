# Verification Qa Open Data Stat Form Context

## Context

- 此功能是資訊公開數據檢核作業主流程。
- `QaOpenDataStatFormController` 繼承 `MasterBaseController`，但除了清單與 CRUD，還額外提供 `Preview`、`Commit`、`Close`、`Download`、`ProxyReportRead` 等流程型動作。
- 大學端與非大學端看到的清單與可操作範圍不同。

## 責任

- 顯示待處理檢核表單清單。
- 維護檢核表單主資料。
- 提供預覽、批次送出檢核完成、批次關閉、下載學校檔案與代理前台報表讀取。

## 邊界

- 不直接維護檢核結果明細，明細由 `QaOpenDataStatAuditResultController` 處理。
- `DefinitionFindAssembly` 透過反射讀 definition version，屬於動態 metadata 載入，不是 CRUD 核心。
- `Download` 會直接走檔案系統 `~/Download/University/`，不是 blob / 外部存儲抽象。

## Outcome

### 成功

- 大學端可看到第一階段待處理的檢核表單。
- `Preview` 可產生含年度、學校名與 deadline 的檢核結果預覽。
- `Commit` 會為勾選的每筆資料新增一筆 `ERROR_ID = 已檢核` 的 audit result。
- `Close` 會把勾選資料的 `CHECK_STATUS` 全部改成 `Finished`。
- `Download` 會回對應學校的 `xlsx` 或 `zip` 檔案。

### 失敗

- `Commit` 未勾選資料時回 warning JSON。
- `Download` 使用者名稱不匹配、查無使用者 / 學校、檔案格式不支援時直接回文字訊息。
- 下載檔案時若讀檔例外，回錯誤文字訊息。

### 例外

- `Initial` 直接用 `Parameter.FilterParameters` 當 `REPORT_NAME.Contains(...)` 查詢字串，不是 JSON filter contract。
- `Close` 迴圈內的 `result` 是區域變數，最後回傳 JSON 用的卻是 controller 欄位 `result`，可能不是迴圈執行結果。
- `DefinitionFindAssembly` 使用反射依 `REPORT_ID + GROUP_ID` 找定義類別，若組態不一致會在執行期失敗。
- `Download` 用 `User.Identity.Name` 做權限比對，但其他地方多以 `User.GetUserKey()` 與 `ORGAN_ID` 工作，身份基準不完全一致。

## Constraints

- `_validationYear = 114`、`_validationDeadline = 114年12月22日(一)下午17時` 是 controller 內固定值。
- `Commit` 新增的 audit result 固定 `ERROR_ID = 已檢核`、`COMMENT = ""`。
- `Download` 只支援 `xlsx` 與 `zip`。

*最後更新：2026-07-09*
