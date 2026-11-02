# 共用欄位 primitive／value object 設計

使用者指定固定規格與驗證重複的欄位應共用primitive物件，且採**參考型別**。本頁為實作設計，尚未建立產品類別。業務規則以legacy實際執行程式為主，Shared測試及Excel說明用來交叉查核；明確使用者調整另標示。

## 已查到的參考

| 來源 | 實際內容 | 採用方式 |
|---|---|---|
| [OpenDataInputModel/Shared](../../../ImportExcel/OpenDataInputModel/Shared) | AcademicYear、StatId、YesOrNo、Period、ContractRank等class／ValueObject，FromValue／FromString及Validate | 共用欄位概念與實際轉換規則；不搬整個WinForms專案依賴 |
| [UlistInputModel/Domain](../../../ImportExcel/UlistInputModel/Domain) | Address、Telecom、Contact、PersonalInformation、Expertise、Agent | 拆固定欄位規格與跨欄業務條件；各種主管／教師／學校重用 |
| [Infrastructure.Shared/Primitive](../../../Infrastructure.Shared/Primitive) | 既有xUnit Spec測試，並非另一套primitive實作 | 作測例與歷史意圖參考；與實作矛盾時以執行程式為主 |
| [legacy ValueObject](../../../ImportExcel/Kernal/Seed/ValueObject.cs) | abstract class，以GetAtomicValues處理值相等 | 參考型別可有值相等語意，不表示資料記錄要去重 |
| Kernal Infrastructure.Seed/Seed/ValueObject.cs | abstract class、GetEqualityComponents、SequenceEqual、HashCode | 固定版本後作新Domain primitive基底；實際檔案hash見analysis-inputs |

已發現Shared測試與程式有差異：ContractRank_Spec期待「講師→Lecturer」，但ContractRank.TransferToId實作回Instructor。遷移不得照測試舊expected覆蓋執行程式；記錄落差，按程式固定相容案例。本輪只讀測試，未執行舊.NET Framework測試專案。

## 放置與型別

置於獨立`IPWeb.Ulist.Domain/Primitives/`，由各匯入命令及領域模型共用。採不可變sealed class（參考型別），使用固定版Seed ValueObject值相等；不用struct或record struct，也不只用string alias。

IO契約仍可用字串／數值表達Excel原文；進入Application／Domain時經唯一factory建立primitive。離開Domain時由adapter明示序列化成標準欄值／DataTable值。不同Excel sheet不能各自複製regex、轉換或錯誤訊息。

同值primitive可值相等，但不得拿相等結果對教師來源列Distinct／GroupBy後刪列。TeacherRecord的身份是BatchId＋SourceRowId，每個來源列仍有獨立內部鍵。primitive的值相等不等於人員身份相同。

## 可重用物件與責任

| 物件（候選名稱，皆class） | 重用範圍 | 固定規格／依據 |
|---|---|---|
| AcademicYear、Semester、PeriodValue | 全部工作表、查詢與比較scope | Shared AcademicYear／Period的數字、上／下轉1／2；查DB取PeriodKey另由resolver負責 |
| ImportSection | manifest、CLI、標準匯入版本、DB projection | 使用者明訂first／second／third↔FIRST／SECOND／THIRD |
| SourceProvider、ImportBatchId、SourceRowId | 全表與結果 | 不混淆來源、版本、內容批次與來源座標，避免都以string互傳 |
| UniversityStatCode、DepartmentStatCode | 學校、沿革、系所、學制 | Shared StatId程式：校碼4碼或含AR型式，系碼6至8碼；不被文件8碼限定覆蓋；保留前導零 |
| ExternalUniversityId、ExternalCollegeId、ExternalDepartmentId、ExternalPersonId | 關聯解析與來源追蹤 | 外部代碼各自語意，與統計碼／內部鍵分離；人員ID空值依legacy處理，不因文件新增必填 |
| YesOrNo、Gender、ContractRank | 三類主管、三類教師與其他旗標 | 依Shared轉換；Y/N、是/否及既有sentinel行為逐一固定；職級以實作對照為準 |
| PersonName | 主管、教師及代理投影 | 依PersonalInformation.ErrorName的問號／HTML片段檢查；不套Excel中文限定regex排除外文名 |
| ExpertiseText | 三路教師、比較與結果 | 原文、legacy可讀性檢查與使用者35當量規則共用；不自動截斷／翻譯／替換 |
| PostalCode | 校區地址 | 使用者指定6位數字文字，保留前導零 |
| TelecomNumber、TelephoneExtension | 學校校區、行政單位、院系及主管 | Telecom.IsCorrectFormat、Contact.CheckNumber實際規則；電話／傳真「無」及「轉」保留既有條件，不照文件regex另寫一套 |
| EmailAddress、WebAddress | 學校、院系、單位、主管 | 先以FrmRptQueryImport實際函式／轉換鎖定規則；required／sentinel由角色規則決定，不在所有使用處強制同一必填政策 |
| CreditValue、StudyDuration | 學制 | 使用decimal解析並保留值；0是否合法須看招生狀態及輸出階段，不能在primitive一律拒絕0 |

Contact、Address、ActingManagerInformation是由上述primitive組成的複合參考型別；DepartmentManagerCanNotBeEmpty、ImportDurationValidation、DurationErrorReportEligibility仍是具名業務規則，不塞進通用字串validator。

## 建立與驗證結果

Factory回具型別結果及問題集合；不以一個FormatException中止整本匯入，也不將非法數值改成0。

- 表示無法解析（例如年限不是數字）時，結果保留raw值、欄位與原因，沒有偽造成功的typed value。
- 已可表示但有品質問題（例如專長超過35當量）時，保留primitive及問題，交已確認的IssueDispositionPolicy決定候選寫入；不能因primitive嚴格建構就把所有品質問題變拒絕。
- 同一primitive的通用格式檢查只有一份。角色必填、關聯存在、代理姓名投影、學制0例外與來源缺值，交上層具名規則判斷。
- 缺欄、空字串、NULL、「無」、「-」分開記錄；不能透過通用Trim／預設值把差別抹掉。
- 來源座標與raw值由ParsedField／row provenance保存；不放入primitive的值相等元件，否則相同欄值會因來源不同而比較不等。

## 舊碼限制與重構邊界

1. Shared Period.FromString會呼叫IPeriodQueryService；新版拆為純PeriodValue與Application reference resolver，避免primitive內查DB。
2. Address.IsDistinctInCity會修改City／Distinct；新版使用區域變數計算，不改不可變物件。其區域字典與比對語意先按程式固定，不順手更新行政區業務規則。
3. Contact與Expertise有NULL時可能拋例外的路徑；新版以結構化解析／技術結果回報，不能因避免exception就宣稱資料合法。
4. StatId舊相等元件未含Type；新版分開校碼與系碼class，避免不同概念同字串視為同一值。
5. 35當量採整數半字單位計算（英文字母1，其餘依已指定規則2，上限70），避免浮點及四捨五入；原文不改。UTF-16／DB長度另算。
6. 不參照現有資訊公開CLI的專案以取得primitive；從legacy抽取必要語意到獨立Domain，將來共用套件需另有版本契約，不在本輪耦合兩個CLI。

## 實作與驗收

WI01先建立Domain primitive、factory result及無IO依賴邊界；WI04將四層責任接好：原始欄位→primitive表示／通用檢查→具名業務規則→結果／DB adapter。重用測試以行為證明，不能只檢查類別名稱存在。

- R17：校碼／系碼、YesOrNo、Period、ContractRank等正反例及程式／舊Spec衝突；以實作語意固定expected。
- R18：電話、Email、專長在不同表／角色重用同一格式結果；角色必填不互相污染；primitive失敗保留raw與來源座標。
- R19：class值相等與hash一致、無public setter、重複驗證不修改值；兩個同值primitive所屬的教師列仍各自保留。
- R13／R15／R16：加權長度、六碼郵遞區號、代理取本列姓名。

本頁仍是架構與執行計畫；尚未建立新CLI或聲稱以上測試已通過。
