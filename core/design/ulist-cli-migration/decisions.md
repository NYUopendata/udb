# 設計決定與資源缺口

最新權威為 [程式碼優先與已確認決定](code-priority-decisions.md)。P4採「文件規則優先」的推論已撤回；來源文件保留參考。明確使用者調整優先，其餘業務判斷以對應執行程式為主。

## 已指定與已確認

| ID | 決定 |
|---|---|
| U01 | 一覽表CLI與資訊公開CLI獨立建置 |
| U02 | Python轉換兩來源為標準Excel，CLI匯入並輸出錯誤Excel |
| U03 | 標準Excel單列表頭、標準欄名 |
| U04 | expertise-diff獨立命令 |
| U05 | create-material-view及creat-book命令，名稱保留 |
| U06 | 參考research／Kernal，規則具名可單測 |
| U07 | 原始資料、Docker驗收、worklog／handoff／atomic commit |
| U08 | 不使用plan skill |
| U09 | 結構錯誤全拒；身份／關聯錯誤列拒；品質問題可存候選；全run單一交易 |
| U10 | 同批重送冪等；修訂新批，明示替換並保留舊批及人工紀錄 |
| U11 | first／second／third；section獨立於BatchId，直接指定版本 |
| U12 | 每筆教師獨立，不去重，不建立跨期人員身份 |
| U13 | 差異CLI只比較選差異及寫入，不考慮人工QC生命週期政策 |
| U14 | 勾代理即本列姓名是代理人，不要求另外重填姓名 |
| U15 | 35中文字當量：英文0.5、中文及標點1；郵遞區號6碼 |
| U16 | 文件僅參考；業務規則以程式碼為第一依據 |
| U17 | 固定欄位規格與驗證使用可重用primitive物件，採class參考型別，參考legacy與Shared |

## 調查已釐清

- 系主管仍按舊招生狀態與類別判斷，院主管按實際旗標條件；不以文件改成全面必填。
- 不分系0年限：匯入仍產issue，但GetEduSystemInfoError依Additional／系名／Comment含不分系排除對外錯誤列；兩個階段分開建模。
- FrmTeacherQuery整理資料；差異Form直接讀基礎教師與關聯表，沒有Teacher Query前置依賴。前期ACTIVE=Y是公開baseline線索，新版指定baseline並驗證範圍。
- 缺人員ID不能只因格式Null=N就新增拒絕：依程式允許內部鍵產生；外部ID保留空值，SourceRowId區分每一列。
- 已取消「跨期身份匹配政策」「停用QC是否重建」「校稿／正式二選一」等先前自行擴大的決策。

## 仍需查證的資源與差異

| ID | 項目 | 下一步／受影響範圍 |
|---|---|---|
| Q02 | 技專缺單位類別，舊系主管條件使用該欄 | 核對reader、來源及實際空值行為；不能拿格式猜一般系所，WI04 |
| Q04 | SSDL專長450→250、學分年限numeric(18,0) | 比對受控實體DDL與程式轉型；小數格式是參考，不等於DB支援；WI03及下游 |
| Q05 | 完整schema／indexes／trigger／配號 | 檢查既有DDL封存，缺項才補匯出；不連正式庫寫入 |
| Q06 | 字典實際代碼及版本 | SYS_SYSTEM_DET、職級、行政區、出版排序快照與hash |
| Q07 | 出版選校View | 取得ULISTBOOK_UNIVERSITY_LIST定義，不能以Teacher Query公開View代替 |
| Q08 | Seed／GemBox／中文字型 | 固定依賴與可用授權、渲染環境，WI01／08 |
| Q11 | 前期公開baseline與WRONG期間映射 | 固定實際公開來源、年度、section及hash；不做跨期人員主檔 |
| Q12 | 全量期望資料及程式／格式差異 | 按程式各路徑獨立oracle；沒有執行證據不得假定全通過 |
| Q13 | 正式部署schema及ledger | 只影響未來正式交付，本輪測試庫可規劃 |
| Q14 | 115檔名仍是114內容 | 不用該清單猜115收集範圍；114回放不受影響 |
| Q15 | 程式bug與文件不一致 | 記錄現行結果，修正提案不混入預設規則；例如NULL漏選及年限重複產錯 |

以上多為查證工作，並非要求使用者再次決定已明確回答的事項。需要業務變更時應附程式位置、目前輸出與新輸出，才提出具體差異。
