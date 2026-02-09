# Playwright 重試機制測試在多卡片頁面上的限制

## 問題描述

在 StatCardList 頁面上測試單一卡片的重試機制時，由於頁面包含多個卡片（約 58 個），即使過濾為特定報表分類（如 StatStudent），仍有 3-5 個報表同時載入，導致無法精確測試單一卡片的重試行為。

## 受影響的測試

### ❌ test_should_implement_exponential_backoff
**問題**：測量到的重試間隔為 0.92 秒，而非預期的 2 秒（exponential backoff: 2s, 4s, 8s）

**Root Cause**：
- 測量的是不同報表的請求間隔，而非單一報表的重試間隔
- 即使過濾為 `StatStudent` 分類，仍捕獲 5 個不同的報表請求
- 多個報表的並發請求混淆了時間序列測量

**測試輸出**：
```
捕獲 5 個 StatStudent 報表請求
AssertionError: 第一次重試間隔應約 2 秒，實際 0.92 秒
```

### ❌ test_manual_retry_button_should_work
**問題**：錯誤卡片未顯示（`.card-error` 元素找不到）

**Root Cause**：
- 多個報表中只有部分請求被 abort
- 其他報表請求成功，導致頁面沒有進入錯誤狀態
- 無法在多卡片環境中創建一致的錯誤情境

**嘗試的解決方案**：
```javascript
// 修改測試邏輯：所有初始請求失敗，手動重試後允許成功
success_on_retry[0] = False  // 初始全部失敗
// 點擊重試後
success_on_retry[0] = True   // 允許成功
```
**結果**：仍然失敗，錯誤卡片未顯示

## 已成功的修正

### ✅ 修正的 Fixtures (3/3)
- `mock_network_error`: 使用 `**/*` + URL 檢查
- `mock_http_error`: 使用 `**/*` + URL 檢查  
- `mock_timeout`: 使用 `route.abort('timedout')`

### ✅ 通過的測試 (4/6)
- test_should_handle_network_error: PASSED
- test_should_handle_http_500_error: PASSED
- test_should_handle_timeout: PASSED
- test_should_stop_after_max_retries: PASSED

## 技術細節

### Playwright Pattern Matching 限制
發現 Playwright 的 glob pattern 有限制：
```python
# ❌ 無法正常工作
page.context.route('**/TourCard*', handler)

# ✅ 需要使用 workaround
def handle_route(route):
    if 'TourCard' in route.request.url:
        # 處理邏輯
    else:
        route.continue_()
page.context.route('**/*', handle_route)
```

### 報表過濾嘗試
```python
# 嘗試過濾為特定報表分類
target_report = 'StatStudent'

def handle_route(route):
    url = route.request.url
    if 'TourCard' not in url or target_report not in url:
        route.continue_()
        return
    # 處理邏輯...
```

**結果**：仍捕獲 5 個 StatStudent 相關報表（而非 58 個），但不足以隔離單一報表。

## 解決方案選項

### 選項 1：創建單一卡片測試頁面 ⭐ 推薦
**優點**：
- 完全控制測試環境
- 精確測試單一卡片行為
- 避免並發干擾

**實作**：
- 創建 `/udata/StatCardList/TestSingle/[reportId]`
- 只渲染一個卡片
- 專門用於集成測試

**工作量**：中等（需要後端支援）

### 選項 2：使用完整 URL 精確匹配
**優點**：
- 不需要改動現有頁面
- 可以測試真實場景

**缺點**：
- URL 包含動態參數（universityKey, year 等）
- 難以精確匹配單一報表
- 仍可能受其他請求干擾

**實作**：
```python
target_url_pattern = '/DetailReport/SirdStudySituation/TourCard/Parameter?Parameter=...'
```

**工作量**：低，但效果不確定

### 選項 3：改變測試策略
**優點**：
- 不需要改動頁面或 fixtures
- 測試整體行為而非細節

**實作**：
- 不測試精確的重試間隔，改測試「是否有重試」
- 不測試單一卡片，改測試「頁面整體錯誤處理」

**缺點**：
- 降低測試精度
- 可能漏掉 edge cases

**工作量**：低

### 選項 4：標記為 @pytest.mark.skip
**優點**：
- 保留測試代碼供未來參考
- 明確標記已知問題

**缺點**：
- 降低測試覆蓋率
- 未來可能被遺忘

**實作**：
```python
@pytest.mark.skip(reason="需要單一卡片測試環境，詳見 issue #xxx")
def test_should_implement_exponential_backoff(...)
```

**工作量**：極低

## 建議行動方案

1. **短期（當前 PR）**：
   - 標記 2 個失敗測試為 `@pytest.mark.skip`
   - 在 commit message 中記錄 issue 編號
   - 保持 4/6 測試通過的狀態

2. **中期（未來 Sprint）**：
   - 實作選項 1：創建單一卡片測試頁面
   - 或實作選項 3：改變測試策略
   - 重新啟用被 skip 的測試

3. **長期（架構改善）**：
   - 考慮將卡片載入邏輯抽取為獨立元件
   - 支援單元測試而非只依賴集成測試

## 相關 Commits

- 565a4febc: fix(tests): 修正 Playwright route mock 的 pattern matching 與 networkidle 問題
- ba7cac650: fix(tests): 修正 mock_http_error 與 mock_timeout fixtures
- 928be1419: fix(tests): 改善重試機制測試的報表過濾

## 測試環境

- **Application**: ASP.NET Framework 4.8, IIS Express (localhost:44300)
- **Test Framework**: Python 3.13.1, pytest 8.3.5, Playwright 0.7.0
- **Browser**: Chromium
- **Page**: StatCardList/University/0001/0001/測試大學
- **Total Cards**: 約 58 個統計卡片
- **Concurrency**: 3 (並發限制)

## 附錄：診斷輸出

### 捕獲的請求數量演變
- **初始**（所有 TourCard）: 29 個請求
- **過濾為 StatStudent**: 5 個請求
- **需求**：1 個請求（單一報表）

### 實際 URL 格式
```
http://localhost:44300/udata/DetailReport/[ReportName]/TourCard/Parameter?Parameter={...}

範例：
- /DetailReport/SirdStudySituation/TourCard/Parameter?...
- /DetailReport/StatStudent/TourCard/Parameter?...
- /DetailReport/StatUniversityTeacherStudentRatio/TourCard/Parameter?...
```
