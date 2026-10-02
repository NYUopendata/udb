# FinancialSituation SH01 角色重構驗證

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
