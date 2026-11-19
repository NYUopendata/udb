# WI-07-0039：CTR002 原始測試案例

`ApplicabilityChangeMigrationTests.before-ctr002.cs.txt` 保存本輪第一次執行 CSharpTestRule 時的完整測試原始碼，SHA-256：`24584f15f5ee233aab9ae9b2a496cc54b56e36a1695e4749972bc9039c37b560`。本輪新增檔尚未提交，故沒有可用的前輪 Git SHA；此快照由首次分析器執行時的工作檔內容還原，分析器原始診斷見 WI-07-0039 的 `verification-logs.tar.gz`。此檔保留供後續辨識「斷言後再次動作」案例，不覆寫。

問題點在測試取得第一輪 migration 斷言後，再次呼叫 `ApplyAsync()` 並斷言重複套用。修正後先完成兩次套用及所有資料觀測，最後集中斷言；仍檢查 schema 存在、約束與重複套用結果。
