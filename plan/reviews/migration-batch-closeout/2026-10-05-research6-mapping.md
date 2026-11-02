# 研6Legacy與CLI對照

本批僅研6category1；WinForms `FrmSirdSpinOutAndCooperativeInfo`及`SirdSpinOutAndCooperative` command/entity/repository遷到net10 `spin-out import`，研7不在範圍。原Excel及legacy原檔不修改。

| Legacy功能／證據 | CLI對應 | 核對結果 |
| --- | --- | --- |
| BaseForm.StudentImport／ExcelToCommandParser | SpinOutReadSourceStage／Validate | shared normalized manifest原始SHA/cells核對；十欄名稱映射、blank停止；17來源保真 |
| DataSource.FromString／BaseForm.Initial | Rules路徑regex | 原完整路徑last-match/defaultMOE；p03 MOE混合cohort獨立驗證 |
| UniversityQueryService.Initial/Find(false) | DapperSpinOutUniversityQueryService.LoadSnapshot／Rules | ACTIVE原SQL與三joins、old/nonCURRENT保留、第一筆ID lookup，readonly snapshot |
| FillInWithZero | Rules補零 | 固定113、現有ID判存在、依系統分群、duplicate join後只補一筆；模擬cohort分列 |
| Count/Currency | Rules数值與warnings | 無效count變0／負值保留加警告；decimal精度差異明示 |
| Info.Id／AddEmployee | ShapeTarget | year-MOE-r6-ID-1，一主四從、零保留、來源重複保留 |
| Repository main/child DataTable | PrepareWrite／SpinOutDataTable | ERD主14/從9欄、Robot/date、精度與容量；trx_user欄修正已review |
| 兩次BulkInsert | SqlSpinOutPersistence | 改單transaction兩bulk；真第二表547失敗兩表回滾、retry通過 |
| DB-owned identity／無SYS_SEQ | SQL schema guard／bulk without KeepIdentity | 兩表不同identity progression；SYS_SEQ全行不變 |
| 原無JSON provider | JsonSpinOutPersistence | 新artifact兩陣列，source碰撞防護；17 JSON前後DB不變 |

刻意差異：主從原子交易、ERD trx_user代替legacy TRX_USER_KEY、unknown school預先定位拒絕、decimal15,2不允許隱含捨入、無效/負counts與負money的非阻斷警告、General/@之外格式拒絕。均先Contract/root review及有效RED，再實作，不宣稱所有未列來源形態與legacy等價。

已完成：Contract/QA/有效RED/Expected鎖版/Observed比較、完整unit/functional/integration/analyzer/architecture GREEN、17實來源JSON/SQL雙輪/全欄合計/rollback-retry、root獨立oracle與live SQL。

限制：正式schema/identity/collation/完整cohort未驗；固定113補零和same-ID SQL tie-order為legacy限制。禁止push；未開始研7。待root scoped stage/hooks/commit記錄hash；本subagent未stage或commit。
