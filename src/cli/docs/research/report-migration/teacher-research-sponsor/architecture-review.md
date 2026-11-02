# 第二輪：架構符合性與GREEN

Contract 1.1.0補缺校／歧義零寫入。新增5情境在骨架有效RED後填充（45項44 RED/1控制PASS）。原1.0 Expected保留；1.1 Expected僅contract版號/hash更新，28型別與7 bindings不變。

Observed：`observed-graph-1.1.0.json`；原始semantic facts `/tmp/research5-filled-roslyn.json`。28型別、7 bindings、337 scoped call facts、0 semantic errors、0結構偏移。

人工審查：

- Program→本表Command→Importer，只有既有TrackedPipelineExecutor與同一Definition。
- ReadSource驗來源hash、raw cell對應，再只調既有GetUniversityKeyByNormalizedId；未改共享SQL，無SBRD CURRENT旁路或第二QueryService。
- Rules只用materialized readonly lookup，無IO／配號；產生每計畫九typed sponsors與immutable warnings。Shape只展開，不合併來源列。
- Prepare負責20欄、nvarchar UTF16及varchar CP950容量、一次clock；DBidentity無client配號。
- Commit只有本表port；SQL adapter的schema guard→SEQ_RPT→BulkInsert→commit同一交易，JSON只CreateNew。
- warning snapshot每次Import獨立建立，成功與後續失敗皆保留；seed錯誤映射不更改。

結論PASS。Graph僅靜態結構／呼叫證據，runtime／DI／警告生命週期由測試補充，不當作資料驗收。

完整.NET：`/tmp/research5-full-dotnet-green.log`，1726通過、1正式參照skip、0失敗（unit1269、functional221、integration61+1skip、analyzer9、architecture37、研4 38、AcademicExchange46、研5 45）。Python：`/tmp/research5-full-python-green.log`，357通過，含研5 oracle19。既有nullable/xUnit warnings非零，不宣稱零警告。

驗收器18項先RED→GREEN；新增schema/source-lookup測試再取得1 RED/18 PASS後修正為19 PASS，避免把研4 numeric schema或CURRENT查詢帶入研5。

此gate不等於MSSQL驗收完成。後續若runtime架構改動須重掃，不覆寫本份Observed。
