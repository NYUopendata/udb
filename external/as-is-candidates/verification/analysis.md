# 現況解析與差異候選

status: candidate。版本與證據索引見 [README](README.md) 與 [evidence](evidence.md)。O 是現況觀察，D 是待核定處置；D02 的完成歸屬及 D05 的業務完成判準已由使用者確認（見 M01、M02）；另依 M03、M04 確認 D20 的表冊與學校再檢核範圍，依 M05 確認 D21 的重新核章上傳，依 M06–M08 確認 D09 的上傳後預設鎖定、管理者例外及兩種解鎖範圍；D05 的舊資料映射及其餘未確認部分仍為 open，建議不代表業務決定。

## 能力清冊

母體為 8 個 Controller，排除 4 個，分析 4 個。以下拆為 6 項能力；Controller 數與能力數不可混為完成率。使用率均 unknown。

| 能力 | 入口及職責 | 主要依賴 | 遷移邊界建議 |
|---|---|---|---|
| C1 檢核工作清單／作業設定 | QaOpenDataStatForm：Index、Read、繼承的 AddNew/Edit/Delete；查授權表冊、期別與階段、設定作業 | FormAuditService、AUDIT_FORM_VIEW、報表／群組／帳號關聯 | 清單查詢與管理作業設定分開授權 |
| C2 檢核結果回報 | QaOpenDataStatAuditResult：繼承 CRUD；QaOpenDataStatForm.Commit 批次標記 | AuditResultService、AUDIT_RESULT、LOG | 單筆與批次共用同一組不變式 |
| C3 預覽與報表取得 | QaOpenDataStatForm.Preview、Download、ProxyReportRead、DefinitionFindAssembly | 進度、各報表 Read/Export/Download、反射統計說明、預製 ZIP/XLSX | 檢核總表與原始報表服務分開；不在本 scope 重寫所有統計 |
| C4 核章資料與附件 | QaOpendataStatAuditSignature：繼承 CRUD、FileUpload、AddNewFile；SysFile 清單／刪除 | SignatureService、SYS_B_FILE、本機檔案、進度 | 封裝附件生命週期與一致性 |
| C5 進度查詢 | QaOpenDataCurrentStatus：Index、Read、Edit 詳情 | CURRENT_STATUS View | 投影／查詢能力，不提供泛用新增刪除 |
| C6 催辦 | QaOpenDataCurrentStatus.SendUndoNotify | 通知紀錄、未檢核清單、帳號聯絡資料、EmailService | 獨立副作用命令與通知結果 |

繼承入口須納入 API 取捨，但不代表畫面上都有使用。AddNewFile、DefinitionFindAssembly 是 public 輔助方法，不能因為宣告 public 就設計成新 API；是否被 MVC 路由呼叫需另驗證。

## 執行鏈與主要場景

1. **學校查看待辦**：使用者 PrimarySid → 舊 USER_KEY → 群組／報表操作權 → FORM_VIEW → 依 USER_KEY 選資料 → 第一階段 → GROUP_SEQ、REPORT_SEQ 排序與分頁。非學校角色仍依其 USER_KEY 取表冊，另有報表名稱篩選，不等同可看全部學校。
2. **閱讀表冊後回報**：編輯頁載入統計說明及對應報表端點；單筆新增先填學校、檢查同學校／表冊是否重複，再經 Service.Add 寫結果及 log，接著查進度。批次 Commit 逐筆產生「已檢核」與空備註，直接 Add，最後彙總成功／失敗。
3. **完成後列印核章**：Preview 對學校先查 STATUS，未完成就回訊息；完成後取第一階段清單，使用硬編碼年度及期限產生預覽。紙本用印是系統外作業，是否另有審核人未知。
4. **上傳／移除附件**：進入核章編輯頁前查完成進度；FileUpload 讀 PrimaryKey，檢查檔名／數量／容量，存實體檔，再寫 HAVE_FILE=Y 與檔案 metadata。SysFile 刪除先刪實體檔，再刪紀錄；最後一筆刪除後設 HAVE_FILE=N。
5. **管理者查看進度與催辦**：列表讀進度 View；SendUndoNotify 先增通知次數，再產生未完成清單與檢查核章狀態，必要時寄信。已完成時不寄信，但前面的計次已執行。
6. **取得彙整檔**：Download 驗證請求 user 等於登入名稱，經 ORGAN_ID 找學校；AD 對應 AllReports，其他學校以名稱找預製檔。只接受 xlsx／zip。本入口不生成彙整檔，檔案產製者需另盤點。

## 現況觀察與 Delta 候選

以下程式觀察為 observed-static，DB 文件觀察為 documented，除 M01 的完成歸屬、M02 的檢核完成與資料修正分工、M03／M04 的再檢核範圍、M05 的重新核章上傳、M06／M07 的上傳後預設鎖定及管理者設定／解鎖例外外，業務意圖尚未核定。每筆 O 由同編號 D 覆蓋。D20 為訪談新增的再檢核需求，引用 M03／M04，並非新增一筆已查證的舊程式觀察。決定者為角色候選，姓名及期限待指派；未定期限不表示門檻已過。

| O / D | 證據錨點（見 evidence）與現況 | 建議處置／類型 | 等價或差異驗證；決定者 |
|---|---|---|---|
| 01 | Form.Initial、FormService.GetProcessingAuditForm、FORM_VIEW：帳號／群組授權；學校僅 First；排序 GROUP_SEQ→REPORT_SEQ | keep 候選／migrate | 同期不同角色可見鍵集合與排序；業務窗口 |
| 02 | Result.AfterConfirm／HasSameData 以學校＋表冊查重；Initial 和清單結果卻依 TRX_USER_KEY | confirmed：以學校＋期別＋表冊共用完成狀態，另記操作人；change／enhance（修正依個人讀取的行為），依 M01 | A 完成後，同校有該表冊讀取權的 B 看見相同完成狀態，操作者仍為 A；使用者確認。停用帳號／歷史資料處置仍屬 D04 |
| 03 | Form.Commit 無該單筆查重，逐筆 Add；ResultService.Validation 直接成功 | change 候選／enhance：統一查重與重送政策 | 同批重複、跨請求並行、中途失敗；業務主管 |
| 04 | Result.ReadData 僅 ACTIVE=Y 且使用者 ACTIVE=Y；FormService.GetProcessingAuditForm 的結果集合未篩 ACTIVE | open：不同讀路徑有效性口徑不一致 | 停用結果／帳號在清單、查重、進度的差異；業務主管 |
| 05 | CURRENT_STATUS：COUNT(FINISH_COUNT) 計算非 NULL 的 Y/N，並非僅 Y；內層按表冊與 ERROR_ID 分組 | partially confirmed：完成檢核並送出問題備註仍算完成，資料修正另行處理（M02）；保留此業務語意／migrate；舊碼映射與重複群組計數處置仍 open | 有問題的有效回報仍完成；無回報不完成。舊非「已檢核」碼與重複資料不可直接視為有效回報；使用者確認業務判準，DBA 待核對舊值域 |
| 06 | CURRENT_STATUS：TOTAL 與 RESULT 僅用學校代碼 join；核章 join 學校＋年，未含學期；可能跨期重複 | change 候選／enhance，須先核對現行 DB | 多年度／學期／階段、重複核章；業務主管／DBA |
| 07 | Form.AfterConfirm 修改設 CHECK_STATUS=Y；下拉只有 Processing/Finished，View 只讀 Processing | open：狀態碼衝突 | 修改後清單消失與歷史資料值域；業務主管 |
| 08 | Form.Preview 固定 114 年及 114/12/22 17 時文字；無此期限的後端截止檢查；ActionTime 是耗時紀錄 | change 候選／enhance：期別化內容，截止是否鎖寫另定 | 跨年度預覽、期限前後操作；業務主管 |
| 09 | Result List 以 HasSignatureFile 隱藏修改；Signature.BeforeAddorUpdate 擋未完成者進編輯頁，FileUpload 本體未重查完成狀態 | partially confirmed（M06／M07）：核章總表上傳完成即結束該次作業，學校不能自行修改備註；將鎖定規則落在 API 所有寫入路徑。資料異動的再檢核依 D20/21；管理者可設定或解鎖作為例外；解鎖支援某校指定表冊與某校整期（M08） | 未經管理者設定或解鎖時，上傳後直接修改須拒絕且零寫入；不得用刪附件繞過鎖定。附件提交邊界、管理設定政策及解鎖期限仍未定 |
| 10 | Signature.FileUpload：上限 4,194,394 bytes，數量僅等於5時阻擋，總量只扣已存檔而未加新檔，未見副檔名白名單 | change 候選／enhance：定義精確大小、總量與格式政策 | 邊界 ±1 byte、6檔、並行、同名、偽裝格式；業務主管 |
| 11 | FileUpload 實體寫入→核章更新→metadata 新增；AddNewFile 收集錯誤，外層仍可回成功；SysFile 刪除相反順序 | change 候選／enhance：一致性與可重試結果 | 磁碟滿、DB 失敗、重試、孤兒檔案；系統負責人 |
| 12 | Status.SendUndoNotify 先計次後寄送；service 可不寄信；回傳條件使用 OR 且 JSON success=false | change 候選／enhance：區分提出、略過、送達、失敗 | 全完成、部分未完成、郵件失敗、重送；業務主管 |
| 13 | Form.Download 以登入名稱及 ORGAN_ID 決定檔案；AD 特例；以學校名稱組路徑 | keep 能力、change 介面候選／migrate+enhance | 自校／跨校、AD、缺檔、大小寫副檔名；業務窗口／系統負責人 |
| 14 | UserExtended 讀 PrimarySid 再查學校與 IsUniversity；Master/Detail 另有 SessionExpire、CreateMenu；部分 Controller 有 Authorize | change 身分接合／migrate | IdentityServer subject 與舊 userKey／schoolKey 對照；系統負責人 |
| 15 | BaseService Add/Update/Delete 呼叫實體與 log Repository；非完整交易證明 | keep 稽核能力／migrate | 主資料、log、副作用故障的原子性與操作者；系統負責人 |
| 16 | FormService.ReadData 接受 whereCondition 但未使用；GetSingle 依 HttpContext 登入名稱回查帳號 | change 內部職責／refactor；可見資料改變另列 enhance | 指定鍵、空值、未授權資料不外洩；系統負責人 |
| 17 | Result 新增畫面 ERROR_ID 固定「已檢核」，備註可填；ViewModel COMMENT 200、ERROR_ID 12 字元 | keep 候選／migrate；不能等同資料無錯誤 | 空／200／201 字、Unicode、備註不改完成語意；業務窗口 |
| 18 | Signature 新增 ENTITY_STATUS=Processing；學校選單排除任何進行中核章的學校，未限定期別；ReadData 僅 Current、ACTIVE 學校 | open：跨期建單與歷史查詢政策 | 同校兩期、歷史／停用學校、重複建單；業務主管 |
| 19 | ProxyReportRead 組 Backend 報表路由；編輯頁呼叫各表冊 Read/Export/Download；DefinitionFindAssembly 反射載入說明 | keep 能力／migrate，路由與反射不照搬 | 報表識別、授權、說明版本、下載內容；報表負責人 |

## 狀態與資料邊界

不要合併為單一「已完成」：作業狀態 CHECK_STATUS、回報 ERROR_ID、進度 STATUS、核章 ENTITY_STATUS、附件 HAVE_FILE 各有不同含義。候選流程是「待檢核→有回報→全校回報完成→列印核章→有附件」，並非已證明的完整狀態機；重新供數造成資料異動時，只有該表冊資料異動的學校須重驗這張表冊（M03／M04）；核章總表上傳完成即結束該次作業且禁止學校自行修改備註（M06）。管理者可設定或解鎖作為例外（M07）；設定範圍、重開觸發方式與上傳提交邊界仍 open。

| 資料責任 | 來源／鍵 | 風險與後續核對 |
|---|---|---|
| 作業與結果 | AUDIT_FORM.QA_OPENDATA_STAT_KEY；AUDIT_RESULT.AUDIT_RESULT_KEY，連回表冊與學校 | 不把表冊設定列誤認為每校獨立案件；完成歸屬已定為學校＋期別＋表冊（D02）；實體鍵與階段識別仍待設計核對 |
| 核章與檔案 | AUDIT_SIGNATURE.AUDIT_SIGNATURE_KEY；SYS_B_FILE.DATA_KEY | metadata、實體檔、HAVE_FILE 三方對帳 |
| 催辦 | AUDIT_NOTIFY.AUDIT_NOTIFY_KEY；UNIVERSTIY_KEY（舊拼字）、PERIOD_KEY、SECTION | 計次查找年度後又取首筆期別，併發遞增需驗證 |
| 共用主檔 | SYS_B_PERIOD、SBRD_UNIVERSITY_MTL、SYS_B_USER、USER_GROUP/MATCH | userKey、universityKey、ORGAN_ID、STAT_UNIVERSITY_ID 不可互換 |
| 授權與內容 | SBR_REPORT_DISPLAY/GROUP/OPERATOR/CONTACT | FORM_VIEW 限 OPERATOR_STATUS=DataIdentifier；進度文件 SQL 未同樣限制 |
| 衍生投影 | AUDIT_FORM_VIEW、FORM_CURRENT_STATUS | 優先重建核定規則，不將 view 輸出當獨立正本搬移 |
| 稽核 | 四種 QA 寫入實體的 *_LOG、SYS_B_FILE 稽核欄位 | 實際保留期限、Repository save/transaction、DB trigger 未核對 |

## 橫切與 11 結構覆蓋

| 結構 | 已有證據／候選 | unknown、索取對象與驗證 |
|---|---|---|
| Intent | C1–C6 與使用者指定 API 優先 | 業務窗口提供使用率與停用功能；以操作紀錄核對 |
| Actor | O01/02/14 | 身分管理者提供去識別 claims 範例與權限矩陣；逐入口負向驗證 |
| Process | 六個場景及紙本核章 | 業務窗口操作錄影／走查，確認代辦及退回 |
| Interaction | 報表、郵件、檔案、共用主檔 | 系統負責人提供介接窗口與失敗補跑方式 |
| State | O05–09/18 | DBA 提供各年度狀態分布、空值與重複；不得自行補預設值 |
| Rule | O01–19 | 業務主管逐筆確認處置與獨立預期輸出 |
| Data | 上述資料責任 | DBA 提供現行 DDL、索引、FK、view、SP、trigger/job、資料量及孤兒統計 |
| Behavior | 繼承 CRUD／特殊入口及副作用 | 舊維護方隔離環境重現錯誤及交易效果 |
| Infrastructure | EF／IP DB、本機 Uploads、預製 Download、郵件 | 維運提供部署拓樸、存取方式、產檔排程、備份與檔案保存位置 |
| Quality | 只見 ActionTime 紀錄程式 | 維運提供延遲、峰值、失敗率、容量、還原耗時；不得虛構 SLA |
| Evolution | 期別、硬編碼年份、歷史主檔風險 | 業務主管決定資料保留、歷史重現、相容、中斷、停用、統計連續、雙軌正本、稽核、外部通知九項 |

上述 unknown 都尚無具名持有人與期限，須由專案負責人指派。關鍵阻擋項是完成判準的舊資料映射與重新供數後流程、權限對照、現行 DB 與資料、寫入原子性、資料保留及切換正本；不阻擋本輪候選分析，但阻擋相關實作／切換。

## M01：完成狀態歸屬確認

- certainty: stated；status: confirmed；來源：本次對話，使用者回覆「是」。
- 確認問題：同校 A 完成某表冊後，B 登入也應看見已完成；以「學校＋期別＋表冊」共同計算完成狀態，另外記錄實際操作人。
- 決定者：本次對話使用者（未另提供姓名／職稱，不代填）。
- 支撐 D02：完成歸屬不依承辦帳號拆分。仍須遵守表冊存取授權，不推導為同校人人可讀寫全部表冊。
- 未涵蓋：何種回報算完成（D05）、核章後修改（D09）、重複提交／版本（D03）、歷史重複資料與停用帳號處置（D04）、階段是否為額外識別維度。

## M02：檢核完成與資料修正分開

- certainty: stated；status: confirmed；來源：本次對話。
- 使用者原話：「是， 資料修正另外處理，因為這需要資料單位在期間有重新提供資料」。
- 回答的問題：承辦人檢查發現資料有誤，填寫問題備註並送出，仍算已完成檢核，資料修正另外處理。
- 決定者：本次對話使用者（姓名／職稱未提供）。
- 支撐 D05：檢核完成表示承辦人完成檢查與回報，不表示原始資料無誤或修正完畢；不以等待資料單位重新供數作為本次檢核完成的條件。
- 職責：Verification 記錄回報、問題備註與檢核進度；原始資料修正由資料單位在期間內重新提供資料處理，不由回報 API 直接修改來源資料。
- 未涵蓋：重新供數後是否重新檢核、回報對應哪個資料版本、供數期間與截止日期、修正介接方式、核章後修改，以及舊結果碼映射與異常資料處置。不得由此推導更新資料後仍維持完成或自動重開。

## M03／D20：只對資料異動學校再次檢核

- M03 certainty: stated；status: confirmed；來源：本次對話。
- 使用者原話：「需要，但不是全部學校都要再次檢核，是資料有被異動到的學校才要」。
- 決定者：本次對話使用者（姓名／職稱未提供）。
- D20 disposition: add；change_type: enhance（暫列新增契約，尚未查證舊系統是否另有此流程）；status: partially confirmed。
- 已確認（M03／M04）：資料單位重新供數後，以期別＋表冊＋學校判定；只有該表冊資料實際異動的學校需重驗該表冊。不能因同批供數重開其他學校，或擴大為該校所有表冊。
- 與 M02 的關係：等待修正期間，原次檢核已完成；重新供數造成異動後，受影響學校須再次檢核。兩次作業不可混為一次完成判定。
- 驗收：甲乙兩校原已完成，重新供數只異動甲校資料，甲需再檢核、乙仍完成；同批未異動的學校不能被重開。
- 待決：異動判定依據與負責者；跨表衍生異動的偵測方式（須依實際異動的表冊與學校判定）；重新供數成功／發布的觸發時點；舊核章附件的歷史保存方式（須重新核章上傳已由 M05 確認）；檢核時再次收到新版本如何處理。
- 提案而非核定：以資料版本與異動清單串接供數流程，保留先前檢核紀錄，避免直接刪除舊回報。介面、去重與歷史保存方式待設計。

後續確認追蹤：M01／M02 的「未涵蓋」保留當次訪談邊界；是否再檢核現已由 M03 補充，仍未解答的部分以 D20 待決清單為準。

## M04：澄清再檢核的表冊與學校範圍

- certainty: stated；status: confirmed；決定者：本次對話使用者。
- 使用者原話：「重驗這張，我說的是另一種情況，每張表冊可能有150間學校，更新時只有資料異動的學校才重新檢核」。
- 支撐 D20：再檢核單位為「期別＋表冊＋學校」；更新一張含多校資料的表冊時，僅其中資料異動的學校需重驗該表冊。未異動學校與該校其他未異動表冊維持原狀態。150 是情境舉例，不是學校數上限。
- 修正先前問題的表達：不得把學校作為整批重開單位；不是先重開某校，再要求該校重做所有表冊。
- 驗收例：同一期表冊 R 有 150 校且原已完成，更新僅改甲乙兩校，只有（R，甲）與（R，乙）需再次檢核；R 其餘 148 校及甲乙的其他未異動表冊維持完成。
- D20 的再檢核對象與範圍已確認；異動辨識、觸發介接、版本仍待收斂；重新核章義務見 M05，舊檔保存方式待定。

## M05／D21：再次檢核後須重新核章上傳

- certainty: stated；status: confirmed；決定者：本次對話使用者。
- 來源：問題「受影響學校若已上傳核章總表，再次檢核後是否需要重新列印核章並上傳？」；使用者回答「是」。
- D21 disposition: add；change_type: enhance（暫列新增契約，未證明舊系統此路徑）；業務義務 confirmed，實作方式待設計。
- 規則：因表冊資料異動而再次檢核的學校，完成再檢核後須重新列印核章總表、核章並上傳。未受影響學校不因本次異動被要求重傳。
- 推導的驗收判準：再檢核完成但尚未重新上傳時，本次核章上傳仍未完成；不能僅憑舊附件存在或 HAVE_FILE=Y 即判為完成。
- 與 D09 的邊界：此確認允許並要求異動後再檢核及重新核章，沒有資料異動時不得自行修改的規則已由 M06 補充。
- 未涵蓋：舊附件保存／取代及保留期限、新總表涵蓋的期別／階段、列印後再次異動的處理、通知與期限。不得將本次確認解讀為授權刪除舊檔。

## M06／D09：核章上傳完成即結束該次作業

- certainty: stated；status: confirmed；決定者：本次對話使用者。
- 問題：沒有資料更新時，學校上傳核章總表後能否自行修改檢核備註，或須管理者退回／解鎖？
- 使用者原話：「不能，上傳完就是結束了」。
- 已確認：核章總表上傳完成後，該次作業結束；學校不能自行修改檢核備註。當次未確認管理者例外；後續 M07 已補充管理者可設定或解鎖。
- 與 M03–M05 一致：後續重新供數造成實際異動，依「期別＋表冊＋學校」再次檢核，受影響學校重新核章上傳；此流程不等同任意修改已結束作業。
- API 推導：上傳後的修改限制須由伺服器強制執行，不能僅藏按鈕；不得讓學校透過刪附件、批次或其他入口自行重開已結束作業。
- 待設計／待決：多檔上傳何時算完成提交、上傳與回報並行的交易邊界、歷史附件保存；管理者例外已由 M07 確認，具體解鎖範圍已由 M08 確認，有效期間待定。
- 驗收：該次總表已完成上傳後，直接呼叫修改備註應拒絕且原資料不變；因資料異動啟動的再檢核依 D20/21 驗證。

## M07／D09：管理者設定或解鎖例外

- certainty: stated；status: confirmed；決定者：本次對話使用者。
- 使用者原話：「除非管理者設定或解鎖」。
- 補充 M06：上傳完成即結束並鎖定是預設規則；管理者可以設定或解鎖，允許後續修改。一般學校帳號不能自行解除限制。
- 修正先前文件：不能把「上傳後結束」解讀為永遠禁止重開；管理者例外現已明確納入範圍。
- 尚未確認：設定是全作業政策或個別例外；解鎖粒度為期別／學校／表冊何種組合；有效期間、允許修改內容、修改後是否重新核章及何時再次鎖定。不得自行推導可全校／全期解鎖，或人工解鎖與資料更新具有完全相同效果。
- API 提案：獨立管理者命令，驗證管理權限及目標範圍；記錄操作者、時間、目標、前後狀態及原因。原因必填與否、命令路徑屬待定介面，不是使用者已核定規則。
- 驗收：未設定／未解鎖維持鎖定；一般學校帳號無權設定或解鎖；授權管理者完成操作後僅核定範圍可修改，其他範圍不受影響。

## M08／D09：兩種管理者解鎖範圍

- certainty: stated；status: confirmed；決定者：本次對話使用者。
- 問題：管理者需針對某校指定表冊解鎖，還是也支援某校整期作業解鎖？使用者回答「都要」。
- 已確認：支援（1）某校、指定期別、指定表冊；（2）某校、指定期別的整期作業。未授權範圍維持原狀態，不能將某校整期解讀為所有學校整期。
- 與資料異動的差別：資料異動仍按 M03／M04 精確重驗受影響表冊與學校；管理者明示選擇整期解鎖才涵蓋該校整期。
- 驗收：解鎖甲校 P 期 R 表，甲校 P 期其他表、乙校及其他期別均維持鎖定；解鎖甲校 P 期整期作業，該校該期適用表冊可修改，乙校及其他期別仍鎖定。
- 待決：有效期間、管理設定政策、允許操作及修改後是否須重新核章；解鎖本身是否改變檢核完成狀態不可自行推論。
- M07 的範圍待決現由 M08 補齊，其餘未決仍保留。

## M09／D09、D21：管理者解鎖後修改須重新核章

- certainty: stated；status: confirmed；決定者：本次對話使用者。
- 問題：管理者解鎖後，學校修改了檢核內容，是否也必須重新列印核章總表、核章並上傳？使用者回答「是」。
- 已確認：不論某校指定表冊或某校整期解鎖，學校修改檢核內容後，須重新列印核章總表、核章並上傳。舊附件不能充當修改後的核章完成證據。
- 與 M05 的關係：資料異動後再次檢核及管理者解鎖後修改，均有重新核章上傳義務；兩者觸發條件及影響範圍仍分開處理。
- 驗收：原作業已核章上傳，管理者解鎖後學校修改備註，在重新核章上傳前，不得判為修改後作業已完成核章；完成重新上傳後回到 M06 的預設結束與鎖定規則。測試涵蓋兩種解鎖範圍。
- 待決：僅解鎖但未修改如何恢復鎖定、解鎖有效期間、管理設定政策，以及舊附件保存方式。本次確認不推導「解鎖當下就強制重傳」。
- M07／M08 的修改後核章待決由本記錄補齊；之前訪談記錄保留當次範圍，以 M09 為後續確認依據。
