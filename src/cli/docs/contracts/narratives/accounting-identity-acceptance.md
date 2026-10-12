# 會計 Identity 與長期驗收

版本 1.0.0，2026-10-03。對應 `accounting-identity-acceptance.contract.yaml`。

RPT_SEQ 在 identity 目標由 SQL Server 產生，與 SYS_SEQ 所配置的十二碼業務 key 分離。
四個 expanded writer 保留 write-plan 的批內 placeholder 供 DataTable materialization，移除從 key 反算 identity 的邏輯；不變更欄位形狀、業務規則、SYS_SEQ 容量限制或 JSON。
舊 2.0 配號策略建立在漏失 identity 的 ERD fixture 上，3.0 明確取代，並非把原錯誤當成正式環境的事實。

九個 append 驗收器 CLI 必須明示 `--expected-first-rpt-seq` 與 `--expected-rpt-seq-increment`。
第一值是待比對來源範圍的第一個預期 identity，不是 SYS_SEQ 起點，也不是讀取匯入後 MIN／MAX 得到。
增量目前只接受正整數；下降 identity 明確拒絕，不產生錯誤 green。值與末值須落在 Int32 範圍。
Python source reader 保持批內 ordinal 語意；呼叫端可指定 identity 兩參數建立 SQL 預期，未指定不得稱作 identity 驗證。
逐值、numeric sum、業務 key 及 SYS_SEQ 必須各自核對。年度字串加總使用 exact Decimal；SQL decimal 不降精度。

fixture 使用明示 (101,3)，不是正式 seed/increment 證據。四個 rollback 測試以測試專用業務 key unique constraint 注入 bulk failure，不修改正式 DDL。檢查已提交列與 SYS_SEQ 回滾，允許 identity 消耗號碼；成功連續匯入另核 identity 與 key 各自遞增。
FinancialSituation 專用 upsert／LOG verifier 與其歷史 fixture 不冒稱本批已全面修正；13 來源回歸仍覆蓋其兩種 LOG 模式。

變更紀錄：1.0.0 明訂 database identity 與業務配號分離，以及九個 append 驗收器的 breaking CLI 參數。
