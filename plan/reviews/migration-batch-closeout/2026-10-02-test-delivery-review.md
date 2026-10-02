# 新.NET CLI 測試交付審查

## Current resolution

使用者後續核准繼續整理。本次列出的 findings 已完成修正：四個 rollback 與日期／mixed SQL tests 使用 case-owned LocalSqlDatabase，移除固定任務連線與前次 replay 依賴；mixed success 真正提交並跨連線比對全欄，日期另查回滾；FinancialSituation oracle 移至 `tools/acceptance/oracles/financial_situation.py`。11 個既有 SQL 案例保留，連同6個容量 SQL 案例全部實跑通過。獨立架構 gate 通過，production graph byte-identical。詳 `2026-10-02-accounting-test-isolation-review.md`；下方為原始審查紀錄，不再是未修待辦。這不代表全部學生測試已審查，或全會計來源已重新驗收。

範圍：`src/cli/tests` 的環境／任務字樣掃描，深入檢查本輪會計新增SQL tests、FinancialSituation oracle、parser及Seed架構測試；不是宣稱所有學生表冊逐case皆已review。使用者原有dirty測試未改。本輪依要求review，不逕自刪除或搬移長期保護。

## Findings

- P1：`IntegrationTests/RelatedRatioRollbackSqlTests.cs`、`PrivateAllIncomesRollbackSqlTests.cs`、`PrivateCurrentExpenditureRollbackSqlTests.cs`、`PrivateCapitalExpenditureRollbackSqlTests.cs` 的collision測試要求先執行real-source replay，從既有表取MIN(RPT_SEQ)。它們保護的是長期交易行為，卻依賴人工任務殘留state，空庫無法獨立執行，且固定localhost14337–14340與SH01庫名。應改為測試自己建立可重複seed的隔離fixture，或移到具明確先決條件的acceptance suite；不能直接刪除回滾assertions。
- P1：`IntegrationTests/FinancialSituationDateSqlTests.cs` 讀既有main第一列再修改，必須先有來源重播資料；固定14341／SH01庫名。日期原值回歸應使用自己建立的deterministic row、交易回滾，不應依賴前一任務的匯入結果。
- P2：`IntegrationTests/FinancialSituationMixedSqlTests.cs` 自建舊列但仍綁14341／SH01庫名、MT01 trigger及fixture名稱，且成功case只核Commit邊界而未持久提交。交易原子性目的適合長期測試；應改為可配置的安全隔離fixture、行為名稱與自有全套schema／sequence，另補跨連線durable success。不可將此次fixture rollback算成真正commit。
- P2：`python/test_financial_situation_role_oracle.py:7` 直接import `plan/reviews/.../2026-10-02-financial-situation-replay.py`。長期測試反向依賴日期任務腳本；應將純source oracle移到`tools/acceptance`報表模組，讓review replay與pytest共同引用，任務腳本僅保留編排及證據路徑。三個oracle規則case應保留。
- P3：上述SQL tests的T14/P13/D01/MT01摘要與名稱是任務識別痕跡；不影響assertion正確性，但任務編號應留在review證據，測試摘要改為穩定的行為敘述。

## 應保留的長期測試

十個ValueParserTests保護不同報表文法、倍率、rounding與欄位錯誤；不是只為任務產生的測試。FinancialSituationMaterializationTests的schema、長度／null邊界與零bulk失敗是穩定契約。Seed architecture tests的禁止adapter回流、report-neutral support與importer boundary屬長期technical guard，不應混同已刪除的transition-only sunset測試。

## 建議整理界線

`tests`只保留可重複、fixture自足、沒有指定任務歷史state的回歸測試；`tools/acceptance`放可重用來源／DB驗收器；`plan/reviews`放本次操作编排與證據。SQL連線仍須有安全guard及明示opt-in，不能為portable而允許任意正式DB。先定義新fixture與等價case對照、證明替代測試通過，才移除舊任務依賴；不以skip或刪測試讓suite變綠。
