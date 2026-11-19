# 建立期程邊界與業務鍵競爭驗證

WI-06 子成果。本輪補repository關鍵情境，產品實作未改，尚未接POST。

runner以管理測試帳號在固定隔離庫建立獨立合成期程：提前關閉、已截止、未設定階段、可建立競爭。全部使用獨立GUID舊鍵，列入恢復manifest；清理主表、稽核、階段與期程後核對零殘留，不重用其他案例的業務鍵。測試服務仍以既有有限權限帳號呼叫repository，未擴張服務權限。

## 情境結果

- 管理者已提前關閉，但截止日在未來：PeriodClosed，序號不變，沒有FORM或LOG寫入。
- 作業截止已過：PeriodClosed，序號不變，沒有FORM或LOG寫入。使用已過截止的固定資料，不靠測試sleep競速；未宣稱覆蓋精確到截止瞬間的並行時序。
- 目錄有效但未設定階段：StageMissing，序號不變，沒有FORM或LOG寫入。
- 同一期程、階段、表冊，以不同資源ID與requestId並行建立：一個Committed、一個AlreadyExists，回傳同一既有設定快照；SQL只留一筆FORM及Add稽核。

每個test只有一項業務目的；共用helper只準備／執行與收集結果，斷言集中在案例最後。沒有排列欄位值窮舉，沒有把測試數量當成功能完成率。

## 證據

- `dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet` exit0，build.log。
- `python3 src/verification/tools/run_consolidated_sql_tests.py` exit0，sql.log。既有建立重播、稽核失敗回滾、Close與HTTP情境也通過；精確清理及schema驗證通過。
- `dotnet build /tmp/wi0645-analyzer-staf1c1i/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false` exit0，analyzer.log；新版CSR／CTR掃描清單在analyzer-scope.csproj。只聲明指定來源範圍。

既有測試檔僅改partial以拆分檔案，沒有刪除既有案例或修改斷言，本輪沒有失敗案例。正式資料庫未存取，未寄信。

## 尚缺條件

Create/Close/期程更新跨操作鎖序、回執索引與執行計畫、停用歷史鍵衝突、POST授權及錯誤映射、真實IdentityServer及獨立複核尚未完成。下一輪先處理回執查詢及鎖範圍，再接HTTP；本輪不能標為WI-06 ACCEPTED。
