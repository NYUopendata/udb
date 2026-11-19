# WI-06 API 登入、通知 analyzer 修復與混合交易回歸

登入 JWT options、事件處理與 HTTP handler 改由具名 instance adapter 負責；通知 HTTP options 與報表投影同樣拆出。來源快照見 ../analyzer-problem-sources/WI-06-0051，未修改測試或壓制診斷。驗證仍用 IdentitySession、授權與通知替身，沒有寄送正式信件。

## 實際回歸失敗與修復

第一次 consolidated SQL 回歸失敗（mixed-deadlock-failure.log，exit 1）。既有 Closing_one_form_while_creating_another_preserves_both_audit_histories 案例發現 SQL 1205；不是測試資料缺失。固定容器 system_health 的 deadlock.xml 時間為 2026-11-19T11:23:05.563Z，資料庫 VerificationLegacyConsolidated、victim spid 54 與失敗日誌一致。

Create 的 receipt 查詢持有 FORM_LOG PK RangeS-S，接著 Existing 等待 FORM PK 的 RangeS-U；Close 已持有 FORM PK X，新增 LOG 等待 RangeI-N。兩者形成循環。

Close 現在於本次寫入交易、讀 stage/FORM/LOG 前取得 SYS_B_PERIOD 的 UPDLOCK/HOLDLOCK，與 Create 一致，讓同一期程的設定寫入依序執行。不新增表、不降低隔離層級、不重試掩蓋失敗。初步 Read 的獨立讀取交易仍在取得此鎖前結束；取得鎖後重新讀取並檢查 binding/ETag。這會序列化同一期程的 Create/Close，是本輪修正的吞吐量取捨；跨期大量併發與未接線 mutation 仍未由此證據證明。

保留原混合交易測試不變；修復後同案例及 consolidated 回歸通過，新增、關閉及其稽核一致，故障回滾、重送、授權與截止情境通過，合成資料清理完成。沒有把單次通過當作所有排程均不會死結的證明。

## 命令與證據

- dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet：exit 0，build.log（SQL 修復後）。
- dotnet test src/verification/tests/IP.Verification.Api.Tests/IP.Verification.Api.Tests.csproj --no-restore -m:1 --verbosity quiet --filter 'FullyQualifiedName~IdentityTests|FullyQualifiedName~NotificationApiRoutingTests|FullyQualifiedName~NotificationV2PreviewClientTests'：exit 0，identity-notification-tests.log。SQL 修復前已驗，之後沒有再改 Identity/Notification；覆蓋登入拒絕、撤銷、外部不可用、路由及預覽 payload。
- python3 src/verification/tools/run_consolidated_sql_tests.py：修復後 exit 0，sql.log，固定容器 guard/schema 與清理通過。正常 build 完成後才執行，沒有與 Rebuild 競爭輸出。
- dotnet build /tmp/wi0650-analyzer-q7y_m34n/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false：exit 0，sql-analyzer.log，來源與分析器範圍見 sql-analyzer-scope.csproj，含本輪 Close 修復。
- dotnet build src/verification/src/IP.Verification.Api/IP.Verification.Api.csproj --no-restore -t:Rebuild -m:1 --verbosity quiet -p:UseSharedCompilation=false -p:CustomAfterMicrosoftCommonTargets=/tmp/wi0649-api-analyzers.targets：exit 1，api-analyzer.log。本輪 Identity/Notification 診斷已消失，但 ConfigurationListsController、InitialSchoolAssignmentsController、SchoolApplicabilityChangesController、Program、BatchOperationJson 與生成 protobuf 尚有既有 CSR 診斷。此結果不是全 API PASS，後續正常 build 已恢復產物。

## 限制與下一步

WI-06 仍 PARTIAL；尚待其餘 API analyzer 修復、consolidated 設定更新與其他 repository 接線、真實外部服務及獨立驗收。正式資料庫未寫入、未部署、未 push。下一輪處理其餘控制器診斷並保留原碼，接續 FORM 設定更新。
