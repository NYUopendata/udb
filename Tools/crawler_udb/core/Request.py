"""
HTTP 請求封裝模組
提供統一的請求介面與延遲機制
"""

import time
import requests
from requests.models import Response
import core.FileReader as FileReader


class RequestHandler:
    """HTTP 請求處理器"""
    
    def __init__(self):
        setting = FileReader.GetSetting()
        self.delay_time = 0.5 if setting is None else float(setting.get('delayTime', 0.5))
        self.api_version = setting.get('apiVersion', 'legacy') if setting else 'legacy'
        self.base_url = setting.get('apiBaseUrl', '') if setting else ''
        self.timeout = setting.get('requestTimeout', 30) if setting else 30
    
    def delay(self):
        """延遲機制（避免伺服器負載）"""
        time.sleep(self.delay_time)
    
    def get(self, url: str, retry: int = 3) -> Response:
        """GET 請求（含重試機制）"""
        for attempt in range(retry):
            try:
                response = requests.get(url, timeout=self.timeout)
                response.raise_for_status()
                self.delay()
                return response
            except requests.exceptions.RequestException as e:
                if attempt == retry - 1:
                    raise Exception(f'GET 請求失敗 ({retry} 次重試): {url}, 錯誤: {str(e)}')
                time.sleep(2 ** attempt)  # 指數退避
        
        raise Exception(f'GET 請求失敗: {url}')
    
    def post_legacy(self, url: str, data: str, retry: int = 3) -> Response:
        """舊版 POST（表單格式）"""
        headers = {
            'Host': 'udb.moe.edu.tw',
            'Content-Type': 'application/x-www-form-urlencoded charset=UTF-8;',
            'X-Requested-With': 'XMLHttpRequest',
            'Origin': 'https://udb.moe.edu.tw'
        }
        
        for attempt in range(retry):
            try:
                response = requests.post(url, headers=headers, data=data, timeout=self.timeout)
                response.raise_for_status()
                self.delay()
                return response
            except requests.exceptions.RequestException as e:
                if attempt == retry - 1:
                    raise Exception(f'POST 請求失敗 ({retry} 次重試): {url}, 錯誤: {str(e)}')
                time.sleep(2 ** attempt)
        
        raise Exception(f'POST 請求失敗: {url}')
    
    def post_json(self, url: str, json_data: dict, csrf_token: str = None, retry: int = 3) -> Response:
        """新版 POST（JSON API）"""
        headers = {
            'Content-Type': 'application/json',
            'Accept': 'application/json',
        }
        
        if csrf_token:
            headers['X-CSRF-Token'] = csrf_token
        
        for attempt in range(retry):
            try:
                response = requests.post(url, headers=headers, json=json_data, timeout=self.timeout)
                response.raise_for_status()
                self.delay()
                return response
            except requests.exceptions.RequestException as e:
                if attempt == retry - 1:
                    raise Exception(f'POST JSON 請求失敗 ({retry} 次重試): {url}, 錯誤: {str(e)}')
                time.sleep(2 ** attempt)
        
        raise Exception(f'POST JSON 請求失敗: {url}')
    
    def post(self, url: str, data, csrf_token: str = None) -> Response:
        """自動判斷版本的 POST 請求"""
        if self.api_version == 'v1':
            return self.post_json(url, data, csrf_token)
        else:
            return self.post_legacy(url, data)


# 全域實例（向後相容）
_handler = RequestHandler()

def get(url: str) -> Response:
    """全域 GET 請求"""
    return _handler.get(url)

def post(url: str, data) -> Response:
    """全域 POST 請求"""
    return _handler.post(url, data)

def delay():
    """全域延遲"""
    _handler.delay()
