# Contributing Guide

本文件適用於本倉庫所有貢獻者（人類與 AI 代理）。

## 必讀政策

- 行為與 Git 操作政策：請先閱讀 `.github/copilot-instructions.md`（內含適用於所有貢獻者的行為與 Git 操作規範，非僅限 Copilot/AI 使用）

## 分支與 PR 流程

- 受保護分支僅：`main`、`release/*`
- 禁止對受保護分支直接 `git push`（包含 `--force` / `--force-with-lease`）
- 請建立功能分支並透過 PR 合併，分支命名建議：`feature/*`、`fix/*`、`refactor/*`、`docs/*`、`test/*`

## AI / 本機設定檔

- `.claude/settings.local.json` 為本機專用設定檔，已移出版控，請各自本機管理
- 請以 `.claude/settings.template.json` 作為範本來源

## 提交前自我檢核

- 參考 [CHECKLIST.md](CHECKLIST.md)（Pre-Commit Checklist）
