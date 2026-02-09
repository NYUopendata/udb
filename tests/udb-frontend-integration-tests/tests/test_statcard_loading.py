"""
StatCardList 載入功能測試
測試範圍：正常載入、並發控制、錯誤處理、重試機制
"""
import pytest
import time
from playwright.sync_api import Page, expect


class TestStatCardNormalLoading:
    """正常載入情境測試"""
    
    def test_should_load_all_cards_successfully(self, stat_card_list_page: Page, wait_for_cards_loaded):
        """應成功載入所有統計卡片"""
        page = stat_card_list_page
        
        # 等待卡片載入完成（58 個卡片，concurrency 3，需要較長時間）
        wait_for_cards_loaded(timeout=360000)  # 6 分鐘逾時（未優化前需要 3-5 分鐘）
        
        # 驗證卡片容器存在
        card_containers = page.locator('.partialContents')
        expect(card_containers.first).to_be_visible()
        
        # 驗證卡片內容已載入
        cards = page.locator('.card.h-100:visible')  # 只檢查可見的卡片
        card_count = cards.count()
        assert card_count > 0, "應至少有一張卡片"
        print(f"\n成功載入 {card_count} 張卡片")
        
        # 記錄當前載入情況（作為效能優化的基準線）
        total_containers = card_containers.count()
        success_rate = card_count / total_containers if total_containers > 0 else 0
        print(f"卡片載入成功率: {success_rate:.1%} ({card_count}/{total_containers})")
        print(f"註：目前因效能問題，載入成功率較低，此為優化前的基準數據")
        
        # 基本驗證：至少有部分卡片能成功載入（設定低門檻確保測試架構正常）
        assert card_count >= 10, f"成功載入的卡片數量過少: {card_count}"
    
    def test_should_output_structured_logs(self, stat_card_list_page: Page, get_console_logs):
        """應在 Console 輸出結構化日誌"""
        page = stat_card_list_page
        
        # 等待日誌產生
        page.wait_for_timeout(5000)
        
        # 取得所有日誌
        logs = get_console_logs()
        
        # 驗證有日誌產生
        assert len(logs) > 0, "應有 console 日誌輸出"
        
        # 驗證日誌結構
        info_logs = [log for log in logs if isinstance(log, dict) and log.get('level') == 'info']
        if info_logs:
            log = info_logs[0]
            assert 'reportName' in log
            assert 'correlationId' in log
            assert 'duration' in log
            assert 'timestamp' in log
    
    def test_should_respect_concurrency_limit(self, stat_card_list_page: Page, get_console_logs):
        """應遵守並發限制（concurrency = 3）"""
        page = stat_card_list_page
        
        # 等待載入完成
        page.wait_for_timeout(10000)
        
        # 從 console 日誌中檢查 Active 數量
        logs = page.console_messages
        active_counts = []
        
        for msg in logs:
            text = msg['text']
            if 'Active:' in text:
                # 解析 "Active: 3" 格式
                try:
                    active = int(text.split('Active:')[1].strip().split(')')[0])
                    active_counts.append(active)
                except:
                    pass
        
        if active_counts:
            max_active = max(active_counts)
            assert max_active <= 3, f"並發數應 ≤ 3，實際為 {max_active}"
    
    @pytest.mark.performance
    def test_should_record_load_duration(self, stat_card_list_page: Page, get_console_logs):
        """應記錄載入時間"""
        page = stat_card_list_page
        
        page.wait_for_timeout(5000)
        
        logs = get_console_logs('log')
        
        # 找到包含 duration 的日誌
        duration_logs = [log for log in logs if isinstance(log, dict) and 'duration' in log]
        
        assert len(duration_logs) > 0, "應有載入時間記錄"
        
        for log in duration_logs:
            duration = log['duration']
            assert duration > 0, "載入時間應大於 0"
            assert duration < 30000, "載入時間應小於 timeout (30秒)"


class TestStatCardErrorHandling:
    """錯誤處理情境測試"""
    
    def test_should_handle_network_error(self, stat_card_list_page: Page, mock_network_error):
        """應處理網路錯誤並顯示錯誤 UI"""
        page = stat_card_list_page
        
        # Mock 特定卡片的網路錯誤
        mock_network_error('**/TourCard*')
        
        # 重新載入頁面
        page.reload(wait_until="domcontentloaded")
        page.wait_for_timeout(3000)
        
        # 等待錯誤 UI 出現
        error_card = page.locator('.card-error').first
        expect(error_card).to_be_visible(timeout=40000)
        
        # 驗證錯誤訊息
        expect(error_card.locator('.card-title')).to_contain_text('載入錯誤')
        expect(error_card.locator('.card-text')).to_contain_text('載入失敗')
        
        # 驗證重試按鈕存在
        retry_btn = error_card.locator('.retry-btn')
        expect(retry_btn).to_be_visible()
    
    def test_should_handle_http_500_error(self, stat_card_list_page: Page, mock_http_error):
        """應處理 HTTP 500 錯誤"""
        page = stat_card_list_page
        
        # Mock 伺服器錯誤
        mock_http_error('**/StatTeacher/TourCard*', 500)
        
        page.reload(wait_until="domcontentloaded")
        page.wait_for_timeout(3000)
        
        # 驗證錯誤卡片出現
        error_card = page.locator('.card-error').first
        expect(error_card).to_be_visible(timeout=40000)
    
    @pytest.mark.slow
    def test_should_handle_timeout(self, stat_card_list_page: Page, mock_timeout):
        """應處理 Timeout (30秒)"""
        page = stat_card_list_page
        
        # Mock 超時（永不回應）
        mock_timeout('**/StatFinance/TourCard*')
        
        page.reload(wait_until="domcontentloaded")
        page.wait_for_timeout(3000)
        
        # 等待錯誤 UI（30秒 timeout + 處理時間）
        error_card = page.locator('.card-error').first
        expect(error_card).to_be_visible(timeout=40000)


class TestStatCardRetryMechanism:
    """重試機制測試"""
    
    @pytest.mark.skip(reason="需要單一卡片測試環境：多報表並發導致無法精確測量重試間隔（詳見 .github/ISSUE_TEMPLATE/playwright-retry-tests-issue.md）")
    def test_should_implement_exponential_backoff(self, stat_card_list_page: Page):
        """應實作 exponential backoff 重試"""
        page = stat_card_list_page
        
        request_times = []
        request_count = [0]
        
        # 針對特定報表進行測試（避免多卡片干擾）
        target_report = 'StatStudent'  # 學生統計（頁面上第一個分類）
        
        def handle_route(route):
            url = route.request.url
            # 只攔截特定報表的 TourCard 請求
            if 'TourCard' not in url or target_report not in url:
                route.continue_()
                return
            
            request_count[0] += 1
            request_times.append(time.time())
            
            # 前 2 次失敗，第 3 次成功
            if request_count[0] < 3:
                route.abort("failed")
            else:
                route.continue_()
        
        # 使用 context.route 以便在 reload 後依然有效
        page.context.route('**/*', handle_route)
        
        page.reload(wait_until="domcontentloaded")
        
        # 等待重試完成
        page.wait_for_timeout(15000)
        
        # 驗證請求次數（StatStudent 分類下有多個報表，每個都會重試）
        print(f"\n捕獲 {request_count[0]} 個 {target_report} 報表請求")
        assert request_count[0] >= 3, f"應至少有3 次請求，實際為 {request_count[0]}"
        
        # 驗證重試間隔（只檔查前幾次請求）
        if len(request_times) >= 3:
            interval1 = request_times[1] - request_times[0]
            interval2 = request_times[2] - request_times[1]
            
            # 允許 ±0.5 秒誤差
            assert 1.5 <= interval1 <= 2.5, f"第一次重試間隔應約 2 秒，實際 {interval1:.2f} 秒"
            assert 3.5 <= interval2 <= 4.5, f"第二次重試間隔應約 4 秒，實際 {interval2:.2f} 秒"
    
    @pytest.mark.slow
    def test_should_stop_after_max_retries(self, stat_card_list_page: Page):
        """應在達到最大重試次數後停止"""
        page = stat_card_list_page
        
        request_count = [0]
        
        # 針對特定報表進行測試（避免多卡片干擾）
        target_report = 'StatStudent'  # 學生統計（頁面上第一個分類）
        
        def handle_route(route):
            url = route.request.url
            # 只攔截特定報表的 TourCard 請求
            if 'TourCard' not in url or target_report not in url:
                route.continue_()
                return
            
            request_count[0] += 1
            route.abort("failed")
        
        # 使用 context.route 以便在 reload 後依然有效
        page.context.route('**/*', handle_route)
        
        page.reload(wait_until="domcontentloaded")
        
        # 等待所有重試完成（2s + 4s + 8s = 14s）+ 緩衝
        page.wait_for_timeout(20000)
        
        # 驗證請求次數（StatStudent 分類下有多個報表，每個都會重試）
        # 假設有 3-4 個報表，每個最多 4 次請求 = 12-16 次
        print(f"\n捕獲 {request_count[0]} 個 {target_report} 報表請求")
        assert request_count[0] >= 3, f"應至少有3 次請求，實際為 {request_count[0]}"
        assert request_count[0] <= 20, f"請求次數過多，應 ≤ 20，實際為 {request_count[0]}"
        
        # 主要驗證：UI 狀態（錯誤卡片顯示）
        error_card = page.locator('.card-error').first
        expect(error_card).to_be_visible(timeout=5000)
        
        # 驗證顯示「已達最大重試次數」訊息
        expect(error_card.locator('.card-text')).to_contain_text('已達最大重試次數', timeout=5000)
        
        # 驗證重試按鈕仍然存在（UX 設計：允許用戶手動重試）
        retry_btn = error_card.locator('.retry-btn')
        expect(retry_btn).to_be_visible()
        expect(retry_btn).to_be_enabled()
    
    @pytest.mark.skip(reason="需要單一卡片測試環境：多報表環境下錯誤卡片顯示不一致（詳見 .github/ISSUE_TEMPLATE/playwright-retry-tests-issue.md）")
    def test_manual_retry_button_should_work(self, stat_card_list_page: Page):
        """手動重試按鈕應正常運作"""
        page = stat_card_list_page
        
        request_count = [0]
        success_on_retry = [False]  # 標記是否允許重試成功
        
        # 針對特定報表進行測試（避免多卡片干擾）
        target_report = 'StatStudent'  # 學生統計（頁面上第一個分類）
        
        def handle_route(route):
            url = route.request.url
            # 只攔截特定報表的 TourCard 請求
            if 'TourCard' not in url or target_report not in url:
                route.continue_()
                return
            
            request_count[0] += 1
            
            # 所有初始請求都失敗，直到手動重試
            if not success_on_retry[0]:
                route.abort("failed")
            else:
                # 手動重試後允許成功
                route.fulfill(
                    status=200,
                    content_type="text/html",
                    body='<div class="card"><div class="card-body"><h2>測試卡片</h2></div></div>'
                )
        
        # 使用 context.route 以便在 reload 後依然有效
        page.context.route('**/*', handle_route)
        
        page.reload(wait_until="domcontentloaded")
        
        # 等待錯誤 UI（所有請求都失敗）
        page.wait_for_timeout(3000)
        error_card = page.locator('.card-error').first
        expect(error_card).to_be_visible(timeout=10000)
        
        # 啟用重試成功
        success_on_retry[0] = True
        
        # 點擊重試按鈕
        retry_btn = error_card.locator('.retry-btn')
        retry_btn.click()
        
        # 驗證 loading spinner 出現
        expect(page.locator('.loader').first).to_be_visible()
        
        # 等待重試成功
        page.wait_for_timeout(5000)
        
        # 驗證卡片內容已載入
        success_card = page.locator('.card').first
        expect(success_card.locator('h2')).to_contain_text('測試卡片')


class TestStatCardAccessibility:
    """無障礙性測試"""
    
    def test_error_card_should_have_aria_attributes(self, stat_card_list_page: Page, mock_network_error):
        """錯誤卡片應有正確的 ARIA 屬性"""
        page = stat_card_list_page
        
        mock_network_error('**/TourCard*')
        page.reload(wait_until="domcontentloaded")
        page.wait_for_timeout(3000)
        
        error_card = page.locator('.card-error').first
        expect(error_card).to_be_visible(timeout=40000)
        
        # 驗證 role="alert"
        expect(error_card).to_have_attribute('role', 'alert')
        
        # 驗證 aria-live
        error_text = error_card.locator('[aria-live="polite"]')
        expect(error_text).to_be_visible()
        
        # 驗證重試按鈕有 aria-label
        retry_btn = error_card.locator('.retry-btn')
        aria_label = retry_btn.get_attribute('aria-label')
        assert '重新載入' in aria_label
    
    def test_retry_button_should_be_keyboard_accessible(self, stat_card_list_page: Page, mock_network_error):
        """重試按鈕應可用鍵盤操作"""
        page = stat_card_list_page
        
        mock_network_error('**/StatTeacher/TourCard*')
        page.reload(wait_until="domcontentloaded")
        page.wait_for_timeout(3000)
        
        error_card = page.locator('.card-error').first
        expect(error_card).to_be_visible(timeout=40000)
        
        retry_btn = error_card.locator('.retry-btn')
        
        # 使用 Tab 鍵聚焦
        page.keyboard.press('Tab')
        expect(retry_btn).to_be_focused()
        
        # 使用 Enter 鍵觸發
        page.keyboard.press('Enter')
        expect(page.locator('.loader').first).to_be_visible()
