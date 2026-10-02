# 會計追加匯入 RPT_SEQ 衝突

狀態：OPEN；已完成全來源失敗基線，尚未修復，不得標記會計整體完成。

## 證據與範圍

最新已提交程式以四份真實 Excel 重新 normalization，在獨立本機容器執行十個命令、十三份已實作來源。十三份 JSON 逐值及首輪 SQL 有序資料／加總均通過；七份第二輪通過，六份第二輪在 RPT_SEQ=0 主鍵衝突。六份對應五個寫入器：CashFlows、TuitionsFeesIncome、BalanceSheet、WebAddress（公私校兩份）、BalanceOfPayments。失敗前後完整資料與序號一致，證明有回滾，但不是功能通過。

結果與 checksum：`src/cli/docs/accounting/stage-role-refactor-2026-10-02/full-source-facts.json`。原始來源零修改、正式資料庫零存取。schema 來自文件化 HEIP ERD，不宣稱是本次重新擷取的正式 schema。

## 原因與限制

五個 SQL persistence adapter 雖向共用 allocator 取得唯一業務 key，卻仍把每批從零開始的 write-plan RptSeq 寫入實體主鍵。文件化建庫 schema 的 RPT_SEQ 為非 identity 主鍵，故第二批與既有列衝突。此差異沒有被只有空表首輪的驗收涵蓋。

不能推論舊 WinForms 也必然失敗：例如旧 CashFlows INSERT 沒有指定 RPT_SEQ，WebAddress／BalanceOfPayments 使用 DataTable AutoIncrement；舊部署資料庫 identity 與遠端 bulk 行為未在本輪驗證。已確認的是新 CLI 對本次文件化 schema 的可重現失敗。

另有驗收器缺陷：WebAddress 的年度來源是字串，但加總直接與 Decimal 相加。最初 baseline 的 Web 第二輪未執行；獨立 review 核准只對數值欄做同值型別轉換後，另存 verified-baseline 全十三份重跑。永久驗收工具仍需獨立回歸修正，不把任務 wrapper 當長期交付。

## 修復與預防計畫

每個寫入器依 SOP 修訂 persistence contract、建立非零起點／第二輪 SQL red，再實作持久化主鍵配號、schema materialization 與正式 source oracle。可參照已核准 RelatedRatio 等寫入器的同交易 allocated key 派生策略，但不能只改任務驗收 oracle 或先改 runtime 再補契約。

保留 JSON 的批內順序與既有業務語意，不以刪表、移除主鍵、忽略錯誤或跳過第二輪取得成功。每批完成架構 review、完整測試、真實來源重播、commit 與 handoff 後才進下一批。最終補公私校網址共享表不清空的跨來源驗收，再重跑十三份。

本次為本地來源驗收調查，沒有遠端 CI 或正式環境驗證；incident 仍 OPEN。跨表冊的可重用教訓是：空表首輪不能驗證既有資料下的追加能力，交易回滾成功也不能替代第二輪功能成功。
