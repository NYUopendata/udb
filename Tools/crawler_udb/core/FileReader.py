"""
設定檔解析模組
解析 .env 配置檔（環境變數格式）
"""

import io
import os


_setting = {}


def GetSetting(path: str = r'.\.env') -> dict:
    """讀取 .env 設定檔"""
    global _setting
    
    if _setting:
        return _setting
    
    try:
        f = open(path, 'r', io.DEFAULT_BUFFER_SIZE, 'utf-8')
    except FileNotFoundError:
        return None
    
    # 收集 PARAM_ 開頭的參數映射
    param_dict = {}
    
    for line in f.readlines():
        line = line.strip()
        
        # 跳過註解與空行
        if not line or line.startswith('#'):
            continue
        
        if '=' not in line:
            continue
        
        key, value = line.split('=', 1)
        key = key.strip()
        value = value.strip()
        
        # 處理 PARAM_ 開頭的參數映射
        if key.startswith('PARAM_'):
            filter_id = key[6:]  # 移除 'PARAM_' 前綴
            param_dict[filter_id] = value
            continue
        
        # 型別推斷
        if value.lower() in ('true', 'false'):
            _setting[key] = value.lower() == 'true'
        elif value.isdigit():
            _setting[key] = int(value)
        elif '.' in value and value.replace('.', '').isdigit():
            _setting[key] = float(value)
        else:
            _setting[key] = value
    
    # 將參數映射加入設定
    if param_dict:
        _setting['parametersDict'] = param_dict
    
    f.close()
    return _setting


def OpenWrite(path: str) -> object:
    import os
    directory = os.path.dirname(path)
    if directory and not os.path.exists(directory):
        os.makedirs(directory, exist_ok=True)
    return open(path, 'w', io.DEFAULT_BUFFER_SIZE, 'utf-8')


def OpenRead(path: str) -> object:
    return open(path, 'r', io.DEFAULT_BUFFER_SIZE, 'utf-8')
