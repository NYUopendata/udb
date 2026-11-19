# 升版探針缺少稽核必填欄位

initial-probe.py.txt 是本輪未提交探針原碼，基線 HEAD 22fd3c39cb0e2a19acbbaa03b8eae9e93e2f37b9. SHA-256：dc47fcd72b9068422e800ce52da811554e04af7451b4b642dc2a9e78a615cce2.

錯誤：合成 FORM_LOG INSERT 漏列 LOCAL_HOST_IP／LOCAL_HOST_NAME；執行在 LOCAL_HOST_IP 遇 SQL 515 NOT NULL 錯誤。finally 已回滾包含暫套 DDL 的交易，尚未進入持久升版。修正為明示空白的合成 host 欄位，未修改約束或放寬產品資料驗證。修正後原業務斷言及預定故障回滾均通過；保留原碼供測試佈置缺欄位特徵分析。
