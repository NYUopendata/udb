# 匯入交易、重送與結果恢復

I7已接通`import --mode commit`；驗收只在隔離Docker。正式庫本批沒有連線、初始化或寫入。其餘三命令仍待完成。

## 提交邊界

沿用I6的PreparedImport與具名Domain規則；不另做一套reader或投影。同一連線的Serializable交易涵蓋SYS_SEQ配號、17張匯入目標表、批次收據、來源結果、問題、實際鍵對應及選定批次。交易持有應用鎖，並行同批只寫一次；SqlBulkCopy明示欄位對應與外部交易，不自行提交。

[02-import-ledger.sql](../../../docker/ulist-import-mssql/02-import-ledger.sql)新增五張CLI專用表：

| 表 | 保存內容 |
|---|---|
| ULIST_IMPORT_BATCH | BatchId、scope、輸入／操作fingerprint、收據、報告archive及hash |
| ULIST_IMPORT_SELECTION | 年度＋學期＋section＋來源單位目前選定的BatchId |
| ULIST_IMPORT_ROW_MAP | 每個候選的來源列、目標表／鍵欄、實際12碼鍵及symbolic token |
| ULIST_IMPORT_SOURCE_RESULT | 全部來源列處置、原始座標及代表來源列，包含前處理拒絕 |
| ULIST_IMPORT_ISSUE | 所有issue及診斷，不只舊SBR_IMPORT_ERROR可寫入的項目 |

DDL只由容器初始化器部署；產品命令不自動建表。選定批次是CLI的修訂選擇，沒有取代網站發布。所有新業務列仍ACTIVE=N；舊資料、人工記錄及公開狀態不修改。

## 重送及替換

操作fingerprint包含標準套件fingerprint、scope、來源集合、明示baseline條件及排序去重後的校區skip集合。BatchId相同但操作不同回BatchContentConflict／exit6。skip集合的去重只是命令選項正規化，不合併教師或校區來源列。

相同操作先讀已提交收據，不重新查字典或校區、不重算候選、不重取號；即使程式或外部基準後來改變，仍恢復原批次報告。當次實際reference、campus及rules hash另存收據。`--replace-batch`是首次寫入的前提，不加入重送fingerprint。

不同BatchId要取代同scope的選定批次，必須明示`--replace-batch <目前批次>`；前提不符回exit6。替換只原子更新本次來源的selection，保留所有舊業務列與ledger。first／second／third各自選定；不同來源也各自選定。後續命令必須透過selection／row map取當批資料，不能僅依年度＋IMPORT_TYPE掃所有歷史修訂。

## 報告及失敗語意

報告在交易內、業務列寫入前先製作於私人暫存，取得實際配號的row map；壓縮archive與收據同交易保存。提交前任何資料或報告製作失敗均回滾，尚未對外發布「已提交」報告。SQL成功後才從archive發布結果目錄。

產物為原有五sheet Excel及JSON／字典／校區快照／xlsx hash，另附receipt.json及row-map.jsonl。archive採固定七檔白名單，拒絕路徑穿越；Linux目錄700、檔案600。已存在且七檔hash完全相同即視為恢復完成；不同內容或符號連結不覆蓋。

| 結果 | Committed | Exit |
|---|---|---:|
| Committed／AlreadyImported且無issue | true | 0 |
| CommittedWithIssues／AlreadyImported且原批有issue | true | 2 |
| 結構或參數拒絕 | false | 3 |
| 技術失敗且未提交／已確認回滾 | false | 4 |
| CommitOutcomeUnknown | null | 4 |
| CommittedReportPending | true | 5 |
| BatchContentConflict／明示替換前提不符 | false | 6 |

報告發布失敗後以相同命令重送，可指定新的結果目錄，從原收據恢復且不再寫業務資料。archive損壞也不能把已提交誤報為回滾；此時保留CommittedReportPending，需要修復原封存，不能重匯當作恢復。SQL提交回應不明時改以新連線查同批收據；若仍不能確認，回Committed=null，不猜false。

## 驗收與限制

[本批證據](evidence/implementation-import-commit.json)分開記錄一般測試、合成資料容器及原始來源全量容器。合成測試逐欄比對所有正常候選及內部參照，另實寫四種WRONG；涵蓋並行同批、內容衝突、明示替換、三個section並存、報告製作失敗／業務中途失敗共同回滾、提交後報告恢復及archive損壞。

全量以107,074來源列核對報告／ledger守恆、各表增量、所有實際鍵、原公開學校保留及重送不配號；另由Python直接讀標準Excel，逐筆比對89,059教師的姓名／外部ID／專長／代理姓名及9,256學制的三個decimal實際值，全部issue欄位也與Excel比對。未執行原WinForms全欄位oracle，也未模擬網路在SQL COMMIT回應瞬間中斷；不能將上述結果擴張為所有業務欄位或所有分散式故障等價。


## 跨範圍資料保留的實際CLI驗收（I22）

[ImportCliProcessDatabaseTests](../../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/ImportCliProcessDatabaseTests.cs)在同一新容器安排6批合成歷史，涵蓋113／114年度、HEDB／TVEDB、兩學期、first／third、同範圍舊批及四種WRONG。未明示替換時CLI回exit6且全部資料不變；明示替換時只更新114學期1 third TVEDB的選定批次，舊業務資料與6份報告封存完整保留。

驗收比較每張dbo表所有既有欄位及重複基數，新增數依收據核對；配號另核對合法增量及其他計數列、設定欄位不變。再重送時全部表與七個報告檔均相同。歷史是測試安排，不冒稱六批都經原始Excel鏈路；真正新批則由CLI讀標準套件。[證據摘要](evidence/implementation-qa-scope-preservation.json)記錄執行與限制，未授權或執行正式資料庫寫入。
