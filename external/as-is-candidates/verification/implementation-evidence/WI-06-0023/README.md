# .NET固定隔離庫連線與歷史寫入拒絕

新增LegacyConsolidatedSqlDatabase，沿用既有本地守衛模式：固定loopback端點、資料庫、非管理測試登入，拒絕整合登入/附加檔/容錯主機；開啟後核對DB名稱、容器machine、可寫狀態及版本1標記。例外清除連線。此類別驗身份與版本標記，不自行重算完整schema；測試runner先呼叫遷移verify核對完整結構。尚未註冊HTTP DI。

真實.NET服務登入成功；UPDATE RESULT_LOG WHERE 1=0遭SQL 229拒絕，即使不涉及任何資料仍不能覆寫歷史。錯誤參考庫在建構階段拒絕，錯誤訊息不含測試密碼。run_consolidated_sql_tests.py只從私有本地憑證建立環境變數，不輸出連線字串。建置與聚焦情境通過。

以目前WI-18-0022的CSR及CTR分析器對本輪新增類別及測試建立獨立編譯範圍，0 warning/error；analyzer-scope.csproj保存精確範圍，analyzer.log保存結果。此結果不表示全專案既有診斷已消除。測試各自單一目的，無資料列窮舉、迴圈或assert後再次操作。

尚缺執行期實際schema漂移防護、Repository/HTTP接線、版本不符真連線負例及正式Identity/部署驗收；此輪不是功能完成。下一輪以此連線實作FORM設定交易，保留既有serial遞增、rowversion、稽核及重送。WI-06 PARTIAL。
