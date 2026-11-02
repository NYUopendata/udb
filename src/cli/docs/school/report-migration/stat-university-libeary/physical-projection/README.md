# 校5 共用 physicalProjection 與固定 CLI

契約0.2.0，核准114單一原件147校×23項＝3381個target。source-facts的candidate字樣是初始盤點，核准範圍依既有Gate A review；其他年度與合併workbook未驗。

```sh
python3 src/cli/tools/excel/normalize_excel.py --source '<原始.xlsx>' --config src/cli/config/school-normalization.headers.json --out '<新目錄>'
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli -- stat-university-libeary import --file '<normalized.xlsx>' --manifest '<manifest.json>' --target json --output '<新結果.json>'
```

共用JSON mapping明定工作表1，原件28欄經既有physicalProjection輸出固定28文字欄：原始列號、原始列序、年度、學校代碼、23個原分類欄名及presence JSON array。Python不產MIDEA、不查學校、不補數值。設立別、學校類別、校名保留完整原值及not-selected理由；每原格恰有輸出或明示省略，空row及停止後原列完整留報告。

CLI先核來源／config／產物雜湊、實際mapping與固定欄、完整ledger、presence與順序，再做業務lookup／分類轉換／逐項clock。欄位座標採通用Excel base26欄名，驗證A～Z／AA／AB，不用單字元轉型跨Z。年、校碼或23項任一缺格均IncompleteItemProfile、不補0；明確空字串仍InvalidCount。numeric General有限Int32顯示由Python既有policy處理，原rawValue與display分開；CLI只讀文字。

保留校5slice專用lookup：Trim／PadLeft4後，以RIGHT('00'+CAST(UNIVERSITY_ID AS VARCHAR),4)查首筆，不加ACTIVE／IS_OLD／current篩選，也不拒絕ambiguous。重複候選無排序、不承諾首筆穩定；核准原件校碼不含此候選。分類按原實體格presence順序展開，逐原列年度、不去重、負數保留；23個MIDEA與每項clock留在CLI。

23個CLI assertion RED經root gate後fill，含有效28欄跨Z與反轉原格順序、跨Z錯ref／重ref／缺cell、missing-item／blank不同業務錯誤。3個Python既有能力控制測試全部PASS，明列非新RED；另3個原件oracle控制測試拒絕丟列、重複列及同MIDEA等總和互換。舊unit改用固定語意索引與新輸入fixture，原件numeric display由Python測試承接。

[Expected](expected-graph.json)綁0.2契約；[Observed](observed-graph.json)由fresh Roslyn取得。[驗收runner](reproduce/run_acceptance.py)從原OOXML獨立建立expected，核對每原格及每原列23個輸出；不以normalized或受驗mapping函式組expected。原件唯讀，既有隔離庫append不reset。正式schema／identity／reference未驗；nullable MIDEA／COUNT是SQL結構，不放寬核准來源完整23項要求。

校1-1、校1-2、校2、校4與校5已完成核准離線profiles，合計5完成／13待補齊。校5共用JSON→Python physicalProjection→固定28欄CLI，147原列／3381項獨立對帳，JSON、SQL雙輪、真回滾重試PASS。既存10144→20287列，新增10143，SEQ同數。全套.NET3100 PASS＋1既有NotExecuted，Python595 PASS＋28subtests；另6個架構scope／fail-fast回歸PASS。Roslyn30types／7bindings／461calls／零差異。詳見[本批receipt](completion-receipt.json)。

架構工具初次誤含校6而FAIL，外層shell未fail-fast仍啟動隔離SQL；原FAIL與順序偏差完整保留。修正source scope後PASS，runtime／assembly SHA未變，補驗fail-fast拒絕啟動，未重跑SQL。Root原件獨立覆核PASS，本批已提交 `03a7c8f8fe87ed63ba98548c7956909c247742cd`，下一項校6。正式資料庫未連線，正式schema／identity／reference未驗。校3正式Issue327仍pending、維持舊匯入；既有校15與校17裁定不變。

封存包含原始RED、全suite、原件ledger、完整SQL snapshots、root原件覆核與架構補救紀錄，見[evidence archive](evidence-archive.json)。[後續重現gate](reproduce/run_after_gate.py)先驗observed與runtime／assembly SHA，任一失敗即不啟動驗收；本次SQL早於此補救，不宣稱當時已受此gate保護。

completion receipt 與封存雜湊代表實作提交前的驗收快照；本次僅回填實際 commit，未改動驗收程式與結果。
