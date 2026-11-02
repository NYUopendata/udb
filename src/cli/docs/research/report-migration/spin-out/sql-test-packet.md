# 研6SQL驗收與schema負向測試

候選驗收資料庫尚未建立；root須先審rendered SQL/manifest與新container/port/DB名稱。runtime使用既有 IAccountingDbContext 的connection/transaction/BulkInsert/Commit，不為測試另造query abstraction；以下由本slice獨立真SQL驗證。

1. 依Contract逐欄比對main14／employees9的SQL sys.columns：ordinal/name/type/max_length/is_nullable/precision/scale及identity；DataTable和records由.NET測試核對。
2. 無identity的目標、audit欄名漂移、nullable漂移、decimal precision/scale漂移各自執行CLI，預期 TargetSchemaMismatch 且兩表全欄保持、無bulk寫入。負向case只修改本slice新隔離庫之空測試表，記錄before/after DDL與原樣恢復，不能改任何既有驗收container。
3. 該slice原始snapshot SQL實測：active old/nonCURRENT仍可見、inactive排除、同ID多joined列保留順序之FirstOrDefault；模擬reference查詢結果完整存檔。正式同ID tie-order無保障是既有界限，驗收不冒稱可決定正式winner。
4. 正式兩輪來源重播間不reset任何表，保留sentinel與reference；每個profile source與補零各自核主/從筆數、ordered每欄、7 numeric欄合計；business id允許重複，依identity排序驗實際append區段。17 profile單輪596來源列，補零數量依fixture cohort另計。
5. 第一輪全部成功後第二輪全部成功；主identity101 step3、從1001 step7，SYS_SEQ即使存在也完全不消耗。比較既有列全欄與reference snapshot不變。
6. 先在從表加可定位的CHECK，選真來源讓主表bulk先完成、從表失敗；要證明兩表原snapshot與SYS_SEQ全還原（identity gap允許且記錄）；解除CHECK後同來源retry成功。
7. JSON artifacts與原Excel獨立oracle核對，不拿JSON當SQL expected。原檔SHA前後不變；全17來源數值全部整數且模擬cohort／identity overlay明列，正式schema/reference不升格。
