# Governance Advisory — udb（2026-07-08）

target_role: upstream project reviewer / external governance evaluator
view_status: derived draft
generated_on: 2026-07-08
source_trace:
  - Docs/ADR/003-governance-docs-update.md
  - Docs/ADR/005-governance-docs-change-process-enforcement.md
  - Docs/COE/2026-01-17-governance-docs-process-gap.md

---

## 提案一：治理文件變更流程強制化（ADR-005）

**狀態**：Proposed（尚待採納）

**摘要**：

ADR-003 已要求治理文件（CHARTER / PRINCIPLES / Implementation-principle）的修改需先提案並以 PR 審閱，但 COE-2026-01-17 顯示流程曾被繞過。ADR-005 提出以下三項補強措施：

1. 所有治理文件變更必須先有 ADR 作為提案根據。
2. 變更前需進行重疊 / 衝突比對並留下記錄。
3. 禁止直接合併，必須以 PR 審閱方式完成。

**待人工判斷**：

- Implementation-principle 與 CHECKLIST 的檢核點措辭是否需進一步明確化？
- COE 觸發條件是否應自動化（如 CI 規則）？

---

## 提案二：AI 代理政策落地一致性（ADR-003）

**狀態**：Accepted

**摘要**：

`.github/copilot-instructions.md` 已定義代理政策邊界：
- 受保護分支（main / release/*）禁止直接推送。
- 資安、Secrets、法務、CI/Infra 重大調整需人工同意。
- `.claude` 已移除 `.gitignore` 忽略，允許版本追蹤。

**建議上游評估**：

- 各下游 repo 是否已同步採用相同的代理邊界政策？
- `.claude` 版本化後是否有個人敏感資料清理規範？

---

## 待解問題

| # | 問題 | 來源 | 優先級 |
|---|---|---|---|
| 1 | ADR-005 是否應升格為 Accepted？ | Docs/ADR/005 | High |
| 2 | COE 流程是否需要 CI 自動化輔助？ | Docs/COE/2026-01-17 | Medium |
| 3 | 跨 repo 代理邊界政策是否需統一範本？ | Docs/ADR/003 | Medium |
