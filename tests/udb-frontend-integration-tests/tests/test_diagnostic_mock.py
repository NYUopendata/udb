"""
診斷測試：驗證 context.route 在 reload 後是否生效
"""
import pytest
from playwright.sync_api import Page, expect


def test_context_route_survives_reload(page: Page, base_url: str):
    """驗證 context.route 在 reload 後依然有效"""
    
    # 計數器
    request_count = [0]
    
    def handle_route(route):
        url = route.request.url
        if 'TourCard' in url:
            request_count[0] += 1
            print(f"[Mock] Intercepted TourCard request #{request_count[0]}: {url}")
        route.continue_()
    
    # 設置 context-level route (使用 **/* 匹配所有請求)
    page.context.route('**/*', handle_route)
    
    # 導覽到頁面
    url = f"{base_url}/StatCardList/University/0001/0001/測試大學"
    page.goto(url, wait_until="domcontentloaded")
    
    # 等待一些請求
    page.wait_for_timeout(5000)
    print(f"[After first load] TourCard Request count: {request_count[0]}")
    
    # Reload 頁面
    page.reload(wait_until="domcontentloaded")
    
    # 等待更多請求
    page.wait_for_timeout(5000)
    print(f"[After reload] TourCard Request count: {request_count[0]}")
    
    # 驗證 reload 後有攔截到請求
    assert request_count[0] > 0, f"應該攔截到 TourCard 請求，實際 {request_count[0]}"
    
    # 清理
    page.context.unroute_all()


def test_check_page_structure(page: Page, base_url: str):
    """檢查頁面結構和 Console 錯誤"""
    
    console_messages = []
    errors = []
    
    def log_console(msg):
        console_messages.append(f"[{msg.type}] {msg.text}")
        if msg.type in ['error', 'warning']:
            errors.append(msg.text)
    
    page.on("console", log_console)
    page.on("pageerror", lambda err: errors.append(str(err)))
    
    # 導覽到頁面
    url = f"{base_url}/StatCardList/University/0001/0001/測試大學"
    page.goto(url, wait_until="domcontentloaded")
    
    # 等待載入
    page.wait_for_timeout(5000)
    
    # 檢查卡片容器
    containers = page.locator('.partialContents').count()
    print(f"\n[Containers (.partialContents)]: {containers}")
    
    # 檢查 StatCardLoader script
    loader_script = page.locator('script[src*="StatCardLoader"]').count()
    print(f"[StatCardLoader script]: {loader_script}")
    
    # 檢查 window.StatCardLoader
    has_loader = page.evaluate("() => typeof window.StatCardLoader !== 'undefined'")
    print(f"[window.StatCardLoader exists]: {has_loader}")
    
    # 檢查 Errors
    print(f"\n[Console Errors]: {len(errors)}")
    for err in errors[:5]:
        print(f"  - {err}")
    
    # 檢查所有 console 訊息
    print(f"\n[All Console Messages]: {len(console_messages)}")
    for msg in console_messages[:10]:
        print(f"  - {msg}")


if __name__ == "__main__":
    pytest.main([__file__, "-v", "-s"])
