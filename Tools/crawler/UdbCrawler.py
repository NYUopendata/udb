import json
import re
from datetime import datetime
from concurrent.futures import ThreadPoolExecutor, as_completed
from bs4 import BeautifulSoup
from Logger import Logger
from entities.Result import Result
from entities.ResultDetail import ResultDetail
from entities.SelectFilter import SelectFilter
from entities.TableData import TableData
import Request
import FileReader

class UdbCrawler:
    def __init__(self, logger: Logger) -> None:
        setting = FileReader.GetSetting()
        if setting is None:
            setting = {
                'rootUrl': 'http://140.125.243.97:5375/',
                'categoryUrl': 'http://140.125.243.97:5375/DetailReportList/',
                'categories': ['學生類', '教職類', '研究類', '校務類', '財務類', '校務評鑑'],
                'parametersDict': {
                    'ddlYearList': 'Year',
                    'ddlBuildTypeList': 'BuildType',
                    'ddlUniversityType': 'UniversityType',
                    'ddluniversityList': 'UniversityList',
                    'ddlEduSystem': 'EduSystem',
                    'ddlGender': 'Gender',
                    'ddlAreaNation': 'AreaNation',
                    'ddlPromotionType': 'PromotionType',
                    'ddlTeacherType': 'TeacherType',
                    'ddlSubjectCategory': 'SubjectCategory',
                    'ddlCourseCategory': 'CourseCategory',
                    'ddlCountyList': 'County',
                    'ddlSemesterList': 'Semester',
                    'ddlPeriodList': 'Year',
                    'ddlsemesterList': 'Semester',
                    'ddlType': 'TypeList',
                    'ddlClassList': 'Class',
                    'ddlPreparedBy': 'preparedByList',
                }
            }
        self.logger = logger
        self.rootUrl = setting['rootUrl']
        self.categoryUrl = setting['categoryUrl']
        self.categories = setting['categories']
        self.parametersDict = setting['parametersDict']

    def _extract_count(self, soup):
        """從回應中提取資料筆數（支援多種格式）"""
        # 方法1: 舊版格式 - .pagination > li:first-child > a
        count_select = soup.select('.pagination > li:first-child > a')
        if count_select:
            count_text = count_select[0].text.replace('共有', '').replace('項結果', '').strip()
            try:
                return int(count_text)
            except ValueError:
                pass
        
        # 方法2: 查找包含「共有」或「共」的文字
        pagination_text = soup.select('.dataTables_info')
        if pagination_text:
            text = pagination_text[0].text
            import re
            match = re.search(r'共[有]?\s*(\d+)\s*[項筆]', text)
            if match:
                return int(match.group(1))
        
        # 方法3: 從表格資料行數推算
        # 注意：這只能給出當前頁面的資料數，不是總筆數
        data_rows = soup.select('table tbody tr')
        if data_rows:
            # 如果有資料，至少有這些筆數
            return len(data_rows)
        
        # 方法4: 檢查是否真的沒有資料
        no_data_msg = soup.select('.dataTables_empty, .alert-info, .alert-warning')
        if no_data_msg:
            return 0
        
        # 無法確定時返回 0
        return 0

    def fetch_table_data(self, category):
        table_datas = []
        target_url = self.categoryUrl + category
        try:
            target_request = Request.get(target_url)
            target_soup = BeautifulSoup(target_request.text, 'html.parser')
            select_target = target_soup.select('tbody > tr > td:first-child > a')
            for result in select_target:
                table_datas.append(TableData(result.text, self.rootUrl + result['href']))
            self.logger.print(f'{category}: 共 {len(select_target)} 張表冊')
        except Exception as e:
            self.logger.print(f'取得類別 {category} 的表冊連結失敗: {str(e)}')
        return table_datas

    def run(self) -> list[Result]:
        table_datas = []
        result_list = []
        self.logger.clearScreen()
        self.logger.print('取得所有類別表冊連結')

        # 使用 ThreadPoolExecutor 來加速請求
        with ThreadPoolExecutor(max_workers=5) as executor:
            future_to_category = {executor.submit(self.fetch_table_data, c): c for c in self.categories}
            for future in as_completed(future_to_category):
                category = future_to_category[future]
                try:
                    table_datas.extend(future.result())
                except Exception as e:
                    self.logger.print(f'類別 {category} 發生錯誤: {str(e)}')

        for table_data in table_datas:
            self.logger.print(f'當前進度: 第 {table_datas.index(table_data) + 1} 張表冊，還有 {len(table_datas) - (table_datas.index(table_data) + 1)} 張表冊', False)
            self.logger.print(f'取得表冊資料: {table_data.name}')
            table_data.name = re.sub(r'\s+', '', table_data.name)
            table_result = Result(table_data.name)
            try:
                table_request = Request.get(table_data.url)
                table_soup = BeautifulSoup(table_request.text, 'html.parser')
                form_select = table_soup.select('.form-group select')
                filters = []
                for select in form_select:
                    target_attr = 'name' if select.get('name') else 'id'
                    select_name = re.sub(r'\s+', '', self.parametersDict[select[target_attr]])
                    values = []
                    cht_values = []
                    option_select = table_soup.select(f'.form-group select[{target_attr}={select[target_attr]}] option')
                    label_select = option_select[0].parent.parent.parent.find('label')
                    for option in option_select:
                        attrs = option.attrs
                        values.append(option['value'] if 'value' in attrs else option.text)
                        cht_values.append(option.text)
                    filters.append(SelectFilter(select_name, label_select.text.replace('：', ''), values, cht_values))

                parameters = {'PageSize': '10', 'PageNumber': 1}
                table_request = Request.post(table_data.filterUrl, f'parameters={json.dumps(parameters)}')
                table_soup = BeautifulSoup(table_request.text, 'html.parser')
                
                # 嘗試多種方式找到筆數
                count = self._extract_count(table_soup)
                
                self.logger.print(f'篩選條件: 無, 共 {count} 筆資料')
                table_result.details.append(ResultDetail('不篩條件', '-', count))

                for f in filters:
                    if table_result.shortTableName != '校6' or f.name != 'Year':
                        parameters[f.name] = []
                    if f.name == 'UniversityList' or f.name == 'County':
                        unit_text = '間學校' if f.name == 'UniversityList' else '個縣市'
                        parameters[f.name] = f.options
                        str_parameters = json.dumps(parameters)
                        table_request = Request.post(table_data.filterUrl, f'parameters={str_parameters}')
                        table_soup = BeautifulSoup(table_request.text, 'html.parser')
                        count = self._extract_count(table_soup)
                        self.logger.print(f'篩選條件: {f.chtName} = {len(f.chtOptions)} {unit_text}，共 {count} 筆資料')
                        table_result.details.append(ResultDetail(f.chtName, f'{len(f.chtOptions)} {unit_text}', count))
                        parameters[f.name].clear()
                    else:
                        for f_value in f.options:
                            if table_result.shortTableName == '校6' and f.name == 'Year':
                                parameters[f.name] = f_value
                            else:
                                parameters[f.name].append(f_value)
                            str_parameters = json.dumps(parameters)
                            table_request = Request.post(table_data.filterUrl, f'parameters={str_parameters}')
                            table_soup = BeautifulSoup(table_request.text, 'html.parser')
                            count = self._extract_count(table_soup)
                            self.logger.print(f'篩選條件: {f.chtName} = {f.chtOptions[f.options.index(f_value)]}，共有 {count} 筆資料')
                            table_result.details.append(ResultDetail(f.chtName, f.chtOptions[f.options.index(f_value)], count))
                            if table_result.shortTableName == '校6' and f.name == 'Year':
                                parameters[f.name] = ''
                            else:
                                parameters[f.name].clear()
                result_list.append(table_result)
            except Exception as e:
                self.logger.print(f'取得表冊資料 {table_data.name} 時發生錯誤: {str(e)}')

        self.logger.print('取得所有表冊資料: 結束')
        csv = FileReader.OpenWrite(f'.\\crawler_result_csv\\{datetime.now().strftime("%Y%m%d")}_資訊公開各表冊數據異動檢測結果.csv')
        csv.write('表冊名稱,篩選條件,篩選值,資料筆數\n')
        for result in result_list:
            for detail in result.details:
                csv.write(f'{result.tableName},{detail.filterName},{detail.filterValue},{detail.dataCount}\n')
        return result_list
