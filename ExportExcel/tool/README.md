# 財務資料匯出工具

## 環境要求
- Python 3.7 或更高版本
- pip 包管理工具

## 安裝說明

### 安裝必要的 Python 包

```bash
pip install pythonnet==2.5.2
pip install pandas
```

注意: 必須使用正確版本的 pythonnet 以確保與 .NET Framework 相容。

## 使用方法

### 方法一：使用批處理文件運行

直接運行 `setup_and_run.bat` 批處理文件，它會自動安裝必要的包並運行腳本：

```bash
setup_and_run.bat --all
```

或

```bash
setup_and_run.bat --unit_key "大學代碼" --folder "輸出資料夾名稱"
```

### 方法二：手動運行 Python 腳本

如果已安裝所需的包，可以直接運行 Python 腳本：

```bash
python finance_export_tool.py --all
```

或

```bash
python finance_export_tool.py --unit_key "大學代碼" --folder "輸出資料夾名稱"
```

## 常見問題

### 如果遇到 "module 'clr' has no attribute 'AddReference'" 錯誤

這通常意味著 pythonnet 未正確安裝或初始化。請確保使用以下命令安裝了正確版本：

```bash
pip install pythonnet==2.5.2
```
