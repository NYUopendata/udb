# WI-11-0003 開發中SQL測試問題原碼

來源為基線47006af2之上的未提交新測試，不覆寫既有13項案例分類。

- 原路徑：`src/verification/tests/IP.Verification.Sql.Tests/SignatureUploadJournalTests.cs`
- SHA-256：`1b2edc84a4e0a6efd01330ecbe7a1a5a963b0a8ea642a2b2432f76a8285c8378`
- 故障trigger建立報 `Incorrect syntax near the keyword TRIGGER`；測試helper對所有SQL附加不必要的@period參數，修正為只在SQL引用時附加。後續實測確認修正效果。
- 升級測試在刪除空v10表後，建立trigger位於try外；若建立失敗，沒有恢復v10。Dispose接著刪不存在的表，掩蓋原始失敗並遺留合成school資料。修正為讓整個降版／故障準備都受finally恢復保護。
- 以上兩項是測試準備／清理失敗，不算產品有效RED。
- 修正前完整原碼留存於本目錄，不納入測試編譯。
