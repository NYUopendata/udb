# 教1-4 獨立驗收審查

Reviewer：主 agent `/root`。日期：2026-10-03。

判定：最終審查 **PASS_WITH_DISCLOSED_LIMITS**，准許本表冊 scoped local commit；本紀錄本身不代表已 commit，不授權 push。

正式契約 1.0.0、narrative、索引、驗收摘要及 17 檔 scope 已核對。主 agent 實跑 `git diff --cached --check` 通過；本批沒有 C# runtime、原始 Excel、秘密設定或其他 worktree 的檔案。scope 記錄 hooksPath 未設定、pre-commit 不存在，以及 fresh build 0 diagnostics。提交前同步 final-review 狀態並重新 stage 本紀錄；提交後以 coding 流程更新 worklog/handoff 與實際 hash。

## 審查範圍與結果

- 完整閱讀候選契約 0.0.2、21 項測試、15 行新增純函式及原始 `OPENDATA_T_STAT_UNIVERSITY_REGULAR_TEACHER_PREPARE_BY_AGE_REPORT_VIEW` SQL。
- 原 20 項 RED 與追加極短列 RED 分別保留。測試可編譯、可發現且實際執行斷言失敗；不是把編譯失敗當 RED。21 項鎖定測試 SHA：`84ec4db3dd81c5d4fb32a06b627b7669a2b0240bd72913584dfe26eac61dd2f2`。
- 實作先檢查 17 欄，映射 10 種年齡，未知年齡歸 0，依年齡分組後重用既有 `appointment_totals`。沒有重複職級分類、C# runtime 或新 writer。
- 主 agent 透過 test skill 獨立重跑 21 項，全數通過；實 runner exit 0。證據：`/tmp/teacher-age-root-green-20261003`。
- 完整閱讀任務驗收腳本後核准既有隔離資料庫新增原始 View；沒有再次匯入 raw data、重設資料庫或替換既有 View。

## 獨立即時複驗

主 agent 另行匯入任務 helper，僅執行來源讀取及 SQL SELECT，沒有再次呼叫 CREATE 主程序。

- 三來源 SHA 與資料讀取通過；統計處 80,036 個數值格、技職來源 13,916 個數值格完整比對。
- 隔離 View 1,929 組資料、27 欄完整 multiset 及唯一報表識別比對通過；數值總量 83,298。
- 實際 `sys.columns` 的 27 欄順序通過，不僅檢查 SELECT 投影順序。
- 重跑原始 SELECT body 的 7 種 typed/collated CTE 關聯情境，包括未知 AGE=0／AGE_NAME=NULL、缺 MTL、重複 MTL、NULL state、合併校與雙學期；結果與 receipt 一致。
- raw target、SYS_SEQ、SYS_RPT_MST、SYS_B_UNIVERSITY、OPENDATA_B_SBRD_UNIVERSITY_MTL 五表即時快照與 before/after 相同。
- 原始 receipt：`src/cli/.local/udb-acceptance-teacher-20261003/prepared-age-attempt1/receipt.json`，SHA `89c9e0d978e86581d94e8228e5d7ca9fcd9ae08caca72f9f3a30752ea2f0970f`。

在上述範圍內未發現阻擋性行為差異。

## 保留限制

- 正式 reference、正式 identity/collation metadata 未驗；隔離驗收不等於正式環境驗收。
- 真來源情境使用既有兩批 114 學年度資料；關聯邊界的合成 CTE 是特徵測試，不是額外正式資料來源。
- NULL state 情境為 SQL CASE 邊界；目前隔離表的 NOT NULL 約束下無法持久化此資料。
- 本表重用已驗收 importer 的雙輪／回滾結果，並獨立驗證衍生報表；沒有把未執行的新 raw import 宣告為本次完成。
