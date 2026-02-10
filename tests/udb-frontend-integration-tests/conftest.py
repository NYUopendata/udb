"""
Pytest 全域設定與 Fixtures
"""
import pytest
from playwright.sync_api import Page, Browser, BrowserContext
from typing import Generator
import json
from datetime import datetime


@pytest.fixture(scope="session")
def base_url():
    """Base URL for the application"""
    return "http://localhost:44300/udata"


@pytest.fixture(scope="session")
def browser_context_args(browser_context_args):
    """瀏覽器 Context 設定"""
    return {
        **browser_context_args,
        "viewport": {"width": 1280, "height": 720},
        "ignore_https_errors": True,
        "extra_http_headers": {
            "X-Test-Source": "Playwright-Python"
        }
    }


@pytest.fixture(scope="function")
def page(context: BrowserContext) -> Generator[Page, None, None]:
    """頁面 Fixture（每個測試獨立）"""
    page = context.new_page()
    
    # 設定預設 timeout
    page.set_default_timeout(35000)
    
    # 收集 Console 訊息
    console_messages = []
    
    def handle_console(msg):
        console_messages.append({
            "type": msg.type,
            "text": msg.text,
            "timestamp": datetime.now().isoformat()
        })
    
    page.on("console", handle_console)
    
    # 將 console_messages 附加到 page 以便測試存取
    page.console_messages = console_messages
    
    yield page
    
    # 測試完成後儲存 console 日誌（如果測試失敗）
    if hasattr(page, '_test_failed') and page._test_failed:
        save_console_logs(console_messages, page._test_name)
    
    page.close()


@pytest.fixture(scope="function", autouse=True)
def mark_test_failure(request, page):
    """標記測試失敗（用於條件式日誌儲存）"""
    page._test_name = request.node.name
    page._test_failed = False
    
    yield
    
    if request.node.rep_call.failed if hasattr(request.node, 'rep_call') else False:
        page._test_failed = True


@pytest.hookimpl(tryfirst=True, hookwrapper=True)
def pytest_runtest_makereport(item, call):
    """Hook: 捕捉測試結果"""
    outcome = yield
    rep = outcome.get_result()
    setattr(item, f"rep_{rep.when}", rep)


def save_console_logs(messages, test_name):
    """儲存 Console 日誌到檔案"""
    import os
    os.makedirs("reports/console_logs", exist_ok=True)
    
    filename = f"reports/console_logs/{test_name}_{datetime.now().strftime('%Y%m%d_%H%M%S')}.json"
    with open(filename, 'w', encoding='utf-8') as f:
        json.dump(messages, f, ensure_ascii=False, indent=2)


@pytest.fixture
def stat_card_list_page(page: Page, base_url: str):
    """導覽至 StatCardList 頁面"""
    url = f"{base_url}/StatCardList/University/0001/0001/測試大學"
    page.goto(url, wait_until="domcontentloaded")
    yield page
    # 清理：測試結束後移除所有 context-level routes
    # 避免影響後續測試
    try:
        page.context.unroute_all()
    except:
        pass  # 如果 context 已關閉則忽略


@pytest.fixture
def mock_network_error(page: Page):
    """Mock 網路錯誤（使用 context-level route，在 reload 後依然有效）"""
    def mock_error(pattern: str):
        def handle_route(route):
            # 檢查 URL 是否實際匹配（Pattern 可能不總是正確工作）
            url = route.request.url
            if 'TourCard' in url:
                route.abort("failed")
            else:
                route.continue_()
        page.context.route('**/*', handle_route)
    return mock_error


@pytest.fixture
def mock_http_error(page: Page):
    """Mock HTTP 錯誤回應（使用 context-level route，在 reload 後依然有效）"""
    def mock_error(pattern: str, status_code: int = 500):
        def handle_route(route):
            url = route.request.url
            if 'TourCard' in url:
                route.fulfill(
                    status=status_code,
                    content_type="text/html",
                    body="Internal Server Error"
                )
            else:
                route.continue_()
        page.context.route('**/*', handle_route)
    return mock_error


@pytest.fixture
def mock_timeout(page: Page):
    """Mock Timeout（模擬超時，使用 context-level route，在 reload 後依然有效）"""
    def mock_timeout_error(pattern: str):
        def handle_route(route):
            url = route.request.url
            if 'TourCard' in url:
                # 使用 abort('timedout') 模擬 timeout 錯誤
                route.abort('timedout')
            else:
                route.continue_()
        page.context.route('**/*', handle_route)
    return mock_timeout_error


@pytest.fixture
def wait_for_cards_loaded(page: Page):
    """等待所有卡片載入完成"""
    def wait(timeout: int = 40000):
        page.wait_for_function(
            """() => {
                const loaders = document.querySelectorAll('.loader:not(.hidden)');
                const allCards = document.querySelectorAll('.card.h-100');
                // 排除錯誤卡片與包含重試 spinner 的卡片，只計算成功載入的卡片
                const successfulCards = Array.from(allCards).filter(card => {
                    const isErrorCard = card.classList.contains('card-error');
                    const hasRetrySpinner = card.querySelector('.spinner-border') !== null;
                    return !isErrorCard && !hasRetrySpinner;
                });
                const totalContainers = document.querySelectorAll('.partialContents').length;
                // 寬鬆條件：至少 90% 的「成功載入」卡片已出現
                // 且可見的 loader 少於 10%
                return loaders.length <= totalContainers * 0.1 && successfulCards.length >= totalContainers * 0.9;
            }""",
            timeout=timeout
        )
    return wait


@pytest.fixture
def get_console_logs(page: Page):
    """取得結構化 Console 日誌"""
    def get_logs(level: str = None):
        logs = []
        for msg in page.console_messages:
            if level and msg['type'] != level:
                continue
            
            # 嘗試解析 JSON
            try:
                parsed = json.loads(msg['text'])
                logs.append(parsed)
            except:
                logs.append(msg)
        
        return logs
    return get_logs
