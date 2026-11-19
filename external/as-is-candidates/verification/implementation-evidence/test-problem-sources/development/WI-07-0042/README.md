# 保留 CTR005 原始測試

`PreUploadCheckCommandTests.ApplicabilityConcurrency.before-ctr005.cs.txt` 是 WI-07-0042 第一次套用 CSharpTestRule 時的原始碼。測試方法本體為等待交易到達指定未提交版本而含 `while`，觸發 CTR005。修正時只把具體等待條件抽成私有 helper，保留並行、鎖等待及最終狀態的業務斷言；未以豁免或降級規則略過。
