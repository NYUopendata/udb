"""
舊版篩選器解析 (DOM)
"""

from parsers.FilterParser import FilterParser
from entities import SelectFilter


class LegacyFilterParser(FilterParser):
    
    def parse(self, soup, url: str):
        filters = []
        
        # 直接找所有 select 元素
        form_selects = soup.find_all('select')
        
        if not form_selects:
            self.logger.print('[警告] 找不到篩選器元素')
            return filters
        
        self.logger.print(f'[成功] 找到 {len(form_selects)} 個 select 元素')
        
        for select in form_selects:
            filter_id = self._extract_filter_id(select)
            label = self._extract_label(select)
            
            # 提取選項（返回 values, cht_values 兩個列表）
            values, cht_values = self._extract_options(select)
            
            if filter_id and values:
                # 創建篩選器對象（4 個參數：name, chtName, options, chtOptions）
                filters.append(SelectFilter(filter_id, label, values, cht_values))
                self.logger.print(f'[篩選器] {label} ({filter_id}): {len(values)} 個選項')
        
        return filters
    
    def _try_selectors(self, soup, selectors):
        for selector in selectors:
            elements = soup.select(selector)
            if elements:
                return elements
        return []
    
    def _extract_filter_id(self, select):
        attrs = ['name', 'id', 'data-filter', 'data-filter-name']
        for attr in attrs:
            if select.has_attr(attr):
                return select[attr]
        return None
    
    def _extract_label(self, select):
        # 先找前面的 label 標籤
        label_tag = select.find_previous('label')
        if label_tag:
            text = label_tag.get_text(strip=True)
            # 移除尾部的冒號和空白
            return text.rstrip('：:').strip()
        
        if select.has_attr('data-label'):
            return select['data-label']
        
        if select.has_attr('aria-label'):
            return select['aria-label']
        
        if select.has_attr('title'):
            return select['title']
        
        return self._extract_filter_id(select) or '未知篩選器'
    
    def _extract_options(self, select) -> tuple:
        """提取選項值與顯示文字（返回兩個獨立列表）"""
        values = []
        cht_values = []
        
        option_tags = select.find_all('option')
        if option_tags:
            for opt in option_tags:
                # 值優先順序：value 屬性 > data-value > 文字內容
                if opt.get('value'):
                    values.append(opt['value'])
                elif opt.get('data-value'):
                    values.append(opt['data-value'])
                else:
                    values.append(opt.text.strip())
                
                # 顯示文字
                cht_values.append(opt.get_text(strip=True))
        
        return values, cht_values
