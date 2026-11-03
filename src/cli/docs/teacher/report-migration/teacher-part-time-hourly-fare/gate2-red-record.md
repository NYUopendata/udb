# 教13 Gate 2 前處理與 Behavior RED

狀態：兩來源共用 Python 前處理與獨立原件逐格預核通過；**Behavior RED 候選待主 agent reviewer 審查**。C# 仍是可編譯的 boundary stub，尚未填充行為，不能稱實作完成。

## 共用 Python 前處理

鎖定 [契約](contract-candidate.md) 的兩份後續平面原件，分別由 [TVEDB mapping](normalization-tvedb.json) 與 [HEDB mapping](normalization-hedb.json) 經 `src/cli/tools/excel/normalize_excel.py` 產出。確切命令、完整 stdout／stderr 與 process exit 分別存於 `evidence/gate2-normalize-{tvedb,hedb}.*`；兩次 exit 均為 0，報告 `success=true`。產物位於本機 `/tmp/udb-teacher13-gate2/{tvedb,hedb}/`，對應 manifest、validation report 同時備份至 `evidence/normalization-{tvedb,hedb}.{manifest,validation-report}.json`，manifest 內有原件、mapping、產物與報告雜湊及完整原列映射。

| 單位 | 原件列 → 平面列 | 原列映射 | 產物 SHA-256 |
| --- | ---: | --- | --- |
| TVEDB | 114 → 114 | 原件 2–115 對平面 2–115 | `95332fef07271c05b968701299b1ced2a0d529b97332066cc07c5b96ce94b3d1` |
| HEDB | 84 → 84 | 原件 2–85 對平面 2–85 | `4c9656185dc095b1aca44c0b7d05c6b7048aefb99010227587539001a91a5cee` |

[獨立原件逐格預核](oracle/verify_gate2_original.py)直接讀核定 Excel，沒有重用共用 Python 正規化程式或 JSON mapping；比對平面檔 198 列 × 11 欄 = **2,178 格，零差**，並核對來源、產物、報告 SHA、原列映射與報告檢查。[機器摘要](evidence/gate2-original-parity.json)、stderr 與實際 exit 已保存。這是前處理預核，尚非 CLI JSON 或隔離 SQL 驗收。

## 同一 source snapshot 的 Behavior RED

依 [Expected Graph](expected-graph.md) 建立 `TeacherPartTimeHourlyFareContractBoundary`、來源／目標 DTO、驗證例外及 `TeacherPartTimeHourlyFareContractTests`。17 個 theory／fact 案例對應鎖定契約的兩來源、四職級展開、日期與薪額、來源重鍵、重匯、manifest 四種 SHA／原列映射與結果追溯。stub 各方法提供可編譯的固定回傳，**沒有** `NotImplementedException`；預期行為皆尚未成立。

同一 source snapshot 的 `dotnet build` exit **0**、0 compiler error；`dotnet test --list-tests` exit **0** 並列出 17 個目標案例；實際 `dotnet test` process exit **1**，TRX 逐案 **17 執行、17 assertion failure、0 pass、0 skip、0 abort**。失敗類型只有 `Assert.True`、`Assert.Equal`、`Assert.Throws`、`Assert.Contains`；沒有 discovery、testhost、依賴或環境故障。原始完整 build、discovery、test log、確切命令及 exit 存在 `evidence/gate2-red-{build,discovery,test}.*`；[reviewer 候選摘要](evidence/gate2-red-review-candidate.json)列出每個 test ID、assertion 原因、來源檔 SHA 與 TRX SHA。

本機 TRX：`evidence/teacher13-gate2-red.trx`，SHA-256 `b2fddec423feec3c7ebf860dd7f75090db100c94ee251a3fbd0b32b99b328fd2`。依 `evidence/.gitignore` 的 `*.trx` 留在本機供審，不納入 commit；原始 log 與機器摘要列為交付證據。先前本紀錄的兩個平面產物與 TRX 雜湊沿用了前次執行值，屬紀錄轉錄錯誤；本次數值已與現存產物、manifest、獨立 oracle、review 摘要逐一重新核對。

## V2 命令邊界補測

主 agent 審查 V1 時指出缺 CLI 命令入口的格式接收／拒絕行為。V1 的 17 案、原始 log 與本機 TRX 均保留，未回寫成完整 RED。另加可編譯 `TeacherPartTimeHourlyFareCommand` stub 與 `Program` dispatch；新增四個命令案例：兩份 normalized XLSX＋manifest＋config 送達 import delegate，以及原始 `.xls`、缺 manifest、缺一來源在呼叫 delegate 前明確拒絕。命令 stub 固定回報未實作，沒有 `NotImplementedException`。

同一 V2 source snapshot 的 build exit **0**、0 compiler error；discovery exit **0** 並列出 **21** 個目標案例；test process exit **1**，TRX **21 執行、21 assertion failure、0 pass／skip／abort**，無 testhost 或環境故障。四個新案例的失敗分別是 valid input 的 `Assert.Equal`，及三個 invalid input 的診斷 `Assert.Contains`；delegate 未被 stub 呼叫。確切命令、完整 stdout／stderr、process exit 存於 `evidence/gate2-red-v2-{build,discovery,test}.*`；[V2 reviewer 候選摘要](evidence/gate2-red-v2-review-candidate.json)保存 21 個 test IDs、逐案 assertion、11 個來源檔 SHA。V2 TRX 留在本機 `evidence/teacher13-gate2-red-v2.trx`，SHA-256 `eee1871481f9a73931b153cb8e3cb5ff78024e027d2950d93cbe71a7feff2594`，依局部 `.gitignore` 忽略。

Gate 2 的 V2 RED 尚待主 agent reviewer 確認，**填充實作不得開始**。Gate 3 實作、Gate 4 隔離資料驗收與 Gate 5 收尾均未開始。正式資料庫仍只有 SELECT，寫入 0。
