# Identity cleanup contract／QA 與驗證記錄

本批：四個 SQL adapter、九個 append source verifiers、四個 case-owned SQL fixture／rollback 測試，及對應契約／文件。
使用者要求修正多餘配號與長期驗收器；離線作業，不連正式 DB、不 push。

## Failure baseline 與 root cause

上一批離線兩 LOG 模式各13份全數通過，但原五 writer PK failure 來自 nonidentity fixture。
目前四個 adapter 仍呼叫 ReportSequence(key)，unit tests 也強制 key-minus-one；Web compare 年度字串加總會 TypeError。
九個 standalone verifiers 沒有獨立 identity 起點／增量，不能直接用於本次(101,3)驗收。

## QA cases

- 四個 adapter：給不同合法十二碼 key，RPT_SEQ 保持來源 placeholder，key 原封不動；existing materialization 邊界保留。
- 九個 verifier：獨立 identity 參數接線及正確來源驗收；Web 新增 key start=37／identity first=101 step=3 與 wrong identity／wrong key／wrong sum 負例，其餘保留各自既有 oracle 案例並以13來源雙模式補 runtime parity。
- 必填 identity 參數缺漏／非正增量／溢位在 DB read 前拒絕。
- Web YEAR 為字串，正確加總通過，不再由 task wrapper 補型別。
- 四個 SQL fixture：identity(101,3)，兩輪不 reset／原列保持；late materialization 與 test-only business key unique collision 都回滾 rows／SYS_SEQ，identity gap 允許。
- Fresh Roslyn 掃描確認只刪四個 ReportSequence helper 及呼叫，不改 Seed／70 bindings；通過後完整 green 與13來源雙模式 replay。

## Guardrails

Header/identifier/source checksum/bootstrap override apply，沿用上一批來源與 config，不修改 Excel。
Totals／companion summary skip：沒有改 source expansion 或 business rules。
正式 metadata 仍未知，不改 Docs/ERD；Financial upsert/LOG長期工具保留獨立後續範圍，不以append修正冒稱全會計治理結案。

## 架構與驗證 gate

Contract／QA reviewer：related_ratio_sop_review，implementation 前 PASS_WITH_CONDITIONS；必填參數、純 ordinal API、錯誤號與 test-only constraint、完整回滾均已落實。
Red：四 adapter 12 fail／13 pass；Python identity/API/Web 加總16 fail／63 pass。
Fresh Roslyn：1718 types 不變，4654→4650 methods 僅刪四個 ReportSequence，16627→16615 calls；266 stage bindings（含會計70）完全相同、0 diagnostics。沒有新增 helper、Seed、泛型接線或 QueryService 變更。
獨立 post-fill reviewer PASS，核准完整 green；建議四個兩輪 SQL 案例補第一輪全部 rows 的全欄保持，已補並完成回歸。

Build PASS（incremental，既有 nullable warnings 不據此撤回）。完整 .NET：1872 pass／0 fail／1 正式 lookup skip；Python326 pass。Python 最初回歸誤用 python3.12 site-packages 造成收集失敗，改用環境既有 python3.10 路徑後通過，沒有安裝或替換依賴。
四 fixture 使用 IDENTITY(101,3)，保留 SYS_SEQ 真實 allocator；兩輪 identity/key 獨立遞增、既有全部 rows 保持，以及 late materialization/bulk 業務 key collision 回滾通過。
共享 SQL transport 同批改用 SQLCMDPASSWORD 環境變數、-b 失敗碼，避免直接執行永久 verifier 時密碼進入程序參數；對應永久 regression 已通過。

兩種 LOG 模式各13份 JSON／首次 SQL／第二次 SQL 全數通過；每模式九個 standalone entrypoints 對10個 append 來源直接比對通過（Web 公私兩來源），未使用 task wrapper 修 YEAR 或 RPT_SEQ。
共享 Web 每模式150列，SYS_SEQ37→187；四份原始來源 hash 不變。詳見 identity-cleanup-facts.json 與各 .local cleanup/facts.json（雜湊已落地）。

## 等價性與範圍

本批沒有改 source expansion、fixed values、學校查詢條件、百分比捨入或 SYS_SEQ；只撤回錯誤 nonidentity fixture 導致的四個手動推導。對 identity destination，SqlBulkCopy 未使用 KeepIdentity，placeholder 不決定實際 identity，兩轮 source parity 證實業務值不變。
永久測試不讀 plan/reviews、任務外接磁碟或固定 task DB；13來源 orchestration 保留於 plan/reviews。
Financial 專用長期 verifier／mixed rollback identity fixture 尚待獨立 SOP；正式 metadata 不明仍明示，未把整體架構簽核改為完成。

## Final independent review

related_ratio_sop_review：PASS，允許提交本批47檔，無阻擋 finding。獨立核對 cached diff/check、五個 .NET project 合計1872通過／1略過、Python326、兩模式 raw facts hash、26來源三階段、20 standalone 結果、sharedWeb150及graph hash／266 bindings。
四 SQL success cases 已補 first-round 全列保存與 second-round 原列逐欄一致；與 source replay 的全欄保留證據相符。Financial 專用後續及正式 schema 未知不因此宣稱已結案。
Pre-commit：git diff --cached --check 通過；core.hooksPath 未設定，預設 .git/hooks/pre-commit 無可執行 hook。
