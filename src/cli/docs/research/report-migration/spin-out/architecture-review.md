# 研6實作架構符合性

基準為root已鎖Contract1.0.0與Expected SHA `70ce52770d0db1cdcef6f10907a85af827c6c0837e71acb3fbc4df46c21185e7`。本審查由執行agent提出，仍須root獨立Gate3確認。

Fresh MSBuild semantic inputs `/tmp/research6-observed-roslyn-inputs`，Roslyn facts `/tmp/research6-observed-roslyn.json`，scanner摘要 `/tmp/research6-observed-scan.log`。`architecture.py observed` exit0：32types、7bindings、355calls、0semantic errors、0結構漂移；`observed-graph.json`保留呼叫位置、泛型binding及工具版本。Expected未改寫。

- Program實際分派SpinOutCommand；command在dry-run/mssql衝突與target policy後才讀settings，明示JSON/SQL provider，建立DapperSpinOutUniversityQueryService及Importer。
- Importer每次建立context/warning state/clock/provider/query的DI container，七stage均AddTransient；唯一TrackedPipelineExecutor.Execute使用同一靜態Definition。沒有第二executor或額外stage。failure透過原AccountingSeedErrorMapper回傳既有ValidationIssue與trace，warning state只對本次import存在。
- ReadSource helpers Matches/Cells只做hash、OpenXML來源與normalized對照；unsupported與provenance先於query，header/width在Validate。query一次LoadSnapshot，Dapper原SQL只active且保留兩combobox及SBRD join、UNIVERSITY_ID排序；readonly immutable records傳到Rules，無DB handle越界。
- ApplyBusinessRules的本地Cell/Count/Money/Warn僅使用來源snapshot及不可變輸出；無IO、DB、JSON或sequence。Warn增量capture使同Rules稍後金額失敗及後续stage失敗仍保留。fixed113零填時以目前report的ID存在判斷，重查snapshot第一列，保持legacy Find(false)與重複join語意。
- ShapeTarget僅投影一主四從business rows。PrepareWrite使用注入clock、CP950及容量／precision檢查，映射精確14/9 ERD模型；stage宣告Effect，不讀DB，不配sequence。
- Commit僅呼叫ISpinOutPersistence，SQL adapter先依DataTable核sys.columns的type/order/name/nullable/decimal/CP950及identity，後用同一context的transaction順序bulk main/employee再Commit。底層SqlAccountingDbContext.Dispose在任何失敗rollback，不KeepIdentity，不呼叫SYS_SEQ。JSON adapter新檔CreateNew，保留exact欄名与decimal數值。
- ProjectResult只投影summary、trace和warnings。PreparedRowCount定義為main+employee總列數；SourceRowCount是來源列（不含補零）；JSON不宣稱DB committed。

人工解讀限制：interface呼叫存在不等於runtime dispatch已驗收；單元pipeline使用port fixture，真Dapper/sql schema及rollback需Gate4。SQL DataTable↔sys.columns guard是runtime行為；正式schema未知，離線identity/CP950只屬明示overlay。資料完整性／SQL交易成功不可由本graph結論取代。

## Root修正後最終版本

初版之built-in百分比格式及source path碰撞政策經root指出後，先新增5項有效RED（/tmp/research6-root-corrections-red.log：5FAIL/62PASS），再修正：numeric格式僅General/@、verified OriginalPath沿既有Ruled/Shaped/WritePlan傳給JSON provider，original/normalized/manifest三種絕對路徑即使在Read後消失仍拒絕。CLI command名稱收斂為Contract的`spin-out`。

最終fresh semantic inputs `/tmp/research6-corrected-roslyn-inputs`、facts `/tmp/research6-corrected-roslyn.json`、`observed-graph-corrected.json`：32types／7bindings／360calls、semantic errors0、差異0；基準Contract/Expected SHA不變。67項專屬測試全通過、全.NET 1747PASS／1既有正式參照SKIP；root已獨立核對，見root-implementation-review.md。SQL資料驗收尚另行處理。
