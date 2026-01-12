# 003 治理文件更新（Copilot 政策與受保護分支推送規範）

## 狀態
已通過（Accepted）

## 背景
- 需要一份全倉庫適用的 Copilot／代理政策：禁止對受保護分支推送，同時允許在其他範圍保持高度自治。
- 治理文件（CHARTER.md、PRINCIPLES.md、Implementation-principle.md）要求透過正式審查流程變更，必須先提案並以 PR 審閱。
- 倉庫先前缺少 .github 目錄與 Copilot 指引；.claude 也被 .gitignore 忽略，導致 AI 設定無法被追蹤。

## 決策
- 新增 .github/copilot-instructions.md，內容包含：
  - 禁止對 main 與 release/* 分支推送。
  - 允許推送分支範例：feature/*、fix/*、refactor/*、docs/*、test/*（destructive 指令僅能用於非受保護分支）。
  - 需人工同意的敏感工作：main/release/* 變更、資安／Secrets／法務、CI/Infra/管線重大調整。
  - 非受保護分支上的一般開發、重構、測試、文件作業可由代理自行處理。
- 停止忽略 .claude，讓 AI 設定能被版本控管（前提是先清理個人／本機專用敏感資訊）。
- 不直接修改治理文件；本 ADR 與 PR 作為正式申請其增補的管道。

## 後果
- 貢獻者與代理可遵循 .github/copilot-instructions.md 的單一可見政策。
- 對 main/release/* 的推送由政策禁止，應搭配受保護分支設定落實。
- 本 ADR 為治理變更留下可追溯記錄；本政策落地後，相關治理文件可視需要補上引用以強化一致性。
- 追蹤 AI 設定（.claude）可降低配置漂移；提交前需先去除敏感／個人化內容。

## 後續行動
- 送出包含政策落地（.github/copilot-instructions.md、.gitignore、PR template、CONTRIBUTING）與相關文件對齊的 PR。
- 視需要更新治理文件（CHARTER/PRINCIPLES/Implementation-principle）以引用新政策。
