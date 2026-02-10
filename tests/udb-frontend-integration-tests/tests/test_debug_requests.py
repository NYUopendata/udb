"""Debug測試：捕獲所有請求"""
import pytest
from playwright.sync_api import Page


def test_capture_all_requests(page: Page):
    """捕獲並打印所有請求 URL"""
    
    all_requests = []
    
    def handle_request(route):
        url = route.request.url
        all_requests.append(url)
        print(f"[Request] {url}")
        route.continue_()
    
    # 攔截所有請求
    page.context.route('**/*', handle_request)
    
    # 導覽到頁面
    base_url = "http://localhost:44300/udata"
    page.goto(f"{base_url}/StatCardList/University/0001/0001/測試大學", wait_until="domcontentloaded")
    
    # 等待一些請求
    page.wait_for_timeout(5000)
    
    print(f"\n[Total Requests]: {len(all_requests)}")
    print("\n[TourCard Requests]:")
    for url in all_requests:
        if 'TourCard' in url or 'tourcard' in url.lower():
            print(f"  - {url}")
