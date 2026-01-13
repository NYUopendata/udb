# 匯入功能重構

## 目的
將 Frm*.cs 的重構標準化為 ADR-002 Command/Handler 模式，讓新表單遵循一致
結構與可測試性規範。

## 參考
- ADR-002: Docs/ADR/002-importexcel-command-pattern-refactoring.md
- 參考表單: ImportExcel/OpenData/Evaluation/FrmInstituionalEvaluation.cs
- 參考工作項目: Docs/ImportExcel/WorkItem/2026-01-06-Refactor-FrmFullTimeTeacherArrears-CommandPattern.yaml

## 作業規範
- 每次只重構一個表單，並在新的分支進行。
- 錯誤處理與訊息規範: 暫時使用集合收集後，再以 Console.WriteLine 輸出。
- 轉換規則來源: 參考原程式碼為準。
- 驗收門檻: handler 覆蓋率 >80%，且完成手動驗證。
- 測試執行: push/PR 後由 GitHub Actions (`.github/workflows/windows-tests.yml`) 執行；若未本機測試需在 PR 明確註記。

## 重構工作項目分析規格（模板）
請在實作前於 workitem 填妥以下項目，讓其他 Frm 可沿用相同的分析與重構
計畫。

### 表單分析
- 表單: ImportExcel/OpenData/{Domain}/Frm{Report}.cs
- 目前模式: 單體 (Monolithic) | Command-as-DTO | Aggregate-wrapped | Hybrid
- 行數:
- Excel 解析: NPOI/手工 | FrmImportBaseForm | ExcelToCommandParser
- 資料來源規則: 檔名 -> DataSource、期別對應、學校對應
- 轉換: 標題/欄位 -> 欄位轉換、預設值
- 驗證: 必填、數值解析、範圍、對照表規則
- 寫入: 目標表/Entity、主鍵產生、批次寫入方法
- 相依: ISysSequence、IPeriodQueryService、IUniversityQueryService、Agent_Conn
- 需保留的既有領域模型: entity/aggregate/commands
- 測試/資料: 範例 Excel、測試資料位置、既有測試
- Processor 呼叫方式: 是否由 ReportProcessor 以無參數建構子建立；若是，請在分析時註明原因與相依性，並於下文〈ReportProcessor 建立規則〉一節一併檢查或調整建立邏輯／註冊方式，避免重構後無法由既有機制正確建立 Processor。

### 目標模式
- DTO + ImportCommand + ImportHandler + Specification（視需求）
- Form 繼承 FrmImportBaseForm<TDto> 並覆寫 Execute
- 需要時更新 RptImportTime enum

### 範圍清單
- 需新增檔案: Dto、ImportCommand、ImportCommandHandler、Specification、Entity（視需求）
- 需移動/移除檔案: 舊 command/handler/batch insert、entity 位置調整
- 需修改檔案: Frm*.cs、ImportExcel.csproj、ReportProcessor（如需）
- 需更新文件: specification、spec-test、acceptance criteria、test plan

### 風險與緩解
- 與舊版 mapping 差異 -> 加入比對測試
- 數值解析/可空欄位 -> 邊界案例單元測試
- 資料來源或期別對應 -> 明確斷言
- 效能/回歸 -> 基準測試或 bulk insert 測試

## 實作步驟（每個表單）
每一步都要確認沒有參考/引用錯誤。

1. 在 OpenDataInputModel 下建立報表資料夾。
2. 依 Excel 標題產生 {Report}Dto 並加上 [Header] 屬性。
3. 建立 Import{Report}Command，承載 IEnumerable<{Report}Dto>。
4. 將 entity 類別移至 Entity/ 或新增，命名採 PascalCase。
5. 實作 Import{Report}Handler（必要時加上 Specification）。
6. 刪除舊 command/handler/batch insert，並更新 ImportExcel.csproj 與引用。
7. 更新 Frm*.cs 繼承 FrmImportBaseForm<TDto> 並覆寫 Execute()。
8. 若 Frm*.cs 仍由 ReportProcessor 以反射或預設方式建立執行個體，必須保留 public 無參數建構子；若改為使用 DI／Factory 或需要有參數建構子，則應同步調整 ReportProcessor 的建立邏輯（例如改用 service provider／factory）並於對應 work item 中明確註記。
9. 必要時修正 RptImportTime 宣告。
10. 更新 ImportExcel.csproj 的編譯項目（若尚未更新）。

## 文件命名與路徑
- Spec: Docs/ImportExcel/Domain/{Domain}/{Report}-Spec.yaml
- Spec Test: Docs/ImportExcel/Domain/{Domain}/{Report}-spec-test.md
- AC: Docs/ImportExcel/AcceptanceCriteria/{Domain}/{Report}-AC.yaml
- Test Plan: Docs/ImportExcel/TestPlan/{Domain}/{Report}-TestPlan.yaml
- Test Data: Docs/ImportExcel/TestData/{Domain}/{Report}/（schema: Docs/ImportExcel/TestData/schema.json）

## 產出物清單與 PR 必填紀錄
- 產出物: Spec、AC、Dto、ImportCommand、ImportCommandHandler
- PR 必填: 產出物清單完成狀態、測試執行狀態（本機未跑需註記由 GitHub Actions 驗證）

## 測試
- Handler/Specification 的單元測試（轉換 + 驗證）。
- 以範例 Excel 進行整合測試，並與舊版輸出比對。
- IEnumerable<Dto> 可正確轉換至 Entity。
- IEnumerable<Entity> 可正確轉換至 DataTable。
