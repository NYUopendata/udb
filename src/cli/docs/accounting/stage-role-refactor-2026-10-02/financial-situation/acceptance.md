# FinancialSituation SH01 角色重構驗證

## 目前結論：schema／MT01 已驗證

persistence 2.1.0 補齊主表17欄／LOG18欄 DataTable 的型別、欄序、長度與可空約束，AUDIT_RANGE model 為不可空；僅 FACTOR／RESULT／COMMENT 可空。所有 insert、old LOG、new update 先建立並驗證，再開始第一個 bulk。新增6項 compiled red 均先失敗，修正後完整 .NET 1722 passed／0 failed／9 skipped，Python245 passed；9項略過為其他四張表的8項SQL測試及formal lookup，FinancialSituation日期與混合SQL測試均實跑。

M04真SQL於Commit邊界核對1新增＋2更新、完整LOG及SEQ，fixture最後回滾，不能稱為混合交易持久提交證據。M05在兩次bulk及第一筆update完成後，第二筆update由交易內trigger拋出51001；main／LOG／SEQ完整回滾，trigger亦不存在。三來源另各執行兩次真正提交，結果22／21／100筆、LOG逐欄等於舊main、serial+1、key／SEQ不變、JSON等價。documented ERD與容器主表／LOG比對通過，reference沿既有snapshot，沒有正式DB存取。

獨立contract／QA及實作後架構gate通過；fresh Roslyn前後0 diagnostics，266 bindings不變。詳見 [materialization-facts.json](materialization-facts.json) 與 [review](../../../../../../plan/reviews/migration-batch-closeout/2026-10-02-financial-materialization-review.md)。DataColumn字元長度不等同SQL varchar所有編碼的byte容量，SQL仍最終強制；既有serial與shared allocator Int32上限另列風險。本slice驗收通過，不代表HP01／QL01／DOC01或會計整體架構已完成。

## 歷史角色批次與日期修正紀錄

以下保留當時結果，未完成敘述已由上述schema／MT01驗證取代。

最新補充：日期投影已依使用者核准另批修正（persistence2.0.1），三來源兩輪update／LOG逐欄驗證通過，見 [date-fix-facts.json](date-fix-facts.json)。下列before/after日期失敗為原角色批次歷史證據；目前仍以schema enforcement及MT01阻擋完整SOP，並非日期問題未解。

狀態：`ROLE_VERIFIED_ACCEPTANCE_BLOCKED`。Rules／Shape重構及現行資料行為等價通過，FinancialSituation完整SOP與SH01總體尚未完成。使用者核准保留現行ACTIVE=N與年度＋學校整組更新；本批SQL adapter／QueryService／DataTable未修改。

## 來源與結果

同一importer涵蓋W2公立113、公立114、W4私校114。兩個115原始Excel重新normalization，原始hash前後不變；normalized workbook與manifest留本機 `.local/accounting-sh01-financial-situation/normalized/`。完整hash與source provenance見 `acceptance-facts.json`。

本機新隔離庫 `IPWEB_ACCOUNTING_SH01_FINANCIAL_SITUATION`、container `udb-acceptance-accounting-financial`、port14341。reference為既有formal snapshot，target/main LOG schema為documented ERD，非本次live capture；無正式DB存取。

- 公立113：8來源列→22筆；公立114：8→21；私校114：36→100。
- before／after均直接讀normalized XLSX對DB首輪全部business欄位、RPT_SEQ／YEAR／COUNT sums、key／serial／date；Tier A通過。
- 三份JSON在只排除artifactPath後完全相同，所有source codes皆存在reference，current predicate排除清單見facts。
- before／after第二輪皆在LOG第15欄失敗；完整main／log／sequence狀態均與第一輪相同，rollback確認通過。沒有成功LOG snapshot，不能宣稱兩輪更新成功。
- 根因：原有QueryService將varchar(19)的TRX_DATE轉成28字串再写LOG varchar(19)。診斷與後續修正條件見 `Docs/COE/2026-10-02-financial-situation-existing-log-date-overflow.md`。
- DB的17／18欄type/length/nullability/order與documented ERD相符。DataTable未約束length/nullability、DataModel AUDIT_RANGE nullable annotation仍與ERD不一致，完整schema gate尚未通過。

## 測試與架構

- 既有baseline16通過。新增role／trace compiled red共16通過、6預期失敗；不是編譯失敗。
- 完整.NET solution：1713通過、0失敗、9條件式略過（其他四張slice的8個SQL rollback及1個formal current-school測試，未提供各自連線）。本slice三來源SQL實際執行，未略過。
- Python245通過。初次runner interpreter缺openpyxl、第二次system interpreter缺pytest；指定已具備pytest/openpyxl/pymssql的`/tmp/udb-capital-venv/bin/python`後全數通過，未修改測試以略過錯誤。
- CLI build 0 warnings／0 errors；test build既有nullable warnings不屬本批，無新增runtime warning。
- Fresh Roslyn前後0 diagnostics，七bindings與executor Definition相同；獨立contract／QA與架構review PASS。圖／工具限制見 `architecture.md`。

## 範圍與後續

正式契約2.0修正舊ACTIVE=T／四欄match描述，保留現行N／school-level upsert；公立TRACE FACTOR=null及RESULT fallback、私校TRACE detail、positive-total parsed-sum-zero fallback保持。公共trace中間筆數改為Rules來源粒度與Shape來源→展開。

本批可提交範圍為角色重構與證據，不是完整migration完成。後續先對日期投影、schema enforcement、MT01另做契約／QA／red-first，再驗三來源第二輪成功update及混合rollback。未開始HP01／QL01／DOC01。

重播：`plan/reviews/migration-batch-closeout/2026-10-02-financial-situation-replay.py --phase after --reset`。reset僅本張固定本機DB，且只在每來源完整兩輪前執行；不得在兩輪之間reset。程式exit0代表限定的首輪與既有失敗等價檢查通過，JSON的`fullAcceptanceSuccess=false`仍是完整驗收未過的權威欄位。
