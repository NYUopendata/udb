# 舊版分析與遷移差距

規則優先順序及本輪使用者修訂見 [code-priority-decisions.md](code-priority-decisions.md)。下列「建議」如會改變業務結果，仍屬提案；不能只憑文件或bug標籤直接取代現碼。

## 調查依據與限制

本次讀取 UDB `1bc147c40` 的程式與本機外部檔案，未啟動 WinForms、未連正式資料庫。DataTable 是 bulk transport；EDMX 是儲存模型快照，兩者都不是當前正式資料庫的完整 DDL 證明。下列「觀察」與「建議」必須區分。

## 匯入流程

入口為 [FrmRptQueryImport.cs](../../../ImportExcel/Ulist/FrmRptQueryImport.cs)，實際順序如下：

1. `ProcessSummary` 從檔名包含「高教／技專／軍校」「第一次／第二次／第三次」推定來源及批次，僅使用 `XSSFWorkbook`。
2. 以 `UlistAppService.SHEET_NAMES.Count`（14）限制讀取數量，卻用 `GetSheetAt(i)` 依實體順序讀取，不是逐一按清單名稱尋找。
3. `StudentImport` 只對 12 個短名稱分流；無 `default` 拒絕未知 sheet。
4. 表頭預設第 1 列，資料第 2 列起；由 `GetCellValue` 按中文標題取值。
5. `UlistAppService` 建立學校聚合、校區、學院、系所、學制與聘任關係。
6. `ImportUniversity` 配置 `SEQ_RPT` 的內部鍵、建立 DataTable、收集業務錯誤，再逐表 bulk insert。

### 工作表與關聯

| 舊 switch 名稱 | 讀取命令 | 主要物件／輸出 |
|---|---|---|
| 學校 | AddUniversityCommand | Organization → SYS_B_UNIVERSITY |
| 學校(2) | AddHistoryCommand | History → SYS_B_UNIVERSITY_DETAIL |
| 校區 | AddAreaCommand | Location／Address／Telecom → SYS_B_UNIVERSITY_AREA |
| 學系 | AddDepartmentCommand，衍生 AddCollegeCommand | College、Department、CollegeGroup |
| 學制 | AddEduSystemCommand | SchoolSystem → SYS_B_DEP_DET |
| 行政單位 | AddUnitCommand | Unit → SYS_B_UNIT |
| 行政主管／行政教師 | AddAdminManager／TeacherCommand | Teacher ＋ SYS_B_UNI_TEA |
| 院聘主管／院聘教師 | AddCollegeManager／TeacherCommand | Teacher ＋ SYS_B_COL_TEA |
| 系所主管／系聘教師 | AddDepartmentManager／TeacherCommand | Teacher ＋ SYS_B_DEP_TEA |

`SHEET_NAMES` 的表4學院、表6一系多所沒有相對應的 switch 路徑；學院是從學系列推導。不能單因清單有名稱就宣稱功能已支援。不同年度表號必須分 profile；本次 114 原始表4已是學系資料。

### UlistInputModel 責任

- [UlistAppService](../../../ImportExcel/UlistInputModel/AppService/UlistAppService.cs)：組裝 Command 與模型；以學校外部 ID 作 Dictionary key。
- [Organization](../../../ImportExcel/UlistInputModel/Domain/Entities/Organization.cs)：學校下的校區、沿革、學院、行政單位與行政聘任；主管／教師依 Objective 路由。
- [Univerty.cs](../../../ImportExcel/Univerty.cs)：College、Department 仍在 UlistInputModel 之外；各容器以外部教師 ID 檢查重複，學制直接加入清單。
- [Teacher](../../../ImportExcel/UlistInputModel/Domain/Entities/Teacher.cs)：人員屬性、聘任狀態、學歷、聯絡方式及代理資訊。
- `PersonalInformation` 的空教師 ID 自動產生 GUID，不能用來保證跨回放身份穩定。
- `UniversityList` 是另一個聚合草案；本入口實際操作的是 AppService 中的 Dictionary，不應把所有同名模型一併搬入新版。

## 已識別規則與語意落差

| 規則族 | 舊版條件／行為 | 遷移處置 |
|---|---|---|
| 學校基本資料 | URL 自動補 http；類型由名稱與代碼推導 Reg/Tech/Rel/Air | 將已確認對照表版本化，未知值拒絕，不靠模糊名稱推定 |
| 沿革 | 無沿革、無 Build 創校沿革 → SBR_IMPORT_ERROR | 保留為可獨立測試的批次規則 |
| 校區 | 無校區、郵遞區號空／NULL、電話傳真格式、地址亂碼 | 區分缺失、格式與地址查證，不能把未查證宣稱有效 |
| 校本部 | `Where(...) == null` 不會判斷空集合 | I30已核定修正；新版MainCampusCanNotBeEmpty按每校分類0檢查，測試另列核定差異，保留原碼作歷史對照 |
| 系所主管 | 無 Manager，且至少一學制 `Stop == Y`，類別為「一般系所／院設班別/學位學程」 → ERROR_DEP_M | `DepartmentManagerCanNotBeEmpty.Apply`；必須以該條件做正、反、未知案例 |
| 學院主管 | 無學院主管，且累積旗標由「缺系主管且特定招生學制」觸發，並且名稱不含不分院 | I32已核定修正：院內有STATUS=Y學制且非不分院時須有院主管，不依賴系主管或學制類別；原碼保留歷史比對 |
| 電話／傳真／Email | 「無」可視為有效；電話移除非數字及「轉」後內容 | 明訂 sentinel 與完整匹配；保留原值，不將「無」當真聯絡資料 |
| 教師專長 | `Expertise.Validate()` 只檢查空值或問號，true 表示異常 | 舊程式重用此判斷當字數超限；拆成內容與長度兩條規則 |
| 學院教師檢查 | Teacher 分支被包在 Manager 分支內 | 不可把未執行的規則當成既有驗證通過 |
| 學制 | `STATUS=Y` 時檢查學分、年限零值 | 匯入仍產issue；GetEduSystemInfoError另排除Additional／系名／Comment含不分系的對外錯誤列，兩階段不可混為0年限合法 |
| 校長／副校長 | JobTitle 包含校長，後由副校長覆蓋成 V_President | 顯式角色分類，不在 DB projection 階段修改模型 |
| 無母資料／重複身份 | 部分方法 return、部分 KeyNotFound、部分 ErrorRow | 統一可追溯的拒絕／隔離結果，不可靜默略過 |

## 不能直接複製的技術行為

- `GetCellValue` 用 `Cells.Count` 判定欄索引，稀疏列可能漏值；catch 後回空字串，無法區分缺欄、空值與解析錯誤。
- `StudentImport` 在 null 檢查前讀取 `dataRow.Cells`；空列不應截斷後續資料。
- 對所有字串先把單引號加倍，再以 bulk 寫入，會污染真實字串；新版保持值原貌，SQL 使用參數。
- 學校外部 ID 未包含來源／期間，兩來源合併會有碰撞風險；新版身份要帶來源、年度、學期、批次。
- 鍵數以 `CollegeCount * DepartmentCount` 估算，與真正關係數不相等；錯誤清單又另取號。
- [Agent_Conn.ExecuteSqlBulkInsert](../../../ImportExcel/Agent_Conn.cs) 使用 `TransactionScopeOption.Suppress` 與自行連線的 SqlBulkCopy；目前不是跨全部表的原子交易。
- Teacher Row 加入與匯入最外層均有吞例外路徑，最後仍回 true；新版不得保留。
- 匯入預設 `ACTIVE=N`；錯誤資料有 `_WRONG` 四表及 `SBR_IMPORT_ERROR`。不能簡化成「有任何問題就沒有任何資料」，也不能把問題全當可發布。

## 教師專長差異：獨立 expertise-diff

[FrmRptUlistTeacherExpertiseDifferent](../../../ImportExcel/Ulist/FrmRptUlistTeacherExpertiseDifferent.cs) 比對行政、院聘、系聘三路教師，另含錯誤教師表。它不只是列出差異，而是配置鍵並插入 `QC_TEACHER_EXPERTISE`，預設 `CHECK_STATUS=N`、`ACTIVE=Y`。

- 本次／歷史年份、FIRST／SECOND、來源類型及錯誤教師時間門檻均寫死。
- 行政教師以學校統計代碼＋姓名比對；院／系教師再加單位名稱。沒有證明這是唯一身份；同名、改名、跨單位可造成誤配或多列。
- 正常教師排除 QC 中任何相同教師鍵；錯誤教師僅排除 ACTIVE=Y，兩路語意不同。
- `A.EXPERTISE != B.EXPERTISE OR B.EXPERTISE IS NULL` 混合「無歷史」與「歷史 NULL」；本次 NULL／歷史非 NULL 在 SQL 三值邏輯下可能漏掉。
- 錯誤教師歷史路徑混用 `SYS_RPT_MST` 與正常路徑的 `SYS_B_PERIOD`，需 schema 與期間契約確認。

新版依使用者要求不做長期身份、教師去重或人工QC生命週期；按原SQL比較欄位與選入條件提供可追溯結果。Teacher Query沒有被此Form讀取；不新增強制前置依賴。

## 教師查詢產製：create-material-view

[FrmTeacherQuery](../../../ImportExcel/Ulist/FrmTeacherQuery.cs) 從系／院／行政三條 SQL 分支 `UNION ALL`，把結果實體化至 `SYS_RPT_TEACHER_QUERY`。這是資料表填入，不是 CREATE VIEW DDL。

- 目前固定 114／Second，分 Reg/Rel/Air 與 Tech；複製 `Full/Part` 與專任／兼任、職級排序、ISCED 前四碼等。
- 系聘 SQL 透過學制關聯後 DISTINCT，可能因多學制造成擴張；院／行政路徑把 LEFT JOIN 的職級字典以 WHERE ACTIVE=Y 轉成有效 inner filter。
- 許多 ACTIVE 條件被註解，不可視為正式發布篩選。
- 逐列失敗被吞掉；每次再取鍵 append，沒有安全替換／重跑語意。
- 新版需要以選定批次和期間範圍原子重建，驗證其餘範圍未變，並回報因字典缺失而無法產製的列。

## 書冊：creat-book

[FrmQueryBookByGemBox](../../../ImportExcel/Ulist/FrmQueryBookByGemBox.cs) 只是選檔介面；實作在 [ExportDoc.cs](../../../ImportExcel/Ulist/ExportDoc.cs) 的 `GemBoxDocument`。

- 讀 `ULISTBOOK_UNIVERSITY_LIST`，依 UNIVERSITY_TYPE_SEQ／BUILD_TYPE_SEQ 排序；每 10 校輸出 `ROWID起-ROWID迄.docx`。
- 產生學校抬頭、校區／聯絡資料、沿革、簡史、行政主管、院系主管、其他學術單位主管；A4、PMingLiU、14／12／10 pt、重複表頭、資料列不跨頁。
- 細節 SQL 固定 SECOND，另依賴 `ORAGAN_RELATION`、`SYS_QUERY_EDU_SYSTEM`、`SYS_SYSTEM_DET`、招生狀態及代理人標示。
- `ULISTBOOK_UNIVERSITY_LIST` 的定義在本次 EDMX 中未找到；不能自行猜出完整校序與篩選條件。
- 使用 Windows 反斜線組檔名。GemBox 授權及字型不能從舊碼複製進新設定或文件。
- 新版需先建立可測試的 BookModel，再渲染 DOCX；不以 DOCX 二進位 hash 相等當版面正確證明。

## 實際來源觀察

本次選擇 11410／第一次作規劃樣本：高教原始檔是 BIFF `.xls`、12 表，標題候選列為 2 或 3；技專為 12 份 `.xlsx`，皆工作表1、第1列標題。詳見來源 inventory，尺寸不是有效資料筆數。

另比對兩份舊整理檔：高教有「學院主管」但 switch 只有「院聘主管」；系所主管表頭還殘留換行。高教院聘教師、技專校區的工作表尺寸也與原始檔不一致。這些只能作差異線索，不直接判定是合法排除或資料遺失，需逐列對帳。

## 知識來源如何落實

已閱讀 `/home/cys/core/research/core/knowledge/` 的「軟體開發品質與設計原則」「設計契約與驗證的收斂模型」「架構師系統設計與QA角色偏好」「investigation-analysis-work-planning/README.md」。採用：規則顯式、Service 組合自身行為、協調者只安排流程、決策唯一命中、資料錯誤與技術失敗分開、行為測試與結構檢查各自負責。

已閱讀 Kernal 的 ValueObject、IValidationRule、AbstractBusinessRuleBase、IUnitOfWork 與 csproj。當前 Seed 為 net10.0；規則介面是 `IsValid`，不是 `Apply`；IUnitOfWork 只提供 SaveChangesAsync／SaveEntitiesAsync，不能宣稱已提供跨 bulk 的 Begin／Commit／Rollback。新版 `Apply` 應是具名業務操作，基礎設施使用經確認版本的 Seed，不以整包搬移替代設計。
