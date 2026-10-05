# 研3 BDD

對應 contract 1.0.1。已完成測試與隔離驗收，證據見verification.md／acceptance.md；D01已指定11410最新第三次高教/技專（資料年度113）；D02整批拒絕及D03離線overlay均已核准。

| ID | Given | When | Then |
| --- | --- | --- | --- |
| B01 | 一來源列七項件數依序為1至7 | 匯入 | 依 ROC/PATENT、ROC/NEW_ITEM、US/PATENT、OTHER/PATENT、OTHER/NEW_ITEM、AUTHORISED/PATENT、AUTHORISED/NEW_ITEM 各存一列且值為1至7 |
| B02 | 七件數皆為0 | 匯入 | 仍產生7列且 COUNT 均為0 |
| B03 | 同校有兩代表單位 | 匯入 | 產生14列，單位與件數不混用 |
| B04 | 同校同單位有不同年度 | 匯入 | 分別保留年度，不合併 |
| B05 | 有兩筆完全相同的來源列 | 匯入 | 仍各展開7列，不去重 |
| B06 | 檔名年度與內容不同 | 匯入 | YEAR 採內容 |
| B07 | 來源分別位於高教／技專路徑 | 分別匯入 | DATA_SOURCE 分別為 HEDB／TVEDB |
| B08 | 合法的 -1、0、2147483647、-2147483648 件數 | 匯入 | 精確保留原值，不截斷或取絕對值 |
| B09 | 件數分別為空字串、小數文字、非數字、超出Int32或有小數部分的numeric值 | 分別匯入 | 回報InvalidCount與來源檔案、列、欄、原值，exit2；整批不寫JSON／DB、不配號，不將該值改成0 |
| B10 | 前面來源列合法，後面一列有無效件數 | 匯入 | 整批拒絕；先前合法列也不寫入，原有資料與業務sequence不變，錯誤定位到後面該欄 |
| B11 | 前一次因無效件數被拒絕，後一次全為合法件數 | 連續匯入 | 後次正常成功，不殘留前次錯誤，不產生件數轉0警告 |
| B12 | 學校未在快照中 | 匯入 | 七列均以 UNIVERSITY_KEY 為 `-` 持久化，不略過 |
| B13 | 學校存在但 ACTIVE=N、IS_OLD=Y 或不在 CURRENT 名冊 | 匯入 | 仍採全表快照的 key，不擅加篩選；三條件各為獨立案例 |
| B14 | ID 有前導零或英數字，快照具有對應 ID | 匯入 | 不轉數字、不補位，不錯配 key |
| B15 | 相同學校 ID 在快照中有兩 key | 匯入 | 取該次快照第一筆，清楚保留原查詢順序限制 |
| B16 | 完整標題的欄位重新排列 | 匯入 | 仍以欄名對應正確件數，不因位置改變錯配 |
| B17 | 來源不符合完整11欄runtime profile，包含歷史缺代表單位來源 | 匯入 | 拒絕缺代表單位，不自行補NULL；兩份選定來源是acceptance範圍，不是runtime SHA白名單 |
| B18 | 重複標題、未知非空欄或空來源 | 分別匯入 | 明確錯誤且無寫入，各有獨立案例 |
| B19 | 年度不是Int32 | 匯入 | 整批失敗，不默認為0 |
| B20 | JSON預覽有可讀學校參照 | 匯入 | 僅產生指定新 artifact，不消耗 sequence、不寫報表 |
| B21 | 同來源已成功匯入一輪 | 不重設庫再匯入 | 再新增完整七倍列數，第一輪全欄不變，業務 key 唯一 |
| B22 | 新一輪已配號，bulk 中途失敗 | 回滾並再重試 | 失敗無部分列且業務 sequence 回復，重試完整成功；不要求 identity 無缺號 |

## 技術驗證

- 新骨架可建置後才記 RED；測試需因未實作的行為失敗，不以 compiler、依賴套件或環境錯誤充數。
- 七階段泛型 I/O、唯一 definition/executor、錯誤 fail-stop、trace、錯誤來源定位及跨次診斷隔離 及依賴方向分別驗證。
- ReadSource 需涵蓋原檔與 normalized 雜湊、raw/type/座標不符、稀疏欄、空字串、實體空列、公式與未審格式。
- 原 numeric 1.0 與原文字 `1.0` 分流；前者數值為整數1而正常接受，後者依D02拒絕；真正有小數部分的numeric值亦拒絕；數值邊界不使用寬鬆 tolerance。
- JSON既有檔與來源碰撞拒絕；dry-run/MSSQL 衝突在讀取及接線前拒絕。
- QueryService 的 SQL 必須等價於無篩選的 legacy 投影；業務層不得直接依賴 Dapper。
- 全15欄的 SQL／DataTable／model 型別、長度、nullable、順序一致；schema guard 在業務配號前執行。
- Expected Graph 於骨架及有效 RED 審查後鎖定；Observed 由實作後 semantic Roslyn 取得，包含入口、泛型接線、介面 binding、call-site 與未解析關係。
- 以獨立原始 workbook oracle 核對每筆15欄與七項合計，保留來源 SHA／正規化 manifest。模擬 fixture、正式 schema、正式參照三者分別標示。

- B23：numeric原token 1.0000000000000001、2147483647.0000001、0.00000000000000000000000000001均InvalidCount；1.0、1e2數值整數合法，文字1.0／1e2仍拒絕。禁止G15或decimal舍入再判斷。
- B24：InvalidCount的sourceFile/sourceRow/sourceColumn/field/rawValue各自以public JSON欄位斷言，raw whitespace不trim；後段失敗整批不寫，重用importer診斷不殘留。
- B25：SEQ_RPT缺列、負值、已無容量皆於bulk前拒絕；schema漂移於sequence allocation前拒絕，已有sequence與rows不變。
- B26：原normalized同raw但numeric/type不同須拒絕；原numeric小數必由Rules回報InvalidCount，不因任何表示转换合法化。

## Provenance amendment 1.0.1

Given 原numeric XML token由shared normalizer寫為inlineString且raw逐字相同
When 研3讀來源
Then 以原始numeric type精確解析，整數1.0合法，小數1.0000000000000001回原file/row/column/raw InvalidCount
And 原text變normalized numeric仍SourceCellMismatch
