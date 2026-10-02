"""
日誌記錄模組
"""

import os
from datetime import datetime


class Logger:
    def __init__(self, log_dir: str = '.\\log'):
        os.makedirs(log_dir, exist_ok=True)
        
        timestamp = datetime.now().strftime("%Y%m%d_%H%M%S")
        log_file_path = os.path.join(log_dir, f'{timestamp}_crawler.log')
        
        self.log_file = open(log_file_path, 'w', encoding='utf-8')
        
        self.statistics = {
            'total_tables': 0,
            'successful_tables': 0,
            'failed_tables': 0,
            'total_requests': 0,
            'failed_requests': 0,
            'start_time': datetime.now(),
            'end_time': None
        }
    
    def print(self, message: str, to_console: bool = True):
        timestamp = datetime.now().strftime("%Y-%m-%d %H:%M:%S")
        log_message = f'{timestamp} - {message}'
        
        if to_console:
            try:
                print(message)
            except UnicodeEncodeError:
                safe_message = message.encode('cp950', errors='replace').decode('cp950')
                print(safe_message)
        
        self.log_file.write(log_message + '\n')
        self.log_file.flush()
    
    def clearScreen(self):
        os.system('cls' if os.name == 'nt' else 'clear')
    
    def record_table_success(self, table_name: str):
        self.statistics['successful_tables'] += 1
        self.statistics['total_tables'] += 1
        self.print(f'[統計] 成功: {table_name}', to_console=False)
    
    def record_table_failure(self, table_name: str, error: str):
        self.statistics['failed_tables'] += 1
        self.statistics['total_tables'] += 1
        self.print(f'[統計] 失敗: {table_name}, 錯誤: {error}', to_console=False)
    
    def record_request(self, url: str, success: bool):
        self.statistics['total_requests'] += 1
        if not success:
            self.statistics['failed_requests'] += 1
        self.print(f'[請求] {"成功" if success else "失敗"}: {url}', to_console=False)
    
    def get_statistics(self):
        self.statistics['end_time'] = datetime.now()
        duration = (self.statistics['end_time'] - self.statistics['start_time']).total_seconds()
        
        return {
            **self.statistics,
            'duration_seconds': duration,
            'success_rate': (self.statistics['successful_tables'] / self.statistics['total_tables'] * 100) 
                if self.statistics['total_tables'] > 0 else 0
        }
    
    def print_statistics(self):
        stats = self.get_statistics()
        
        self.print('\n' + '='*60)
        self.print('執行統計資訊')
        self.print('='*60)
        self.print(f'總表冊數: {stats["total_tables"]}')
        self.print(f'成功: {stats["successful_tables"]}')
        self.print(f'失敗: {stats["failed_tables"]}')
        self.print(f'成功率: {stats["success_rate"]:.2f}%')
        self.print(f'總請求數: {stats["total_requests"]}')
        self.print(f'失敗請求: {stats["failed_requests"]}')
        self.print(f'執行時間: {stats["duration_seconds"]:.2f} 秒')
        self.print('='*60)
    
    def close(self):
        self.print_statistics()
        self.log_file.close()
