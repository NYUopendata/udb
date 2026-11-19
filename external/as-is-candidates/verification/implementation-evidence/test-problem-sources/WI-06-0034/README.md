# HTTP host 設定 lambda 的 analyzer 診斷

原碼 LegacyConsolidatedHttpTests.cs.txt 為本輪未提交來源；基線 HEAD d7b5b0cfc365b279da0599f6b67bf19cc4a5d6d9. SHA-256：d8dbe5bba8c24260762e9018653d66c4c23690952c7c1898634ce81ec505a391.

新版 CSR001 對 Host.ConfigureWebHost 的 ConfigureAppConfiguration／ConfigureServices lambda 回報 write.target 與 escape.target。這是測試 host 設定閉包的分析診斷，不是業務測試失敗；HTTP 情境當時已通過。修正為具名 instance 方法，不壓制規則、不改斷言。initial-analyzer.log 同時記錄臨時掃描專案的 MSB3277 套件版本衝突；依受測專案 project.assets.json 對齊依賴後，最終掃描無警告／錯誤。原碼保留供特徵分析。
