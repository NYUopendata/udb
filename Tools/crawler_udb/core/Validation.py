"""
數據驗證模組
比對兩份 CSV 檔案的差異
"""

import os
import csv
from datetime import datetime
from entities import ValidateResult, ValidateError, ResultDetail
from core.Logger import Logger
import core.FileReader as FR


class Validation:
    def __init__(self, logger: Logger):
        self.logger = logger
        
        # 讀取輸出路徑設定
        script_dir = os.path.dirname(os.path.abspath(__file__))
        setting_path = os.path.join(script_dir, '.env')
        setting = FR.GetSetting(setting_path) or {}
        self.csv_folder = setting.get('OUTPUT_CSV_PATH', r'.\crawler_result_csv')
    
    def validate(self, csv_folder: str = None) -> ValidateResult:
        """
        比對最新兩份 CSV 檔案的差異
        
        Returns:
            ValidateResult: 驗證結果，包含所有差異項目
        """
        if csv_folder is None:
            csv_folder = self.csv_folder
        
        try:
            # 1. 取得最新兩份 CSV 檔案
            csv_files = self._get_latest_csv_files(csv_folder)
            
            if len(csv_files) < 2:
                self.logger.print(f'[錯誤] CSV 檔案數量不足（需要至少 2 份，目前 {len(csv_files)} 份）')
                return ValidateResult(False, '', '', 0)
            
            file1, file2 = csv_files[0], csv_files[1]
            self.logger.print(f'[比對] 檔案 1: {os.path.basename(file1)}')
            self.logger.print(f'[比對] 檔案 2: {os.path.basename(file2)}')
            
            # 2. 讀取兩份 CSV 檔案
            data1 = self._read_csv(file1)
            data2 = self._read_csv(file2)
            
            self.logger.print(f'[資訊] 檔案 1 共 {len(data1)} 筆資料')
            self.logger.print(f'[資訊] 檔案 2 共 {len(data2)} 筆資料\n')
            
            # 3. 比對差異
            errors = self._compare_data(data1, data2)
            
            # 4. 建立驗證結果
            result = ValidateResult(
                validateResult=(len(errors) == 0),
                validateFilePath1=file1,
                validateFilePath2=file2,
                errorTableCount=len(set(e.tableName for e in errors))
            )
            
            for error in errors:
                result.addErrorDetail(error)
            
            # 5. 輸出統計
            if result.validateResult:
                self.logger.print('[成功] 數據一致，無異動')
            else:
                self.logger.print(f'[警告] 發現 {len(errors)} 筆差異')
                self.logger.print(f'[警告] 涉及 {result.errorTableCount} 張表冊\n')
                
                # 顯示前 10 筆差異
                for i, error in enumerate(errors[:10]):
                    self._print_error(error)
                
                if len(errors) > 10:
                    self.logger.print(f'\n... 還有 {len(errors) - 10} 筆差異（詳見 Excel 報表）')
            
            return result
            
        except Exception as e:
            self.logger.print(f'[失敗] 驗證失敗: {str(e)}')
            import traceback
            traceback.print_exc()
            return ValidateResult(False, '', '', 0)
    
    def _get_latest_csv_files(self, folder: str) -> list[str]:
        """取得最新兩份 CSV 檔案（按修改時間排序，舊→新）"""
        if not os.path.exists(folder):
            return []
        
        csv_files = []
        for root, _, filenames in os.walk(folder):
            csv_files.extend(
                os.path.join(root, filename)
                for filename in filenames
                if filename.endswith('.csv') and '資訊公開各表冊數據異動檢測結果' in filename
            )
        
        # 按修改時間排序（舊到新）
        csv_files.sort(key=lambda x: os.path.getmtime(x))
        
        return csv_files[-2:] if len(csv_files) >= 2 else csv_files
    
    def _read_csv(self, filepath: str) -> dict:
        """
        讀取 CSV 檔案並建立字典索引
        
        Key: (表冊名稱, 篩選條件, 篩選值)
        Value: 資料筆數
        """
        data = {}
        
        try:
            with open(filepath, 'r', encoding='utf-8-sig') as f:  # 使用 utf-8-sig 自動移除 BOM
                reader = csv.DictReader(f)
                
                # 驗證必要欄位
                required_fields = ['表冊名稱', '篩選條件', '篩選值', '筆數']
                if not all(field in reader.fieldnames for field in required_fields):
                    raise ValueError(f'CSV 格式錯誤，缺少必要欄位。實際欄位: {reader.fieldnames}')
                
                for row in reader:
                    key = (
                        row['表冊名稱'].strip(),
                        row['篩選條件'].strip(),
                        row['篩選值'].strip()
                    )
                    data[key] = int(row['筆數']) if row['筆數'].isdigit() else 0
        
        except Exception as e:
            self.logger.print(f'[錯誤] 讀取 CSV 失敗: {filepath}')
            self.logger.print(f'[錯誤] 詳細資訊: {str(e)}')
            raise
        
        return data
    
    def _compare_data(self, data1: dict, data2: dict) -> list[ValidateError]:
        """比對兩份資料的差異"""
        errors = []
        
        # 找出所有的 key（union）
        all_keys = set(data1.keys()) | set(data2.keys())
        
        for key in sorted(all_keys):
            table_name, filter_name, filter_value = key
            
            count1 = data1.get(key, None)
            count2 = data2.get(key, None)
            
            # 情況 1：新增的項目（只在 data2）
            if count1 is None and count2 is not None:
                error = ValidateError(
                    tableName=table_name,
                    errorMessage=f'新增項目：{filter_name}={filter_value}',
                    preDetail=None,
                    newDetail=ResultDetail(filter_name, filter_value, count2)
                )
                errors.append(error)
            
            # 情況 2：刪除的項目（只在 data1）
            elif count1 is not None and count2 is None:
                error = ValidateError(
                    tableName=table_name,
                    errorMessage=f'刪除項目：{filter_name}={filter_value}',
                    preDetail=ResultDetail(filter_name, filter_value, count1),
                    newDetail=None
                )
                errors.append(error)
            
            # 情況 3：數量變更
            elif count1 != count2:
                diff = count2 - count1
                diff_str = f'+{diff}' if diff > 0 else str(diff)
                error = ValidateError(
                    tableName=table_name,
                    errorMessage=f'數量變更：{filter_name}={filter_value} ({diff_str})',
                    preDetail=ResultDetail(filter_name, filter_value, count1),
                    newDetail=ResultDetail(filter_name, filter_value, count2)
                )
                errors.append(error)
        
        return errors
    
    def _print_error(self, error: ValidateError):
        """顯示單筆差異"""
        if error.preDetail and error.newDetail:
            # 數量變更
            diff = error.newDetail.dataCount - error.preDetail.dataCount
            diff_str = f'+{diff}' if diff > 0 else str(diff)
            self.logger.print(
                f'[差異] {error.tableName} | {error.newDetail.filterName}={error.newDetail.filterValue} '
                f'| {error.preDetail.dataCount} → {error.newDetail.dataCount} ({diff_str})'
            )
        elif error.newDetail:
            # 新增
            self.logger.print(
                f'[新增] {error.tableName} | {error.newDetail.filterName}={error.newDetail.filterValue} '
                f'| 筆數: {error.newDetail.dataCount}'
            )
        elif error.preDetail:
            # 刪除
            self.logger.print(
                f'[刪除] {error.tableName} | {error.preDetail.filterName}={error.preDetail.filterValue} '
                f'| 原筆數: {error.preDetail.dataCount}'
            )
