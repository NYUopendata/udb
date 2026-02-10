# 啟動應用程式並執行測試指南

## 步驟 1: 啟動應用程式

### 方法 A: 使用 Visual Studio (推薦)
1. 在 Visual Studio 中開啟 `IP_Web.sln`
2. 設定 `slnOpenInfo` 為啟動專案
3. 按 F5 或點擊「開始偵錯」
4. 確認應用程式在 `https://localhost:44300` 執行

### 方法 B: 使用 IIS Express (命令列)
```powershell
cd d:\E\repos\ip_web
& "C:\Program Files\IIS Express\iisexpress.exe" /config:.\.vs\IP_Web\config\applicationhost.config /site:slnOpenInfo
```

## 步驟 2: 確認應用程式運行

```powershell
# 測試連線
Test-NetConnection -ComputerName localhost -Port 44300

# 瀏覽器測試
Start-Process "http://localhost:44300/udata"
```

## 步驟 3: 執行測試

### 3.1 測試錯誤卡片顯示
```powershell
cd d:\E\repos\ip_web\tests\udb-frontend-integration-tests
.\.venv\Scripts\python.exe -m pytest tests/test_statcard_loading.py::TestStatCardErrorHandling::test_should_handle_network_error -v -s
```

**驗證項目:**
- ✅ 出現 `.card-error` 元素
- ✅ 顯示「載入錯誤」標題
- ✅ 顯示「載入失敗」訊息
- ✅ 顯示「重新載入」按鈕

### 3.2 測試自動重試機制
```powershell
.\.venv\Scripts\python.exe -m pytest tests/test_statcard_loading.py::TestStatCardRetryMechanism::test_should_implement_exponential_backoff -v -s
```

**驗證項目:**
- ✅ 至少 3 次重試請求
- ✅ 第 1 次重試延遲 ~2 秒
- ✅ 第 2 次重試延遲 ~4 秒
- ✅ Exponential backoff 正確運作

### 3.3 測試手動重試按鈕
```powershell
.\.venv\Scripts\python.exe -m pytest tests/test_statcard_loading.py::TestStatCardRetryMechanism::test_manual_retry_button_should_work -v -s
```

**驗證項目:**
- ✅ 重試按鈕可見且可點擊
- ✅ 點擊後顯示 loading spinner
- ✅ 成功後載入卡片內容

### 3.4 執行完整測試套件
```powershell
.\.venv\Scripts\python.exe -m pytest tests/test_statcard_loading.py -v
```

## 步驟 4: 手動功能驗證

### 瀏覽器測試
1. 開啟 `http://localhost:44300/udata`
2. 導覽到任一學校的統計資訊頁面
3. 開啟瀏覽器開發者工具 (F12)
4. 切換到 Network 標籤

### 測試自動重試
1. 在 Network 標籤中，設定 Throttling 為 "Offline"
2. 重新整理頁面
3. 觀察 Console:
   - 應該看到錯誤日誌
   - 應該看到「正在重試...」訊息
   - 應該看到重試倒數計時

### 測試錯誤卡片
1. 保持 Offline 模式
2. 等待重試 3 次完成
3. 驗證:
   - 出現紅色邊框的錯誤卡片
   - 顯示警告圖示 ⚠️
   - 顯示「載入錯誤」
   - 顯示「已達最大重試次數」訊息

### 測試手動重試
1. 恢復網路連線 (Throttling 設為 "No throttling")
2. 點擊錯誤卡片中的「重新載入」按鈕
3. 驗證:
   - 立即顯示 loading spinner (無延遲)
   - 卡片成功載入

## 預期測試結果

### 通過的測試 (4/12)
- ✅ `test_should_load_all_cards_successfully` - 基本載入
- ✅ `test_should_output_structured_logs` - 結構化日誌
- ✅ `test_should_respect_concurrency_limit` - 並發控制
- ✅ `test_should_record_load_duration` - 時間記錄

### 現在應該通過的測試 (3/12)
- ✅ `test_should_handle_network_error` - 錯誤卡片
- ✅ `test_should_implement_exponential_backoff` - 自動重試
- ✅ `test_manual_retry_button_should_work` - 手動重試

### 功能未實作的測試 (5/12)
- ❌ `test_should_handle_http_500_error` - HTTP 500 處理
- ❌ `test_should_handle_timeout` - Timeout 處理  
- ❌ `test_should_stop_after_max_retries` - 最大重試驗證
- ❌ `test_error_card_should_have_aria_attributes` - ARIA 屬性
- ❌ `test_retry_button_should_be_keyboard_accessible` - 鍵盤無障礙

## 疑難排解

### 問題: ERR_CONNECTION_REFUSED
**解決方案:** 確認應用程式正在執行
```powershell
Test-NetConnection -ComputerName localhost -Port 44300
```

### 問題: 測試逾時
**解決方案:** 增加 timeout 或檢查後端效能
```python
# conftest.py
page.set_default_timeout(60000)  # 提高到 60 秒
```

### 問題: 找不到 .card-error
**解決方案:** 檢查 StatCardLoader.js 是否正確載入
```javascript
// 在瀏覽器 Console 執行
console.log(typeof StatCardLoader);  // 應該顯示 "function"
```

## 效能優化後的重新測試

當後端效能優化完成後，重新執行基準測試:

```powershell
.\.venv\Scripts\python.exe -m pytest tests/test_statcard_loading.py::TestStatCardNormalLoading::test_should_load_all_cards_successfully -v -s
```

**目標指標:**
- 卡片載入成功率: 90%+ (目前 36.2%)
- 總執行時間: < 30 秒 (目前 ~6 分鐘)
- 並發請求: 持續維持 ≤ 3
