# WI-06-0010：側表必要性與 UK 關聯設計審查

使用者要求新增表／欄位採 UDB 命名、不使用實體 FK，並質疑欄位少的側表是否需要存在。本輪先盤點，不將既有隔離候選直接升格為正式 schema。

## 產物

- [目前隔離庫 HTML ERD／逐表 schema](schema-report.html)：已在本機瀏覽器開啟。29 張舊表、10 張已提交的 v5 側表、15 條現存 FK；完整欄位、PK／UK、現存 FK 與收斂矩陣。
- [未提交 v7 試作快照](schema-prototype-v7.html)：29 舊表、12 側表、21 條 FK。僅供比較，**v6／v7 已從本地隔離庫回復，沒有併入正式 DDL**。
- [逐表必要性分析](schema-consolidation-review.md)：說明哪些表能以舊 PK／UK 取代、哪些表承擔獨立資料粒度，以及必須先證實的條件。
- [報表產生器](../../local-db/generate-schema-report.py)：只連固定本地隔離庫，查詢 SQL Server catalog，輸出獨立 HTML；不連正式資料庫。

## 查證與回復

現行資料庫僅執行聚合 SELECT：學校鍵 196 個，轉小寫後仍 196 個，API ID 不合法字元及前後連字號為 0；期別 35 列且目前 `PERIOD_KEY` 各異，但沒有單欄 UK；FORM 886 列且 `RPT_SEQ` 各異。既有唯讀快照另記錄 FORM `(PERIOD_KEY, SECTION, FORM_KEY)` 有 2 組有效重複。沒有取出逐校資料，也沒有寫入現行庫。

v6／v7 只曾套用於本地 `VerificationLegacyEnhanced`，兩張試作適用集合表及所有其他側表均為 0 資料。回復時先核對本庫 marker、v1～v7 ledger、完整 schema 指紋與所有側表空白，再於單一交易中移除 v6／v7 的觸發器、新表與欄位、兩筆 ledger；回復後指紋等於既有 v5 ledger `8540a3dfb75a43da9276a67d6fc3e5d5ec294f49cba5f210adb4544f587f7df1`。正式資料庫沒有變動。

| 驗證 | 結果 | 限制 |
| --- | --- | --- |
| `python3 external/as-is-candidates/verification/local-db/legacy-enhanced.py verify-extension` | PASS；v5、29 舊表、2 View、schema hash 符合 | 隔離結構核對 |
| `python3 external/as-is-candidates/verification/local-db/legacy-enhanced.py verify-bindings` | PASS；舊表對照與交易回滾情境 | 合成資料，不是 HTTP 驗收 |
| `dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1` | PASS；0 warning／0 error | 建置，不證明 schema 收斂後 API 可用 |
| `dotnet test ... --no-build --filter FullyQualifiedName~LegacySqlReportRepositoryTests` | PASS；隔離庫 rollback-only 回報、重試、Close、失敗回復情境 | 現有 v5 候選回歸；測試數量不作品質指標 |
| HTML 解析 | 目前報表 39 張表卡；v7 快照 41 張表卡 | 文件完整度檢查 |

## 尚缺

目前 v5 的 10 張側表與 15 條 FK 仍是舊候選，未符合使用者的新 UK／UDB 命名裁定。`SchoolBinding` 可從目標設計收斂，`PeriodBinding` 需確認舊 `RPT_SEQ` 對 API 名稱的穩定性；`ReportBinding` 受有效表冊鍵重複影響，不能直接移除。移除表／FK 前，須同步改 `LegacySqlReportRepository`、實際 HTTP 使用的 `IPreUploadCheckRepository`、讀取端及交易驗證。正式資料仍唯讀，WI-06 維持 PARTIAL。
