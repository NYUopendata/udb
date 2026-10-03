# 研1 離線來源驗收設計

狀態：ROOT_APPROVED_FOR_TOOL_RED_FILL_AND_OFFLINE_BUNDLE。生成的 SQL／hash 仍須 root 再審才可建立 container；此文件不代表 DB 已啟動或驗收通過。

## 隔離及來源

專屬 container `udb-acceptance-research-20261003`，loopback port `14346`，建議 DB `IPWEB_RESEARCH_20261003`。未取得 root bundle 核准前不啟動。來源三份 SHA、sheet 及來源路徑以 v1.2 contract 為準，全部唯讀；第二／三次各自驗，不選業務最終版。

長期驗收器置於 `src/cli/tools/acceptance`，不混入 Excel normalization。採單一 normalization 入口及 research profile；驗收器獨立由原檔推導 expected，不 import runtime mapper 或複製執行結果當 expected。

## Bootstrap 與假設

沿既有 shared bootstrap renderer，實際依賴為 SYS_B_UNIVERSITY、OPENDATA_B_SBRD_UNIVERSITY_MTL、SYS_SEQ 及 SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT。其餘 shared readiness 表明列非本 callsite 依賴。學校 reference 使用明示 `UT-` simulated keys；參照 workbook 由三来源學校代碼及名稱投影，build/type 如需必填只填明示 fixture 值，不宣稱正式資料。每個來源 school ID 必須有唯一 current/non-old fixture。

專屬 bootstrap 生成器先輸出 simulated 學校清單，再呼叫既有 renderer；僅對產物 `02-slice-target-schema.sql` 增加 RPT_SEQ `IDENTITY(101,3)`，不改 ERD 或 shared renderer。03 seed 的 SEQ_RPT 起點使用既有 0；identity seed/increment 与 business sequence 無關。manifest 更新產物 hash、overlay provenance、正式 metadata 未驗證標記。中文 collation 明示使用 Chinese_Taiwan_Stroke_CI_AS / CP950，執行後檢查 DB collation、sys.columns/sys.identity_columns、型別長度順序及 nullable。

## 獨立來源 Oracle

- 原檔 SHA 執行前後相同，normalized 及 manifest hashes 一致。
- 三來源所有 16 欄逐格比對；先檢查 formula、physical blank、text blank、缺 header／缺 numeric。任何不在已核准支援範圍的情境 fail，而非只比 row count。
- normalizer text-blank 與 legacy physical-blank 不宣稱通用等價；對選定來源須證明首 blank 前無 text-only blank，無公式影響。
- Decimal 獨立解析 signed／parentheses／thousands，half-away-from-zero；每來源列展開契約十二桶，對每桶 ordered amount 與總和核對。T/N 是獨立總額欄，不假定等於其他十一桶之和。
- 原始完整 path 三次 if last-wins 決定 DATA_SOURCE；unknown 空字串。校碼對顯式 simulated key table；代表單位 Trim，金額不禁止負數。

## JSON、SQL 與交易證據

每次 CLI 子程序明示覆寫 `IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING` 為專屬連線；啟動前驗證 expected loopback endpoint 及 DB_NAME，不輸出 credential。長期工具必須顯式傳 endpoint／expected database，不硬編此次 port／日期；本次 profile 使用 127.0.0.1,14346。JSON 亦 lookup，故同樣防護。正式連線零使用。

先放一筆固定 sentinel，再對各 profile 在同一 target 連續匯入兩次，兩次間不 reset；每次以新 business key 區間選出本批，驗全部 15 欄、精確 row order、12 bucket amounts／sums、19-char timestamp、CP950 中文保真。JSON 使用獨立新路徑，完整 15 欄核對（技術 key／identity placeholder 與 SQL DB-generated 值分開斷言）。記錄每輪前後 SEQ_RPT 與 identity metadata，驗兩輪 key 唯一、序號增長與 sentinel 全欄不变，不以相同 row count 替代。

真實 rollback 使用專屬 target 上具名 CHECK constraint 拒絕特定合法準備列，令失敗發生於 BulkInsert 而非 Validate；在已有 sentinel／前批成功資料下呼叫同一 CLI。失敗後核對 target 全欄快照及 SEQ_RPT 完全回復、全部既有 rows 不变；identity gap 允許。constraint 只在專屬 DB 新增／移除，finally 清理，不 reset 共用表或容器。移除 constraint 後相同來源成功 retry，驗未消耗的 business key 重新配置且不要求 identity gap 回填。每一成功輪也比較全部既有 rows，不只 sentinel。

## 長期測試設計

驗收器單元測試只鎖定可重用功能：獨立金額解析／12 桶映射、來源 SHA 改動偵測、text-blank/formula 限制、15 欄 comparison、identity metadata 及兩輪序號斷言、endpoint 拒絕、manifest overlay hash/provenance。一律 synthetic fixture，不將任務進度／日期／暫存路徑作測試斷言。實際三檔與資料庫結果另存 acceptance receipt，formal reference 仍 NOT_RUN。
