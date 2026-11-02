# 研4範圍化提交檢查

本文件所屬commit包含研4runtime、測試、contract/graph、normalization設定、長期驗收器與研4進度文件。不包含AcademicExchange、研2或source-inventory尚未提交的修改；共用Program/slnx與進度文件僅stage研4差異。

將staged tree的src/cli與Directory.Build.props匯出至全新目錄 `/tmp/research4-commit-snapshot-bkzM6O` 驗證，未依賴dirty程式碼：

- build skill成功：`c31447a6-36d6-4c04-b0c4-e11119ed5258`，log `/tmp/build-log-2xz6jdu4.json`；有4筆diagnostics，不聲稱零warning。
- 完整staged solution：1635 passed、1 formal-reference skipped、0 failed，`/tmp/research4-commit-snapshot-tests.log`。相較完整worktree的1681項少46項AcademicExchange，屬提交範圍差異。
- 研4Python驗收器：18 passed，`/tmp/research4-commit-python.log`。
- `git diff --cached --check`通過；core.hooksPath未設定，預設無可執行pre-commit，不聲稱執行不存在的hook。
- 新舊靜態對照及刻意差異見 `plan/reviews/migration-batch-closeout/2026-10-04-research4-second-agent-review-prompt.md`；此prompt供後續獨立review使用，不冒稱第二agent已簽核。

前述驗收、worklog及handoff的「未commit」為提交前時間點狀態，本次使用者已明示要求commit。正式環境未驗證、其他歷史profile未涵蓋的限制不變；不push。
