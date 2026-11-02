# 研1 獨立 Final Review

Reviewer：root。判定：PASS_WITH_DISCLOSED_LIMITS，無剩餘阻擋 finding；允許逐 slice SOP 本地研1 commit，不允許 push。

## 審查範圍

Root 已逐讀架構／實作／provider／驗收器、實際 replay／rollback receipt、inlineStr 修正與 datatype audit，以及先前 37 檔精確 staging scope／cached check。本 review 文件是額外第 38 個治理產物，不擴大 runtime 範圍。

## Finding 與處理

長期 oracle 曾以 `all(cell.value is None)` 誤判空 inlineStr 為 physical blank。可執行 regression Red：1 failed、23 controls；修正成 value=None 且 datatype=n 才終止，空 text cell fail-closed。修正後完整 Python 245 passed。

三原檔逐 cell datatype audit 無空 text cell／ambiguous row／formula，SHA 未變，重算 expected 與先前 SQL 驗收相同；未 reset 已驗庫。Root 再審接受此修正，無剩餘阻擋 finding。

## 通過證據

- .NET 1,597 passed／1 formal-reference skipped；Python 245 passed。
- Targeted CLI build／fresh Roslyn 無錯；七階段 bindings 与核准契約一致。
- 三來源逐格／JSON15欄／SQL15欄／十二桶、各兩輪不 reset、全既有 rows unchanged。
- 真 CHECK→BulkInsert Commit 失敗後 main rows／SEQ_RPT 回復；移除 constraint 後同 source retry 成功。
- Root 核准 bootstrap SQL/hash 後才建立專屬 loopback container；實查 collation/codepage/schema/149 current keys。

## 必須保留的限制

- Formal reference NOT_RUN；正式 identity metadata NOT_VERIFIED。
- identity(101,3)、Chinese_Taiwan_Stroke_CI_AS/CP950、UT- keys 與 Public/Reg 均屬明列 offline fixtures，非正式核定。
- Normalizer physical/text blank 及 formula 不宣稱通用 legacy 等價；只對選定三来源证明安全。
- 研2仍為 derived/report view 候選，不建立第二 importer；其他研究表冊未實作。
- 原資料、local receipts不stage；不 push，不碰正式DB或其他容器。
