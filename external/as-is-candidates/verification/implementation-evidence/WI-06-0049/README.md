# 設定式 consolidated DI

WI-06 子成果。新增LegacyConsolidatedSql模式，在PersistenceRegistration選用既有LegacyConsolidatedReportConfigRepository、LegacyConsolidatedCreationRepository及LegacyConsolidatedConfigurationCatalog。options驗證沿用嚴格隔離SQL guard並要求正保留期限；未完成repository及batch改為僅IsolatedSql才啟用原型實作，避免新模式意外落入舊分支。

連線與容器MachineName由設定注入，不寫入憑證。未切換任何部署設定，預設仍Unconfigured。使用與邊界見 src/verification/contracts/legacy-consolidated-runtime.md。

## 驗證

- 建置：`dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet` exit0，build.log。
- `python3 src/verification/tools/run_consolidated_sql_tests.py` exit0，sql.log：使用設定模式、不覆寫read/create/catalog註冊，HTTP GET成功並核對解析到consolidated型別；有更新權限的PATCH因尚未接此模式回503，FORM快照不變。既有HTTP建立仍用internal合成sequence注入，不能把它宣稱為本模式SEQ_RPT端到端驗證。各獨立DI期程清理與schema核對通過。
- 指定C#範圍CSR/CTR：`dotnet build /tmp/wi0649-analyzer-lpe3b9v5/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false` 最終exit0，analyzer.log／analyzer-scope.csproj。

## 擴大掃描發現與未通過範圍

另用api-analyzers.targets在API專案完整Rebuild套新版CSR，結果FAIL，見api-analyzer.log；不能宣稱全API analyzer通過。診斷在既有IdentityRegistration、Program、通知、其他controller／JSON及產生的protobuf來源，不在本輪PersistenceRegistration／BatchOperationRegistration。

為核對是否新增：建立提交前567a787的API副本（兩個本輪修改的API檔回復HEAD，其餘API來源未變），相同analyzer執行結果見api-analyzer-baseline.log；api-analyzer-comparison.json證明相同位置／診斷碼，沒有新增診斷。這是新增問題比對，**不是忽略既有問題的全專案PASS**；既有問題保留待修，不關閉WI或放行。

完整命令：`dotnet build src/verification/src/IP.Verification.Api/IP.Verification.Api.csproj --no-restore -t:Rebuild -m:1 --verbosity quiet -p:UseSharedCompilation=false -p:CustomAfterMicrosoftCommonTargets=/tmp/wi0649-api-analyzers.targets`；baseline用`/tmp/wi0649-api-baseline-1mtsvbkw/IP.Verification.Api/IP.Verification.Api.csproj`相同targets，執行build。

最初同時跑完整Rebuild與引用其輸出DLL的範圍掃描，前者清理輸出使後者CS0246／參照缺失，見analyzer-parallel-build-failure.log。屬編排相依錯誤，沒有改產品／測試來消音；已依序完成正常build再範圍掃描，均exit0。以後不得平行執行會刪除另一分析所需輸出的Rebuild。

## 後續

HTTP截止／重複業務鍵錯誤映射、設定模式Create的SEQ_RPT隔離驗證、未完成repository接線、全API既有analyzer問題、正式IdentityServer與獨立複核仍待處理。正式庫未存取、未push。WI-06 PARTIAL。
