# 教1-4 SQL 驗收候選

Runner：`src/cli/.local/teacher-prepared-age-acceptance-task.py`；root 審查版本 SHA `2cd4834f233ebd3251c2d4e5b13f0c6cd6d1fb3e575e265d9bb470f6f79babba`，依 reviewer 指示新增 actual view sys.columns ordinal gate 與來源 hash receipt 後為 `a55aa8cfa01581ab319e0d6e87259de78773eb4f1fecb8c4686f8dc7390e6ff9`，已准執行。沿既有隔離連線 helper 的 exact container / DB / loopback port guard，不輸出 credential。無raw/ref/SEQ寫入、不重匯/reset/發布，原view不存在才可CREATE，任何失敗保留目錄/view不得DROP。

## 獨立來源期望

原始17欄raw及兩summary檔先hash，raw完整header及58098列皆核。統計處sheet1-4按year/school/age label/official/kind/rank/gender逐80036cells對照、0未覆蓋bucket；技職994列×14逐13916cells比較。純age oracle已鎖定21測試，預期1929groups及每批41649總計。

27欄expected包含14numeric及13metadata：年度、設立/類別ID/中文標籤、校碼/名稱、編制ID/名稱、age int、age name、ACTIVE N、UT模擬key。學校欄來自raw一致性檢查，age name由原CASE的10碼對照獨立字典，unknown為None。宗教研修學院使用原SQL CASE標籤。數值兩倍對應既有兩批，不能新增第三批。

實SQL讀取Unicode投影只為FreeTDS中文傳輸解碼；YEAR/AGE/14numeric仍int。實view由 sys.columns 按 column_id 核對原27欄名稱及序別；另檢查SELECT projection欄序、含age的唯一identity，再exact multiset，不用dictionary吞duplicate。1929×14=27006numeric、×13=25077metadata全核。

## Typed CTE 關聯

只替換原SELECT body的四個來源identifier：dbo.STAT_TEACHER_INTEGATION_STATISTICS / SYS_RPT_MST / SYS_B_UNIVERSITY / OPENDATA_B_SBRD_UNIVERSITY_MTL，各恰好一次；反向替換須byte完全相同。所有CTE欄CAST依sys.columns逐項核型別與長度，CONTRACT_RANK為nvarchar(30)、AGE/YEAR/SEMESTER為int。字串COLLATE Chinese_Taiwan_Stroke_CI_AS且先核DB collation。原DDL/CREATE/body/query各SHA保存。

7 cases：Current unique、missing MTL、duplicate MTL、NULL state、Merged state、same key two semesters，以及unknown AGE=0。全部比完整27欄及輸出multiplicity；duplicate MTL/兩semester累加為一組Total4，其他正常Total2，missing零列，unknown age同正常count但AGE_NAME=NULL。NULL state是NOT NULL overlay外的CASE characterization，不冒稱真source覆蓋。

執行順序：source全欄→db guard→五表before snapshot→typed schema/7readonly cases→原CREATE VIEW→全27欄→五表after相同。全target116199列含sentinel/115retry、SYS_SEQ116198及三reference保持；原教1-2/教1-3view不修改。receipt只記本slice，不替代正式reference/schema檢查（NOT_RUN）。
