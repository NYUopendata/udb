# 既有 FORM_LOG 的建立回執讀取

WI-06 子成果。LegacyFormCreationReceiptReader 以期程、actor issuer（位元組精確比較）、subject、requestId及Add操作讀取既有FORM_LOG，不新增回執表。

只讀取未過期且非未來的建立稽核，使用明確傳入的保留期限（測試5分鐘，不代表業務預設）。省略requestId時不讀回執；不同主體查不到其他人的回執。同一期程同一主體的requestId若被拿來建立不同資源／表冊／階段／排序，回RequestIdReused。遇到多筆有效回執明確失敗，不隨意取第一筆。

回應使用LOG中原始資源ID、排序、建立／更新時間與AFTER_VERSION，固定還原原始OPEN建立結果；不讀目前FORM或目前目錄，不因後續改動而改寫歷史。呼叫端仍必須先授權，才能取得回執。取得回執不代表目前資源可修改。

## 驗證與限制

- `dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet` exit0，build.log。
- `python3 src/verification/tools/run_consolidated_sql_tests.py` exit0，sql.log：建立後目前FORM改排序／狀態，仍回原建立快照；同requestId改資源被拒絕；不同subject及issuer尾端空白均無法讀取；過期回執不重播且歷史仍在。既有建立、Close、HTTP及故障回滾回歸通過，合成資料精確清理及schema核對完成。
- `dotnet build /tmp/wi0643-analyzer-ag0ughiz/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false` exit0，analyzer.log／analyzer-scope.csproj。本輪CSR／CTR為指定C#範圍，不是全repo掃描。

新增回執測試在隔離交易內使用合成period/report識別，全部回滾；未宣稱目錄合法性、repository並行建立或HTTP驗收。測試數量只保留在原始執行輸出，不用於品質評等。

兩項測試夾具問題的原碼與失敗log保存在 ../test-problem-sources/WI-06-0043：前輪已提交建立案例與既有讀取案例共用業務UK，順序變動後碰撞；新增過期案例複製同主鍵／serial的LOG而碰撞歷史UK。分別改用獨立report/stage及獨立歷史主鍵，沒有移除UK、放寬產品規則或刪改舊稽核。

## 下一步

整合建立repository的期程內交易序列化、交易內目錄與階段核對、UK／主體映射、建立writer及回執，並評估回執查詢索引。完整POST、正式IdentityServer、查詢執行計畫與獨立複核尚待驗收。WI-06 PARTIAL，正式庫未存取。
