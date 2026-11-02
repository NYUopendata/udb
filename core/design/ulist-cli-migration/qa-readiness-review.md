# QA實作準備度審查

日期：2026-11-02。受審基準：`c8bcbd6d5`，標準workbook design_revision=3。範圍為遷移規劃與實作準備度，不是產品驗收；本次未修改受審業務契約，未開始產品實作。

## 判定

**有條件可開始：WI00契約收斂、WI01獨立建置與已明確的純primitive可以進行；尚不可把整份計畫當成四命令全面實作的固定規格。**

目前6項發現：4項高優先、2項中優先，均列明受影響邊界及解除條件。這些多為設計補齊與證據查核，不需要使用者重新決定section、教師不去重、代理姓名或其他已回答事項。QA提出的修正方向不等於已改寫契約；依程式即可釐清的部分由實作前置工作處理，只有真正改變業務結果時才提出具體差異。

| 工作 | 可進行範圍 | 進入／交付條件 |
|---|---|---|
| WI00 | 可立即收斂契約、盤點與固定期望值 | 依本頁逐項補齊，不以文件validator通過代替語意審查 |
| WI01 | 可開始獨立solution、ports及ImportSection／PostalCode等明確primitive的純測試 | 固定可重現SDK／Seed供應；尚有歧義的primitive先固定正反例再實作 |
| WI02 | reader小範圍探索及無DB原型可做 | 完整converter交付前關閉QA-02及其QA-06案例缺口 |
| WI03 | 可整理既有DDL封存、合成seed及模型測試庫草稿 | 相容性庫與實寫驗收前關閉QA-03；不得以寬鬆schema通過 |
| WI04／WI05 | 純規則characterization可做 | 端到端匯入前關閉QA-01～04及相應QA-06案例；不得宣稱現已具備實寫判準 |
| WI06 | 可依既定NULL真值表作純比較測試 | QC寫入需期間baseline、schema、receipt契約及X系列獨立期望 |
| WI07 | 可整理三路投影與合成例子 | 缺職級等行為須先解QA-01，並固定重建介面、schema與M系列判準 |
| WI08 | 可分析BookModel與已找到的View | 解除QA-05錯誤缺件描述，完成版本參數化、排序字典、授權及渲染環境查核 |
| WI09 | 尚不可驗收／發布 | 相關發現關閉且T0～T6有實際證據；目前沒有新產品測試通過證據 |

此表說明工作項目中哪些前置部分可先做，沒有把原計畫WI00→WI01等完成依賴標成已滿足，也不授權啟動並行agent或正式部署。

## QA-01／高：部分規則與驗收的處置尚未收斂

證據：[架構規則](architecture.md) UL-R04／UL-R13及錯誤分類、[命令契約](commands.md) create-material-view、[驗收](acceptance-plan.md) R04／R08／M03、[primitive建立結果](primitive-design.md)。

- M03把職級／字典缺失寫成「拒絕／阻擋」，但命令契約要求保留原篩選。實際[FrmTeacherQuery](../../../ImportExcel/Ulist/FrmTeacherQuery.cs)第117～123行，系聘為LEFT JOIN，SL3.ACTIVE條件註解；第157～161及194～198行，院聘／行政卻要求SL3.ACTIVE=Y。缺職級的系聘列可能保留、院聘／行政列被濾除，不能共用「全部拒絕」expected。
- UL-R04名稱要求校本部，但R04要求保留Where==null未報錯；[CheckUniversityComment](../../../ImportExcel/Ulist/FrmRptQueryImport.cs)第1642～1646行確實如此。規則應明列相容結果及診斷，不讓實作者依名稱自行修正業務結果。
- IssueDispositionPolicy只有分類原則，尚無各RuleId／階段的完整處置對照。例如Indeterminate、電話空值、郵遞區號錯誤及儲存超限，分別如何進正常候選、WRONG、Issues與exit code，仍須具體映射。

影響：同份來源可能被不同實作者判成不同DB結果；純primitive格式失敗也可能被錯當整列拒絕。

解除條件：WI00建立RuleId×階段×結果→列處置／錯誤表／輸出資格對照，附程式成員及手寫expected。M03至少分系／院／行政三路，校本部與年限匯入／輸出分開。依已確認程式優先收斂，不擴張人工QC政策。

## QA-02／高：Python與CLI共用的sidecar與身份計算仍是概念契約

證據：[source-standard](source-standard.md)產物清單、[architecture](architecture.md)batch identity；`contracts/`目前只有[標準表頭契約](contracts/standard-workbook.v1.json)，沒有完整manifest／provenance／result樣本或等價逐欄定義。180欄對照是格式模板映射，不能證明兩來源全部raw欄位的profile已固定。

缺少：SourceRowId的穩定組成、BatchId與內容fingerprint的分工、語意hash的排序與字串／decimal／NULL正規表示、年度／學期／來源／section在各sidecar的型別與一致性規則。workbook本身含BatchId，若再直接用含BatchId的workbook語意hash產生BatchId，可能形成循環；目前尚未明訂是否排除該欄或使用獨立識別碼。

影響：Python與CLI各自實作後可能無法互認；改輸入檔順序、重新封裝xlsx或修訂內容可能錯判重送。這不是要求對教師去重。

解除條件：WI00／WI02固定完整兩來源profile、可重讀的sidecar樣本及欄位契約；固定身份與hash演算法。至少手寫「同內容重新封裝」「同內容改檔案輸入順序」「單格變更」「重複內容但不同來源列」「空值與not_supplied」的expected，Python產物由獨立CLI契約測試消費。資料列內容hash不得用來刪除相同教師列。

## QA-03／高：有DDL封存，但不足以直接支援相容性實寫驗收

證據：[schema計畫](schema-and-database.md)第30～40、98～106行，以及[19表盤點](evidence/datatable-schema.json)。本次確認19表皆有`Docs/ERD/IP_114_PRODUCTION/tables/`封存，詳見[QA證據](evidence/qa-readiness.json)。

- [SYS_B_DEP_DET](../../../Docs/ERD/IP_114_PRODUCTION/tables/SYS_B_DEP_DET.md)封存為numeric(18,0)，與decimal來源／年限3.5案例仍有精度落差；不能只按decimal建測試表。
- 19份封存CREATE TABLE皆未帶IDENTITY宣告，但SSDL有StoreGeneratedPattern=Identity；目前寫入設計要求排除DB-generated RPT_SEQ。直接照封存建表再照計畫bulk，可能因RPT_SEQ非自動產生而失敗。
- 專長450→250、配號、字典來源、ledger唯一約束及指定批次切換仍待具體化；這些已列為原計畫缺口，並非QA新加業務需求。

影響：可能只在自製寬鬆模型庫通過，或第一筆bulk即失敗；不能證明實體相容。

解除條件：WI03逐表核對封存、SSDL與可取得的受控metadata，標出來源日期與刻意差異，釐清identity／allocator及精度處置。建立模型庫可先做，但相容性結論必須另有證據；沒有證據時只停止相依驗收，不擅自修改業務資料或正式schema。

## QA-04／高：提交未知與重跑後的公開結果契約未完整

證據：[commands](commands.md)第13～20行、[acceptance-plan](acceptance-plan.md) D09／D10及第112行。

- D10允許COMMIT後斷線且無法立即查到receipt，但exit 4只表示「未提交或已回滾」、exit 5表示「已提交」。持續無法查證的UnknownCommitOutcome沒有明確對應；不能冒充已回滾。
- exit 0允許「同一次操作已完成」，exit 2表示有品質issue。若首次有issue且已提交，重跑應否仍回2、如何保存原始結果，未固定優先序；目前可能讓自動化把未修正資料視為乾淨成功。
- D09描述只補報告，但命令尚未明示既有import如何選擇恢復、驗證receipt與重新產物；material重建也未明訂替換參數／版本衝突的完整介面。

解除條件：WI00／WI05固定執行狀態、資料提交狀態、issue狀態與exit code的對照及恢復呼叫方式，不一定新增命令。補「有issue批次重送」「提交未知且查證連線仍失敗」「報告已補齊再重送」「兩個重建競爭同一版本」的expected，保證不重複DML及不虛報rollback。CLI骨架可先做，公開回傳契約須在寫入流程完成前鎖定。

## QA-05／中：書冊View的缺件判斷錯誤，應使用已有封存

證據：[schema資產表](schema-and-database.md)與[decisions](decisions.md) Q07仍列「需取得定義」；但[ULISTBOOK_UNIVERSITY_LIST](../../../Docs/ERD/IP_114_PRODUCTION/views/ULISTBOOK_UNIVERSITY_LIST.md)已包含CREATE VIEW，標示產生時間2026-02-12T18:05:59。

該定義以五段UNION ALL組合公立一般／技專、私立一般／技專及空大，依SORTING_CODE等欄位排序，並硬編碼YEAR=114、IMPORT_TYPE=SECOND。它能作選校與排序分析依據；不代表third已可直接查這個固定View，也不代表當前正式庫仍相同。

解除條件：WI00／WI08把缺件改為「已有封存，待核對參數化及依賴字典」，補first／second／third與不同年度的選校／排序expected。不能要求使用者再提供已存在的檔案。字型、GemBox授權、字典及渲染仍是獨立未驗證項目。

## QA-06／中：64個CaseId是情境綱要，尚非64個可直接執行的測試

證據：[acceptance-plan](acceptance-plan.md) T0～T6及BDD矩陣、[execution-plan](execution-plan.md)各WI Verification Surface。

R13加權長度、R15郵遞區號已有明確輸入／結果，可直接細化；但R08僅稱「旗標反例」、R09只列角色名稱、M02稱「正確投影／固定排序」、B04稱「依契約去重／排序」，仍不足以獨立寫出assert。尚未列每個測試群組的確切專案／命令、必要真實依賴及允許替身；沒有新產品目錄或測試執行結果。

解除條件：在各WI動工前只細化該批案例，保留CaseId；給明確raw輸入、expected issues／DB投影／順序、一次主要操作、禁止副作用與獨立期望來源。WI01固定SDK、套件與測試入口；WI03固定Docker image／schema／seed。不要為了開工先補寫全部64個測試，也不要用新實作產expected。

## 已支持的設計與審查限制

可支持的方向：兩CLI獨立solution、Python與CLI責任分開、單列表頭契約、具名Apply、不可變class primitive、每教師來源列獨立、單一交易與來源對帳、四命令獨立。這些不需要重新詢問使用者。

本次實際執行文件validator，96筆來源hash、180個模板欄位映射、19表metadata存在、12表契約及64個CaseId唯一性均通過。這些檢查沒有驗證規則語意、DB寫入或測試案例可執行性。已安裝SDK含10.0.203／10.0.402；Kernal global.json指定10.0.100，未在本輪執行該專案restore／build，不能宣稱依賴供應已驗證。

本輪只做靜態程式／文件／DDL封存查核，未執行legacy WinForms、新CLI、Python產品轉換、Docker建庫、正式庫連線或DOCX渲染。未重新執行無產品變更的既有CLI回歸；舊回歸記錄不能作本案可實作或可驗收的替代證據。

## 下一輪的最小可交付批次

先在WI00關閉當批會用到的QA-01／02／04契約，再交付WI01獨立solution及明確primitive的有效RED→GREEN測試；同時可進行QA-03／05的唯讀證據整理，但不啟動並行agent。每個發現關閉時記錄修訂契約、具體案例及檢查證據，更新worklog／handoff，再作atomic commit。完整CLI與Docker驗收仍依原工作項目推進。
