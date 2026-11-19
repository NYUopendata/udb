# FORM Repository 讀取、Close 與原始回應重播

新增 LegacyConsolidatedReportConfigRepository，實作 IReportConfigRepository 的 ReadAsync／CloseAsync，使用固定隔離庫的既有 FORM、FORM_LOG、SYS_B_PERIOD、SBR_REPORT_DISPLAY、SYS_B_USER 及已建階段期程表。未新增資料表，尚未註冊 HTTP DI。

Read 使用 Serializable 交易保持 FORM／目錄多次讀取一致。Close 先取得階段資訊，再於交易內依階段→精確 FORM 更新鎖順序重新核對綁定；由既有協調器處理回執與寫入。使用者稽核版次查 SYS_B_USER 的有效精確鍵，缺失／歧義拒絕，未寫死為 1。每次呼叫的管理權限仍由 Application 的 ResourceAuthorizer 驗證，Repository 不提供登入或授權替代品。

新增 LegacyFormCloseReceiptReader：以 FORM、issuer／subject、requestId、after version 找原 LOG，從該 LOG 的期程、表冊、階段、原操作者、原因、Close UTC 時刻重建 ClosedReportConfig；不以當前 FORM 快照假冒原回應。FORM_LOG 的 OCCURRED_AT_UTC 由 Close writer 與 FORM.CLOSED_AT_UTC 使用同一 SQL 時刻寫入。缺失／歧義回執使交易失敗。

協調器 PreconditionFailed 依當前 ETag／CLOSED 狀態映射成 VersionConflict／AlreadyClosed；未達可解釋狀態（如 serial 上限）明確失敗，不回假成功。沒有 requestId 時產生一次 trace；具名 requestId 驗 UUIDv4。期程列存在性與鎖順序沿用既有 Close 行為，未將「學校修改截止」規則擅自改為管理者 Close 的新限制。

## 實際驗證

新的完整 Repository 情境：讀 OPEN→提交 Close→模擬後續 FORM 備註修改與 serial 遞增→相同 Close 重送→回讀目前 FORM。驗得第一次 Committed、第二次 Replayed，ClosedReportConfig 完全相等，而目前 FORM 的 ETag 已不同；證明回執取自歷史。這是資料層整合，不是 HTTP／IdentityServer 驗收。

runner 在固定隔離庫建立當次隨機 period/catalog/user，服務帳號執行 Repository；測試帳號使用無效登入占位內容，不對外登入、寄信。結束清理當次 FORM／LOG、階段、目錄、帳號及期程並核對無殘留。未觸碰現行庫。

故障修復：

- runner USER_ID 長度佈置失敗，原碼及輸出見 ../test-problem-sources/WI-06-0033/；已以正確合成鍵修復。
- 合法 Guid.NewGuid 被新加入的 Guid.Variant==2 判準拒絕，見 initial-uuid-failure.log；改為專案既有 UUIDv4 字元判準後，原案例不變即通過。這是產品實作錯誤，沒有改測試掩蓋。

最終命令：`dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet`、`python3 src/verification/tools/run_consolidated_sql_tests.py`、`dotnet build /tmp/wi0633-analyzer-8vjxm9m_/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false`，皆 exit 0。結果見 build.log、sql.log、analyzer.log；新版 CSR/CTR 範圍見 analyzer-scope.csproj，不宣稱全專案通過。

## 尚缺

HTTP DI、服務層錯誤翻譯、真實授權與端點驗收未完成；新 Repository 的並行鎖順序僅經單流程整合，本輪未宣稱完整並行驗收（前輪協調器並行證據範圍較小）。建立／更新表冊等其他 Repository 仍用原型表，不能只切換全域 DI 而造成不同入口讀寫不同資料。下一輪以隔離 HTTP host 接合 GET／Close、確認授權與錯誤映射，再逐一遷移其他寫入入口。WI-06 PARTIAL。
