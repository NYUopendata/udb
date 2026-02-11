"""
新版篩選器解析 (API)
"""

from parsers.FilterParser import FilterParser
from parsers.LegacyFilterParser import LegacyFilterParser
from entities import SelectFilter


class APIFilterParser(FilterParser):
    
    def parse(self, soup, url: str):
        try:
            api_endpoint = self._extract_api_endpoint(soup, url)
            
            if not api_endpoint:
                self.logger.print('[警告] 找不到 API 端點，降級使用 DOM 解析')
                legacy_parser = LegacyFilterParser(self.requester, self.logger, self.setting)
                return legacy_parser.parse(soup, url)
            
            response = self.requester.get(api_endpoint)
            if not response:
                self.logger.print('[警告] API 請求失敗，降級使用 DOM 解析')
                legacy_parser = LegacyFilterParser(self.requester, self.logger, self.setting)
                return legacy_parser.parse(soup, url)
            
            filters = self._parse_json_response(response.json())
            return filters
            
        except Exception as e:
            self.logger.print(f'[錯誤] API 解析失敗: {str(e)}，降級使用 DOM 解析')
            legacy_parser = LegacyFilterParser(self.requester, self.logger, self.setting)
            return legacy_parser.parse(soup, url)
    
    def _extract_api_endpoint(self, soup, url: str):
        script_tags = soup.find_all('script', {'data-api-config': True})
        if script_tags:
            return script_tags[0].get('data-api-config')
        
        divs = soup.find_all('div', {'data-api-url': True})
        if divs:
            return divs[0].get('data-api-url')
        
        return None
    
    def _parse_json_response(self, json_data):
        filters = []
        
        if isinstance(json_data, dict):
            if 'filters' in json_data:
                json_data = json_data['filters']
            elif 'data' in json_data:
                json_data = json_data['data']
        
        if isinstance(json_data, list):
            for item in json_data:
                filter_id = item.get('id', item.get('name', ''))
                label = item.get('label', item.get('name', filter_id))
                options = item.get('options', [])
                
                if filter_id and options:
                    filters.append(SelectFilter(filter_id, label, options))
        
        return filters
