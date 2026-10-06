# 校6共用Python與固定CLI驗收

核准原件為114統計處「近三年學校購買圖書資料費及其每生平均經費.xlsx」，工作表4，147列／15原欄；原SHA與[source facts](../source-facts.json)一致。來源資料年度均114，三組欄名110／111／112，無缺格、明空、公式或合併。

共用JSON `school-stat-university-libeary-avg-fee-stat-114` 明列原F/G/H→NEARLY_2、I/J/K→NEARLY_1、L/M/N→CURRENT、O→NEARLY_3_BOOK_FEE。Python固定輸出原列號、ordinal、年、校碼、10語意數值與presence共15欄；General有限Int32顯示沿用共用policy。未選設立別／學校類別／校名仍完整記錄raw值及處置。全部原列與格唯一對帳至輸出或附原因排除，停止列與其後資料亦留ledger。

CLI先核manifest、actual config mapping及SHA、固定文字列與presence原格順序、完整source inventory／cell partition，再lookup與逐列clock；不讀原件geometry或動態年度表頭。固定114profile的年度不一致拒絕。缺numeric仍預設0（不同於校5完整23項要求），明空仍InvalidFee／InvalidStudentCount；費用decimal固定styles、AwayFromZero0及numeric18,0範圍、學生數Int32、負數與來源供給平均值不重算皆保留。學校query沿用RIGHT('00'+CAST(ID AS VARCHAR),4)首筆、不加ACTIVE／IS_OLD篩選；歧義首筆無排序保證。

24個實際assertion RED经root核可後fill，原RED tests保持不變且全GREEN；3個Python既有mapping控制案例另列PASS，包含真manifest/config schema驗證。既有unit轉固定語意索引，未知動態欄名及0／113年度容忍改為核准固定profile拒絕；rawnumeric display案例改驗Python顯示文字／CLI拒數值cell。另3個獨立原件oracle控制拒絕丟列、重複列及同總和換值，非僅比較sum。

最終solution build／.NET3124 PASS＋1既有NotExecuted、Python607 PASS＋28subtests。Fresh Roslyn[Observed](observed-graph.json)與鎖定[Expected](expected-graph.json)比較29types／7bindings／457calls、零差異；runtime／assembly SHA固定後，透過[run_after_gate](reproduce/run_after_gate.py)才執行SQL，本批無架構先失敗後SQL的順序偏差。

[獨立OOXML runner](reproduce/run_acceptance.py)不import normalizer或mapping執行邏輯組expected，直接逐原列與15原格核ledger，147筆21欄核JSON／SQL。保留隔離庫既存442列／SEQ442，JSON零寫入，雙輪各147列至736；CHECK真失敗全rollback仍736，retry至883，新增441列／SEQ441，既存資料、參照、schema與原件SHA不變。identity失敗配置空號允許。Root另用原件openpyxl及轉換前preread独立覆核。

正式DB零連線。正式schema／identity／collation／reference未驗，離線overlay與模擬參照限制保留；只核准114來源，其他年度及綜合表未擴充。詳見[完成receipt](completion-receipt.json)與[完整封存](evidence-archive.json)。本批已提交 `d63f955294ca2cfa21e07a91edb2c05569f4ddc2`，下一項校7。

completion receipt 與封存雜湊代表實作提交前的驗收快照；本次僅回填實際 commit，未改動驗收程式與結果。
