# 建立 repository 交易整合

WI-06 子成果，尚未切換DI或接POST。

LegacyConsolidatedCreationRepository 實作既有 IReportConfigCreationRepository，限既有嚴格隔離資料庫 guard。對外建構子固定 SEQ_RPT；internal測試建構子接受runner的專用合成序號，非客戶端參數。

建立流程在serializable交易中鎖住期程列（UPDLOCK/HOLDLOCK），再次查主體／期程／request回執，再核對目錄快照revision、可選狀態及階段，確認階段存在且未提前關閉、未截止。查資源ID（包含停用列）及有效期程／階段／表冊業務鍵，避免別名重複；既有衝突快照交由application執行讀權限檢查。新增前查有效legacy使用者serial，呼叫原子建立writer、讀回快照再提交。同一期程建立操作序列化，但未宣稱已驗全部跨操作鎖序。

目錄已變更或不適用時fail closed，回既有PersistenceUnavailable型別，呼叫端需重新讀取目錄。建立重播在目錄核對之前，保存成功結果的歷史語意。FindReplayAsync同樣僅在application授權後使用。

抽出 LegacyAuditUserReader 供Create與Close共用，保留原有精確key、有效狀態、正serial及唯一性檢查。沒有新增表或欄位。runner新增獨立建立用目錄與First期程，列入恢復清單和精確清理。

## 已驗證

- `dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet` exit0，build.log。
- `python3 src/verification/tools/run_consolidated_sql_tests.py` exit0，sql.log：兩個獨立repository並行送相同建立請求，得到Committed與Replayed及同一快照；重新開repository仍能重播；SQL僅留同一筆FORM與Add稽核且serial=1。過期／不同主體回執、建立稽核故障回滾與既有Close/HTTP情境繼續通過。
- 目錄revision不符時回PersistenceUnavailable，沒有建立FORM或消耗序號。此案例驗revision mismatch，不宣稱已測所有目錄併發修改時序。
- `dotnet build /tmp/wi0644-analyzer-_wrltrvk/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false` exit0，analyzer.log；來源與新版CSR/CTR範圍見analyzer-scope.csproj。
- runner精確清理、schema核對通過；測試只使用合成序號，未使用真實SEQ_RPT，正式庫未存取。

## 未驗及下一步

POST授權／錯誤映射、關閉與截止期間建立、不同資源但相同業務鍵競爭、停用歷史鍵衝突、跨Create/Close/期程更新鎖序、回執索引與查詢計畫、既有孤兒資料補正、正式IdentityServer及獨立複核仍未完成。不得用本輪repository並行案例取代上述驗收。接續先補關鍵拒絕與競爭情境，評估回執索引，再接HTTP。WI-06 PARTIAL。
