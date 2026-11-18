# 測試問題原始碼分析材料

保留[13項問題清單](../test-refinement-read-services.md)修改前的原始碼，供後續分析特徵。這裡的原始檔直接取自 Git，不重新排版、不修改註解，也不將已修正版本冒充原始案例。

基線提交：`2f7b9e012f521818b744ea7e19c3ca339f7b61e3`。三個檔案均已與各自修正提交的 parent 逐 byte 比對，確認就是修正前內容。

| 原始檔 | 對應問題 | 保留範圍 |
| --- | --- | --- |
| [ReportCheckApiTests.cs](original/ReportCheckApiTests.cs) | 1–9 | 完整 HTTP 測試類別、參數、斷言、fixture及輔助類別 |
| [ReportCheckReadTests.cs](original/ReportCheckReadTests.cs) | 10–12，也提供1–5的下層對照 | 完整單筆讀取用例測試 |
| [VerificationSummaryReadTests.cs](original/VerificationSummaryReadTests.cs) | 13 | 完整核章總表讀取測試 |

[manifest.json](manifest.json)提供13筆問題標註，包含：

- 原始檔、類別、方法、指定參數及方法行號範圍。
- 問題位置的行／欄、原始文字與所在整行。
- 問題類型、標註範圍、應保留的驗證責任與修正提交。
- 檔案 SHA-256、Git blob、原始提交與修正後內容雜湊。

問題標註與原始碼分開。13項問題共涉及9個方法；部分項目是同一方法的不同參數列或不同斷言，不能當成13個獨立錯誤方法。完整檔案中的其他方法、fixture與安全斷言是分析上下文，**未標註不代表有錯，也不代表已審查無誤**。

## 修正對照

- [WI-10-0004.patch](fixes/WI-10-0004.patch)：HTTP案例精簡，來源提交 `80c5176ae5fbcff1a60544445fb870e1d089c5f9`。
- [WI-10-0006.patch](fixes/WI-10-0006.patch)：Application斷言精簡，來源提交 `4c0dfcd13ccc17bd4c7d688f4030dce572a5d567`。

patch以`git diff --unified=0`保存對應測試檔案的修正，不混入state及其他文件；完整上下文已由原始檔保留。原始檔加patch可重建修正後內容；驗證程式會在暫存目錄以`git apply --unidiff-zero`套用，再與Git中的修正版本逐byte核對，不變更目前工作目錄。

## 驗證與使用

在repository根目錄執行：

```bash
python3 external/as-is-candidates/verification/implementation-evidence/test-problem-sources/verify.py
```

此檢查核對原始bytes、來源提交／blob、方法及問題定位、patch雜湊與重建結果。它是分析材料的完整性檢查，不執行歷史測試，也不將標註視為已完成獨立複核的分類標準。

這三個`.cs`檔放在`external/`的分析材料目錄，不加入目前測試專案。若需重跑歷史案例，須在隔離checkout使用基線提交的完整專案與依賴；不能把舊測試直接加入目前版本後，就以失敗結果認定原案例有缺陷。

## 後續保存規則

後續修正或刪除已辨識的問題測試前，先保存完整原始碼、版本來源及精確問題位置，再記錄修正對照。既有快照不可覆寫；新版本放入獨立目錄。分類與解釋可以修訂，但必須保留版本及理由，不改動原始碼以配合分類。

本次只保存已列出的13項，沒有把完整性矩陣或尚待審查的案例預先標成錯誤。原始測試可能仍會通過；這批材料分析的是測試設計與維護問題，不是產品執行失敗的集合。
