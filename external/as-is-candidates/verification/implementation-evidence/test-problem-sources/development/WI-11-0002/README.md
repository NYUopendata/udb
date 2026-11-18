# WI-11-0002 開發中編譯診斷原碼

保存首次建置時的新測試原始碼，尚未提交的開發版本；不是既有13項案例分類的新增業務錯誤。

- 原路徑：`src/verification/tests/IP.Verification.Api.Tests/LocalSignatureFileStoreTests.cs`
- SHA-256：`b47f379dc38ef37ed79c45b520eea6ba44d3cec47e16789630d84b037cf103de`
- 第46行：`Assert.Single(results.Where(...))` 觸發 xUnit2031。
- 診斷：Do not use a Where clause to filter before calling Assert.Single. Use the overload of Assert.Single that accepts a filtering function.
- 修正：改為 `Assert.Single(results, predicate)`，保留「競爭只有一個成功者」的斷言語意。
- 此次建置失敗不是有效RED，也未執行測試；修正後另外取得行為RED。
- 原碼位於候選證據目錄，不加入測試編譯；不得覆寫。
