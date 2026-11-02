# 遷移與執行計畫

## 當前與最終成果的區別

本輪工作是分析及產生可交接設計文件，並非立即實作四命令。規劃分支 `docs/ulist-cli-migration-plan` 已用P1／P2保存調查與設計；P3交付本計畫及驗收矩陣。P4補足OpenInfo下載與欄位對照。P5依使用者要求改回程式碼優先，文件僅參考，收斂六項決定。下列WI均未實作。

最終產品：Python將高教與技專原始檔轉成一致的12表Excel；獨立一覽表CLI提供import、expertise-diff、create-material-view、creat-book，且通過原始來源→標準表→隔離DB→錯誤結果與衍生產物的回放。

## 實作優先序

先完成與legacy等價的邏輯及功能，再考慮其他業務改善。各WI採「固定當批舊行為與明確例外→最小完整功能→新舊結果比對」；具名規則與primitive抽取服務於等價遷移，不新增整套框架或變更業務條件。QA查證隨相依WI完成，不以全部未來缺口關閉作為開始第一批的前提；確實影響該批正確性的缺口仍須先釐清。詳細基準見[程式碼優先](code-priority-decisions.md)。

## 共同執行契約

| 要素 | 固定要求 |
|---|---|
| Outcome | 每批是一項可獨立審查的能力，不把類別建立或文件存在當功能完成 |
| Verification Surface | 對應acceptance-plan CaseId、真實命令、exit code、receipt、結果diff與程式SHA |
| Constraints | 原始檔唯讀、身份可追溯、無靜默資料遺失、單一交易、規則不可由實作擅改 |
| Boundaries | 只改該WI允許的目錄／schema；不動資訊公開CLI、正式DB或他人stash／工作 |
| Iteration Policy | 固定判準→有效RED→最小實作→GREEN→相關回歸→交付；保留失敗證據 |
| Blocked Stop Condition | 權威不足、目標DB不符、身份／規則未裁定、契約需要放寬、連續無證據改善時停止受影響WI |
| Current progress | 每批完成／阻塞均更新worklog與handoff；完成且檢查通過才atomic coding commit |

不使用plan skill、plan runtime/state或排程。Markdown工作項目及Git歷史是本案進度介面。除非另有明示要求，不啟動多agent執行。

## 工作順序與依賴

```mermaid
flowchart TD
  W0[WI00 契約／來源／決策鎖定] --> W1[WI01 獨立建置與ports]
  W0 --> W2[WI02 Python標準化]
  W0 --> W3[WI03 SQL schema與測試字典]
  W1 --> W4[WI04 一校端到端匯入]
  W2 --> W4
  W3 --> W4
  W4 --> W5[WI05 全量匯入與恢復]
  W5 --> W6[WI06 expertise-diff]
  W5 --> W7[WI07 create-material-view]
  W5 --> W8[WI08 creat-book]
  W6 --> W9[WI09 完整驗收與獨立發佈]
  W7 --> W9
  W8 --> W9
```

可獨立工作只是相依分析，不代表已授權並行agent。先一校完整垂直流程，避免先做完所有parser／repository才發現端到端無法成立。

## WI00：來源與規則鎖定

- **Outcome**：本次raw清單、12表欄位、兩來源profile、IssueDispositionPolicy、身份及特殊規則有一致版本；依[decisions.md](decisions.md)逐項保留／修正／暫停。
- **Verification Surface**：15檔盤點重驗；缺值欄清單、表頭映射逐欄審查、N01–N12與R01–R19的具體期望資料草案；已下載的OpenInfo格式180欄對照及規格矛盾清單。
- **Constraints**：不把舊程式bug、舊人工整理或樣本尺寸當業務事實；不能把資料owner決策寫成agent已批准。
- **Boundaries**：本設計、contracts、profile草案及外部資料唯讀；無DB寫入。
- **Iteration Policy**：有歧義先以原始列與舊邏輯定位；增加可反駁案例後再收斂契約。
- **Blocked Stop Condition**：同一欄／身份有多種合法解釋且無決策；只停相依規則，不停資料盤點。
- **Current progress／commit**：PLANNED；完成後提交「鎖定一覽表來源及規則契約」，handoff列每個決策的依據與尚未覆蓋年度。

## WI01：獨立solution與公開邊界

- **Outcome**：`src/ulist-cli/IPWeb.Ulist.slnx`可獨立build/test/publish，四命令路由、Contracts及class參考型別primitive清楚；命令尚未實作時回NotImplemented而非成功。
- **Verification Surface**：T6依賴檢查；禁止參照ImportExcel WinForms、IPWeb.AccountingImport.Cli、Windows Forms、資料庫driver進Domain；兩個solution各自build，publish輸出互不覆蓋。
- **Constraints**：不得只在既有資訊公開Program.cs加四個子命令；不得依賴開發者絕對路徑。
- **Boundaries**：`src/ulist-cli/`、獨立CI／建置入口；Kernal來源唯讀，套件版本固定。
- **Iteration Policy**：先建最小ports及共用primitive（見primitive-design），以R17–R19驗證參考型別、不可變、共用格式與不去重；不為空抽象建多餘adapter。
- **Blocked Stop Condition**：Seed／OpenXML版本或依賴供應無法重現時，停止該adapter交付並記錄替代方案需求。
- **Current progress／commit**：PLANNED；提交「建立獨立一覽表CLI建置與介面」。

## WI02：兩來源Python標準化

- **Outcome**：單一Python入口處理實際xls與12份xlsx，產出精確標準Excel、manifest、provenance、錯誤結果。
- **Verification Surface**：N01–N12；全原始列分類守恆與header重讀；兩次語意checksum相同；源檔hash不變。
- **Constraints**：不查DB、不跑人員業務規則、不吞unknown columns、不覆寫raw、不產生隨機人員ID。
- **Boundaries**：`tools/ulist-normalize/`、profiles、標準契約及外部run目錄。
- **Iteration Policy**：先兩來源各一校小片段RED，再完整raw；錯誤回到來源座標後修profile或code，不能編輯raw避錯。
- **Blocked Stop Condition**：新表號／欄位／合併資料無規格、同時命中多個profile、必要檔缺失。
- **Current progress／commit**：PLANNED；提交「完成高教技專單列表頭轉換」，交接完整回放計數與所有未處理列。

## WI03：隔離DB與參照資料

- **Outcome**：獨立Docker SQL Server由CREATE SQL＋seed可重建19表與必要reference／ledger，schema-manifest可比對。
- **Verification Surface**：D01、D06；兩個fresh volumes重建；nullable／長度／precision／identity／PK／索引逐欄核對；SQL allowlist掃描。
- **Constraints**：不能用全nvarchar寬鬆表掩蓋正式限制；不能把模型庫標成正式相容；不執行plan-work刪除腳本。
- **Boundaries**：`docker/ulist-import-mssql/`、合成fixture與metadata；本run專屬DB／volume。正式schema只能使用既有受控匯出，若需新連線先取得相應範圍。
- **Iteration Policy**：schema差異先定位來源，不改DDL讓actual湊expected；缺參照逐項記錄。
- **Blocked Stop Condition**：DB身份非本run、實體DDL缺漏影響相容性、字典沒有來源；書冊View缺失只停書冊fixture。
- **Current progress／commit**：PLANNED；提交「建立一覽表隔離schema及驗收字典」。

## WI04：一校完整匯入垂直流程

- **Outcome**：兩來源各一所學校的12表由Python經CLI寫入隔離DB，含正常／拒絕／品質issue與Excel回報。
- **Verification Surface**：R01–R19、D02–D04、D08、D11；SourceRowId→實際DB鍵、關聯與錯誤逐值一致。
- **Constraints**：Domain Apply獨立可測；協調者不塞規則；同一SQL交易；不得先上全量才補錯誤報表。
- **Boundaries**：新CLI Domain／Application／Excel／SQL adapters及測試；不動legacy程式。
- **Iteration Policy**：針對交易失敗、缺母資料、系主管缺失先RED；每一則必要規則確認反例抓得到bug。
- **Blocked Stop Condition**：已核定處置無法實現、鍵配置不安全、欄位型別存在未解截斷／捨入。
- **Current progress／commit**：PLANNED；提交「完成一覽表一校端到端匯入」。

## WI05：全量、冪等與失敗恢復

- **Outcome**：完整13份raw回放、同批重跑、並行衝突、故障回滾與提交後報告恢復成立。
- **Verification Surface**：N01–N12全量；D05–D11；雙fresh DB語意相同、範圍外摘要不變、效能baseline。
- **Constraints**：不因跑很久放寬驗證；無issue遺失；技術失敗不回成功；不按TRX_DATE刪除回放。
- **Boundaries**：新CLI與converter效能／恢復部分、受保護證據目錄及本run DB。
- **Iteration Policy**：先看鍵集合／multiset／column diff再定位規則；每次重跑run-id不同，舊證據保留。
- **Blocked Stop Condition**：完整來源不可讀、獨立oracle與契約衝突、COMMIT結果無法新連線查證。
- **Current progress／commit**：PLANNED；提交「完成全量匯入與重跑恢復」。

## WI06：獨立expertise-diff

- **Outcome**：正常三路＋錯誤教師的差異報表／明示QC寫入，歷史與本次scope參數化。
- **Verification Surface**：X01–X07；同名多筆保留、legacy NULL語意、WRONG批次與同操作重送；獨立SQL期望集。
- **Constraints**：import不得自動觸發；不按姓名取第一筆；不截斷250字；不重設既有人工狀態。
- **Boundaries**：ComparisonService、QC repository、對應命令與驗收；不修改publication。
- **Iteration Policy**：先固定legacy比較真值表，再使用上一期公開snapshot；獨立期望計算保留程式語意，不做跨期人員身份。
- **Blocked Stop Condition**：上一期公開來源、期間關聯或QC欄位長度未解；不把人工QC生命週期列阻塞。
- **Current progress／commit**：PLANNED；提交「新增教師專長差異獨立命令」。

## WI07：create-material-view

- **Outcome**：三路教師查詢資料preview／原子替換scope完成，`SYS_RPT_TEACHER_QUERY`可重跑。
- **Verification Surface**：M01–M06；28欄／合法聘任multiplicity、範圍外不變與替換rollback。
- **Constraints**：不以CREATE VIEW冒充本功能；不發布、不清掉已檢核資料、不因字典inner join漏列。
- **Boundaries**：MaterialService、query／repository與獨立命令；僅目標projection範圍。
- **Iteration Policy**：先preview鎖定行集合，再測replace及故障；列數相同仍逐欄比較。
- **Blocked Stop Condition**：查詢專長長度或指定section／BatchId無法解析；教師不去重，不另設publication scope gate。
- **Current progress／commit**：PLANNED；提交「新增教師查詢資料實體化命令」。

## WI08：creat-book

- **Outcome**：明確scope經BookModel產出10校一檔DOCX及manifest，可在預定執行環境正確渲染。
- **Verification Surface**：B01–B09；原始資料→DB→BookModel→OOXML→渲染頁面；歷史DOCX只在等scope下比較。
- **Constraints**：只讀DB，無Windows對話框；產檔不代換字型，明示未驗證渲染；缺字／截頁不得通過完整驗收。
- **Boundaries**：BookAssemblyService、OpenXML adapter、字型／版型部署資產、外部輸出目錄；不改網站。
- **Iteration Policy**：先BookModel內容測試，再小fixture版面，最後完整scope；版面baseline變更要附原因及前後對照。
- **Blocked Stop Condition**：原出版SQL／校序定義缺失則停止相關查詢；實際字型不可用或跨平台renderer不支援版型則停止視覺驗收，不用替代字型結案。
- **Current progress／commit**：PLANNED；提交「新增一覽表書冊產製命令」。

## WI09：整合驗收與獨立發佈產物

- **Outcome**：四命令加Python在乾淨checkout與新容器完成整套回放，獨立publish artifact可重現；操作文件可由下一輪照做。
- **Verification Surface**：T0–T6全部適用案例、acceptance-summary、原始hash、teardown、兩solution建置測試與命令help／exit code一致。
- **Constraints**：不能用NotRun／Blocked填Pass；不能修改既有資訊公開CLI公開命令／artifact；不自動部署正式環境。
- **Boundaries**：獨立CI／包裝、SOP、受保護驗收證據與摘要。
- **Iteration Policy**：失敗回到負責WI修復並回歸，保留原receipt；不要為收尾而撤掉案例。
- **Blocked Stop Condition**：任何必要層級未驗證、清場未完成、文件與實際命令不一致。
- **Current progress／commit**：PLANNED；提交「完成一覽表CLI完整回放與交付」。

## 每次迭代如何繼續

失敗先分類：環境缺少→修環境並重跑原案例；資料不合法→確認disposition而非改raw；產品bug→最小修正；需求／schema衝突→記錄決策待確認，暫停受影響WI。每次記錄假設、改動、結果、下一個假設。

同一根因連續兩次修正仍未縮小差距，先停止盲改做因果分析；三次仍沒有新證據，留下blocked handoff與最小重現。這是迭代政策，不代表能證明需求不可行，也不影響已可獨立進行的工作。

## Atomic commit與交接格式

每個WI邊界在同一commit包含該能力的code／contract／必要test／非敏感證據索引、worklog及handoff。先selective stage，再檢查scope、build／tests／hook及diff；不得 `git add .` 把現有stash旁的檔案混入。程式測試失敗則不標done，保留未提交工作與blocked原因。

worklog記錄：日期、WI、Outcome、實際命令、exit code、證據路徑、驗證限制、決策。handoff記錄：最後完成WI與commit、未完成WI、讀取順序、下一步精確範圍、禁止操作、缺失資源、可重跑命令。當前commit的SHA由下一邊界或`git log -- <path>`取得，不為填入自我SHA反覆amend。

每個WI都更新進度；只有明示要求才push／開PR／部署。原先推送架構分支的授權不視為此新規劃分支自動發布要求。
