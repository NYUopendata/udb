# 批次回報帳本 SQL schema v9

WI-09-0002，依 [逐筆恢復判定](batch-respond-recovery.md)新增隔離候選 schema。Migration 009 只建立兩張表及索引，不回填舊作業、不修改學校完成、核章歷史、表冊資料或既有 migration 紀錄。現行 DB 未存取。本輪沒有批次受理／執行 repository 或 HTTP，因此不能將資料庫約束通過視為 AC08／24／25 驗收。後續 WI-09-0003 已接合[內部受理與完整帳本讀取](batch-respond-admission-sql.md)，逐筆執行器與 HTTP 仍待完成。

## 資料責任

| 表 | 唯一鍵與責任 |
|---|---|
| BatchRespondOperation | period＋school＋operation；保留原始操作者、請求 JSON、payload 雜湊、明確 total、格式／帳本版本、作業狀態及可選冪等保證與結果保存期限 |
| BatchRespondItem | operation 範圍＋原始零起算 index；同作業 check 唯一，保留 PENDING／RUNNING／SUCCEEDED／FAILED、執行 attempt、互斥歷史成功 receipt／穩定失敗種類及完成時間 |

Operation 以 FK 關聯同校期 SchoolVerification；Item 只以 FK 關聯同校期 Operation。不存在的表冊也需要被記成 NOT_FOUND，因此 Item 沒有 ReportCheck FK，不會替缺少的表冊建立假資料。兩張表沒有串接 IdempotencyRecord 的 FK，也沒有 cascade delete。

原始請求集中保存在 Operation.RequestJson，逐筆以 index 及 CheckId 對應，避免拆欄時丟掉可供逐筆判定的原始輸入。payload 雜湊與 requestKey 均使用固定 32 bytes；其計算、碰撞時比對原始範圍及語意相等由後續 repository 負責，schema 不會替任意提供的 hash 證明正確性。

新 ID 使用既有 canonical 字元規則，另拒絕尾端空白。Revision、格式版本及 TotalCount 有明確約束；本輪不把尚待配置的批次上限固化為正式數字。

## 狀態與資料約束

| 狀態 | 必要資料 |
|---|---|
| Operation RUNNING | 無完成時間及作業級錯誤；不得建立可清理期限 |
| Operation COMPLETED | 完成時間不早於建立時間，無作業級錯誤；逐筆失敗可存在，不能解讀為全部業務完成 |
| Operation FAILED | 完成時間及作業級錯誤 JSON；已確認逐筆成功、失敗與待處理資料仍保留 |
| Item PENDING | 無 attempt、成功 receipt、失敗種類或完成時間 |
| Item RUNNING | 非空 attempt，無終態資料；同一作業不能共用同一執行 attempt |
| Item SUCCEEDED | 成功 receipt 與完成時間，無 attempt／失敗種類 |
| Item FAILED | 明確白名單失敗種類與完成時間，無 attempt／成功 receipt |

SQL 檢查 request、成功 receipt 及作業錯誤為 JSON object，不接受陣列或無效 JSON。這只驗證基本結構，不證明內容符合應用層契約、沒有重複屬性或沒有敏感欄位。單筆失敗欄位只能存穩定白名單，不能塞原始 SQL stack trace。授權、錯誤安全映射與對外 google.rpc.Status 仍由服務層處理。

資料列約束不保證狀態轉移歷史。以下必須在後續受控 repository 中完成：完整原請求與逐筆數量／連續 index 比對、payload 雜湊、成功 receipt 語意、不可倒退的終態、到期及當前授權、逐筆資料／稽核／結果同交易、排他 attempt 的 fencing 與版本核對。Operation COMPLETED 不會由 SQL CHECK 自動證明所有 items 已終態；不能直接使用未核對列產生完成 API。

## 冪等與保存

未提供 batch requestId 時，requestKey 及保證到期欄位皆為 NULL，多個這類作業可並存。提供 requestId 時必須為 UUIDv4，同時提供 requestKeyHash 與晚於建立時間的保證期限。filtered unique index 防止相同 key 同時對應兩個作業；key 的主體／操作／parent 語意由後續 repository 建立及再次核對。

RetainUntilUtc 沒有預設值。NULL 表示尚未建立刪除期限，不可解讀為立即清理；非 NULL 必須在作業結束後，且不早於完成時間及 requestId 保證期限。本輪沒有清理器、刪除 API 或排程。保證到期不會自動刪除 Operation 或 items，也不能用單筆暫存 receipt 到期來判定批次成功項可重做。保存政策接合及終態故障恢復仍待後續。

## 升版與回復

SchemaMigrator 沿用受控容器防護、排他 migration lock、同一交易 DDL、腳本 hash 與完整 schema fingerprint。v1～v8 腳本及記錄不改；v9 完成後共 16 張表，其中 15 張業務表。空資料 rollback 將新帳本納入檢查，先刪 Item 再刪 Operation；只要有業務資料就拒絕 rollback，不因 migration 可回復而授權刪除歷史。

本輪使用專用容器 SQL Server 16.0.4250.1、相容層級 160。JSON object 約束使用 SQL Server 2022 的 ISJSON type constraint；正式部署引擎及相容性尚未驗收，不以容器版本推定正式環境。依據 [Microsoft ISJSON 文件](https://learn.microsoft.com/en-us/sql/t-sql/functions/isjson-transact-sql?view=sql-server-ver16)，查閱日期 2026-11-18。

## 證據界線與接續

[本輪證據](../../../external/as-is-candidates/verification/implementation-evidence/WI-09-0002.json)記錄有效 RED、兩組建置、一般回歸及隔離 SQL 測試。新增測試重建受信任 v8、保留既有 rowversion／原始長備註／核章歷史三態，並在兩張表及兩個索引建立後注入 DDL 故障，核對原資料與 v8 記錄不變、無殘留新表，再重新升版。另驗證狀態／唯一性／JSON／保存期限約束、缺少目標仍可保留失敗及非空 rollback 拒絕。

測試中的原始請求與 receipt JSON 為 schema 專用合成資料，只證明儲存與約束，沒有冒充實際執行器結果。既有升版測試的「目前版本／表數」斷言同步更新；舊版受測邊界與故障條件保留。

下一輪接合原始請求受理、冪等及完整帳本讀取，然後讓核章前回報與逐筆成功同交易提交，才能驗證程序中斷後不重做成功項。批次 API、標準 Operation 查詢、正式 IdentityServer／授權來源、核章後整合、獨立複核及業務驗收仍未完成，WI-09 保持 PARTIAL。
