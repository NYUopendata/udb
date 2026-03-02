"""
UDB 爬蟲引擎
"""

from bs4 import BeautifulSoup
from concurrent.futures import ThreadPoolExecutor, as_completed
from datetime import datetime
from entities import Result, TableData
from parsers import LegacyFilterParser, APIFilterParser
from core.Logger import Logger
from core.Request import RequestHandler
import core.FileReader as FR
import csv


class UdbCrawler:
    def __init__(self, logger: Logger):
        import os
        script_dir = os.path.dirname(os.path.abspath(__file__))
        setting_path = os.path.join(script_dir, '.env')
        
        setting = FR.GetSetting(setting_path)
        if not setting:
            raise Exception('無法讀取 .env 設定檔')
        
        self.requester = RequestHandler()
        self.logger = logger
        self.rootUrl = setting.get('ROOT_URL', 'https://udb.moe.edu.tw')
        self.url = setting.get('BASE_URL', 'https://udb.moe.edu.tw/udata/ReportCategories')
        self.delay = float(setting.get('DELAY', 0.5))
        self.max_workers = int(setting.get('MAX_WORKERS', 5))
        
        # 載入參數映射 (ddlYearList -> Year)
        self.parametersDict = setting.get('parametersDict', {})
        
        # 篩選器模式設定
        self.filter_mode = setting.get('FILTER_MODE', 'year_only')  # all / limited / year_only
        self.filter_names = setting.get('FILTER_NAMES', 'ddlYearList')  # 逗號分隔的篩選器名稱
        self.year_filter_name = setting.get('YEAR_FILTER_NAME', 'ddlYearList')
        
        # 表冊查詢模式設定
        self.table_mode = setting.get('TABLE_MODE', 'all')  # all / single
        self.single_table = setting.get('SINGLE_TABLE', '')  # 單表關鍵字
        
        # 輸出路徑設定
        self.output_csv_path = setting.get('OUTPUT_CSV_PATH', '.\\crawler_result_csv')
        self.output_excel_path = setting.get('OUTPUT_EXCEL_PATH', '.\\crawler_result_excel')
        self.output_validation_path = setting.get('OUTPUT_VALIDATION_PATH', '.\\validation_result')
        
        self.filter_parser = self._detect_filter_parser(setting)
        
        self.logger.print(f'[設定] 目標網址: {self.url}')
        self.logger.print(f'[設定] 延遲時間: {self.delay}s')
        self.logger.print(f'[設定] 執行緒數: {self.max_workers}\n')
    
    def _detect_filter_parser(self, setting):
        parser_type = setting.get('FILTER_PARSER_TYPE', 'Legacy')
        self.logger.print(f'[設定] 篩選器解析模式: {parser_type}')
        
        # 顯示篩選器模式
        if self.filter_mode == 'all':
            self.logger.print(f'[設定] 篩選器模式: 全部組合')
        elif self.filter_mode == 'limited':
            filter_list = self.filter_names.split(',')
            self.logger.print(f'[設定] 篩選器模式: 限定篩選器 ({len(filter_list)} 個: {self.filter_names})')
        else:  # year_only
            self.logger.print(f'[設定] 篩選器模式: 僅年度 ({self.year_filter_name})')
        
        # 顯示表冊查詢模式
        if self.table_mode == 'single':
            self.logger.print(f'[設定] 表冊模式: 單表查詢 (關鍵字: {self.single_table})')
        else:
            self.logger.print(f'[設定] 表冊模式: 全部表冊')
        
        if parser_type.lower() == 'api':
            return APIFilterParser(self.requester, self.logger, setting)
        else:
            return LegacyFilterParser(self.requester, self.logger, setting)
    
    def fetch_table_data(self, url: str):
        """抓取表冊清單（兩層結構：類別 -> 表冊）"""
        self.logger.print(f'[抓取] 正在抓取類別清單: {url}')
        
        try:
            response = self.requester.get(url)
            if not response:
                return []
            
            soup = BeautifulSoup(response.text, 'html.parser')
            
            # 第一層：抓取類別連結
            category_links = soup.select('a[href*="DetailReportList"]')
            
            if not category_links:
                self.logger.print('[失敗] 找不到類別連結')
                return []
            
            self.logger.print(f'[成功] 找到 {len(category_links)} 個類別')
            
            # 第二層：從每個類別抓取表冊
            table_list = []
            for cat_link in category_links:
                cat_name = cat_link.get_text(strip=True)
                if cat_name in ['More', '更多']:
                    continue
                
                cat_url = cat_link.get('href', '')
                if not cat_url.startswith('http'):
                    cat_url = self.rootUrl + cat_url
                
                self.logger.print(f'[處理] 類別: {cat_name}')
                
                # 抓取該類別下的表冊
                cat_response = self.requester.get(cat_url)
                if not cat_response:
                    continue
                
                cat_soup = BeautifulSoup(cat_response.text, 'html.parser')
                
                # 找真正的表冊連結（包含 /Index 的）
                table_links = cat_soup.select('a[href*="/Index"]')
                
                for link in table_links:
                    table_name = link.get_text(strip=True)
                    table_url = link.get('href', '')
                    
                    # 過濾掉首頁、導覽等連結
                    if not table_name or table_name in ['首頁', '網站導覽', '']:
                        continue
                    
                    if 'DetailReportList' not in table_url:
                        continue
                    
                    if not table_url.startswith('http'):
                        table_url = self.rootUrl + table_url
                    
                    table_list.append(TableData(table_name, table_url))
                
                self.logger.print(f'[完成] {cat_name}: 找到 {len([t for t in table_list if cat_name in t.url])} 張表冊')
            
            # 單表過濾
            if self.table_mode == 'single' and self.single_table:
                original_count = len(table_list)
                table_list = [t for t in table_list if self.single_table.lower() in t.name.lower()]
                self.logger.print(f'[過濾] 單表模式: 從 {original_count} 張過濾到 {len(table_list)} 張（關鍵字: {self.single_table}）')
            
            self.logger.print(f'[成功] 總共找到 {len(table_list)} 張表冊\n')
            return table_list
            
        except Exception as e:
            self.logger.print(f'[失敗] 抓取表冊清單失敗: {str(e)}')
            import traceback
            traceback.print_exc()
            return []
    
    def fetch_category(self, table: TableData):
        self.logger.print(f'[處理] 表冊: {table.name}')
        self.logger.print(f'[處理] 網址: {table.url}')
        
        try:
            response = self.requester.get(table.url)
            if not response:
                self.logger.print('[失敗] 無法取得頁面內容')
                return None
            
            soup = BeautifulSoup(response.text, 'html.parser')
            filters = self.filter_parser.parse(soup, table.url)
            
            if not filters:
                self.logger.print('[警告] 未找到篩選條件')
                result = Result(table.name)
                result.addDetail('無篩選條件', '-', 0)
                return result
            
            self.logger.print(f'[成功] 找到 {len(filters)} 個篩選器')
            
            result = Result(table.name)
            detail_count = 0
            
            # 根據篩選器模式決定要查詢哪些篩選器
            if self.filter_mode == 'all':
                # 全部篩選器都查詢
                filters_to_query = filters
            elif self.filter_mode == 'limited':
                # 只查詢指定的篩選器（保持原始順序）
                filter_name_list = [name.strip() for name in self.filter_names.split(',')]
                filters_to_query = [f for f in filters if f.name in filter_name_list]
                self.logger.print(f'[過濾] 限定模式：從 {len(filters)} 個篩選器過濾到 {len(filters_to_query)} 個')
            else:  # year_only
                # 只查詢年度篩選器
                filters_to_query = [f for f in filters if f.name == self.year_filter_name]
                self.logger.print(f'[過濾] 年度模式：從 {len(filters)} 個篩選器過濾到 {len(filters_to_query)} 個')
            
            # 根據 ARCHITECTURE.md：按照網頁順序逐一查詢每個篩選器
            for filter_obj in filters_to_query:
                # 判斷是否為學校篩選器（特殊處理：僅統計數量，不逐一查詢）
                if filter_obj.name == 'ddluniversityList':
                    # 取得所有學校選項（排除空值）
                    all_schools = [opt for opt in filter_obj.options if opt != '']
                    school_count = len(all_schools)
                    
                    # 查詢選取全部學校的筆數
                    all_schools_count = self._query_data_count_with_all_values(
                        table.filterUrl, filter_obj.name, all_schools)
                    result.addDetail(filter_obj.chtName, str(school_count), all_schools_count)
                    self.logger.print(f'[篩選] {filter_obj.chtName} = {school_count}，共 {all_schools_count} 筆')
                    detail_count += 1
                    
                    # 添加「不篩選」記錄（查詢不加學校篩選的總筆數）
                    unfiltered_count = self._query_data_count(table.filterUrl, filter_obj.name, '')
                    result.addDetail('不篩選', '-', unfiltered_count)
                    self.logger.print(f'[篩選] 不篩選 = -，共 {unfiltered_count} 筆')
                    detail_count += 1
                    continue  # 學校篩選器不逐一查詢每個學校
                
                # 一般篩選器處理
                # 首先計算該篩選器所有選項的總筆數
                all_options = [opt for opt in filter_obj.options if opt != '']
                if all_options:
                    # 查詢該篩選器所有值的總筆數
                    total_count = self._query_data_count_with_all_values(
                        table.filterUrl, filter_obj.name, all_options)
                    result.addDetail(filter_obj.chtName, '總計', total_count)
                    self.logger.print(f'[篩選] {filter_obj.chtName} = 總計，共 {total_count} 筆')
                    detail_count += 1
                
                # 逐一查詢每個選項的資料筆數
                for i, option_value in enumerate(filter_obj.options):
                    if option_value == '':
                        continue
                    
                    # 使用對應索引取得中文顯示文字
                    option_text = filter_obj.chtOptions[i] if i < len(filter_obj.chtOptions) else option_value
                    
                    # 查詢該篩選條件的資料筆數
                    data_count = self._query_data_count(table.filterUrl, filter_obj.name, option_value)
                    
                    result.addDetail(filter_obj.chtName, option_text, data_count)
                    self.logger.print(f'[篩選] {filter_obj.chtName} = {option_text}，共 {data_count} 筆')
                    detail_count += 1
            
            self.logger.print(f'[完成] 產生 {detail_count} 筆明細\n')
            return result
            
        except Exception as e:
            self.logger.print(f'[失敗] 處理表冊失敗: {str(e)}\n')
            return None
    
    def _query_data_count(self, filter_url: str, filter_name: str, filter_value: str) -> int:
        """
        查詢指定篩選條件的資料筆數
        根據 ARCHITECTURE.md：POST form-urlencoded 格式到 Filter API
        支援空字串查詢（不篩選）
        """
        try:
            import json
            
            # 映射參數名稱 (ddlYearList -> Year)
            api_param_name = self.parametersDict.get(filter_name, filter_name)
            
            # 建構參數（參考舊版格式）
            parameters = {
                'PageSize': '10',
                'PageNumber': 1
            }
            
            # 如果 filter_value 不為空，才加入篩選條件（空字串表示不篩選）
            if filter_value != '':
                parameters[api_param_name] = [filter_value]  # 使用映射後的參數名
            
            # POST 請求
            data_str = f'parameters={json.dumps(parameters)}'
            response = self.requester.post(filter_url, data_str)
            
            if not response:
                return 0
            
            # 解析 HTML 取得筆數
            soup = BeautifulSoup(response.text, 'html.parser')
            
            # 新版選擇器：.pagination span.page-link
            count_element = soup.select_one('.pagination span.page-link')
            if count_element:
                # 解析 "共有85586項結果" 格式
                text = count_element.text.strip()
                import re
                match = re.search(r'共有(\d+)項結果', text)
                if match:
                    return int(match.group(1))
            
            return 0
            
        except Exception as e:
            self.logger.print(f'[警告] 查詢筆數失敗: {str(e)}')
            return 0
    
    def _query_data_count_with_all_values(self, filter_url: str, filter_name: str, all_values: list) -> int:
        """
        查詢指定篩選條件的資料筆數（傳入所有值的列表）
        用於一次性查詢所有學校的總筆數
        """
        try:
            import json
            
            # 映射參數名稱 (ddlYearList -> Year)
            api_param_name = self.parametersDict.get(filter_name, filter_name)
            
            # 建構參數（參考舊版格式）
            parameters = {
                'PageSize': '10',
                'PageNumber': 1,
                api_param_name: all_values  # 傳入所有值的列表
            }
            
            # POST 請求
            data_str = f'parameters={json.dumps(parameters)}'
            response = self.requester.post(filter_url, data_str)
            
            if not response:
                return 0
            
            # 解析 HTML 取得筆數
            soup = BeautifulSoup(response.text, 'html.parser')
            
            # 新版選擇器：.pagination span.page-link
            count_element = soup.select_one('.pagination span.page-link')
            if count_element:
                # 解析 "共有85586項結果" 格式
                text = count_element.text.strip()
                import re
                match = re.search(r'共有(\d+)項結果', text)
                if match:
                    return int(match.group(1))
            
            return 0
            
        except Exception as e:
            self.logger.print(f'[警告] 查詢筆數失敗（多值）: {str(e)}')
            return 0
    
    def save_csv(self, results, filename: str = None):
        if not filename:
            date = datetime.now().strftime("%Y%m%d")
            filename = f'{self.output_csv_path}\\{date}_資訊公開各表冊數據異動檢測結果.csv'
        
        import os
        os.makedirs(os.path.dirname(filename), exist_ok=True)
        
        with open(filename, 'w', newline='', encoding='utf-8-sig') as f:
            writer = csv.writer(f)
            writer.writerow(['表冊名稱', '篩選條件', '篩選值', '筆數'])
            
            for result in results:
                for detail in result.details:
                    writer.writerow([
                        result.tableName,
                        detail.filterName,
                        detail.filterValue,
                        detail.dataCount
                    ])
        
        self.logger.print(f'[儲存] CSV 已儲存: {filename}')
    
    def run_single_table(self):
        self.logger.print('='*60)
        self.logger.print('   UDB 單表測試模式')
        self.logger.print('='*60)
        self.logger.print('')
        
        table_list = self.fetch_table_data(self.url)
        
        if not table_list:
            self.logger.print('[失敗] 無法取得表冊清單')
            return []
        
        first_table = table_list[0]
        self.logger.print(f'[測試] 選擇第一張表: {first_table.name}\n')
        
        result = self.fetch_category(first_table)
        
        if result:
            self.logger.print(f'\n[成功] 爬取完成')
            self.logger.print(f'[資訊] 類別: {result.category}')
            self.logger.print(f'[資訊] 明細數: {len(result.details)} 筆')
            return [result]
        
        return []
    
    def run(self):
        self.logger.print('='*60)
        self.logger.print('   UDB 資訊公開表冊數據異動檢測')
        self.logger.print('='*60)
        self.logger.print('')
        
        table_list = self.fetch_table_data(self.url)
        
        if not table_list:
            self.logger.print('[失敗] 無法取得表冊清單')
            return [], []
        
        results = []
        table_status = {}  # {table_name: {'status': 'success'|'failed', 'details_count': int}}
        
        with ThreadPoolExecutor(max_workers=self.max_workers) as executor:
            futures = {executor.submit(self.fetch_category, table): table for table in table_list}
            
            for future in as_completed(futures):
                table = futures[future]
                try:
                    result = future.result()
                    if result:
                        results.append(result)
                        table_status[table.name] = {'status': 'success', 'details_count': len(result.details), 'category': result.category}
                    else:
                        table_status[table.name] = {'status': 'failed', 'details_count': 0, 'category': '未知'}
                except Exception as e:
                    table_status[table.name] = {'status': 'error', 'details_count': 0, 'category': '未知', 'error': str(e)}
        
        if results:
            self.save_csv(results)
        
        self.logger.print(f'\n[完成] 共處理 {len(results)} 張表冊')
        return results, table_status
