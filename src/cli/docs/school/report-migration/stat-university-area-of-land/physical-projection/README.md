# 校7共用Python與固定CLI验收

核准114原件工作表1為217列／13欄，147校、22縣市；來源SHA與[source facts](../source-facts.json)相符。六項面積每列展開成6筆，合計1302筆；不合併同校跨縣市列。

共用JSON `school-stat-university-area-of-land-stat-114`→Python physicalProjection，固定輸出原列、ordinal、年度、校碼、縣市、六面積原欄名與presence共12欄。General有限Int32格式處理由Python既有policy負責；B/C/E三個資訊欄及I小計保完整raw格／值與not-selected-column原因，不將subtotal另寫入目標。每個來源列／格完整且唯一對帳，空列停止後餘列亦記排除報告。

CLI先嚴驗manifest/config實際mapping及來源／產物SHA、綁定sheet、固定文字header與連續列、physical inventory／ordinal、presence原實體格順序、完整output／omission partition，再呼叫學校／縣市lookup及逐項clock。六項A/E/F/G/H/I業務分類、縣市Unicode Nd及ASCII連字號清洗與Trim仍CLI；縣市ID不Trim、null為空字串，學校query不新增ACTIVE／IS_OLD條件、不去重。面積Int32四種NumberStyles及decimal(10,2)範圍保留，缺任一必備格拒絕、不補0，明空亦失敗。

23個有效assertion RED經root核可後fill，原RED tests維持不變且全GREEN。3個共用Python既有能力controls另記PASS，明驗subtotal原值／處置與產物schema。既有unit移為固定語意索引，raw格式／blank-tail責任移至Python；縣市規則、範圍、順序與clock測試保留。獨立原件oracle另以丟列、重列、同總和換值驗證逐列比對。

[Expected](expected-graph.json)綁0.2契約；[Observed](observed-graph.json)由fresh Roslyn取得。最終runtime／assembly SHA與架構gate通過後，才經[fail-fast入口](reproduce/run_after_gate.py)執行[獨立OOXML驗收](reproduce/run_acceptance.py)。expected直接讀原件，不由normalized或mapping函式反推；root另以openpyxl及預讀原件獨立核對。

正式DB零連線。正式schema／identity／collation／reference未驗；隔離identity overlay與模擬參照不可視為正式驗證。僅核准114原件、其他年度及綜合表未擴充。最終結果見[完成receipt](completion-receipt.json)與[完整封存](evidence-archive.json)。

最終.NET3147 PASS＋1既有NotExecuted、Python613 PASS＋28subtests，fresh graph30types／7bindings／469calls／errors0。既存3907列／SEQ3907，JSON不變；兩輪各1302至6511，CHECK失敗完整rollback維持6511，retry至7813，共新增3906，原件／schema／reference／既存rows不變。

實作已提交 `ab8c68ec77523421d0d271873c001a5cd897600e`。completion receipt 與封存雜湊代表實作提交前的驗收快照；本次僅回填實際 commit，未改動驗收程式與結果。
