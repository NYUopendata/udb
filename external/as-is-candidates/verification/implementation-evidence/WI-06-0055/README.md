# 聚合邊界確認與中止草稿回復

使用者確認一期表冊檢核作業aggregate對外提供核心業務行為、封裝完整生命週期；內部model分責協作。責任盤點與原文見 ../../review/aggregate-design/responsibility-map.md。這取代本輪先擴寫stage repository的方向，並非完成聚合重構。

未提交的兩個C#草稿、SQL與升版腳本已移到review/aggregate-design/superseded-stage-draft，不參與產品建置或現行升版。產品DI與原schema verifier已精確回到本輪前提交版本。

固定本地庫的stage-audit-1曾成功套用（migration.log）。回復腳本在migration applock與交易內先查前版雜湊、feature輸入、零LOG資料及新增欄位全NULL，再刪本輪空結構；完整schema必須精確等於WI-06-0054，否則rollback。recovery.json證明回復成功，schema.json再次verify PASS。沒有刪除業務或歷史資料，正式庫未連線。

命令：python3 external/as-is-candidates/verification/implementation-evidence/WI-06-0055/revert-empty-stage-draft.py（exit0，僅在草稿尚未歸檔、marker仍存在時執行；不是一般降版工具）；python3 external/as-is-candidates/verification/local-db/legacy-consolidated.py verify（exit0）；dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet（exit0，build.log）；dotnet test src/verification/tests/IP.Verification.Api.Tests/IP.Verification.Api.Tests.csproj --no-build --verbosity quiet --filter 'FullyQualifiedName~StageConfigurationTests|FullyQualifiedName~StageApiTests'（exit0，stage-regression.log）。

本輪沒有產品程式差異；沒有重新掃描analyzer，先前生成碼診斷仍未完成。無新功能驗收、正式外部接合或獨立複核。下一輪依已確認aggregate邊界落實檢核／撤回與核章失效的模型協作，不能再按細碎repository堆疊功能。
