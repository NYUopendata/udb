# 學術專長 AI 遷移：設計與執行約束

[驗收規格](acceptance-spec.md) · [作業說明](operations.md) · [現況調查](integration-analysis.md)

日期：2026-11-05。狀態：本輪CLI執行範圍完成，詳見[交付盤點](delivery-audit.md)。使用者已授權按兩份文件完成，並在每個明確邊界盤點、更新worklog／handoff及原子提交；不推送。各工作包實際進度見 [handoff](handoff.md)，未驗收項不視為完成。
權威來源為 `core/design/ulist-expertise-ai/` 這兩份文件；`view/ulist-expertise-ai/` 為相同內容投影。計畫登錄於 `plan/backlog/ulist-expertise-ai-migration`。


2026-11-05最新範圍決議（優先於下列舊工作包與契約）：本輪僅確保CLI可讀案、執行AI審查、保存結果、查詢、續跑及匯出。報價設定、費用／用量管理、收據功能與其新增驗收全部延後，不作執行前置。核價、費用核對、例外確認及交接可由人工業務流程處理，不再為此新增自動化。既有已提交且支援執行的內部紀錄保留，不展開移除重構；只修妨礙CLI完成作業的缺陷。網站、正式切換／退役及額外部署演練維持延後，不擴大本輪範圍。

## 1. 目的與範圍

將 Python 三層審查移植至 .NET 10 ulist CLI，完成讀案、AI審查、續跑、查詢、Excel匯出及既有Python成果承接。

2026-11-05使用者調整：本輪以CLI能完成作業為交付目標；網站整合與Windows網站驗收延後，不作CLI完成前置。正式切換與Python入口退役另依明示資源及作業授權執行，不以CLI驗收宣稱已完成正式作業。

| 範圍 | 必須交付 |
|---|---|
| C01–C03 | 凍結基準；依明確範圍讀取正常／錯誤教師案件。 |
| C04–C08 | 35字檢查、Decision、Responses、分類／備註策略及個資遮蔽。 |
| C09–C12 | CLI、重試與恢復、AI作業保存；用量／費用管理及收據新增工作延後。 |
| C13–C16（CLI部分） | AI一案多分類、審查Excel、等價測試；網站人工結果連案及額外部署／回滾演練延後。 |
| E03、E05（延後） | 網站新案／人工來源及EF／LOG整合延後。已完成且CLI依賴的nullable SQL結構與來源核對保留，不因延後而移除或回填歷史資料。 |
| E08（延後） | 網站人工派工與完成數整合延後。CLI自己的案例／job計數仍須驗證。 |
| B04；E14另次作業 | CLI提供既有Python成果report／commit及修復對帳；正式承接收據及Python入口退役另次執行，保留離線基準與原成果。 |

暫緩 E01/E02/E04/E06/E07/E09–E13/E15/E16、B01–B03/B05/B06：網站AI顯示／採納、採納併發、差異作業重構、學校版AI匯出、自動預算停止、效能最佳化、AI選項子表、自動清理、自動放行、第四層、歷史回填／去重／搬移。第四層研究、混淆矩陣、小數欄位及issue #333亦不納入；暫緩項不是交付前置條件。

## 2. 六要素

| 要素 | 執行約束 |
|---|---|
| **Outcome** | 完成上述CLI範圍與適用D／AC：五個命令可完成實際作業，含失敗恢復、歷史成果承接及全量Excel。網站延後項不列CLI完成門檻；CLI就緒與正式切換／退役分開記錄，未執行不得標完成。 |
| **Verification Surface** | 固定Python基準與API回應、CLI實際輸出、隔離SQL、B04 manifest、CLI部署／恢復證據；每個案例及獨立變體保存結果、來源指紋與證據位置。 |
| **Constraints** | 除使用者明示的AI備註75字純文字限制外，不改凍結判準；不猜案件來源、不改寫歷史人工結果；保留多錯誤、授權、交易、LOG及未知費用。既有未提交成果不得覆蓋或混入。 |
| **Boundaries** | 僅操作下節資源及選定功能；依使用者授權實作並按邊界原子提交，不推送。正式寫入、付費呼叫與停用入口須先滿足D18及明確作業設定，不因執行授權省略前置驗收。 |
| **Iteration Policy** | 先固定契約與可偵測缺陷的RED，再實作、逐案驗收；每次失敗保存證據，定位原因後修正並重驗失敗項與受影響回歸。前置未通過不得推進相依工作；有範圍內可行修正就續作，不以刪案例、改基準或放寬斷言取得通過。 |
| **Blocked Stop Condition** | 必要來源／設定／環境缺失、規則衝突，或已查核與嘗試後無範圍內可行修正時，停止受影響工作。回報案例、實際失敗、已嘗試方法、所需決策／資源／擴張及恢復條件；獨立工作可續作。B04允許的單筆例外不等於全案阻擋。 |

## 3. 操作邊界與基準

| 資源 | 允許範圍 |
|---|---|
| 文件與追蹤 | 本worktree的 `core/design/ulist-expertise-ai/`、對應 `view/` 投影及既有計畫入口；research F4僅作唯讀寫法參考。 |
| 產品工作 | `src/ulist-cli/`、`docker/ulist-import-mssql/`；`slnOpenInfo/` 及網站EF／LOG專案本輪不修改。每工作包開始先列實際檔案與既有變更；其他表冊、差異演算法及Store重構排除。 |
| 基準來源 | `spike/decision-api` 的commit `096546cfc`（PR #334）、實際Python成果與manifest；唯讀凍結版本、依賴及SHA256。40項原測試是基礎，不代替新增驗收。 |
| 工具與環境 | Git唯讀查核、Python離線回放、.NET build/test、假HTTP、隔離SQL；網站Windows/.NET Framework驗收延後。正式DB先唯讀核對schema、部署路徑與資料範圍。 |
| 執行證據 | 去識別摘要存 `core/design/ulist-expertise-ai/evidence/`；敏感快照、API原始回應及密鑰留在明示且受控的位置，不進Git。作業開始前固定artifact目錄及存取方式，保存期限不得猜定。 |

現況SQL與筆數須於執行前重查。正式沒有OPERATION／ROW_MAP而開發Store仍依賴它們的差異，須核對實際部署路徑；不得藉本案新增這兩表或重構該Store。

## 4. 條件與必要結果

| ID | 條件 | 必要結果 |
|---|---|---|
| D01 | 讀取指定年度、section、來源、批次的ACTIVE=Y且CHECK_STATUS=N案件 | 年度／section必填，period唯一解析；批次去重且來源一致，案件不重複、筆數與expected-count一致才建立RUN。歧義／缺批次拒絕，不新增學期要求、不寫死16,720。 |
| D02 | 案件來自正常或WRONG教師，或同教師有多案 | 依DATA_SOURCE取得正確原文，以QC.RPT_SEQ識別案件；不只用TEACHER_KEY猜案、不讀人工答案作AI輸入。 |
| D03 | 計算35字規則 | ASCII英文字母0.5，其餘Unicode碼點1；不trim，超過35才K。非BMP不按UTF-16長度計算。 |
| D04 | 合併K與模型分類；使用choice／predicate | K不送Decision選項；K移除A但保留其他錯誤。拒答／錯誤不因K轉成功；REVIEW、未知碼、閾值及機率語意依凍結truth table，不強制獨立機率加總為1。 |
| D05 | 產生single／per-option備註 | 保留逐選項job、引文、supported、needs_review及錯誤優先序；single遇多分類拒絕且零HTTP。原文引用必須連續、欄位正確。AI生成備註須為1至75個Unicode碼點、純文字，禁止表情符號；違反即無效，不刪符號或截斷後當成功。人工既有200碼點及SQL UTF-16容量規則不變。 |
| D06 | 建立API輸入及保存回應 | 只送準則、去年／今年專長、選項與K計算；姓名遮蔽，教師鍵及人工答案不外送。原始回應與usage先保存，解析／引文失敗仍可追溯。 |
| D07 | prepare重送、run續跑或設定改變 | prepare自動載入部署設定中的分類／備註方法與模型；缺失或無效時拒絕建RUN，不猜預設模型。RUN凍結實際設定、案件、原文、規則／方法／模型與hash；同RUN_KEY重送取既有RUN，不同判準另建RUN；部署設定更新不改既有RUN，續跑使用原快照。已成功job零新增HTTP；同RUN只一協調程序，失鎖停派工，HTTP不持SQL長交易。 |
| D08 | 429／暫時5xx、401／403、拒答或結果未知 | 暫時錯誤遵守Retry-After及有限嘗試；致命／設定錯誤停止新增派工，已在飛行者可收尾。拒答不自動重送；未知呼叫須明示重試並記原因與可能重複費用。 |
| D09 | 每次API嘗試、取消或DB／檔案中斷 | 先記Started，每次重試新增ATTEMPT；保存回應後才更新彙整。usage缺失不填0，費用含失敗與重試；提交不明、Unknown／ArtifactPending以收據及hash對帳，不覆寫成功結果。 |
| D10 | 部署資料結構或批次remove | 只新增AI_RUN／RESULT／ATTEMPT及選定nullable欄；沿用QC、QCT與LOG。維持RUN_KEY、RUN+QC、RESULT+stage+option+attempt唯一性；FK不cascade刪人工／AI證據，remove有依賴即阻擋。 |
| D11 | CLI讀案及原文快照；網站新案關聯延後 | CLI只使用有證據的來源，未知不猜補；歷史NULL不回填／去重／收緊約束，完整原文先快照、不截斷。網站新QC／QCT寫入與人工連案延後。 |
| D12 | CLI多分類及AI完成 | D與K可並存，A與錯誤互斥；AI不寫QCT／CHECK_STATUS，無採納入口。既有SQL可空／同案FK保留；網站人工防重、交易及LOG整合延後。 |
| D13（延後） | E08網站派工計畫數／完成數 | 核對QC_USER_KEY等業務欄，兩者同年度、section、來源、學校、ACTIVE及可證實批次集合；按案件去重，AI成功不算人工完成。範圍無法唯一界定即回報，不猜舊NULL批次。 |
| D14 | CLI status／export或既有命令相容 | 案例與選項job分列；export零HTTP，中立／AI／人工欄、標黃原因、逐選項備註與基準一致。Excel防公式執行；既存人工欄不得直接覆蓋，覆寫須明示且備份；只提供內部review格式。 |
| D15 | import-python report／commit | 以manifest、hash、原文、規則及case→QC唯一映射承接；只寫AI表且零HTTP。過期保留歷史標記，歧義／缺檔列例外；成功加例外等於總數，重送不重複。缺usage標LegacyPython/Incomplete，不補造。 |
| D16（延後） | 網站整合與跨框架共用 | 保留學校授權、POST／防偽保護及既有人工流程；Framework 4.8不得引用net10 assembly。透過DB契約／相容DTO，共用庫須驗證相容，不連帶升級網站。 |
| D17 | 宣稱Python等價 | 同資料集合、固定回應結果、報表語意逐欄比對；不比xlsx二進位或兩次真實模型逐字輸出。移除硬編碼DB、模型設定化、逐次紀錄、多選結構、獨立export、固定檔名及AI備註75字／禁止表情符號為刻意差異，分別驗收。 |
| D18 | 執行部署或真實API smoke | 先完成CLI適用的隔離DDL重入、備份／還原與回滾演練；明示模型、批次、預期筆數、artifact與人工預算。先expand nullable結構再部署；DDL不由run自動執行，無預算自動停機。 |
| D19 | 正式回滾或B04修復 | 停新RUN，退相容程式，保留新增表、人工與AI證據；禁止整庫還原覆蓋後續人工工作。B04以manifest辨識，優先修復，不批次刪已引用結果。 |
| D20 | E14退役Python正式入口 | CLI與B04驗收後才停入口／排程並更新作業文件；另次變更保存清單與恢復步驟，凍結程式可離線回放，原成果不刪除。 |

## 5. 必要契約與輸出

| 對象 | 必須固定並保存 |
|---|---|
| CLI | `expertise-review prepare/run/status/export/import-python`；既有expertise-diff／export-errors語意保留。不提供 `--decision-method`、`--decision-model`、`--remark-method`、`--remark-model`；由部署設定統一管理，prepare與status顯示實際採用的方法／模型。參數、預設值、help、stdout JSON、退出碼一致；log走stderr，stdout無原文／密鑰。 |
| 作業 | 範圍、預期／實際筆數、規則與原文快照、方法／模型、設定及schema版本、hash、RUN狀態、案例與job計數。 |
| AI結果／嘗試 | RUN與QC關聯、完整多標籤及逐選項備註／狀態、複核原因、並行版本；逐次stage／option／attempt、request ID、錯誤、耗時、usage、費用／幣別／價格版本、artifact路徑及hash。 |
| 已有SQL來源契約（網站映射延後） | QC的IMPORT_BATCH_ID、SOURCE_ROW_ID、BASELINE_PERIOD_KEY、BASELINE_TEACHER_KEY、BASELINE_DATA_SOURCE；QCT的QC_RPT_SEQ、AI_RESULT_ID及對應LOG欄。未知留NULL；網站EF／LOG程式映射延後。 |
| 報表／承接 | 預設「自動化學術專長審查結果.xlsx」；B04核對manifest、成功／過期／歧義／缺檔／成本不完整數、例外與提交收據。 |
| 驗收 | AC及變體、受測版本／fixture hash、命令／環境、預期／實際、pass/fail/blocked、證據位置與刻意差異。敏感原文不放公開摘要。 |

W02／W03／W08實作前分別固定方法truth table與fixtures、SQL型別／collation／容量／索引／JSON schema、CLI參數及退出碼契約；未知設定保留待決，不依實作方便改判準。Domain不依賴HTTP／SQL／Excel；Application負責流程，Infrastructure負責外部整合。

## 6. 執行順序

| 工作包 | 前置 | 通過後才能交接的結果 |
|---|---|---|
| W01 基準凍結 | 無 | Python／CLI／部署／schema指紋、既有改動分類。 |
| W02 等價契約 | W01 | truth table、去識別fixtures、固定回應與刻意差異。 |
| W03 結構契約 | W01 | 三張AI表、選定nullable欄與隔離重入；保留既有人工資料，網站相容驗收延後。 |
| W05 Domain策略 | W02 | 固定fixtures逐欄等價。 |
| W06 SQL與執行器 | W03、W05 | 範圍、鎖、續跑、提交不明對帳及逐次紀錄。 |
| W07 API adapters | W02、W06 | 假HTTP成功／失敗與CLI執行；報價、費用及收據新增工作延後。 |
| W08 CLI與Excel | W06、W07 | 五個命令入口、輸出與參數契約。 |
| W09 新案關聯（延後） | W03 | E03／E05網站與EF／LOG整合，不作CLI前置。 |
| W10 派工完成數（延後） | W09 | E08網站人工計數，不作CLI前置。 |
| W11 Python承接 | W06、W08 | B04 report/commit、重入、總數守恆與零HTTP。 |
| W12 CLI驗收演練 | W08、W11 | CLI讀案、執行、保存、查詢、續跑及匯出可完成；不依賴W09／W10或Windows網站驗收。 |
| W13 正式切換（另次作業） | W12及明示作業資源 | 受控部署、B04收據與觀察。 |
| W14 Python退役（另次作業） | W13 | E14入口／排程／文件切換與恢復證據。 |

W04歷史關聯修復暫緩。工作包保持可獨立檢查的變更邊界；未執行不標完成，沒有證據的前期調查不算驗收。
