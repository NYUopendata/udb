# 研6行為與測試設計候選

每個 GWT 以單一可觀察行為為目的；技術守則另列。

- G01 給定一個來源校列，當匯入研6，則保留年度、企業數、兩金額，產出一主列及四個有序員工列，含零值，category=1。
- G02 給定來源只含111年的某校、同系統snapshot另有缺校，當補零，則已有校不另補113，缺校新增113全零列。
- G03 給定HEDB snapshot含技專、非技專及null系統，則只有非技專及null缺校補零；TVEDB/其他來源只補技專。
- G04 給定active old或非CURRENT學校，則仍用其master key；inactive 不在snapshot；同ID多列用snapshot第一列。
- G05 給定snapshot重複join列，則補零最多一筆同ID，原始來源重複列保持兩筆。
- G06 給定查無學校，則整批失敗並列來源列/代碼，兩表無寫入。
- G07 給定Count無效或溢位，則其值為0並有定位警告；合法負counts/金額保留且警告，下游失敗仍可見警告。
- G08 給定正負兩位小數金額，則精確保留；超decimal15,2範圍或非零第三位小數則在寫入前失敗。
- G09 給定investment空白，則拒絕out-of-scope category2，不能把研7帶入研6。
- G10 給定相同資料成功匯入兩次，則第二次append相同business id的新主從列，舊列全欄不變、identity各自遞增，SYS_SEQ不變。
- G11 給定第二表bulk遭SQL constraint失敗，則本次主表與从表全部回滾；既存列不變；移除失敗條件後retry成功。
- G12 給定JSON目的地，則新artifact含兩組精確schema列與單一時間；不能覆寫既有檔、來源或manifest；stdout僅summary。
- G13 給定dry-run與MSSQL同時選用，則在任何讀取或查詢前拒絕。
- G14 給定manifest hash/cells不符、公式/error/boolean/date/merged，則ReadSource在查庫前拒絕；重複/缺header或row width不符在Validate拒絕（snapshot可已讀），兩者皆不寫入。
- G15 給定17份實來源，則原檔hash不變，source與normalized/JSON/SQL的全欄、來源列數、補零列數、年度企業數金額與四員工合計一致。

技術守則：七階段泛型接線及fail-stop、Pure/Effect、query只在ReadSource、persistence只在Commit port、兩表SQL transaction、14/9欄型別／nullable／order／length／precision、DB-owned identity、無SYS_SEQ消耗、new artifact guard、CP950容量、warnings每次匯入獨立。
