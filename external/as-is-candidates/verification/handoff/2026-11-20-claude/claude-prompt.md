請在同一台機器的 /home/cys/core/projects/udb 工作目錄接手「資訊公開表冊檢核遷移」。先讀 external/as-is-candidates/verification/handoff/2026-11-20-claude/ 下的 worklog.md、handoff.md、goal.md，以及其中列出的治理與規格入口。以當下 Git、state.json 和未提交檔案對帳，先回報實際分支、HEAD、輪次、未提交成果與阻擋，再直接接續實作。

交接時停在 WI-06-0061，請先核對 SqlStageRepository 的剩餘診斷、對應業務案例與提交門檻。保留原始問題測試，維持一期單一聚合與 FORM／RESULT 設計，按依賴持續推進 WI-01～WI-21。每輪交付可驗證成果，更新 state，依 coding 技能做含 Verification-Round trailer 的 atomic commit 並核對實際 SHA。禁止自動 push。正式 DB 僅唯讀，寫入限隔離測試容器，寄信限測試帳號。所有驗收以實際證據為準，遇到缺口先處理可獨立進行的工作。
