# 🚀 快速部署指南

## ✅ 5 分鐘快速開始

### 1️⃣ 安裝依賴（1 分鐘）
```powershell
pip install -r requirements.txt
```

### 2️⃣ 配置設定（1 分鐘）
編輯 `.env`：
```env
# 最簡配置：日常監控模式
FILTER_MODE=year_only
TABLE_MODE=all
OUTPUT_CSV_PATH=.\\crawler_result_csv
OUTPUT_EXCEL_PATH=.\\crawler_result_excel
OUTPUT_VALIDATION_PATH=.\\validation_result
```

### 3️⃣ 測試執行（1 分鐘）
```powershell
# 執行爬蟲
echo "1`n9" | python main.py

# 預期執行時間：約 27 秒
# 預期輸出：118 張表冊數據
```

### 4️⃣ 檢查輸出（1 分鐘）
```powershell
# 查看 CSV 輸出
dir crawler_result_csv

# 查看 Excel 輸出
dir crawler_result_excel

# 預期：6 個類別各 1 個 Excel 檔案 + 1 個 CSV 檔案
```

### 5️⃣ 驗證比對（1 分鐘）
```powershell
# 再執行一次爬取
echo "1`n9" | python main.py

# 執行驗證比對
echo "2`n9" | python main.py

# 查看驗證報告
dir validation_result
```

---

## 📋 完成檢查

- [ ] CSV 檔案已生成
- [ ] Excel 檔案已生成（6 個類別）
- [ ] 驗證報告已生成
- [ ] 日誌檔案正常

✅ **部署完成！**

---

## 🔗 進階配置

詳細說明請參閱：
- **完整使用說明**：[README.md](../README.md)
- **部署指南**：[DEPLOYMENT.md](DEPLOYMENT.md)
- **配置指南**：[FILTER_CONFIG_GUIDE.md](FILTER_CONFIG_GUIDE.md)
- **架構文件**：[ARCHITECTURE.md](ARCHITECTURE.md)

---

## 🆘 快速故障排除

### 問題：pip install 失敗
```powershell
python -m pip install --upgrade pip
pip install -r requirements.txt
```

### 問題：找不到模組
```powershell
pip list  # 檢查已安裝套件
```

### 問題：執行時間過長
修改 `.env`：
```env
FILTER_MODE=year_only  # 從 all 改為 year_only
```

### 問題：查看日誌
```powershell
Get-Content ".\log\$(Get-Date -Format 'yyyyMMdd')_log.txt" -Tail 50
```

---

## 📞 需要幫助？

檢查完整文檔：
- 常見問題：[README.md](README.md) → 常見問題與解決
- 部署問題：[DEPLOYMENT.md](DEPLOYMENT.md) → 故障排除
- 配置問題：[FILTER_CONFIG_GUIDE.md](FILTER_CONFIG_GUIDE.md) → 故障排除與最佳實踐
