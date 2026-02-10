"""基本連線測試"""
import pytest
from pathlib import Path
from playwright.sync_api import Page


def test_page_loads(stat_card_list_page: Page):
    """測試頁面是否載入"""
    # 檢查頁面標題
    title = stat_card_list_page.title()
    print(f"\n頁面標題: {title}")
    
    # 檢查是否有 StatCardLoader
    has_loader = stat_card_list_page.evaluate("typeof StatCardLoader !== 'undefined'")
    print(f"StatCardLoader 已載入: {has_loader}")
    
    # 檢查是否有 .partialContents 元素
    partial_contents = stat_card_list_page.locator('.partialContents')
    count = partial_contents.count()
    print(f"找到 {count} 個 .partialContents 元素")
    
    # 列印前 5 個 console 訊息
    if hasattr(stat_card_list_page, 'console_messages'):
        print(f"\nConsole 訊息 (共 {len(stat_card_list_page.console_messages)} 則):")
        for msg in stat_card_list_page.console_messages[:10]:
            print(f"  [{msg['type']}] {msg['text']}")
    
    # 截圖（輸出到 reports/screenshots/ 目錄）
    screenshot_dir = Path("reports/screenshots")
    screenshot_dir.mkdir(parents=True, exist_ok=True)
    screenshot_path = screenshot_dir / "test_page_loads.png"
    stat_card_list_page.screenshot(path=str(screenshot_path))
    print(f"\n已儲存截圖: {screenshot_path}")
    
    assert title is not None, "頁面應該有標題"
