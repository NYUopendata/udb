# 建立回執的必要索引與實際計畫

WI-06 子成果。在固定隔離庫既有FORM_LOG新增 IX_QA_FORM_LOG_CREATE_RECEIPT，沒有新增表或欄位。

索引鍵為 PERIOD_KEY、REQUEST_ID、ACTOR_SUBJECT，include OCCURRED_AT_UTC，篩選 TRX_MODE='Add' 且request非NULL。只服務建立回執，不把未帶request的歷史與Close操作納入；沒有為issuer或整份快照增加寬索引。issuer仍以原位元組精確比較驗權範圍，透過key lookup讀取快照，索引沒有取代業務唯一性或授權。

查閱實際metadata發現TRX_MODE是varchar；原reader使用Unicode常數，不能匹配本次filtered index。改成相同varchar常數Add，語意不變。最初DDL的N常數造成SQL10611，修正後又由實際計畫證實原查詢未採用索引，均在交易回滾後修正；原碼／問題計畫保存在 ../test-problem-sources/WI-06-0046。

## 實際計畫與界線

plan-probe.py從C# reader抽取原查詢，以相同參數型別執行sp_executesql及STATISTICS XML，沒有強制索引hint。使用1000筆合成建立歷史作為計畫資料量（不是1000個測試）。

- before.sqlplan：Clustered Index Scan，ActualRowsRead=1000，logical reads=41。
- after.sqlplan：新索引Index Seek讀1列（2 logical reads），再key lookup讀1列（2 logical reads），回應一列。
- 這是單一隔離合成分布的實際計畫；不能推論正式資料量延遲、所有選擇性或跨Create/Close無死鎖。

probe的合成資料及暫套DDL同交易，注入THROW51046後完整回滾；前後schema指紋相同且資料零殘留。其後用版本化upgrade套用索引，feature hash與schema指紋同交易保存，重複套用ALREADY_APPLIED。base verifier檢查新feature腳本雜湊。未新增FK，仍31表。

## 命令與證據

- `python3 external/as-is-candidates/verification/implementation-evidence/WI-06-0046/plan-probe.py` 最終exit0，checks.json與sqlplan檔。此探針要求升版前基線，已套feature會拒絕重跑；目前重驗用index-upgrade與base verify，不自動降版。
- `dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet` exit0，build.log。
- `python3 src/verification/tools/run_consolidated_sql_tests.py` exit0，sql.log；建立／重播／期程拒絕／競爭、Close、HTTP與故障回滾通過；清理及schema核對通過。
- `dotnet build /tmp/wi0646-analyzer-v134qlnf/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false` exit0，analyzer.log／analyzer-scope.csproj，限定範圍新版CSR／CTR。

正式資料庫未存取。下一步驗跨Create/Close交易鎖序；本輪只證明讀取計畫改善，不宣稱混合操作驗收。POST接線、真實IdentityServer、正式資料補正與獨立複核仍待完成。WI-06 PARTIAL。
