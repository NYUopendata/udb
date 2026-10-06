# 校16固定格式與原件驗收

核准113高教43列與114mixed60列，原始表均「工作表1」、同basename六欄。現行統一使用 `school-normalization.headers.json`，113指定 `--mapping-id school-member-of-the-board-relatives-by-blood-hedb-113`，114指定 `--mapping-id school-member-of-the-board-relatives-by-blood-mixed-114`；不猜路徑年度或學校類別。

共用Python＋JSON產固定6欄：原始列號、原始列序、學年度、學校代碼、人數、存在欄位順序。設立別、學校類別、學校名稱全原文與實體格留not-selected ledger。103原列／630原格（含header）獨立核對，year／lookup／Count.TryParse／filter原順序仍由CLI處理，MOE固定；缺人數與TryParse失敗維持0，不補來源0。

數值policy限定finite signed Int32，113僅General、114另允格式3千分位。數值1000→1,000→CLI TryParse0；字串（包括既帶逗號）不重格式化。小數、非finite、越界及其他格式不在本批profile，不能宣稱支援所有舊G15來源。負零格式3由NPOI2.7.0／zh-TW實測為-0，本批保同顯示及原raw值，CLI結果0；此為既有行為control，非新增RED。

原件直接推導JSON9／SQL10，每欄及順序完整比對，不用normalized結果產生expected。隔離127.0.0.1:14380、IPWEB_SCHOOL16_20261006，兩轮append、兩真CHECK rollback/retry、合成缺校allfiltered JSON／SQL no-op全通過。310→619列、SEQ0；SQL identity1353→1765，失敗gap保留、不reseed；JSON local RptSeq與SQL identity分開驗。JSON每次均保存完整before/after，既存資料／schema／reference全保留。

初次baseline guard發現歷史identity413與live1353不同，310完整列及SEQ0相同，原因UNKNOWN。首FAIL保全；root核准且二次唯讀完整state一致後以live1353續验，不reset。此為離線identity overlay，正式schema/reference/runtime未驗，正式零連線。

26 C#＋16 Python有效assertion RED後fill，原RED tests未修改。最終3397 .NET PASS＋1既有未執行、Python682＋28 subtests，另3原件丟列／重列／同總和交換控制PASS。實產兩config／三manifest schema通過。Roslyn31 types／7 bindings／557 calls、errors=[]，runtime/assembly hash gate先於SQL。

[交付receipt](completion-receipt.json) · [封存索引](evidence-archive.json) · [原件驗收runner](reproduce/run_acceptance.py) · [root獨立review](reproduce/root_original_review.py)

```sh
python3 src/cli/tools/excel/normalize_excel.py --source "$SOURCE_XLSX" --config src/cli/config/school-normalization.headers.json --mapping-id "$MAPPING_ID" --out "$NORMALIZED_OUTPUT"
dotnet IPWeb.AccountingImport.Cli.dll member-of-the-board-relatives-by-blood import --file "$NORMALIZED_XLSX" --manifest "$NORMALIZED_MANIFEST" --target json --output "$OUTPUT_JSON" --format json
```

來源path／SHA见source-facts與manifest封存。舊byte-copy工具及證據僅歷史用途，新CLI不接受其manifest。

實作已提交 `930730831dc62e4b63b9008d03036fdbe7d4ebef`。completion receipt 與封存雜湊代表實作提交前的驗收快照；本次僅回填實際 commit，未改動驗收程式與結果。
