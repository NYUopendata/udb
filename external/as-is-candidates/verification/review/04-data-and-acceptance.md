# 資料邊界、持久化與驗收規格

status: candidate；本稿不建立正式新表、不修改舊DB。既有 [20個物件欄位清冊](../schema/inventory.md) 仍是SSDL與2026-02-12文件快照；本輪追到檔案Service的`SYS_B_FILE_LOG`，於文末補第21個物件。這不是全庫或所有遞移依賴完整清冊。

已依[M11–M15](decisions-2026-11-17.md)更新規則。以下學校回報／核章資料限第一階段；第二階段內部檢核另有責任與完成投影，不能共用校方核章義務。

最新[M16/M17](decisions-withdrawal-and-batch.md)核定核章前撤回與批次部分成功；逐筆交易、批次結果持久化及撤回歷史的設計與驗收更新如下。

## 遷移設計原則：現況證據與新系統判準分開

使用者再次確認：「舊的是目前的處理方式，不代表是對的，依照合理設計的方式遷移。」這延續原先以能力、職責、核心邏輯等價、驗證與流程優先的要求；不是要求逐表、逐語句或逐個歷史異常重製。

- 新系統以已確認 M01–M20、BR 與 AC 作為正確性判準，保留必要能力與資料追溯。舊輸出只作 characterization；差異須說明哪些能力保留、哪些缺陷或耦合改善，以及新判準的依據。
- 以期別、階段、學校／內部目標及表冊界定任務；目前有效完成、回報歷史、問題備註、核章要求／提交、授權與稽核各自承擔明確責任。內部目標粒度仍依 X08，不從舊表缺欄位自行推定。
- 不沿用「以操作人目前組織代替學校歸屬」「以歷史結果列數代替完成表數」「依資料庫當年度固定查 First」「以備註字樣推斷正確與否」作為新業務規則。資料修正仍由資料單位另外處理，遷移不擅自修復現行資料。
- 舊 PK／UK 的可寫入行為不決定新領域唯一性、版本或交易邊界。邏輯約束以下表為準，再由相應 WI 選擇能可靠保障它的持久化設計；未決業務裁定及驗收門檻仍須完成。
- 本地 `VerificationLegacyReference`／`VerificationLegacyCatalog` 只用於對照與風險重現。新 API 的 `VerificationMigration` 尚未套用舊表設計；不能將參考庫測試通過標為新設計驗收。

依據：[實際唯讀基線](../read-only/README.md)、[額外 module 語意](../read-only/module-analysis.md)、[本地對照庫](../local-db/README.md)。本節明確化設計取捨原則，不更改 M01–M20、18 條 BR、32 個 AC 或既有順序與放行條件。

### 實體資料表方向（2026-11-19 補充）

使用者指定：「跟現在legacy表的結構差多少，我希望是沿用舊表，然後增加新表增強完善」。據此，正式持久化設計應先沿用本功能的 legacy 主表與既有鍵，再以新表或必要欄位補足版本、歷史、稽核、冪等與新作業規則；保留原有資料識別與相容查詢。這不表示沿用舊的完成計算、授權缺口或檔案狀態判斷。詳細差距及逐表建議見 [WI-06-0003](../implementation-evidence/WI-06-0003/README.md)。

目前 `VerificationMigration` 的 25 張 `verification` 表與 legacy 29 張範圍內表沒有同名表，屬隔離 API 原型；其 SQL 測試通過不能升格為正式資料表方向的驗收。先在另一個可寫容器庫驗證「舊表＋增強表」的交易與回復，正式資料庫仍只讀。既有資料異常由資料單位另行提供修正，不在本次遷移中猜補；新表數量及正式切換寫入位置須依逐操作映射與放行證據收斂。

## L5：舊資料映射與新持久化責任

| 舊物件 | 舊用途／鍵 | 新概念與必須保存的事實 | 未決與風險 |
|---|---|---|---|
| QA_OPENDATA_STAT_AUDIT_FORM | 作業設定，QA_OPENDATA_STAT_KEY；PERIOD_KEY、FORM_KEY、SECTION、CHECK_STATUS | ReportConfig、First校方ReportCheck與Second內部任務候選映射；保留舊鍵及SECTION | 兩階段獨立已確認；Second實際結果來源／粒度待X08；不能把CHECK_STATUS=Y映射校方完成 |
| QA_OPENDATA_STAT_AUDIT_RESULT | 結果，AUDIT_RESULT_KEY；表冊鍵、UNIVERSITY_KEY、ERROR_ID、COMMENT | 學校期別表冊的有效回報＋不可變歷史＋實際操作者 | 無直接期別，需join FORM；缺校不能盲目按當前操作者學校回填；舊碼、重複Q08 |
| QA_OPENDATA_STAT_AUDIT_SIGNATURE | 核章，AUDIT_SIGNATURE_KEY；PERIOD_KEY、學校、HAVE_FILE、ENTITY_STATUS | SignatureSubmission＋當次核章要求與總表快照 | 單純有檔無法證明符合最新資料；舊核章版本如何起始映射Q08 |
| QA_OPENDATA_STAT_AUDIT_NOTIFY | 催辦彙總，AUDIT_NOTIFY_KEY；UNIVERSTIY_KEY拼字、期別、次數 | 舊彙總唯讀歷史；新Reminder及逐次嘗試 | 原NOTIFY_COUNT不是成功寄送數，不得換標籤冒稱ACCEPTED次數 |
| 上述四張 *_LOG | 異動欄位、TRX_*、序號 | 原始稽核保存＋新AuditEvent，保留舊來源識別 | 不假定每次主資料必有LOG；刪除前已記LOG也未必代表刪除成功 |
| SYS_B_FILE／SYS_B_FILE_LOG | FILE_KEY、DATA_KEY、FILE_PATH、FILE_SIZE及稽核 | 檔案證據metadata、checksum、儲存參照、提交／要求版本 | DATA_KEY在共用表可指不同主檔；只遷移已確認核章關聯，不把全檔案庫搬入此模組 |
| SYS_B_PERIOD／SBRD_UNIVERSITY_MTL | 期別、學校代碼／鍵與狀態 | 穩定主檔參照；檢核政策另外承載 | 學年不可替代學期；Current／ACTIVE是查詢條件，不等於刪歷史 |
| SYS_B_USER／GROUP／GROUP_MATCH | 操作者及群組 | 身分對照與表冊能力的來源證據 | IdentityServer主體不等同USER_NAME；同校共享完成不表示共享權限 |
| SBR_REPORT_DISPLAY／GROUP／OPERATOR／DISPLAY_CONTACT | 報表、排序、DataIdentifier權限與聯絡資訊 | 報表目錄、適用集合及資源授權adapter | 不允許前端指定任何reportId就呼叫任意Controller |
| QA_OPENDATA_STAT_AUDIT_FORM_VIEW | processing、active與使用者可見表冊投影 | 授權清單比對基線 | 每人可見清單與學校適用集合需分開；T01忽略predicate不能沿用 |
| QA_OPENDATA_STAT_FORM_CURRENT_STATUS | 學校進度、核章、催辦彙總 | 舊輸出characterization；新進度依明確校期適用集合計算 | COUNT非空Y/N可能重算、跨期join、核章只按年等差異不能當正確公式 |

### 新概念的必要約束（logical schema提案）

以下是必須被持久化或可可靠推導的資料，不預設一個概念就是一張新表，也不直接將容器原型當正式DDL。

| 概念 | 唯一性／必備資料 | 一致性要求 |
|---|---|---|
| CheckIdentity | 第一階段period＋school＋report唯一有效作業；若共表持久化須帶stage識別與約束 | 不以actor當歸屬；Second不能覆蓋First；不可跨校換parent |
| VerificationStagePolicy | period＋stage唯一；openTime、closeTime、發布日期來源／版本、參與者及核章政策 | First校方且須核章，Second內部且免核章；時間到期與完成／發布分開，不以期別主檔ACTIVE代替期程 |
| InternalCheckIdentity／History | period＋second＋內部檢核目標；粒度待X08；保存資料版本、內部操作者、完成事實與歷史 | 不借用校方回報或簽章證據；全部內部任務完成可投影準備公開；不直接改公開狀態 |
| CheckResponseHistory | check＋responseRevision；comment、dataRevision、actor、時間、來源舊鍵 | 歷史不可被目前帳號停用刪除；修改新增版本，不覆蓋前次稽核 |
| WithdrawalEvent | check、被撤回的response參照、操作者、時間、前後版本 | 原回報保留；目前有效參照解除，狀態回PENDING；撤回事件、進度／總表版本與稽核同交易；重送不重複扣數 |
| BatchOperation／ItemOutcome | operation識別、主體、parent、請求摘要；operation＋原始index唯一；每筆輸入及處理狀態／Status | 每筆成功與回報／稽核／逐筆結果同交易；單筆失敗不回滾其他成功；作業故障仍可對帳已提交項目，不盲目重做 |
| SignatureRequirement | school＋period＋requirementRevision；所依據表冊資料／回報版本集合 | 解鎖當下或任一受影響表的變更使該校舊核章不再滿足目前義務；不改其他表完成狀態 |
| SignatureSubmission | submissionId及attemptId唯一；同校同期同requirementRevision可有多次歷史提交；另有唯一的目前有效組指標 | 全組檔案、metadata、要求完成與進度必須一致；刪單檔使目前組失效；舊檔不能關聯到新要求充數 |
| UnlockGrant | grant ID、school、period、First、範圍、原因、授與者、對應期程、建立時核章要求與消耗事實 | 解鎖立即使原核章失效，未修改仍須重核章；期限跟隨合法期程調整；成功再次上傳不鎖定；不提供提前重新鎖定，不代校回報、不跨期 |
| SourceChangeReceipt | sourceSystem＋sourceBatchId唯一；配對逐筆前後版本及套用結果 | 不接受同批不同內容；亂序不得覆蓋較新版本；依可信順序而非字串大小比較 |
| Reminder／Attempt | 請求識別、內容與收件快照、每次派送時間／結果 | QUEUED不算ACCEPTED；傳送後失聯可為UNKNOWN，重試須考量重複信 |
| AuditEvent | 實際subject、舊USER_KEY（若有）、操作、資源、前後版本、原因、request追蹤及時間 | 與核心成功操作同交易；避免將token、全文檔案或其他秘密寫入 |
| IdempotencyRecord | 主體＋操作＋目標＋requestId、語意payload雜湊、成功回應、到期 | 與成功操作一致保存；到期不刪來源批次及業務唯一約束 |

原表模型的 RPT_SEQ 為主要實體 PK、*_KEY 為常用應用鍵。WI-01-0007 的[實際基線](../read-only/snapshot.json)已確認 29 表欄位／PK 比對一致、另有 28 個 UK；擷取的 31 物件範圍內未找到 FK／trigger，不代表全庫不存在。這些 UK 不保證新任務的業務唯一性，詳見本地合成對照；不能把 *_SERIAL_KEY 當 SQL rowversion，或將文字 TRX_DATE 當已知 UTC。時間轉換、缺值／歷史歸屬仍需 X01／Q08 證據，禁止靜默截短或猜期別。

### 進度公式提案

對指定校期的第一階段，在授權外另有一個**全校負責表冊集合**。`totalCount`為該集合不同作業數；`completedCount`為對目前資料仍有效的完成作業數；`pendingCount=totalCount-completedCount`，且0≤completedCount≤totalCount。某操作者只見部分表冊時，學校總進度與個人清單數不同，API須清楚標示範圍，不把個人看不到的表冊直接剔除全校分母。只有全校totalCount>0且pendingCount=0才可下載核章總表，第二階段內部表冊不混入此分母。

歷史回報幾筆、ERROR_ID有幾種、帳號是否停用都不增加完成張數。問題備註不扣完成張數。是否有本次有效核章另列signatureState。第一階段仍欠檢核或有效核章者，到期保留未完成原因；不得清除已完成表冊或自動補核章。Second另按內部適用任務計數，核章不適用，內部全部完成即結束準備公開。零適用顯示「無需檢核」，不列紅／黃／綠且免核章。管理者可提前Close，未完成紀錄保留未完成，不刪已完成或改分母；作業中新增／移除適用表冊依[Q01集合調整裁定](decisions-applicability-changes.md)：保留其他表冊完成、移除保留歷史且退出分母，受影響校舊核章失效並由管理者確認一併解鎖；期程調整仍待Q01。

## 交易與外部副作用

| 流程 | 必須同一領域提交 | 外部失敗處理／需驗證 |
|---|---|---|
| 回報／修改 | 歷史、目前回報版本、必要核章要求更新、稽核、冪等紀錄 | 任何內部步驟失敗都不留半筆完成；以實際Repository路徑驗證 |
| 批次回報 | 依M17逐筆提交：該筆回報、必要核章要求更新、稽核、成功結果及去重紀錄在同一交易；各筆互不要求共同回滾 | 第N筆故障只回滾該筆，其他成功保留；失敗結果可查。重啟先依持久化結果對帳；未確定是否提交不得標為可直接重試 |
| 撤回已檢核 | 撤回事件、目前有效回報解除、PENDING狀態、進度／總表版本與稽核一致提交 | 舊回報、備註及實體證據不刪；撤回與上傳並行要決定先後，舊總表不能通過新狀態 |
| 核章上傳／重傳 | 新提交紀錄、全部檔案metadata、目前有效組指標、要求滿足與稽核 | bytes先安全暫存及確認可用；核心提交失敗後清理孤兒且原有效組維持；成功回應後不得找不到檔。不得宣稱檔案系統受DB交易回滾 |
| 核章單檔刪除 | 目標附件摘要與刪除事實、目前組失效、校級進度、待清理工作與稽核 | 先持久失效及清理工作，再刪除檔案內容；清理成功才回報已刪完，失敗可對帳重試；歷史下載不得讀被刪內容，不偽稱仍完成 |
| 供數異動 | 批次收據、精準配對狀態、受影響校要求版本、稽核 | 資料可見與事件發布邊界由供數契約保證；事件重送不重開第二輪；失敗不得出現部分配對被默默略過 |
| 解鎖 | 解鎖紀錄、新核章要求、舊核章失效事實、校期版本與稽核／冪等回應 | 原檔案與回報歷史保留；與回報／再次核章並行時版本判斷一致；成功再次上傳與舊解鎖消耗同交易 |
| 催辦 | Reminder、收件／內容快照、待派送意圖、稽核 | DB回滾不寄；SMTP接受後斷線不能宣稱絕對不重寄；保留UNKNOWN並按Q07處理 |

源資料異動識別本身不在Verification內重算；消費端須驗證批次可信與版本鏈，不能把隨機變化的檔名／時間戳直接當實際內容異動。

## L6：驗收追溯與現況

原E1–E15見 [前版驗收清單](../api-preparation.md)。下面補本輪新釐清的負向、並行及API行為。**所有正式API測試均NOT_RUN**；open案例先列前置裁定，不捏造預期答案。

| ID | Given／When | 判準 | 追溯／目前狀態 |
|---|---|---|---|
| AC01 | 同校A/B有某表讀權，A回報含問題備註；B讀取，另一無權限校帳號直接取name | 同校同一完成結果、actor=A；備註保留；跨校403且零寫入 | E1/E3、BR01/02；NOT_RUN |
| AC02 | 150校同表已完成；獨立供數證據只列甲乙；事件重送 | 僅甲乙該表待重驗，其餘148校、甲乙其他表及其他期不變；重送不多一輪 | E11/E12、BR03/04；SQL原型部分PASS、API NOT_RUN |
| AC03 | 核章後、截止前有權學校以單筆／批次修改或撤回檢核；另以直接附件／狀態輸入繞過授權；截止後再試 | 期限內合法檢核修改成功且目前核章立即失效；缺權、舊版本與截止後零寫入；output-only輸入不能改狀態；不靠曾上傳旗標鎖定 | [最新裁定](decisions-signature-replacement.md)、BR05/15；NOT_RUN |
| AC04 | 管理者分別給單表與整期grant；核對原核章失效、學校修改與重傳 | 範圍正確，解鎖當下舊核章立即過期、表冊完成不變；新總表及上傳後恢復完成，重傳不鎖定；一般截止前修改不依賴grant | E14/E15、BR06–08；原型部分PASS、API NOT_RUN |
| AC05 | 解鎖但未修改；合法延長／縮短期程；嘗試提前重新鎖定 | 解鎖當下原核章立即失效，全部表冊已完成者由綠轉黃且仍須新總表／核章上傳；期限跟隨新期程；不提供提前重新鎖定，舊核章不自動恢復 | [Q03已確認](decisions-admin-unlock.md)、BR08/10/17；NOT_RUN |
| AC06 | A/B讀同etag後同時回報；核章與來源異動交錯 | 一個舊etag寫入ABORTED；不得覆蓋；來源先到則舊總表上傳拒絕，上傳先成功則隨後過期 | E2/E7/E10、K04/K05；NOT_RUN |
| AC07 | 同requestId同payload重送、不同payload重送、不同主體重送、保存期限外重送 | 保存內同請求不重做；不同內容INVALID_ARGUMENT；主體不共用結果；期限外仍守業務唯一性 | K04、AIP-155；NOT_RUN |
| AC08 | 合法同校批次混入無表冊權限／舊etag／第N筆儲存失敗；另測整體無parent權限或重複目標 | 前者逐筆失敗且該筆零寫入，其他有效項目成功保留；後者受理前整體拒絕、全部零寫入。逐筆錯誤不洩漏無權限資訊 | M17、E2/E10、F05；NOT_RUN |
| AC09 | 核章0/5/6檔、大小邊界、內容格式不符、同名、第二檔失敗、metadata失敗；同要求重傳與刪除其中一檔，注入檔案清理失敗 | 依Q05精確bytes及格式驗證；整次上傳失敗不變更目前有效組；成功重傳改用新完整組且不鎖定；刪除目前組任一必要檔即退回未完成，內容清除只保留摘要與稽核；清理失敗可重試且不假報已刪完，重傳完整組恢復 | E6/E7、BR05；NOT_RUN，依Q05與[最新裁定](decisions-signature-replacement.md) |
| AC10 | 舊重複結果、非已檢核碼、停用操作者、缺學校、跨年學期樣本 | 舊輸出另記characterization；新差異只能由核定D/K解釋；未知歸屬不直接完成 | E3/E4、T03/T05/T07、Q08；NOT_RUN |
| AC11 | 同校同期查詢全校進度、個人有限清單、第二頁與更換filter/token | 總分母不受個人可見清單污染；分頁穩定排序；變更查詢條件拒絕；每頁重新驗權 | E1、AIP-158；NOT_RUN |
| AC12 | 已全完成／缺表／只缺核章各催辦；SMTP失敗及接受後斷線 | 內容符合各原因；已完成SKIPPED；QUEUED/ACCEPTED/FAILED/UNKNOWN不混用；不把次數當送達 | E8、P03/T08、Q07；NOT_RUN |
| AC13 | 下載學校包、AllReports、歷史核章，錯誤期別或越權name | 權限、期別、版本、checksum及實際內容一致；錯誤不回路徑與其他校資訊 | E9、Q06/X04；NOT_RUN |
| AC14 | 新增及更新兩輪，在核心與LOG之間注入失敗 | 真正新寫入路徑原子回滾、可重試；legacy行為獨立記錄，不以原型SQL代替 | E10、T12/T13；NOT_RUN |
| AC15 | 欄位、etag、期別鎖定等錯誤；缺token／錯audience／無權限不存在資源 | error.code/status/details與03一致；ErrorInfo可機讀；IdentityServer實例測試通過 | X02、AIP-193；NOT_RUN |
| AC16 | 管理者於作業期間解鎖，分別在截止前／截止時後修改；期間內重新核章上傳後再修改與重傳 | expireTime對應合法調整後的作業期程結束；截止時後拒絕寫入且零異動；重傳不鎖定，但舊grant不得放大其原範圍；精確時間邊界以契約時間設定驗證 | M11、BR10；NOT_RUN |
| AC17 | 第一階段全校10表，A可見3表已完成，但另7表有1表未完成；A直接呼叫核章總表下載 | 拒絕下載且不能上傳完成核章；第10表完成後才允許下載；第二階段尚未完成不混入此門檻；一般資料包不自動套用核章門檻 | M13、BR12；NOT_RUN |
| AC18 | 管理者對校方ReportCheck直接Respond或BatchRespond，即使先建立解鎖 | 不允許代校回報、零寫入；管理者解鎖成功仍須由有權校方執行 | M14、BR13；NOT_RUN |
| AC19 | 學校請求Second內部清單／Complete；內部人員完成自己被指派的第二階段任務 | 校方PERMISSION_DENIED；內部完成保留實際actor，不建立核章要求；全部內部任務完成後READY_FOR_PUBLICATION | M15、BR14；NOT_RUN，任務粒度待X08 |
| AC20 | 作業期程結束，First有未檢核表或尚欠核章；其他學校已完成；Second已內部完成 | 未完成者保留原因、不自動完成；不反轉其他校或個別已完成表冊；Second不因沒有附件而列未完成 | M12/M15、BR11/14；NOT_RUN |
| AC21 | 第一階段上傳完成尚未到公開日；第二階段內部完成；或公開日已到但仍有未完成 | 檢核結束／準備公開與已公開分開；前兩者不能由Verification直接提前公開；未完成時發布範圍依Q10核定後驗證 | M15、X08/Q10；已知部分NOT_RUN，未決部分BLOCKED_ON_DECISION |
| AC22 | 全校10張已完成、尚未核章上傳；校方撤回其中1張，同校另一有讀權帳號查進度 | 該表PENDING，全校完成9／待檢1；舊回報與備註及撤回actor可追溯；舊總表不能下載／上傳結案；重新完成後才可取得新版本總表 | M16、BR15；NOT_RUN |
| AC23 | 撤回與上傳並行；另測核章後未解鎖、期限後、跨校或管理者代校撤回 | 撤回先成功則舊快照上傳失敗；上傳先成功後合法撤回仍可成功且同步使核章失效；其餘未授權／超期請求零寫入；同requestId撤回重送不再減完成數 | M16、[最新裁定](decisions-signature-replacement.md)、M11/M14；NOT_RUN |
| AC24 | 10筆批次，第4筆可辨識的儲存失敗，其餘皆符合前置條件；取得Operation終態並補做失敗項 | 成功9、失敗1、pending0；metadata能以原始index定位第4筆及標準錯誤；原批次重送回同Operation；新請求只補做第4筆，不再寫其他9筆 | M17、BR16、AIP-151/193；NOT_RUN |
| AC25 | 批次處理器在部分提交後中斷；重啟；其中成功項後續被合法撤回，或剩餘項已跨截止 | 不回滾其他成功，逐筆對帳後只續做未完成；成功項不因重播又變完成；截止後項目失敗並有結果；Operation歷史成功與目前資源狀態可分辨 | M16/M17、BR10/15/16；NOT_RUN |

## M18–M20：即時進度與 legacy UI 補充驗收

以下案例仍為 NOT_RUN；UI 以[06](06-ui-and-progress.md)角色對照為準。即時延遲與斷線門檻須先由 X09 量測及審查，不能只確認有刷新程式就標 PASS。

| ID | Given／When | 判準 | 追溯／目前狀態 |
|---|---|---|---|
| AC26 | 四校各10表：甲0完成、乙4完成、丙10完成未核章、丁10完成且本次核章有效；讀取該期全校進度 | 四校均列出；依序紅／黃／黃／綠，文字與數字一致；丁只有舊過期附件時不得綠。另以零適用樣本驗證「無需檢核」、不列三色且免核章；查詢失敗不可填0冒充零適用或判綠 | M18、BR17、UI-P01–06；NOT_RUN；零適用依[Q01裁定](decisions-progress-and-close.md)已確認 |
| AC27 | 管理者開啟150校進度；另一帳號回報、撤回或上傳，逐種變體執行一次；另測失聯及恢復 | 變更確認提交後，在X09核定延遲內自動反映數字、核章及顏色；不要求人工重整；不影響其他校；失聯標非即時，恢復重新驗權，不能拿舊綠色冒稱最新 | M18、K09/X09；NOT_RUN，門檻待核定 |
| AC28 | 管理者選定P1、既有表冊R，分別以First／Second建立作業；另測學校直接建立、非法階段與跨期篡改 | 正確期別／階段的設定與任務彼此隔離；學校及違規請求零寫入；建立作業不等於任何學校已完成 | M19、BR18、F02；NOT_RUN |
| AC29 | 具權限校方在開放期間，對目前版本未檢核表按「正確無誤（快速檢核）」；鎖定／過期／舊版本各自負向執行 | 成功只完成該表，保留actor與歷史、空問題備註；與一般檢核使用相同規則；負向零寫入，不能藉快速入口清掉歷史問題 | M19、BR01/02/18；NOT_RUN |
| AC30 | 明確勾選10張表，執行「完成檢核」且第4筆失敗 | 呼叫批次檢核而非管理Close；只作用選取範圍，9成功1失敗可辨識與補做；未選取／其他校期／其他階段不受影響；進度仍黃且未達核章門檻 | M19、M17、AC24、BR16/18；NOT_RUN |
| AC31 | 管理者於截止前且仍有學校未完成時使用「作業完成」關閉指定表冊作業；另測校方直呼該管理入口 | 允許提前Close；指定作業停止後續檢核，未完成保留未完成，已完成／歷史及其他範圍不被改寫；不得新增學校回報、核章或發布；校方拒絕且零寫入。學校核章上傳無第二個完成命令，但仍可於開放期限內重傳或刪檔 | M19、F04、BR05/13/18；NOT_RUN；提前Close依[Q01裁定](decisions-progress-and-close.md)已確認 |
| AC32 | 分別以學校、管理、內部檢核角色開啟First／Second功能並直接呼叫對應API | 提供06所列的角色功能；學校不能Second檢核，管理者不能代校，Second不要求列印／上傳核章；內部多選契約依K10核定後逐筆驗收，不混用校方batch parent | M19/M20、BR14/18、X08/K10；NOT_RUN，內部批次待審查 |

既有 [SQL容器模擬](../simulation/README.md) 的18項檢查只涵蓋當時20物件、SQL查詢與候選狀態原型；本輪沒有重新執行，也沒有測到新補SYS_B_FILE_LOG、新API、Google契約、真token、實體檔案／郵件。模擬資料不等同獨立的正式舊輸出預期值。

M11–M15新增的期程邊界、全校下載門檻、禁止代填與Second內部流程亦未由前輪18項SQL模擬驗證；AC16–AC21為新增驗收規格，不是測試成功證據。

M16/M17的撤回、部分成功、長作業逐筆結果與重試亦尚未執行正式測試；AC22–AC25與更新的AC08是待實作驗收情境。

進入實作前需完成核心Q裁定、X01/X02/X03所需證據、獨立預期值與切片邊界；每片要跑新增／更新兩輪、正式同等寫入路徑及故障回滾。切換十項仍引用前版cutover表，不在本輪假稱放行。

## 補充物件：SYS_B_FILE_LOG

由SysFileService的帶LOG基類及SysFileLog Repository確認引用；不是僅按名稱推測。以下欄位最初取自 `IP_Web.DataAccess.IP/IP.edmx` SSDL；後續 WI-01-0007 已完成現行 metadata 欄位／PK 比對，UK 另見實際基線及本地對照庫。

SSDL Key：RPT_SEQ；這是模型快照，不是現行DB約束查詢。

| 欄位 | 型別／長度 | Nullable | 生成方式 |
|---|---|---|---|
| RPT_SEQ | int  | false | Identity |
| FILE_KEY | varchar 12 | false | 未標示 |
| FILE_SERIAL_KEY | int  | false | 未標示 |
| DATA_KEY | varchar 12 | false | 未標示 |
| FILE_ID | varchar 100 | false | 未標示 |
| FILE_NAME | varchar 150 | false | 未標示 |
| FILE_PATH | varchar 150 | false | 未標示 |
| FILE_SIZE | int  | false | 未標示 |
| ACTIVE | varchar 1 | false | 未標示 |
| TRX_MODE | varchar 10 | true | 未標示 |
| TRX_DATE | varchar 19 | false | 未標示 |
| TRX_USER_KEY | varchar 12 | false | 未標示 |
| TRX_USER_SERIAL_KEY | int  | false | 未標示 |
| LOCAL_HOST_IP | varchar 15 | false | 未標示 |
| LOCAL_HOST_NAME | varchar 100 | false | 未標示 |
