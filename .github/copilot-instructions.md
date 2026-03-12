# Copilot / 代理使用政策

## 適用範圍

- 適用於本倉庫中所有 AI 代理（含 GitHub Copilot）與協作者。
- 代理可讀取倉庫內容（含 .github）以生成建議，但不得自動執行未授權的敏感操作。

## Git 操作規範

- 禁止對受保護分支（`main`、`release/*`）執行 `git push`（包含 `--force` / `--force-with-lease`）。
- 允許推送的分支範例：`feature/*`、`fix/*`、`refactor/*`、`docs/*`、`test/*`（可依需求新增，但不得為受保護分支）。
- 允許使用 destructive git 指令，但不得作用於受保護分支（`main`、`release/*`）。

## AI / 本機設定檔

- `.claude/settings.local.json` 為本機專用設定檔，**不得提交**至版控（已移出版控，請各自本機管理）。
- 請以 `.claude/settings.template.json` 作為可追蹤的範本來源。

## 需人工介入的敏感事項

- 對受保護分支（`main`、`release/*`）的任何推送、合併或變更。
- 安全、憑證、Secrets 或法務／授權相關決策。
- CI / Infrastructure / Pipeline 的重大調整或停機風險作業。

## 代理自治範圍

- 一般開發、重構、測試、文件撰寫與對非受保護分支的推送均可由代理執行。
- 若需例外於上述敏感事項，必須取得明確的人為同意並在 PR／紀錄中註明。

## 測試專案框架

- 測試專案框架使用 xUnit 搭配 NSubstitute。
- 單元測試請針對 Specification 與 Validator。
- 功能測試請針對 TourCard action。
- 測試案例中需新增 XML 註解與測試目標說明。
- `TourCard` 不應使用獨立的審核卡片部分，當 `AuditStatus = "Y"` 時，應避免使用不同的審核卡片視圖。

## 參考文件

- CHARTER.md、PRINCIPLES.md、Implementation-principle.md、AGENTS.md（層級治理需依序遵循）。
- ADR 提案：Docs/ADR/003-governance-docs-update.md（本政策的對應治理變更提案）。
