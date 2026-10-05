# 校1-1 隔離資料庫驗收

校1-1 在下列來源與隔離環境範圍內為 `CLI_DONE`。本次為離線作業，禁止連線正式資料庫；正式資料庫部署、正式 schema／參照資料驗證不在本次完成範圍。

## 來源與規則

- 11410 第三次高教來源：1,846列；技專來源：1,173列。原始檔及 normalized 檔雜湊符合 manifest。
- 契約0.6：NBSP 轉一般空白；相容字在 CLI／JSON 保留原碼位，SQL 沿用既有 CP950 轉換。費用範圍與 NULL literal 保持文字。
- 原始檔、共用正規化輸出及去重粒度均未修改。JSON expected 與 SQL expected 由原始 Excel 和唯讀參照快照獨立推導，不從 CLI 結果反推。

## SQL 結果

容器 `udb-acceptance-school-20261003`、本機 port 14345、資料庫 `IPWEB_SCHOOL11_ACCEPTANCE_20261003`。使用原容器與原保護列續跑，未重建或 reset。

| 驗證 | 結果 |
| --- | --- |
| 高教／技專 JSON | 各1次成功，全17欄相符，全部DB列與SEQ不變 |
| 首輪 | 高教1,846＋技專1,173＝3,019列 |
| 次輪 | 再新增3,019列，兩輪合計6,038列，未reset |
| 高教 CHECK bulk失敗 | process exit2；已完成Prepare，沒有Commit success；既存全部列與SEQ不變 |
| 高教解除constraint後retry | 新增1,846列成功 |
| 技專 CHECK bulk失敗 | process exit2；已完成Prepare，沒有Commit success；既存全部列與SEQ不變 |
| 技專解除constraint後retry | 新增1,173列成功 |
| 最終資料 | 9,057業務列＋1保護列；SEQ_RPT=9,057 |
| 原保護列 | 17欄完全不變 |
| Schema | 每次process前後與全程首尾欄位／identity／collation／PK一致 |
| 欄位與數值 | 各成功批次全17欄比對；年度整數值與兩個serial欄位合計相符；費用依文字逐值比對 |

每次 process 保存完整 stdout／stderr、exit、時間窗、outcome、before／after、schema-before／after與hash。最初失敗attempt未覆寫；續跑綁定原before／after／stdout完整hash及精確container ID。完整replay verifier為PASS、errors=[]；第二agent另行執行同一唯讀oracle亦為PASS。

## 程式驗證

- .NET solution：1,589 passed、1 skipped、0 failed。分項：Unit 1,257、Functional 225、Architecture 37、Analyzer 9、Integration 61 passed／1 skipped。
- skipped為未提供專用SQL連線的共用CurrentUniversityLookupSql測試，未計為通過；校1-1實際SQL驗收另如上表。
- Python全套：322 passed。JUnit實際testcase與stdout均322；外層testsuite摘要tests=350不採用。
- NBSP：5個.NET及4個Python新增案例取得有效assertion RED後才實作；相容字容量／SQL projection另2＋2個案例取得RED後才實作。
- Fresh Roslyn v4 facts已產出，七stage的介面與Stage attribute事實可見，另以原始碼核對順序／effect邊界。未以圖譜取代SQL行為驗證。
- 第二agent review：isolated acceptance PASS，見[審查紀錄](../../../../../plan/reviews/migration-batch-closeout/2026-10-05-school11-second-agent-review.md)。

## 限制

參照資料為依來源識別值建立的synthetic fixture，identity(101,3)為明示離線設定；正式schema、正式reference與正式部署仍未驗。正式資料庫零連線。歷史初版behavior RED缺口與其後補救紀錄保留，不回填為原始test-first通過。既有sequence極限Int32風險未納入本次安全初值驗收。

## 證據入口

- [機器摘要與hash](school11-acceptance-2026-10-05.json)
- [已定字元規則](school11-source-preservation-decision-2026-10-05.md)
- `src/cli/.local/school11/acceptance-resume-20261005/`：原始replay manifest、每步receipt與完整快照。
- `src/cli/.local/school11/nbsp-20261005/`：RED／GREEN、build／test logs、fresh graph及task-local續跑腳本。
