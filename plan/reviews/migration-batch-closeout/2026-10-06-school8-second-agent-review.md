# 校8獨立審查結果

PASS（含JSON零寫入完整快照補證）。

- 29份source snapshot與RED全部SHA核實；25 C# assertion RED＋1校9控制PASS、13 Python assertion RED。GREEN實際命中各拒絕code及schema。
- 共用Python新增opt-in多列header/僅header merge/明列formatCode與id的finite raw lexeme；保decoded原XML值與展開header矩陣不同欄位。CLI N固定20文字欄、manifest必填；校9grade1歷史入口保留並維持pending，不宣稱完成。
- Root用openpyxl重讀原件與預讀一致，另直接解XML獨立核對2907個實體格（含5列表頭）rawValue/type及14merge。全部166×17原資料保留，subtotal未丟失。18business欄及順序對JSON、SQL雙輪與retry全部相符。
- 既存1317列完整未變，最終1815列，真CHECK failure之rows/SEQ回滾一致；school/county/master references前後不變。
- TRX3173 passed＋1既有未執行；Python XML654 testcase（626＋28subtests）全通過；另3原件loss controls拒絕丟列、重列、同總和換值。build/test/collect/scanner exit0，freshgraph34types/7bindings/654calls/errors0。

限定核准114校8原件及隔離nonidentity/schema/reference overlay，正式未驗。校9下一張獨立驗收；校3正式Issue327維持pending。

Root補驗JSON唯讀重播：before/after完整1815rows/SEQ1815逐byte一致，補證artifact writePlan與原件已驗結果相同，補證receipt所有SHA核實。原SQL執行runner快照保留，新runner追加JSON state落檔；未重跑SQL寫入。
