# 研3：申請專利、新品種及授權件數

現行契約：1.0.1，已鎖版並完成root獨立離線驗收。選定來源稽核見 [selected-source-audit.json](selected-source-audit.json)，歷史17檔另見source-audit.json；最新實證見 [acceptance.md](acceptance.md) 與 [amendment.md](amendment.md)。

## 匯入範圍與資料意義

每筆來源為一個年度、學校及代表單位的七項件數。依序展開為中華民國專利、中華民國新品種、美國專利、其他國家專利、其他國家新品種、已授權專利、已授權新品種。零值仍持久化，不另產生總計列。資料表為 `SIRD_RESEARCH_AUTHORIZATION_STATISTICS`。

年度取自內容，不從檔名推導。來源標記依原始路徑的高教、技專、統計處判定，後匹配者覆蓋前者；無匹配維持空字串。同校不同單位、不同年度及完全重複的來源列均分別保留，符合 legacy `AddDataRowRange` 的行為。

D01已由使用者指定11410最新第三次高教與技專两份；來源資料年度均113，不能改成114。技專61列、高教62列，共123列，預期展開861列。兩份完整11欄，原檔hash及七件數合計重新唯讀核對於selected-source-audit.json；其餘歷史15份不屬本輪acceptance，17份歷史audit原樣保留。CLI的runtime profile以完整唯一11欄及原normalized同名sheet/manifest為界，不是檔名或hash白名單；選定兩份是實際驗收範圍。

## 來源讀取與精度

原始 Excel 唯讀。CLI 消費共用正規化工具產物及 manifest；讀取前核對兩檔雜湊，再核對原始儲存格型別、位置及內容。來源DTO保留每個cell原始raw與numeric標记。文字只trim後signed Int32解析，numeric直接以原XML數值token的十進位digits/exponent判斷精確整數，再檢查Int32範圍；禁止先走binary64/G15/decimal捨入。因此numeric 1.0可接受，text 1.0拒絕，1.0000000000000001等真小數必須InvalidCount，不能被G15轉為1。

本輪直接查验 XML 的 numeric token 均為整數；17份來源七項件數皆可表示為 Int32。沒有實際資料證據需要 decimal 或金額型別。舊程式遇到解析失敗會取0。使用者已於2026-10-05核准新版改為拒絕整批：空白、非整數文字、非數字、超出Int32及有小數部分的數值不得轉0；回報InvalidCount及來源檔案、列、欄、原值，exit code為2。拒絕發生於任何artifact寫出、資料庫寫入或業務配號之前。合法0正常展開七項資料，既有合法signed Int32語意維持。

唯一欄名決定讀取位置；拒絕缺欄、重複標題、未知非空欄及未審格式。實體空列停止讀取；空白文字列仍進驗證。稀疏儲存格不得造成欄位左移。公式、日期、boolean、error、合併儲存格及未審自訂格式不屬目前 profile。

## 七階段與邊界

| 階段 | 職責 | 輸出 |
| --- | --- | --- |
| ReadSource | 核對來源證據、讀取含座標資料、取得唯讀學校快照 | readonly source DTO |
| Validate | 驗證來源規格、欄位唯一性、列寬與非空批次 | validated source |
| ApplyBusinessRules | 解析年度及七件數、依快照找學校、判定來源、以定位錯誤拒絕無效件數 | 每來源列一筆 business row |
| ShapeTarget | 按固定七種對應展開，保留來源列序與零值 | target facts |
| PrepareWrite | 投影15個資料庫欄位、文字容量及同批時間 | write plan |
| Commit | 呼叫本表 persistence port | commit result |
| ProjectResult | 投影筆數、警告、錯誤與七階段 trace | outcome |

使用既有 Seed definition／executor。唯讀 DTO、business row、target fact、資料庫 model 分離。SQL／JSON adapter 不識別 Excel profile；SQL adapter 內完成 schema guard、業務配號與 bulk insert 同交易。不得新增第八階段或另一套 executor。

## 學校查詢

Legacy `Public.GetUniversity` 讀取全表 ID、key、name，沒有有效、舊校或 CURRENT 篩選。研3應設專屬 readonly QueryService，不能沿用有額外條件的共用查詢。來源 ID trim 後保留前導零及英數代碼，不以數字補位。找不到時仍寫入七列，key 為 `-`。

若快照有重複 ID，保留 legacy 取第一筆快照資料的語意；原查詢沒有 ORDER BY，不能宣稱跨資料庫執行時重複 ID 的結果必然一致。正式參照需另外檢查重複資料，不能以模擬唯一名冊消除這項限制。

## 持久化與驗收限制

15欄的名稱、順序、型別及 nullable 以鎖定 YAML 明列的既有 DDL 為依據；只有代表單位 nullable。件數為 signed Int32。時間使用19字元格式，業務 key 使用同交易 SEQ_RPT 的12字元大寫十六進位結果。

DDL 未記載 identity／collation，目前不宣稱正式 schema 已核對。已核准離線設定為新隔離庫 `IDENTITY(101,3)`、`Chinese_Taiwan_Stroke_CI_AS` 及來源衍生學校 fixture；D03此設定已由使用者核准。RPT_SEQ 不從業務 key 反算。兩輪不重設匯入、失敗 rollback 及重試須比較完整列、各件數合計、既有列及業務 sequence；identity gap 不當成 rollback 失敗。

業務 source-to-DB parity 與參照真實性分別判定。離線模擬通過不代表正式學校 key 或正式 schema 通過。

## 診斷與業務配號

InvalidCount結構化issue含code/message/sourceFile/sourceRow/sourceColumn/field/rawValue；sourceColumn為實體一基欄序，rawValue為原始未trim文字或原numeric token。per-import DiagnosticState在Seed error mapping前保存細節，失敗outcome原樣投影，不能僅把file拼在message或漏raw。普通參數/schema錯誤可保留nullable座標；成功件數warning陣列空。

SQL adapter先驗15欄完整live schema，再同transaction以UPDLOCK核SEQ_RPT為非負Int32且足夠容納本批列數，才呼既有ISysSequenceService配號。JSON使用0 identity與000000000000 preview key，不讀寫sequence。Bulk失敗回滾sequence與全部新增資料；既有列保持。
