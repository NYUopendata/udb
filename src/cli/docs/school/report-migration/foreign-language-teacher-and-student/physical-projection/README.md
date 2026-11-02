# 校15固定格式與原件驗收

核准範圍為113第三次高教268列與技專168列。共用 `normalize_excel.py`＋`school-normalization.headers.json` 產固定17欄；CLI必須manifest，舊byte-copy入口不接受。

全436原列、5625原始格（含表頭）逐格對帳。高教學制班別名稱保留not-selected原格，不當學制名稱；技專缺學制代碼與兩教師欄明示source-column-absent，教師0只由CLI原model預設產生。原始學期缺少，不造來源學期，master固定1查詢仍在CLI。Python只處理格式，校碼／學制reference、計數、年度與CP950規則留CLI。

原件及Python／JSON／DataTable保U+F9E4與U+F969；SQL僅高教第139列系名投影為U+7406／U+6578，是使用者接受限制，不稱Unicode完全等價。歷史雙driver及CAST證據沿[舊驗收](../acceptance-2026-10-06.md)，本批不重跑該probe；本批每列SQL仍獨立對照原件及兩字限定投影。

離線環境127.0.0.1:14379、IPWEB_SCHOOL15_20261006。既有1309列／SEQ1309與歷史完整快照一致，兩來源JSON18／SQL19、雙輪append及兩真CHECK rollback/retry通過，最終2617列／SEQ2617。JSON首次即保完整before/after。原有資料、參照、schema及PK不變；正式零連線，nonidentity及reference僅隔離overlay，正式Framework runtime未驗。

3371 .NET PASS、1既有未執行，Python665＋28 subtests，另3原件丟列／重列／同總和換值控制PASS。Roslyn30 types、7 bindings、592 calls、errors=[]；runtime及assembly SHA gate先於SQL。兩實產manifest與config通過正式JSON schema。

RED28個assertion失敗，10既有Python controls PASS。高教fixture數值policy及ignored-column ledger兩次helper修正均保存原RED／首次GREEN失敗、原reader補證及final還原hash；不宣稱原測試逐byte未改。既有測試僅fixture接固定入口，業務斷言保留。

[交付receipt](completion-receipt.json) · [封存索引](evidence-archive.json) · [原件驗收runner](reproduce/run_acceptance.py) · [root獨立review](reproduce/root_original_review.py)

正式前置流程：

```sh
python3 src/cli/tools/excel/normalize_excel.py --source "$SOURCE_XLSX" --config src/cli/config/school-normalization.headers.json --out "$NORMALIZED_OUTPUT"
dotnet IPWeb.AccountingImport.Cli.dll foreign-language-teacher-and-student import --file "$NORMALIZED_XLSX" --manifest "$NORMALIZED_MANIFEST" --target json --output "$OUTPUT_JSON" --format json
```

來源完整path／SHA在歷史source-facts與本次封存manifest；expected直接讀原Excel，不從normalized或共用mapping計算。

實作已提交 `65b1b842f27ef6ac1c1575a776d91c17b48d9115`。completion receipt 與封存雜湊代表實作提交前的驗收快照；本次僅回填實際 commit，未改動驗收程式與結果。
