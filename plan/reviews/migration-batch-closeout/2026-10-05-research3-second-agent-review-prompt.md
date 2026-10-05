# 研3第二Agent Review Prompt

請以code review核對本批行為回歸、legacy差異、stage邊界與缺漏驗證，先列findings按嚴重度，再列剩餘限制；無finding請明示。

批次：research-authorization CLI七角色，D02 exact件數與公開位置錯誤，原XML→normalized provenance，15欄SQL/JSON、同交易業務序號與bulk。11410第三次兩檔資料年度113；123來源→861每輪、兩輪不reset/rollback/retry，最終2150列/SEQ2150。

Legacy與新路徑逐項見2026-10-05-research3-mapping.md。精確stage scope由 `src/cli/docs/research/report-migration/research-authorization/delivery-files.json` 與 `shared-head.patch` 提供；不要整檔stage原先研2dirty。

已驗：Contract→stub build/87有效RED+2control→Expected鎖→填充/Observed→1915GREEN→真normalization發現type承載→經root核准1.0.1 amendment、3RED→92GREEN、fresh Observed31types/7bindings/326calls/0semantic/0drift→完整.NET1918PASS/1既有formal skip、Python435PASS。二輪15欄/筆數/七合計、5schema負向、3sequence負向、10D02公共CLI負向、真CHECK rollback/retry全通過。最新圖 **observed-graph-amended2.json**，中途failed圖不可替代。

特別檢查：originalnumeric→normalizedtext必須raw逐字一致，反向拒絕；極小小數不可round為整數；InvalidCount structured欄位並非只message；合法0/negative保留；query全表無filter且ID不補零；unknown '-'；每列七項無合併；SequenceMissing/InvalidSequence/SequenceExhausted在allocation前同transaction鎖定檢查；schema guard在sequence前；原舊列及失敗sequence不變。

刻意偏離：invalid legacy0改整批拒絕、prewrite schema/精度/CP950guard、SQL transaction與JSON新artifact。formal schema NOT_VERIFIED／reference NOT_RUN，113校與identity/CP950皆SIM offline，不冒稱正式完整。

root需於scoped stage後 `git diff --cached --check`、檢查實際hooksPath／pre-commit，依SOP執行commit；本實作agent未stage/commit/push。所有runtime凍結，execution lock20檔吻合；主agentread-only獨立review與最終commit另記。
