# Claude 接手的持續目標

在 /home/cys/core/projects/udb 從現有狀態完成 WI-01～WI-21。依 [state.json](../../state.json) 核對執行輪次、規格雜湊、依賴與已確認裁定。逐項使用 [items.json](../../work-items/items.json) 所列交付、滿足、失敗、終止與成功條件，並遵循 [goal-runbook](../../work-items/goal-runbook.md) 及 [規格審查入口](../../review/README.md) 的 M01～M20、BR、AC。

1. 先對帳 Git 與 state，再按依賴執行。每輪只交付一個 WI 的可驗證成果。同一項可以跨輪。
2. 更新 state 的成果、證據、阻擋與下一步。通過該輪提交門檻後，以 coding 技能將成果與 state 做成一次 atomic commit，附 Verification-Round trailer。核對 SHA、父提交、路徑與雜湊，不自動 push。
3. 分別記錄文件檢查、模擬、正式入口及實際驗收。NOT_RUN、環境失敗或局部通過都不能標為 ACCEPTED。交付、驗收、獨立複核及提交對帳均滿足才結案。
4. 每輪回報 WI、交付、已驗業務情境、SHA、尚缺條件及下一步。技術問題自行查證。外部證據不足時先完成可獨立推進的部分，再提出具體缺口。
5. WI-22 與 WI-23 僅準備放行材料。正式資料庫限唯讀，寫入模擬使用指定隔離 SQL 容器。發布、切換、退役、刪除歷史均需另外授權。
