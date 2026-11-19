# WI-18-0019 進度 API 測試情境整理

## 原碼與問題清單

修改前完整原碼：`SchoolProgressListSqlTests.Http.before.cs.txt`，SHA-256 `69611be8923302aad20ddbbc243a2b3e8d84306ec88d9f843022e7cec42d3ca6`；修改後原碼：`src/verification/tests/IP.Verification.Sql.Tests/SchoolProgressListSqlTests.Http.cs`，SHA-256 `b9ff32bad4f387860c8c4b659e5a338d201add4fed083ea3e0b1fc4bb642acfa`。使用 research 的 CSharpTestRule 0.1.0 發佈組件，Analyzer SHA-256 `36f190e034fec1e8563db764979e54dcb47c08cca3677db870e77f802af150f4`。原碼快照不可覆寫；既有 [WI-18-0004 診斷基線](../WI-18-0004/diagnostics.json) 的此檔共 5 筆：

| 測試情境 | 原始問題 | 本輪處理與判準 |
|---|---|---|
| 150 校 List 與單校 Get 同口徑 | CTR002、CTR005；先斷言 List 再呼叫 Get；測試本體用迴圈逐欄斷言 | 先取得兩個 HTTP 結果，再連續判斷完整名單、共同觀測時點、紅／黃／綠／無需檢核及 Get 對應欄位；以具名投影取代逐欄迴圈。 |
| 換頁與名單變更 | CTR002；換頁、篩選及名單變更斷言交錯 | 換頁及名單變更視為同一 cursor 情境；篩選排序移至獨立情境，原預期學校與順序維持。 |
| SQL 逾時與恢復 | CTR002、CTR005；測試本體迴圈兩次故障，斷言後再恢復 | 明列兩次 503，再由同一客戶端讀取恢復結果；所有直接斷言集中在動作後。保留兩次故障及恢復判準。 |

## 執行證據

- 一般 SQL 測試專案建置：PASS，0 warning／0 error。
- 聚焦的 150 校同口徑、換頁名單變更、篩選排序、兩次逾時後恢復，均在受控本機 VerificationMigration 容器經產品 HTTP／SQL 路徑通過。未連線現行資料庫。
- 對 SQL 測試專案暫時載入 CSharpTestRule 0.1.0 的 Analyzer 與 Contracts，並以 `-t:Rebuild -m:1 -p:UseSharedCompilation=false` 重掃：**此檔 0 診斷**；全專案仍有既存診斷，退出碼 1，不能標為分析器整體通過。暫時的 `Directory.Build.targets` 已移除，正式建置尚未套用 analyzer gate。
- 第一次重掃在平行 MSBuild 節點出現 MSB4166，無可用診斷；順序重跑才取得上述結果，保留原始 log。`ctr-scan-logs.tar.gz` SHA-256 `aff6fc5a45153fe90303a6b9b725861147570224e54165dce788a76458a66772`。
- 正式 IdentityServer／真實學校主檔、X09 即時門檻與獨立 API 驗收：NOT_RUN。測試筆數僅為執行範圍，不代表品質或完成度。
