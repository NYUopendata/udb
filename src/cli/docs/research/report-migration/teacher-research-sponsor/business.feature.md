# 研5業務情境（Contract候選）

## B01 完整研究計畫
Given 一筆研究計畫有九項資助金額與可解析的學校
When 匯入明細
Then 依G1–G6、E、O、S產生九筆，不丟棄零金額，所有計畫識別資料一致。

## B02 欄位調序
Given 同一計畫所有唯一標題與內容相同，但來源欄位順序改變
When 讀取已正規化資料
Then 各資助單位仍取得自己標題下的金額，不依offset錯配。

## B03 負額仍匯入
Given 一筆計畫有負的資助金額
When 執行匯入
Then 保留負金額、提供學校／計畫／來源列警告，其他資料繼續匯入。

## B04 無效金額（D02已核准）
Given 資助金額空白、非整數、小數或超過Int32
When 轉換該金額
Then 按舊流程寫0，附可定位的非阻斷警告，不悄悄四捨五入。

## B05 相同計畫列
Given 兩列具有相同學校、學系與計畫名稱
When 匯入
Then 仍保留十八筆明細，不合併或以後列覆蓋前列。

## B06 學校參照（待D01）
Given 學校存在於legacy參照，但被current/non-old條件排除
When 依鎖定的學校查詢政策匯入
Then 結果必須與核准政策一致；缺合格key建議整批零寫入失敗，歷史例外須另准，不能自行略過、填「-」或偽造key。

## B07 主持人與學系
Given 主持人為中文已知類別或既有代碼，且學系代碼有前導零
When 匯入
Then 中文映射A–E、原始代碼保留，DEPARTMENT_ID與ISCED_ID保留同一學系字串。

## B08 原始來源不可竄改
Given manifest來源hash或正規化值與原始來源不符
When 要求匯入
Then 在查詢或寫入前拒絕，不產生資料與配號。

## B09 試跑與輸出保護
Given 使用者選JSON試跑或誤選MSSQL試跑
When 執行
Then JSON只產生新artifact而無DB寫入；MSSQL試跑在讀檔前拒絕；既有artifact不得覆寫。

## B10 警告後發生失敗
Given 負額已產生警告，後續欄位容量檢查或資料庫寫入失敗
When 回報結果
Then 保留本次警告與失敗原因；下一次匯入不攜帶上次警告。

## B11 重複匯入与回滾
Given 符合核准schema的隔離庫已有成功匯入資料
When 同一來源再次匯入，或bulk寫入中途失敗
Then 成功時追加完整資料與新identity／業務key；失敗時既有資料及業務sequence不變，允許重試，identity空洞不視為錯誤。

## B12 業務合計
Given 多筆合法Int32資助金額的合計超過Int32
When 按年度、主持人、資助者驗收合計
Then 使用足夠容量精確核對，不溢位、不改變個別DOLLAR的int欄位。

## B13 結構錯誤
Given 缺必要標題、重複標題、非空未知欄或不支援的公式／合併儲存格
When 讀取或驗證
Then 拒絕該未審查來源，不透過補值掩蓋來源變更。

## 技術守則

七stage的泛型接線、單一executor、讀取與寫入依賴隔離、schema與DataTable/model的一致性另由architecture／adapter tests核對，不把型別存在當業務成功。
