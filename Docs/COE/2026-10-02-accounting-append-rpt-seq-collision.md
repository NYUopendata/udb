# 會計追加匯入 RPT_SEQ 衝突

狀態：RESOLVED_OFFLINE／FORMAL_SCHEMA_METADATA_PENDING。追加式與Financial永久驗收修復已完成；正式schema核對留獨立後續，非离線工作blocker。2026-10-03 撤回「五個寫入器有缺陷」的歸因；下方原始執行結果保留，但僅適用於遺漏 identity 的驗收庫，不能作為正式 schema 等價證據。

## Financial 永久验收修復完成（2026-10-03）

永久verifier v3以匯入前快照＋Excel獨立推導upsert，主表identity保留、LOG舊值／獨立identity分開核對。兩種LOG模式均通過mixed insert/update晚期失敗的完整main／LOG／SYS_SEQ回滾與真retry；identity gap不判錯。
三份Financial來源兩輪×兩LOG模式共12次standalone全部通過；全13來源也通過兩模式回歸。程式runtime完全未改，純驗收／fixture修復。
證據：`src/cli/docs/accounting/stage-role-refactor-2026-10-02/financial-identity-facts.json`。下方Financial待辦與OPEN敘述為歷史紀錄，已由本節取代；正式metadata尚待核實，不宣稱全部SOP結案。

## 追加式修復完成（2026-10-03）

四個展開式 writer 已移除 key-minus-one 推導；真正的 SYS_SEQ 配號與容量防護保留。
九個永久追加式驗收器改用獨立明示 identity 預期，Web 年度加總與 decimal 五位精度已修復。
四個 identity SQL fixture 通過兩輪舊列保持、late materialization 與 test-only business-key unique collision 回滾驗證；不以 identity gap 判定失敗。
新版 binary 在兩種 LOG 模式各13來源的 JSON／兩輪 SQL、公私網址同表，以及九個 standalone entrypoints（每模式10個來源）全部通過。
證據：`src/cli/docs/accounting/stage-role-refactor-2026-10-02/identity-cleanup-facts.json`。
下方「仍需修正」為歷史狀態，追加式範圍已完成；FinancialSituation 專用長期 verifier／mixed rollback fixture 與正式 metadata 核對仍未完成，整體 COE 保留 OPEN，非離線工作 blocker。

## 離線重驗進度（2026-10-03）

使用者指定離線作業；下方等待正式連線的計畫已被離線方案取代，不再作為工作 blocker。
使用 repo ERD 與明示 identity 假設建立兩個全新 container，主表 (101,3)，Financial LOG 分別 nonidentity／identity(1001,7)。
每模式 13 來源 JSON、首輪及第二輪 SQL 全數通過，公私網址同表連續匯入 150 列也通過。
沒有改 CLI runtime；五個 writer 不需要新增手動配號來解決本次問題。
完整 facts 見 `src/cli/docs/accounting/stage-role-refactor-2026-10-02/offline-acceptance-facts.json`。
仍需獨立修正長期 fixture／oracle（含 Web 年度加總），清理四個展開 writer 多餘的 RPT_SEQ 推導，並補 identity 交易失敗驗證；因此 COE 尚未結案。
本次證明離線假設下的正確行為，不代表取得正式 schema metadata，也不宣稱完整 SOP 結案。

## Identity 更正

使用者指出 RPT_SEQ 由資料庫 IDENTITY 自動產生。舊 HEIP.edmx 的 ACCOUNTING_WEB_ADDRESS 確實宣告 Identity；現行 SqlBulkCopy 未設定 KeepIdentity。確認 ERD 擷取工具未查詢 identity flag、seed、increment，DDL generator 也未輸出 IDENTITY，因此「文件化 DDL」不是完整的實體 schema authority。

先修工具並補精確 metadata 回歸；正式十一表的 identity、seed、increment、LOG 與 update 語意須重新核實。2026-10-03 設定的 production-local 端點連線逾時，default production hostname 無法解析，尚未取得新正式 metadata；未執行正式寫入。不得推測全部表都是 IDENTITY(1,1)，也不應再以手動配號修補錯誤驗收 schema。

## 證據與範圍

最新已提交程式以四份真實 Excel 重新 normalization，在獨立本機容器執行十個命令、十三份已實作來源。十三份 JSON 逐值及首輪 SQL 有序資料／加總均通過；七份第二輪通過，六份第二輪在 RPT_SEQ=0 主鍵衝突。六份對應五個寫入器：CashFlows、TuitionsFeesIncome、BalanceSheet、WebAddress（公私校兩份）、BalanceOfPayments。失敗前後完整資料與序號一致，證明有回滾，但不是功能通過。

結果與 checksum：`src/cli/docs/accounting/stage-role-refactor-2026-10-02/full-source-facts.json`。原始來源零修改、正式資料庫零存取。schema 來自文件化 HEIP ERD，不宣稱是本次重新擷取的正式 schema。

## 原因與限制

五個 SQL persistence adapter 雖向共用 allocator 取得唯一業務 key，卻仍把每批從零開始的 write-plan RptSeq 寫入實體主鍵。文件化建庫 schema 的 RPT_SEQ 為非 identity 主鍵，故第二批與既有列衝突。此差異沒有被只有空表首輪的驗收涵蓋。

不能推論舊 WinForms 也必然失敗：例如旧 CashFlows INSERT 沒有指定 RPT_SEQ，WebAddress／BalanceOfPayments 使用 DataTable AutoIncrement；舊部署資料庫 identity 與遠端 bulk 行為未在本輪驗證。已確認的是新 CLI 對本次文件化 schema 的可重現失敗。

另有驗收器缺陷：WebAddress 的年度來源是字串，但加總直接與 Decimal 相加。最初 baseline 的 Web 第二輪未執行；獨立 review 核准只對數值欄做同值型別轉換後，另存 verified-baseline 全十三份重跑。永久驗收工具仍需獨立回歸修正，不把任務 wrapper 當長期交付。

## 修復與預防計畫

先取得實際 identity metadata，修正 schema authority、container DDL 及測試預期，再依 SOP 評估必要 runtime 變更。先前 RelatedRatio 等四個展開式寫入器的 allocated-key 衍生 RPT_SEQ 也必須重審，不能再拿它們作為正確範本。FinancialSituation 主表／LOG 的 identity 插入與更新行為同樣需查證。真正的業務 key 配號與資料庫 identity 分開處理。

保留 JSON 的批內順序與既有業務語意，不以刪表、移除主鍵、忽略錯誤或跳過第二輪取得成功。每批完成架構 review、完整測試、真實來源重播、commit 與 handoff 後才進下一批。最終補公私校網址共享表不清空的跨來源驗收，再重跑十三份。

本次為本地來源驗收調查，沒有遠端 CI 或正式環境驗證；incident 仍 OPEN。跨表冊的可重用教訓是：空表首輪不能驗證既有資料下的追加能力，交易回滾成功也不能替代第二輪功能成功。
