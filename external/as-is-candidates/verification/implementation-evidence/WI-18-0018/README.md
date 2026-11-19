# 初始適用表冊指派的來源與授權情境

本輪只修改 `src/verification/tests/IP.Verification.Api.Tests/InitialSchoolAssignmentTests.cs`。修改前完整原碼已封存在 `test-problem-sources/development/WI-18-0004/analyzer-baseline/src/verification/tests/IP.Verification.Api.Tests/InitialSchoolAssignmentTests.cs`，SHA-256 為 `3764b806925386ce4a9d2776fd87774ce92139fe70b1ac7ecc0c29b6ac26318c`，與起始 HEAD 相同；封存檔未修改。

| 業務風險 | 保留的判準 |
| --- | --- |
| 來源清單在最後授權時遭修改 | 初始指派仍成功保存原本的一校一表冊快照；保存的學校集合不能由呼叫端修改。 |
| 歷史收據重播 | 已有成功收據時，可略過目前暫時不可用的來源；當前授權已撤銷則拒絕，不能以舊收據繞過權限。兩種結果各自執行一次請求。 |
| 未設定來源與期限策略 | 未設定來源明確失敗；最大來源年齡為零或負值都不能成為默認的有效設定。 |

歷史收據的有權／無權情境改為獨立資料列；未設定來源與期限設定分案；來源集合的異動例外在同一動作階段擷取。未新增輸入種類。以 WI-18-0004 封存的原版 CSharpTestRule Analyzer/Contracts 暫時載入，目標檔 3 筆 CTR002 降為 0；整體 API 測試專案仍有 31 筆診斷（CTR002 26、CTR005 5），分析器建置退出碼為 1。暫時的 `Directory.Build.targets` 已移除。

焦點案例與完整 API 回歸均通過，原始輸出保存於 `probe-logs.tar.gz`。測試執行數僅作範圍對帳，**不得用於評價品質或推算功能完成率**。本輪使用合成身分與替身來源、儲存庫，尚未驗證正式 IdentityServer、正式資料讀取及初始清冊；正式分析器接入、E／AC 與獨立複核仍待完成。CSR 效能議題依使用者指示由既有工作處理。
