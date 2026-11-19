# 同期建立與關閉混合操作

WI-06 子成果。新增獨立MIXED合成期程，由既有runner記入恢復manifest並精確清理，不重用其他案例的表冊業務鍵。產品實作本輪未變。

情境：先透過建立repository提交既有表冊，隨後同時啟動其Close與另一張表冊的Create，兩個獨立repository交易使用相同期程／階段及有效目錄。15秒取消期限讓阻塞可觀察為失敗，不以無限等待掩蓋問題。

結果：兩操作均Committed；重新讀取分別為CLOSED與OPEN，與各自回應相同。SQL保留兩筆FORM、兩筆Add與一筆Update歷史，兩筆FORM的當前serial／rowversion／狀態均有相符最新稽核。不是只檢查Task成功或HTTP狀態碼。

## 證據

- `dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet` exit0，build.log。
- `python3 src/verification/tools/run_consolidated_sql_tests.py` exit0，sql.log：本次混合操作無取消／SQL1205，既有建立拒絕、冪等、唯一鍵競爭、HTTP及故障回滾回歸通過。合成資料清理與schema核對通過。
- `dotnet build /tmp/wi0647-analyzer-8yk013xq/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false` exit0，analyzer.log／analyzer-scope.csproj，指定範圍新版CSR／CTR。

此為代表性混合呼叫驗證，沒有控制每個SQL鎖取得點，不能宣稱涵蓋所有交錯、期程更新競爭、鎖升級或正式負載。未為了測試加入產品sleep、retry或資料庫權限。沒有修改或刪除既有測試原碼，沒有新增問題測試快照。

## 下一步

接既有POST入口到本輪可用的建立repository與目錄adapter，驗授權、重送、錯誤映射與故障回滾。正式IdentityServer、正式規模與獨立複核仍待驗收。WI-06 PARTIAL，正式資料庫未存取，未push。
