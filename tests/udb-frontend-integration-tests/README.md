# UDB Frontend Integration Tests

使用 Playwright (Python) 進行 StatCardList 前端功能的端對端測試。

## 環境需求

- Python 3.8+
- pip

## 安裝

```bash
cd tests/udb-frontend-integration-tests

# 建立虛擬環境（推薦）
python -m venv venv
venv\Scripts\activate  # Windows
# source venv/bin/activate  # Linux/Mac

# 安裝依賴
pip install -r requirements.txt

# 安裝 Playwright 瀏覽器
playwright install
```

## 執行測試

### 基本執行

```bash
# 執行所有測試
pytest

# 執行特定測試檔案
pytest tests/test_statcard_loading.py

# 執行特定測試類別
pytest tests/test_statcard_loading.py::TestStatCardNormalLoading

# 執行特定測試
pytest tests/test_statcard_loading.py::TestStatCardNormalLoading::test_should_load_all_cards_successfully
```

### 使用標記 (Markers)

```bash
# 只執行冒煙測試
pytest -m smoke

# 執行無障礙性測試
pytest -m accessibility

# 執行效能測試
pytest -m performance

# 排除慢速測試
pytest -m "not slow"
```

### 顯示瀏覽器視窗

```bash
# Headed 模式（顯示瀏覽器）
pytest --headed

# Slow motion（減慢操作速度以便觀察）
pytest --headed --slowmo 1000
```

### 多瀏覽器測試

```bash
# 測試 Chromium
pytest --browser chromium

# 測試 Firefox
pytest --browser firefox

# 測試 WebKit (Safari)
pytest --browser webkit

# 測試所有瀏覽器
pytest --browser chromium --browser firefox --browser webkit
```

### 平行執行

```bash
# 使用 4 個 worker 平行執行
pytest -n 4
```

### 詳細輸出

```bash
# 顯示詳細資訊
pytest -v

# 顯示 print 輸出
pytest -s

# 顯示完整錯誤訊息
pytest --tb=long
```

## 測試報告

### HTML 報告

測試執行後會自動產生 HTML 報告：

```bash
# 報告位置
reports/report.html

# 在瀏覽器中開啟
start reports/report.html  # Windows
```

### Console 日誌

失敗的測試會自動儲存 Console 日誌：

```bash
reports/console_logs/
```

### Allure 報告（選用）

```bash
# 產生 Allure 報告
pytest --alluredir=reports/allure-results

# 查看報告
allure serve reports/allure-results
```

## 測試結構

```
tests/udb-frontend-integration-tests/
├── tests/
│   ├── __init__.py
│   └── test_statcard_loading.py    # StatCard 功能測試
├── conftest.py                      # Pytest 設定與 Fixtures
├── pytest.ini                       # Pytest 配置檔
├── requirements.txt                 # Python 依賴
└── README.md                        # 本文件
```

## 測試範圍

### ✅ 正常載入情境
- 所有卡片成功載入
- 結構化日誌輸出
- 並發控制（concurrency = 3）
- 載入時間記錄

### ✅ 錯誤處理情境
- 網路錯誤處理
- HTTP 500 錯誤
- Timeout (30秒) 處理

### ✅ 重試機制
- Exponential backoff 驗證
- 最大重試次數限制
- 手動重試按鈕功能

### ✅ 無障礙性 (Accessibility)
- ARIA 屬性驗證
- 鍵盤操作 (Tab, Enter, Space)

## 環境設定

### 修改測試目標 URL

編輯 `pytest.ini`:

```ini
[pytest]
base_url = https://your-test-environment.com
```

或使用命令列參數:

```bash
pytest --base-url=https://localhost:44300
```

### 瀏覽器設定

編輯 `pytest.ini`:

```ini
[pytest]
browser = chromium  # 可選: chromium, firefox, webkit
headed = true       # 顯示瀏覽器視窗
slowmo = 500        # 減慢操作速度（毫秒）
```

## Fixtures

### 內建 Fixtures

- `page` - Playwright Page 物件（自動建立與關閉）
- `context` - Browser Context
- `browser` - Browser 實例

### 自訂 Fixtures

- `stat_card_list_page` - 自動導覽至 StatCardList 頁面
- `mock_network_error` - Mock 網路錯誤
- `mock_http_error` - Mock HTTP 錯誤回應
- `mock_timeout` - Mock Timeout
- `wait_for_cards_loaded` - 等待所有卡片載入完成
- `get_console_logs` - 取得結構化 Console 日誌

### 使用範例

```python
def test_example(stat_card_list_page, mock_network_error):
    page = stat_card_list_page
    
    # Mock 網路錯誤
    mock_network_error('**/StatStudent/TourCard*')
    
    # 驗證錯誤處理
    page.reload()
    error_card = page.locator('.card-error')
    assert error_card.is_visible()
```

## CI/CD 整合

### Azure DevOps Pipeline

```yaml
- task: UsePythonVersion@0
  inputs:
    versionSpec: '3.10'

- script: |
    cd tests/udb-frontend-integration-tests
    pip install -r requirements.txt
    playwright install --with-deps chromium
  displayName: 'Install dependencies'

- script: |
    cd tests/udb-frontend-integration-tests
    pytest --base-url=$(TEST_BASE_URL) --browser chromium
  displayName: 'Run tests'

- task: PublishTestResults@2
  inputs:
    testResultsFiles: '**/reports/*.xml'
  condition: always()
```

### GitHub Actions

```yaml
- name: Setup Python
  uses: actions/setup-python@v4
  with:
    python-version: '3.10'

- name: Install dependencies
  run: |
    cd tests/udb-frontend-integration-tests
    pip install -r requirements.txt
    playwright install --with-deps chromium

- name: Run tests
  run: |
    cd tests/udb-frontend-integration-tests
    pytest --base-url=${{ secrets.TEST_BASE_URL }}

- name: Upload test results
  uses: actions/upload-artifact@v3
  if: always()
  with:
    name: test-reports
    path: tests/udb-frontend-integration-tests/reports/
```

## 疑難排解

### SSL 憑證錯誤

已在 `conftest.py` 中設定 `ignore_https_errors: True`。

### Timeout 錯誤

調整預設 timeout:

```python
page.set_default_timeout(60000)  # 60 秒
```

### 找不到元素

使用更穩定的等待方式:

```python
page.wait_for_selector('.card-error', state='visible', timeout=40000)
```

## 最佳實踐

1. **使用 Fixtures** - 避免重複程式碼
2. **適當使用 Markers** - 組織測試分類
3. **避免硬編碼延遲** - 使用 `wait_for_*` 方法
4. **Mock 外部依賴** - 確保測試穩定性
5. **平行執行** - 提升測試速度
6. **定期更新依賴** - 保持與最新版本相容

## 參考資源

- [Playwright Python 官方文件](https://playwright.dev/python/)
- [Pytest 官方文件](https://docs.pytest.org/)
- [pytest-playwright 套件](https://github.com/microsoft/playwright-pytest)
