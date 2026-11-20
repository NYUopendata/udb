# 資訊公開表冊檢核遷移工作紀錄

2026-11-20 交接時，分支為 `feature/openinfo-report-verification-migration`，本機 HEAD 為 `ca2d66ed29d993982e8d42df1b70dff9fdfc7859`。state 記載已結案 WI 數為 0。已有可執行的功能與局部驗證，仍須逐項檢視驗收條件。

| 已提交版本 | 聚合已承接的行為 |
|---|---|
| 1fa391f10 | 檢核、撤回與核章失效 |
| e70d6f0d1 | 核章資格與上傳 |
| 6d9b0f081 | 建立階段與關閉表冊 |
| 075c7925e | 異動適用表冊與核章失效 |
| ca2d66ed2 | 核章組內單檔刪除與失效 |

**未提交輪次 WI-06-0061。** LegacyConsolidatedSql 模式的單校表冊 GET 已透過 DI 讀取既有表。隔離 SQL 容器補上學校適用範圍的核章證據欄位，測過完整資料及缺少指派證據時的 HTTP 回應。其餘學校寫入仍需逐入口接線。原型資料庫的摘要、進度、提醒、核章及附件刪除已有局部 SQL／HTTP 回歸，判讀時須核對實際使用的持久化模式。[整合測試紀錄](../../implementation-evidence/WI-06-0061/consolidated.log) · [本輪工作與驗證索引](../../implementation-evidence/WI-06-0061/README.md)

最近完成提醒投遞結果的保存與測試整理，模擬供應者回應，使用本地 SQL。建置及指定回歸通過。Infrastructure CSR 與 SQL Tests CTR 全專案掃描仍失敗。期程寫入目前只讀過 SqlStageRepository，尚未修改。歷史 fixture 曾造成隔離測試庫版本不一致，修復後已記錄指紋。勿重跑一次性復原腳本。[CSR 剩餘項目](../../implementation-evidence/WI-06-0061/remaining-infrastructure-after-reminder-attempt.json) · [CTR 掃描](../../implementation-evidence/WI-06-0061/sql-test-analyzers-after-reminder-attempt.log) · [原始問題測試](../../implementation-evidence/WI-06-0061/problem-tests/) · [復原結果](../../implementation-evidence/WI-06-0061/recovery-final-state.json)
