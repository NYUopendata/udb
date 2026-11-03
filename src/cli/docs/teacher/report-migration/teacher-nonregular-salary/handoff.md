# 教10 raw 匯入交接

工作目錄 `/home/cys/core/projects/udb-teacher`，分支 `refactor/teacher`。使用者核定 114 學年度技職 12/09 與高教 12/22 修訂兩份整包，各自以一個 CLI invocation／SQL transaction 匯入 `dbo.MOE_TEACHER_AVG_SALARY` raw。兩份原件 SHA、欄位、分類、比例及異常政策見[已鎖契約](contract-candidate.md)。

Gate 1–4 均經主 agent 審查。Gate 4 以獨立原件 oracle 核對 267 原列、3,738 個原件至平面格、14,952 個詳細預覽欄位及本機隔離 SQL 的 1,068 筆 raw；首匯 TVEDB 476、HEDB 592。全重匯忽略、部分既存補缺並保留差異值、`0007` 現行新 key 八筆、數值無效整來源拒絕、未知分類／找不到或歧義學校逐原列跳過、真 SQL rollback/retry、兩來源交易獨立及公開 CLI 三種結構篡改拒絕均通過。[驗收紀錄](gate4-acceptance-record.md)、[Gate 4 路徑](gate4-observed-graph.md)、[原始證據索引](gate4-evidence.json)。

本次 Gate 5 完整 solution build 通過（0 error、13 個既有 warning），完整 C# unit 1,474/1,474，architecture 37/37；[Gate 5 證據索引](gate5-closeout.json)保留 commit 前的命令、log／exit／TRX 雜湊及 staged 路徑 SHA。相關 Python 教10 3/3 與教9未宣告 skip 6/6 已於 Gate 4 通過。另一次可選廣域 Python 測試因本機缺 `pytest` 在模組載入時失敗，未宣稱該套件 GREEN。

正式 schema 與主檔的 Gate 1 證據僅唯讀；Gate 4 寫入只在本機 allowlist 隔離庫。正式庫 0 寫入。112／113 學年度、衍生報表 view、正式匯入、發布皆未驗收。原件、含逐校金額的預覽與合成變造檔留本機 `.local` 或原目錄，受版本控制的紀錄只放摘要與 SHA。主 agent 已建立教10及必要共用改動的 scoped commit `00ac443ff`；本段是 commit 後狀態補記，封存的 Gate 4／Gate 5 證據索引不回寫。尚未 push、merge 或部署。
