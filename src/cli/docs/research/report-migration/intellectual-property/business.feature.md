# 研4業務案例（Given／When／Then）

契約：1.1.0；D01／D02／D04、D03離線設定及來源 numeric 相容讀取已核准。以下是測試規格，不是已執行的測試；正式 schema／reference 不因離線核准而視為完成。技術接線檢查另列，不混入業務措辭。

## B01 正常匯入

- Given 同年度、學校與代表單位有完整五種方式、十一機關的來源資料。
- When 匯入該組資料。
- Then 產生44筆資料，各機關分別保留現金、股數、股價及附說明的其他金額，包括零值。

## B02 同校不同代表單位（D01）

- Given 同校的「學校」與「國際金融學院」各有完整資料，金額不同。
- When 一併匯入。
- Then 各自產生44筆，不合併、覆蓋或交叉配對。

## B03 同校不同年度（D01）

- Given 相同學校與代表單位的112及113年度資料。
- When 一併匯入。
- Then 各年度的金額、說明及股數／股價互不混用。

## B04 改變方式列順序（D01）

- Given 一組資料的其他金額與說明列提前到現金列之前。
- When 匯入。
- Then 業務值與原排列一致，輸出採契約方式順序，來源列號仍指向新排列的原列。

## B05 缺少其他說明

- Given 某機關其他金額為100，說明為空或 `-`。
- When 匯入且儲存成功。
- Then 金額仍為100，结果為成功，並包含可定位年度、學校、單位、機關及來源列的 OtherDescriptionMissing 警告。

## B06 股數有值但股價為零

- Given 某機關股數為10、股價為0。
- When 匯入且儲存成功。
- Then 保留兩值，成功結果包含 SharesWithoutPrice 警告。

## B07 股價有值但股數為零

- Given 某機關股數為0、股價為2.5。
- When 匯入且儲存成功。
- Then 保留兩值，成功結果包含 PriceWithoutShares 警告。

## B08 不應產生警告

- Given 股数與股價均為零，其他金額為零且說明為 `-`。
- When 匯入。
- Then 不產生上述三項警告，不刪除零值資料。

## B09 說明文字零不是空白

- Given 其他金額為100、說明為文字 `0`。
- When 匯入。
- Then 不產生 OtherDescriptionMissing，說明仍為 `0`。

## B10 有警告後儲存失敗

- Given 來源會產生警告，而儲存發生錯誤。
- When 執行匯入。
- Then 結果為失敗且包含儲存錯誤與先前警告，不回報成功或完成筆數。

## B11 重複執行不殘留警告

- Given 第一次來源有警告，第二次為另一份沒有警告的資料。
- When 先後執行兩次匯入。
- Then 第二次結果不包含第一次的警告。

## B12 列缺失、重複或未知方式（D02，分成獨立測試）

- Given 分別存在缺少股價列、重複現金列、未知方式三種來源。
- When 分別匯入。
- Then 各自明確拒絕且無資料寫入，不補零、不取最後一列、不默默忽略。

## B13 年度以內容為準

- Given 檔名含111，但資料年度欄為113。
- When 匯入。
- Then 儲存113，不以檔名覆蓋。

## B14 高教與技專名稱別名

- Given 相同值分別使用「股票股數／股票股價／其他項目說明／其他合計金額」與含連字號的技專名稱。
- When 分別匯入。
- Then KIND 與數值對應一致，資料來源分別維持 HEDB 與 TVEDB。

## B15 保留負數與小數

- Given 合法可儲存的現金值 -1.25、股價 2.50。
- When 匯入。
- Then 數值維持 -1.25 與 2.50，不取絕對值、不整數化，也不將股價乘以股數。

## B16 來源規格不符（D02）

- Given 舊來源缺代表單位，或有無標題的非空欄。
- When 使用本次16欄來源規格匯入。
- Then 拒絕來源規格，不猜補代表單位、不誤位讀取金額。

## B17 預覽不得寫資料庫

- Given 選擇 JSON 預覽並具備可讀學校對照。
- When 匯入。
- Then 只產生指定的新 artifact，不新增資料庫資料或消耗流水號。

## B18 重播與交易原子性

- Given 新隔離驗收庫及同一份完整來源。
- When 不重設資料地連續匯入兩輪，再故意令下一次 bulk 寫入失敗。
- Then 前兩輪各新增完整資料且既有列不變；失敗輪不留下部分資料，也不消耗已回滾的業務流水號。Identity gap 不視為業務流水號消耗。

## 技術驗證（不是業務案例）

## B19 Excel 數值與文字金額分流

- Given 原始 numeric 儲存格的 XML 為 `1.0900000000000001`，另有文字型的同內容及 numeric／文字的 `1.001`。
- When 讀取由同一原始檔正規化的資料。
- Then 僅原始 numeric 尾差轉為舊程式語意的 `1.09`，之後以 decimal 處理；文字尾差及真正的 `1.001` 仍因超出兩位小數拒絕，不全面 Round(2)。

## B20 來源型別與原值不可冒用

- Given manifest 的兩檔 hash 皆正確，但正規化內容已將原 numeric XML 尾差改成 `1.09`。
- When 核對來源儲存格。
- Then 因 raw cell 不一致，在學校查詢前拒絕；不能只因數值看似相等而略過 provenance。

## 技術驗證範圍

- 同一 TrackedPipelineDefinition 精確七個角色，單一 TrackedPipelineExecutor 呼叫，無 CheckWarnings 第八節點。
- Rules 純規則不依賴資料庫／Console；warning snapshot 只在 report-local 每次匯入狀態，不修改共用 context。
- Rules 執行例外為 failure，不能吞成空 warnings；失敗後下游 NotRun。
- Schema16欄的型別、長度、nullable、順序及 numeric(20,2) 邊界逐一核對；identity／collation 不從其他表推定。
- Manifest／原檔／正規化檔雜湊不符時，查詢及寫入皆未開始。
- JSON output 不得覆蓋來源或既有檔案；dry-run 與 MSSQL 衝突在接線前拒絕。
- Expected graph 在填充前鎖定，observed 由 semantic Roslyn 掃描；圖比對不是業務驗收的替代品。
