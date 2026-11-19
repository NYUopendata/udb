# WI-06-0008 測試規則原碼保存

`LegacySqlReportRepositoryTests.before-ctr002.cs.txt` 是首次 CSharpTestRule 掃描時 `LegacySqlReportRepositoryTests.cs` 的完整未提交原碼，SHA-256 `60c29ce945075a1c177df32a395d87446340d9e92dc300d4f1a56a341569ef48`。當時起點 HEAD 為 `026efb2b2008805f6d8618800cdf9019987f42cc`，新檔尚未存在於該提交；不可將 HEAD 當作此原碼來源。

原始診斷：`Missing_legacy_sequence_leaves_no_response_or_journal`，測試檔第 56 行，CTR002「動作 → 斷言 → 動作 → 斷言」。起因為 `Assert.ThrowsAsync` 先斷言異常，接著再查詢資料庫計數。修正為先以 `Record.ExceptionAsync` 收集異常與所有計數，再集中斷言；仍驗證缺少舊序號時沒有 RESULT、歷史、稽核或冪等列。

本快照與診斷標註分開保存；未標註的其他測試不推定有錯誤。
