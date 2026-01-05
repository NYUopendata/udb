"""
Excel Generator - Python版本
用於從JSON統計定義生成Excel報表

使用 openpyxl 庫來操作 Excel，功能對應 C# 的 GenerateExcel 和 GemboxeExportExcel
"""

import json
import os
from datetime import datetime
from typing import List, Dict, Any, Optional
from dataclasses import dataclass
from openpyxl import Workbook
from openpyxl.styles import Font, PatternFill, Border, Side, Alignment
from openpyxl.utils import get_column_letter
import csv


@dataclass
class ExcelConfig:
    """Excel 配置"""
    title_bg_color: str = "C2E699"  # 標題列背景色 (194, 230, 153)
    odd_row_color: str = "FFFFFF"   # 奇數行背景色
    even_row_color: str = "FFFFCC"  # 偶數行背景色 (255, 255, 204)
    border_color: str = "000000"    # 邊框顏色
    freeze_panes: str = "A4"        # 凍結窗格位置
    col_small_width: int = 35       # 小欄寬
    col_large_width: int = 110      # 大欄寬


class DefinitionLoader:
    """統計定義載入器"""
    
    @staticmethod
    def load_from_json(json_path: str) -> List[str]:
        """
        從 JSON 檔案載入統計定義
        
        Args:
            json_path: JSON 檔案路徑
            
        Returns:
            統計說明字串列表
        """
        if not os.path.exists(json_path):
            raise FileNotFoundError(f"找不到 JSON 檔案: {json_path}")
        
        with open(json_path, 'r', encoding='utf-8') as f:
            data = json.load(f)
        
        # 支援多種格式
        if "definitions" in data:
            definitions = data["definitions"]
        elif "Definitions" in data:
            definitions = data["Definitions"]
        elif isinstance(data, list):
            definitions = data
        else:
            raise ValueError("不支援的 JSON 格式")
        
        # 遞迴處理巢狀定義
        result = []
        DefinitionLoader._process_definitions(definitions, result, indent_level=0)
        return result
    
    @staticmethod
    def _process_definitions(definitions: List[Dict], result: List[str], indent_level: int = 0):
        """
        遞迴處理定義列表，包括 subDefinitions
        
        Args:
            definitions: 定義列表
            result: 結果列表（會被修改）
            indent_level: 縮排層級
        """
        for item in definitions:
            node_type = item.get("nodeType", 0)
            title = item.get("title", "")
            content = item.get("content", "")
            sub_definitions = item.get("subDefinitions", [])
            attached_name = item.get("attachedName", "")
            attached_link = item.get("attachedLink", "")
            
            # 如果 content 中有 /link/ 且有 attachedLink，則替換
            if "/link/" in content and attached_link:
                content = content.replace("/link/", attached_link)
            
            # 根據 nodeType 決定縮排
            # nodeType 0: 主標題，不縮排
            # nodeType 1: 子項目，需要縮排
            if node_type == 0:
                # 主標題
                if title and content:
                    result.append(f"{title}{content}")
                elif title:
                    result.append(title)
                elif content:
                    result.append(content)
            else:
                # 子項目，加上適當縮排
                indent = "\t" * indent_level
                if title and content:
                    result.append(f"{indent}{title}{content}")
                elif title:
                    result.append(f"{indent}{title}")
                elif content:
                    result.append(f"{indent}{content}")
            
            # 遞迴處理子定義
            if sub_definitions:
                # 如果當前是主標題（nodeType 0），子項目縮排一層
                # 如果當前已經是子項目（nodeType 1），子項目再多縮排一層
                next_indent = indent_level + 1 if node_type == 0 else indent_level + 1
                DefinitionLoader._process_definitions(sub_definitions, result, next_indent)
    
    @staticmethod
    def get_json_path(report_name: str, category: str, academic_year: str = "113") -> str:
        """
        根據報表名稱和類別取得 JSON 路徑
        
        Args:
            report_name: 報表名稱 (例如: StatStudent)
            category: 類別 (學生類/教職類/校務類/財務類/研究類)
            academic_year: 學年度
            
        Returns:
            JSON 檔案完整路徑
        """
        # 嘗試多個可能的路徑
        possible_paths = [
            f"slnOpenInfo/Static/udata/json/{academic_year}/{category}/{report_name}.json",
            f"../slnOpenInfo/Static/udata/json/{academic_year}/{category}/{report_name}.json",
            f"../../slnOpenInfo/Static/udata/json/{academic_year}/{category}/{report_name}.json",
            f"../../../slnOpenInfo/Static/udata/json/{academic_year}/{category}/{report_name}.json",
            f"../../../../slnOpenInfo/Static/udata/json/{academic_year}/{category}/{report_name}.json",
            # 絕對路徑備選
            f"c:/code/udb/slnOpenInfo/Static/udata/json/{academic_year}/{category}/{report_name}.json",
        ]
        
        for path in possible_paths:
            if os.path.exists(path):
                return path
        
        # 如果都找不到，返回第一個路徑
        return possible_paths[0]


class ExcelGenerator:
    """Excel 報表生成器"""
    
    def __init__(self, form_name: str, config: Optional[ExcelConfig] = None):
        """
        初始化 Excel 生成器
        
        Args:
            form_name: 報表名稱
            config: Excel 配置（可選）
        """
        self.form_name = form_name
        self.config = config or ExcelConfig()
        self.wb = Workbook()
        self.ws = self.wb.active
        self.ws.title = "Current"
        
        # 預先建立共用的 Border 物件以提升性能
        self._thin_border = Border(
            left=Side(style='thin'),
            right=Side(style='thin'),
            top=Side(style='thin'),
            bottom=Side(style='thin')
        )
    
    @staticmethod
    def _is_money_column(header: str) -> bool:
        """判斷欄位是否為金額欄位"""
        money_keywords = ['金額', '經費', '收入', '支出', '資產', '負債', '餘額', '總額', '淨額', 
                         '成本', '費用', '預算', '決算', '撥款', '補助', '獎學金', '學費']
        return any(keyword in header for keyword in money_keywords)
    
    @staticmethod
    def _has_money_columns(headers: List[str]) -> bool:
        """判斷表冊是否包含金額欄位"""
        return any(ExcelGenerator._is_money_column(h) for h in headers)
    
    @staticmethod
    def _get_money_unit_by_report_name(report_name: str) -> str:
        """根據報表名稱判斷金額單位"""
        # 單位：元 - 使用關鍵字匹配（更寬鬆）
        yuan_keywords = [
            "學18.",
            "教9.",
            "教10.",
            "教13.",
            "研1.",
            "研2.",
            "研4.",
            "研5.",
            "研6.",
            "研7.",
            "校1-1.",
            "校1-2.",
            "校6.",
            "校11.",
        ]
        
        # 單位：千元 - 使用關鍵字匹配
        thousand_yuan_keywords = [
            "財1-1.",
            "財1-2.",
            "財1-3.",
            "財2-1.",
            "財2-2.",
            "財2-3.",
            "財2-6.",
            "財2-7.",
            "財2-8.",
            "財2-10.",
        ]
        
        # 檢查報表名稱是否包含關鍵字
        for keyword in yuan_keywords:
            if keyword in report_name:
                return "(單位：元)"
        
        for keyword in thousand_yuan_keywords:
            if keyword in report_name:
                return "(單位：千元)"
        
        # 不在清單中的報表不顯示單位
        return ""
    
    def generate_excel(
        self,
        data: List[Dict[str, Any]],
        headers: List[str],
        columns: List[str],
        definitions: List[str],
        file_type: str = "xlsx",
        money_unit: str = ""
    ) -> Workbook:
        """
        生成 Excel 報表
        
        Args:
            data: 資料列表（字典列表）
            headers: 表頭列表（第一個元素是報表標題）
            columns: 欄位名稱列表
            definitions: 統計說明列表
            file_type: 檔案類型 (xlsx/csv/ods)
            money_unit: 金額單位
            
        Returns:
            Workbook 物件
        """
        if not headers or len(headers) == 0:
            raise ValueError("headers 不能為空")
        if not columns or len(columns) == 0:
            raise ValueError("columns 不能為空")
        if not definitions or len(definitions) == 0:
            raise ValueError("definitions 不能為空")
        
        current_row = 1
        
        # 判斷是否為金額表冊
        has_money = self._has_money_columns(headers)
        
        # CSV 格式不需要標題列
        if file_type != "csv":
            # 合併第一行作為報表標題
            self.ws.merge_cells(
                start_row=1, 
                start_column=1, 
                end_row=1, 
                end_column=len(columns)
            )
            title_cell = self.ws.cell(1, 1)
            title_cell.value = headers[0]
            title_cell.font = Font(name='Calibri', size=11, bold=True)
            self._apply_title_style(1, 1, len(columns))
            
            # 金額單位 - 根據報表名稱判斷
            if not money_unit:
                money_unit = self._get_money_unit_by_report_name(headers[0])
            
            if money_unit:
                money_cell = self.ws.cell(2, len(columns))
                money_cell.value = money_unit
                money_cell.font = Font(name='Calibri', size=11)
                money_cell.alignment = Alignment(horizontal='right')
            
            current_row = 3
        
        # 建立表頭列
        for i, header in enumerate(headers[1:], start=1):
            cell = self.ws.cell(current_row, i)
            cell.value = header
            cell.font = Font(name='Calibri', size=11, bold=True)
            self._apply_header_style(current_row, i)
        
        # 凍結窗格
        self.ws.freeze_panes = self.config.freeze_panes
        
        current_row += 1
        
        # 建立資料列
        start_time = datetime.now()
        # 判斷哪些欄位是金額欄位
        money_col_indices = []
        if has_money:
            for idx, header in enumerate(headers[1:], start=1):
                if self._is_money_column(header):
                    money_col_indices.append(idx)
        
        for row_data in data:
            for col_idx, column_name in enumerate(columns, start=1):
                cell = self.ws.cell(current_row, col_idx)
                value = row_data.get(column_name, "")
                
                # 處理燈號欄位
                if "LIGHT" in column_name.upper() and value:
                    cell.value = "●"
                    cell.font = Font(color=self._color_name_to_hex(str(value)), name='Calibri', size=11)
                elif col_idx in money_col_indices:
                    # 金額欄位：使用數值格式並添加千分位符號
                    try:
                        # 嘗試轉換為數值
                        if value is not None and str(value).strip() != "":
                            # 移除可能存在的逗號
                            clean_value = str(value).replace(',', '')
                            numeric_value = float(clean_value)
                            cell.value = numeric_value
                            # 設定千分位格式
                            if '.' in clean_value or numeric_value != int(numeric_value):
                                cell.number_format = '#,##0.00'
                            else:
                                cell.number_format = '#,##0'
                        else:
                            cell.value = ""
                    except (ValueError, TypeError):
                        # 無法轉換為數值時，保持文字格式
                        cell.value = str(value) if value is not None else ""
                        cell.number_format = '@'
                    cell.font = Font(name='Calibri', size=11)
                else:
                    # 一般欄位：以文字格式儲存，保留前置零等格式
                    cell.value = str(value) if value is not None else ""
                    # 設定為文字格式
                    cell.number_format = '@'
                    # 設定字型為 Calibri 11
                    cell.font = Font(name='Calibri', size=11)
                
                # 數據部分添加邊框
                self._apply_border(current_row, col_idx)
            
            current_row += 1
        
        elapsed_time = datetime.now() - start_time
        print(f"{headers[0]} 工作表建立完成，耗時: {elapsed_time}，建立了 {len(data)} 列")
        
        # 設定欄寬
        self._set_column_widths(len(columns))
        
        # 建立統計說明
        # 修正：統計說明應該在所有資料行之後
        # current_row 現在指向下一行（資料結束後的第一行）
        stats_row = current_row
        if len(data) == 0:
            # 無資料時顯示訊息  
            self.ws.merge_cells(
                start_row=stats_row,
                start_column=1,
                end_row=stats_row,
                end_column=len(columns)
            )
            no_data_cell = self.ws.cell(stats_row, 1)
            no_data_cell.value = "無相關統計資料"
            no_data_cell.font = Font(name='Calibri', size=11)
            stats_row += 1
        
        if file_type != "csv":
            self._create_definitions(definitions, stats_row, len(columns))
        
        return self.wb
    
    def save(self, output_path: str, file_type: str = "xlsx"):
        """
        儲存 Excel 檔案
        
        Args:
            output_path: 輸出路徑
            file_type: 檔案類型 (xlsx/csv/ods)
        """
        try:
            os.makedirs(os.path.dirname(output_path), exist_ok=True)
            
            if file_type == "csv":
                self._save_as_csv(output_path)
            elif file_type == "ods":
                self._save_as_ods(output_path)
            else:
                self.wb.save(output_path)
            
            print(f"檔案已儲存: {output_path}")
        except Exception as e:
            print(f"❌ 儲存檔案失敗: {e}")
            import traceback
            traceback.print_exc()
            raise
    
    def _save_as_csv(self, output_path: str):
        """儲存為 CSV 格式 (UTF-8 無 BOM)"""
        with open(output_path, 'w', newline='', encoding='utf-8') as f:
            writer = csv.writer(f)
            for row in self.ws.iter_rows(values_only=True):
                writer.writerow(row)
    
    def _save_as_ods(self, output_path: str):
        """儲存為 ODS 格式"""
        try:
            from odf.opendocument import OpenDocumentSpreadsheet
            from odf.style import Style, TableCellProperties, TextProperties
            from odf.table import Table, TableColumn, TableRow, TableCell
            from odf.text import P
            from odf.number import NumberStyle, Number
            
            # 建立 ODS 文件
            ods_doc = OpenDocumentSpreadsheet()
            
            # 建立樣式
            # 表頭樣式（第 3 行，綠色背景）
            header_style = Style(name="HeaderCell", family="table-cell")
            header_style.addElement(TableCellProperties(backgroundcolor="#C2E699"))
            header_style.addElement(TextProperties(fontweight="bold"))
            ods_doc.styles.addElement(header_style)
            
            # 報表標題樣式（第 1 行，粗體但無背景）
            title_style = Style(name="TitleCell", family="table-cell")
            title_style.addElement(TextProperties(fontweight="bold"))
            ods_doc.styles.addElement(title_style)
            
            # 一般儲存格樣式
            normal_style = Style(name="NormalCell", family="table-cell")
            ods_doc.styles.addElement(normal_style)
            
            # 建立表格
            table = Table(name="Current")
            
            # 添加欄位
            for _ in range(self.ws.max_column or 1):
                table.addElement(TableColumn())
            
            # 逐行處理
            row_count = 0
            for row_idx, row in enumerate(self.ws.iter_rows(values_only=True), start=1):
                table_row = TableRow()
                for col_idx, cell_value in enumerate(row, start=1):
                    table_cell = TableCell()
                    
                    # 套用樣式
                    if row_idx == 1:
                        # 第 1 行：報表標題（粗體，無背景）
                        table_cell.setAttribute("stylename", title_style)
                    elif row_idx == 3:
                        # 第 3 行：表頭（綠色背景，粗體）
                        table_cell.setAttribute("stylename", header_style)
                    else:
                        # 其他行：一般樣式（第 2 行金額單位和資料行）
                        table_cell.setAttribute("stylename", normal_style)
                    
                    # 添加值並設定適當的類型
                    if cell_value is not None:
                        # 處理數值類型
                        if isinstance(cell_value, (int, float)):
                            table_cell.setAttrNS("urn:oasis:names:tc:opendocument:xmlns:office:1.0", "value-type", "float")
                            table_cell.setAttrNS("urn:oasis:names:tc:opendocument:xmlns:office:1.0", "value", str(cell_value))
                            p = P(text=str(cell_value))
                        else:
                            # 文字類型
                            table_cell.setAttrNS("urn:oasis:names:tc:opendocument:xmlns:office:1.0", "value-type", "string")
                            p = P(text=str(cell_value))
                        table_cell.addElement(p)
                    else:
                        table_cell.addElement(P())
                    
                    table_row.addElement(table_cell)
                table.addElement(table_row)
                row_count += 1
                
                # 每1000行顯示進度（避免大檔案無回應）
                if row_count % 1000 == 0:
                    print(f"   ODS 處理進度: {row_count} 行...")
            
            ods_doc.spreadsheet.addElement(table)
            ods_doc.save(output_path)
            
        except ImportError as e:
            print(f"❌ 缺少 odfpy 套件: {e}")
            print("   請執行: pip install odfpy")
            raise
        except Exception as e:
            print(f"❌ 儲存 ODS 失敗: {e}")
            import traceback
            traceback.print_exc()
            raise
    
    def _apply_title_style(self, row: int, start_col: int, end_col: int):
        """套用標題樣式"""
        for col in range(start_col, end_col + 1):
            cell = self.ws.cell(row, col)
            cell.border = self._thin_border
    
    def _apply_header_style(self, row: int, col: int):
        """套用表頭樣式"""
        cell = self.ws.cell(row, col)
        cell.fill = PatternFill(
            start_color=self.config.title_bg_color,
            end_color=self.config.title_bg_color,
            fill_type="solid"
        )
        cell.border = self._thin_border
    
    def _apply_border(self, row: int, col: int):
        """套用邊框"""
        cell = self.ws.cell(row, col)
        cell.border = self._thin_border
    
    def _apply_number_format(self, cell, value, header: str):
        """套用數字格式"""
        if value is None or value == "":
            return
        
        # 處理 Decimal 類型
        from decimal import Decimal
        if isinstance(value, Decimal):
            # 如果是整數，轉為 int
            if value == int(value):
                cell.value = int(value)
                cell.number_format = '#,##0'
                return
            else:
                cell.value = float(value)
                cell.number_format = '#,##0.#####'
                return
        
        value_str = str(value)
        
        # 嘗試轉換為數字
        try:
            if '.' in value_str:
                num_value = float(value_str.replace(',', ''))
                # 檢查是否為整數值的小數
                if num_value == int(num_value):
                    cell.value = int(num_value)
                    cell.number_format = '#,##0'
                    return
            else:
                num_value = int(value_str.replace(',', ''))
                cell.value = num_value
                cell.number_format = '#,##0'
                return
            
            # 根據表頭決定格式
            if "千元" in header:
                cell.number_format = '#,##0.000#####'
            elif "比率" in header and "財務相關比率" in self.form_name:
                cell.number_format = '#,##0.00###'
            elif "註冊率" in self.form_name:
                cell.number_format = '#,##0.00###'
            else:
                cell.number_format = '#,##0.#####'
        except (ValueError, TypeError):
            pass
    
    def _set_column_widths(self, total_columns: int):
        """設定欄寬"""
        for col_idx in range(1, total_columns + 1):
            col_letter = get_column_letter(col_idx)
            current_width = self.ws.column_dimensions[col_letter].width
            
            if current_width > self.config.col_large_width:
                self.ws.column_dimensions[col_letter].width = self.config.col_large_width
            elif current_width > self.config.col_small_width:
                self.ws.column_dimensions[col_letter].width = self.config.col_small_width
    
    def _create_definitions(self, definitions: List[str], start_row: int, end_col: int):
        """建立統計說明區域"""
        for i, definition in enumerate(definitions):
            row = start_row + i
            
            # 合併儲存格
            self.ws.merge_cells(
                start_row=row,
                start_column=1,
                end_row=row,
                end_column=end_col
            )
            
            # 設定內容
            cell = self.ws.cell(row, 1)
            cell.value = definition.replace("&", "")
            cell.alignment = Alignment(wrap_text=True)
            cell.font = Font(name='Calibri', size=11)
            
            # 設定邊框
            for col in range(1, end_col + 1):
                self.ws.cell(row, col).border = Border(
                    left=Side(style='thin'),
                    right=Side(style='thin'),
                    top=Side(style='thin'),
                    bottom=Side(style='thin')
                )
    
    @staticmethod
    def _color_name_to_hex(color_name: str) -> str:
        """顏色名稱轉 Hex"""
        color_map = {
            'red': 'FF0000',
            'green': '00FF00',
            'blue': '0000FF',
            'yellow': 'FFFF00',
            'orange': 'FFA500',
            'purple': '800080',
            'black': '000000',
        }
        return color_map.get(color_name.lower(), '000000')


def main():
    """測試範例"""
    # 範例：從 JSON 載入統計定義並生成 Excel
    
    # 1. 載入統計定義
    json_path = DefinitionLoader.get_json_path(
        report_name="StatStudent",
        category="學生類",
        academic_year="113"
    )
    
    try:
        definitions = DefinitionLoader.load_from_json(json_path)
        print(f"成功載入 {len(definitions)} 條統計定義")
        
        # 2. 準備測試資料
        headers = [
            "學1-1.正式學籍在學學生人數-以「系(所)」統計",
            "學年度",
            "學期",
            "設立別",
            "學校名稱",
            "人數"
        ]
        
        columns = ["YEAR", "SEMESTER", "BUILD_TYPE", "UNIVERSITY_NAME", "COUNT"]
        
        test_data = [
            {
                "YEAR": "113",
                "SEMESTER": "1",
                "BUILD_TYPE": "公立",
                "UNIVERSITY_NAME": "國立臺灣大學",
                "COUNT": 12345
            },
            {
                "YEAR": "113",
                "SEMESTER": "1",
                "BUILD_TYPE": "私立",
                "UNIVERSITY_NAME": "私立東海大學",
                "COUNT": 8765
            }
        ]
        
        # 3. 生成 Excel
        generator = ExcelGenerator("學1-1.正式學籍在學學生人數")
        wb = generator.generate_excel(
            data=test_data,
            headers=headers,
            columns=columns,
            definitions=definitions,
            file_type="xlsx",
            money_unit=""
        )
        
        # 4. 儲存檔案
        output_path = "output/test_report.xlsx"
        generator.save(output_path)
        
        print("\n✅ Excel 生成成功！")
        print(f"   檔案位置: {output_path}")
        print(f"   統計說明: {len(definitions)} 條")
        
    except FileNotFoundError as e:
        print(f"❌ 錯誤: {e}")
        print("\n提示: 請確保 JSON 檔案存在於正確的路徑")
    except Exception as e:
        print(f"❌ 發生錯誤: {e}")
        import traceback
        traceback.print_exc()


if __name__ == "__main__":
    main()
