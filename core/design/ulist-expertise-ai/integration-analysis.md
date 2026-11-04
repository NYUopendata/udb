# 一覽表學術專長：既有審核資料整合 AI 的分析方案

日期：2026-11-04。狀態：分析提案，未執行DDL、未變更網站或CLI程式。依slnOpenInfo程式及IP_114_PRODUCTION唯讀schema與彙總查詢；證據見evidence/existing-schema.json。查詢涵蓋歷史有效資料，不限本次115年批次。

## 1. 既有資料表與流程

|表|用途|整合決策|
|---|---|---|
|QC_TEACHER_EXPERTISE|案件：本期教師、去年專長、年度期間、學校、檢核狀態及來源表|沿用為唯一審查案件主表|
|QCT_EXPERTISE_ERROR|最終分類、欄位、備註；A亦存此表|沿用為人工確認結果，不混入未採納的AI建議|
|QC_TEACHER_EXPERTISE_LOG|案件變更歷史|沿用並納入新增欄位稽核|
|QCT_EXPERTISE_ERROR_LOG|結果變更歷史|沿用並保存明確案件關聯及AI來源|
|SQCM_UNIVERSITY|學校審核人員指派|沿用，不用AI執行者覆寫人工指派|
|SWIP_ENTITY|學校流程與完成狀態|沿用；AI完成不得等同人工完成|
|SYS_B_TEACHER / SYS_B_TEACHER_WRONG|今年專長來源|依QC.DATA_SOURCE取得，避免只查正常教師|
|SYS_B_PERIOD / SYS_B_UNIVERSITY|年度期間及學校|沿用現有鍵|
|SSYS_COMBOBOX_LIST|CHECK_COLUMN、SKILL_ERROR_CODE選項|沿用最終分類字典；REVIEW為待審狀態，不直接當已確認錯誤|
|SYS_B_USER、SBRM_STEP等|操作者、流程步驟|沿用網站授權與流程|

網站依SQCM_UNIVERSITY、SWIP_ENTITY=QC派發案件，顯示今年／去年專長；人工可點無誤，或逐項新增錯誤。完成案件時CHECK_STATUS改Y；刪到沒有錯誤明細時改N。學校完成由SwipEntityService比較PLAN_COUNT與FINISH_COUNT後改Finish。

## 2. 實際確認的整合缺口

### 2.1 明細的TEACHER_KEY混用兩種鍵

- 無誤路徑：畫面傳QC_TEACHER_KEY，QcTeacherExpertiseService.ChangeStatus按QC key找案件；同一值傳AddError，存進QCT_EXPERTISE_ERROR.TEACHER_KEY。
- 錯誤路徑：編輯畫面以Model.Entity.TEACHER_KEY載入明細；QcTExpertiseErrorController亦依教師鍵更新案件。
- 既有錯誤匯出ExpertiseErrorList.sql只用教師鍵join。
- 實庫有效明細197,918筆：73,906筆只命中QC案件鍵，124,011筆只命中QC表的教師鍵，0筆同時命中兩種，1筆兩者皆未命中。進一步依兩種鍵建立候選後：196,357筆只有一個候選案件，1,560筆對到2至5個案件，1筆無候選。因此歷史回填不能直接取第一筆；單一候選仍需核對期間及資料範圍。
- 影響：同一教師跨案件容易錯掛，無誤與錯誤明細讀取方式不一致，不能直接將AI結果灌入舊欄位。

### 2.2 主鍵與外鍵

實庫QC主鍵是RPT_SEQ（int）。QC_TEACHER_KEY在現況未發現重複，但既有唯一索引是含期間、學校、單位、教師、狀態的複合鍵，並非QC_TEACHER_KEY單欄唯一。所查七張表未查到實體FK。

新關聯建議以QC_RPT_SEQ對到既有RPT_SEQ；不要直接宣稱QC_TEACHER_KEY已具單欄唯一約束。

### 2.3 查詢與完成計數

QcTeacherExpertiseService.ReadData只join SYS_B_TEACHER，未依DATA_SOURCE讀SYS_B_TEACHER_WRONG。畫面亦依學校／教師ACTIVE=N、工作流程QC與指派限制顯示；新增AI結果不會自然出現在畫面。

SwipEntityService以學校鍵計算總案件及CHECK_STATUS=Y，沒有同時用相同ACTIVE／來源批次範圍；移除或重跑案件須同步修正計數。資料指派查詢使用QC_USER_KEY，列表TrxUser卻投影sqcm.TRX_USER_KEY，也應核對兩者意義，不能將異動者當審查者。

### 2.4 明細顯示與字典

QctError服務inner join有效SYS_B_USER及有效分類字典；若任意寫AI操作者或不存在的REVIEW代碼，舊頁面可能看不到。COMMENT為nvarchar(200)，不能以截斷JSON或整份回應塞入。現有K已在字典，標點類別是全形Ｉ，移植須保持代碼一致。

## 3. 補欄位方案（候選，非已部署schema）

### QC_TEACHER_EXPERTISE

|新增欄位|型別方向|用途|
|---|---|---|
|IMPORT_BATCH_ID|nvarchar(128) NULL|直接記來源匯入批次，方便範圍與移除|
|SOURCE_ROW_ID|varchar(64) NULL|原始來源列識別，供追溯|
|DIFF_OPERATION_ID|char(64) NULL|同一次差異作業識別，無須獨立ROW_MAP|
|PAIR_ID|char(64) NULL|本期／基準配對識別；與DIFF_OPERATION_ID建立篩選唯一索引，避免同一配對重複寫入|
|BASELINE_PERIOD_KEY|nvarchar(12) NULL|基準年度期間|
|BASELINE_DATA_SOURCE / BASELINE_TEACHER_KEY|nvarchar(30)/nvarchar(12) NULL|基準來源表及教師鍵，可還原配對|
|ROW_VERSION|rowversion|人工採納時偵測案件並行異動|

CHECK_STATUS維持N/Y代表人工檢核，不用AI狀態覆寫。新增欄位先允許NULL，舊案件不靠猜測補批次或去年教師。相關LOG、EF EDMX及ViewModel需一併盤點更新。

### QCT_EXPERTISE_ERROR

|新增欄位|型別方向|用途|
|---|---|---|
|QC_RPT_SEQ|int NULL，FK→QC.RPT_SEQ|明確關聯審查案件，後續新寫入必填|
|AI_RESULT_ID|bigint NULL，FK→AI_RESULT|人工採納哪次AI建議；純人工為NULL|

保留舊TEACHER_KEY相容期，最終新程式不再拿它猜案件。採納後的ERROR_ID、ERROR_COLUMN、COMMENT及操作者仍走原有業務與LOG；同一案件可有多個分類，不新增一組人工結果表。

歷史回填：分別建立QC key及teacher key候選，合併去重；只對唯一且範圍一致的候選回填。零筆、多筆及歷史版本不明者保留未解析紀錄，不能FirstOrDefault。先dry run與核對總量，再批次交易更新。LOG保留原始資訊，新增關聯不得虛構歷史事件。

## 4. 新增三張AI表即可支援首版

### QC_EXPERTISE_AI_RUN：一次正式審查

RUN_ID、RUN_KEY（範圍/輸入/設定指紋唯一）、SCOPE_JSON（批次集合與年度section）、INPUT_HASH、RULES_HASH、RULES_SNAPSHOT、SETTINGS_JSON（模型/判定方法/備註方法及版本）、STATUS、STARTED_AT、FINISHED_AT、CREATED_BY。

此表處理AI執行批次與續跑，不代替人工學校流程。規則內容與版本一併保存，模型或判準變更即產生新RUN，不覆蓋舊結果。

### QC_EXPERTISE_AI_RESULT：一次run中的一個案件

RESULT_ID、RUN_ID FK、QC_RPT_SEQ FK、INPUT_HASH、PREVIOUS_TEXT、CURRENT_TEXT（本地快照）、DECISION_STATUS、REMARK_STATUS、LOCAL_CHECK_JSON、MODEL_RESULT_JSON、FINAL_CODES_JSON、OPTION_REMARKS_JSON、NEEDS_REVIEW、UPDATED_AT、ROW_VERSION。

UNIQUE(RUN_ID,QC_RPT_SEQ)。JSON欄位使用nvarchar(max)+ISJSON檢查與版本化schema，保存多選、逐選項備註/引用/支持與否。首版只讀整案，可少建一張選項表；若需大量按選項SQL統計，再將FINAL_CODES及OPTION_REMARKS正規化為明細表。案件狀態單獨可查，不依賴解析整份API回應。

完整資料庫關聯只留本地。送API的文字須依現有遮蔽規則另行建構，請求不可帶教師鍵、姓名欄位或人工答案。此表的文字快照與實際API請求有各自雜湊，不混為同一份資料。

### QC_EXPERTISE_AI_ATTEMPT：每次實際呼叫

ATTEMPT_ID、RESULT_ID FK、STAGE（Decision/Response）、OPTION_CODE（Response逐選項）、ATTEMPT_NO、REQUEST_HASH、PROVIDER_REQUEST_ID、STATUS、HTTP_STATUS、ERROR_CODE、STARTED_AT、FINISHED_AT、ELAPSED_MS、USAGE_JSON、ESTIMATED_COST、CURRENCY、PRICE_VERSION、REQUEST/RESPONSE_ARTIFACT_PATH與SHA256。

UNIQUE(RESULT_ID,STAGE,正規化OPTION_CODE,ATTEMPT_NO)。每次重試新增一列，不覆寫；原始回應存受控檔案並留雜湊。逾時但服務端結果未知須記UNKNOWN，不能當作零成本或宣稱恰好一次。多執行程序需工作租約/原子claim或明確限制同一RUN單一執行者。

## 5. 與原OPERATION／ROW_MAP的關係

- 案件批次、來源列、配對及基準關係移到QC主表，可省ULIST_EXPERTISE_ROW_MAP。
- 報表封存移到檔案；可省OPERATION中的大型REPORT_ARCHIVE。
- AI_RUN補足AI設定、規則與狀態，不將其假裝成差異提交收據。
- 差異DIFF_OPERATION_ID與PAIR_ID可支援有案件產出的去重，但「零差異作業完成紀錄」、作業級狀態及提交中斷復原仍不能只靠QC rows完整解決。需保留精簡差異operation收據或擴充既有批次作業紀錄；原ULIST_IMPORT_BATCH的匯入收據不可任意覆寫成差異收據。

## 6. 網站與CLI如何銜接

1. CLI expertise-diff建立/更新QC案件來源關係。
2. CLI expertise-review建立RUN與案件快照，執行本地規則、Decision、Responses，寫AI_RESULT/ATTEMPT；CHECK_STATUS仍為N。
3. slnOpenInfo在既有案件畫面加入AI建議、逐選項備註、引用及是否需複核；沿用學校指派與權限。
4. 人工按「採納AI建議」或自行修改：檢查案件權限、ROW_VERSION、原文hash及結果有效性；同一交易更新QCT最終明細、QC.CHECK_STATUS及LOG。AI_RESULT_ID回鏈所採納建議；人工使用者仍為TRX_USER_KEY。
5. REVIEW、API失敗、引用錯誤不能直接當成已確認分類。人工可以自行完成判斷，但不能無條件採納無效備註。
6. A與實際錯誤類別不得並存；多錯誤類別分列QCT；人工判定完成才影響學校FINISH_COUNT。
7. 各校對外錯誤匯出以人工確認明細為準，改用QC_RPT_SEQ關聯，AI內部建議不自動混入對外正式報表。

## 7. 遷移及驗收順序

1. 盤點並固定既有關聯缺口、資料量及LOG/EDMX依賴；完成補欄DDL與回填dry run設計。
2. 先加nullable欄與新表、不改歷史資料；部署網站新讀寫關聯與API建議區。
3. 有唯一證據者回填QC_RPT_SEQ；異常另列，維持舊資料可見但不跨案錯配。
4. CLI先離線驗證input/output與三層行為，再接正式資料；不在長SQL交易中等待API。
5. 驗收A與錯誤兩路徑、多標籤、WRONG來源、同教師多案件、人工先改資料、重試中斷、重跑與批次移除。
6. 採納交易需確認明細+主表+LOG一併成功；失敗整體回滾。AI已完成不應提高人工完成計數。
7. 更新批次移除的依賴檢查：有人工結果或AI歷史不得未經規則直接cascade刪除；明確保留或封存。

## 8. 程式證據位置

- slnOpenInfo/Areas/Backend/Controllers/Verification/QcTeacherExpertiseController.cs
- slnOpenInfo/Areas/Backend/Controllers/Verification/QcTExpertiseErrorController.cs
- slnOpenInfo/Areas/Backend/Views/Verification/QcTeacherExpertise/QcTeacherExpertiseEdit.cshtml
- IP_Web.Service.ReportVerification/QcTeacherExpertiseService.cs
- IP_Web.Service.ReportVerification/QcTExpertiseErrorService.cs
- IP_Web.Service.System/SwipEntityService.cs
- src/ulist-cli/src/IPWeb.Ulist.Infrastructure/Sql/ErrorReports/ExpertiseErrorList.sql
- IP_Web.DataAccess.IP的四張QC/QCT entity與LOG entity；實庫欄位、索引與統計見evidence。
