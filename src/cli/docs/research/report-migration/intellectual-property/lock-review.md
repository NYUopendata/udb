# 研4 1.0.0 鎖版審查

> 驗收補證發現來源精度判斷不完整：兩格 XML 為 1.0900000000000001。下述「最多兩位小數」僅是 reader 解碼結果，不是 XML 字面證據。見 numeric-source-review.md；1.0.0 基準保留，成功匯入驗收暫不成立。

依使用者四步目標進行；2026-10-04 核准 D01／D02／D04，並明示允許隔離驗收 IDENTITY(101,3)、Chinese_Taiwan_Stroke_CI_AS、模擬學校對照。正式 schema／reference 維持未驗證，不將離線驗收升格正式驗收。

## 本輪來源證據

重新讀取 contract 兩份來源，SHA 與先前記錄一致。高教315列，3465數值型與1575文字型儲存格；技專185列，2960文字型儲存格。皆無合併儲存格、公式、空白資料列或空文字儲存格。

不含說明列的4400個數值：高教2766個整數、5個兩位小數、1個一位小數；技專1628個整數。既有 SQL 目標為 numeric(20,2)，本次輸入可完全精確保留，故不新增四捨五入邏輯；超過容量／無法精確表示兩位小數時回報錯誤。這不宣稱涵蓋所有歷史格式。

## Gate 與可交付範圍

contract.yaml 1.0.0 為第一輪基準；候選文件移為正式名稱。可建立七階段骨架、RED 測試、expected graph，之後填充及離線验收。MSSQL adapter 必須查實際目標 identity 與文字欄位 codepage；不符即停止，不自行配 RPT_SEQ。原來源、歷史資料與正式資料庫保持不變。

## QA 設計審查

採契約的業務 BDD 與独立技術guard；B12拆成缺列／重複／未知方式，B18拆成重播與rollback。RED須是可建置後的行為斷言失敗，不將編譯失敗計入。錯誤碼、警告定位、列序與數值均須獨立預期，不複製實作計算expected。骨架階段只允許型別與接線，Core保留未實作；expected graph鎖定後才填充。

## 預期節點範圍

IntellectualPropertyCommand → IntellectualPropertyImporter → TrackedPipelineExecutor；七個 IntellectualProperty*Stage。Contracts 專屬 source／validated／business group／organization metrics／warning／ruled／shaped／write plan／commit result／outcome／data model；report-local warning state 與既有 AccountingSeedPipelineContext 並列注入。持久化採 IIntellectualPropertyPersistence，兩 adapter 與專屬 DataTable。ReadSource 僅經 IUniversityQueryService 讀 reference；Commit 才透過 IAccountingDbContextFactory／ISysSequenceService 進行交易。禁止新增通用框架與第二入口。

來源讀取 private helper、Rules private parsing/pairing helper 及 stage wrapper 屬於此邊界；不得將其變成可繞過 importer 的新 public orchestration。對外 JSON 與模型欄位遵循既有命名慣例，Warnings 與 Issues 分開。
