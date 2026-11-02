# 校3 獨立審查結果

離線補齊 PASS；正式相容性仍 PENDING（Issue327）。school_normalization實作，root獨立審查。

- 原21 C#＋10 Python assertion RED與19份snapshot SHA核實。C# fixture的deferred LINQ捕捉迴圈變數使outputRow失真，改ToArray後對舊reader補跑21項真RED；原RED保留，未宣稱測試bytes不變。修正證據與runtime還原hash核實。
- 共用Python宣告式physical inventory保留原實體列、0-based ordinal與worksheet最後實體列；CLI固定21文字欄並檢查所有原格完整分配與順序，來源/hash失配在lookup前拒絕。原數值G15/precision與blank-tail邏輯已移出CLI。
- 原始Excel由root以獨立openpyxl重讀，與實作前預讀8817列一致。16業務欄逐一對照2JSON、4SQL及2retry，全部相等；逐列AREA分組、原始ordinal與兩段SEQ配置一致。技專3原列NoCenter排除保留完整原值及理由。Expected未引用normalizer/mapping或writeroracle。
- 核定numeric儲存值按有限binary64-G15顯示語意，JSON與SQL各按既有契約比較；原值及顯示值分開保留。無byte-level無損宣稱。
- 隔離庫264421→528841列；SEQ290872→581743。既存列保持、兩CHECK failures完整before/after與SEQ不變、兩retry通過。所有receipt artifact與最終runtime hash核實。
- 全suite build/test/scanner exit0；TRX直接解析3054 Passed＋1既有NotExecuted，Python601 testcase（573＋28subtests）零failure/error；fresh Roslyn28 types、7 bindings、479 calls、零差異。

只覆蓋兩核定來源及離線YEAR schema/synthetic references/identity overlay；正式表RPT_MST_KEY相容性尚未修正。正式仍舊匯入，MIGRATION_PENDING保留；未連正式DB、未改原件、未push。下一張校4。
