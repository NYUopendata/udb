# 測試 runner 佈置長度錯誤

原碼：run_consolidated_sql_tests.py.txt；來源為本輪未提交 runner，基線 HEAD 83fa0ebba4dcbc2e4fac3d8b32d0760fbd509bbb. SHA-256：82ae4db1562ac535949e3c77eae1b21405ed90c07fad757a2f263428cb83622c.

錯誤：將 WI06_RUN_ 加 32 位十六進位值（41 字元）放入 SYS_B_USER.USER_ID（varchar(40)）。第一次 setup 失敗，案例尚未執行；原始輸出只有經過保密處理的環境失敗，未列 SQL 例外內容。依欄位容量修正為當次 12 字元 catalog 鍵後可進入案例。沒有放寬 schema 或截短正式資料。

修正：合成帳號 USER_KEY／USER_ID 皆使用當次鍵；清理核對該鍵與 WI06 標記。本檔是測試基礎設施問題，不能當作產品案例失敗或驗收通過。原碼與 initial-setup-failure.log 保留供後續分析。
