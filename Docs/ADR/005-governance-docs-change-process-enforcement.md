# ADR 005: 治理文件變更流程強制化與重疊檢查

## Status
Proposed

## Context
- 治理文件（CHARTER/PRINCIPLES/Implementation-principle）曾在未啟動正式流程下更新。
- ADR-003 已要求治理文件需透過提案與 PR 審閱，但缺少明確檢核與落實點。
- 需要避免層級內容重疊或相互矛盾，確保治理一致性。

## Decision
- 治理文件變更必須：
  - 先提出 ADR 作為變更提案與理由依據。
  - 進行重疊/衝突比對並記錄結果。
  - 以 PR 方式審閱與合併（禁止直接合併）。
- 在 Implementation-principle 與 CHECKLIST 加入檢核點以強制執行。
- 若流程未依規定啟動，啟動 COE 進行修復與追蹤。

## Consequences
### Positive
- 提升治理文件一致性與可追溯性。
- 降低跨層級規範衝突風險。
- 形成可稽核的變更流程。

### Negative
- 增加流程成本與審閱時間。
- 需要維護 ADR 與檢核清單的一致性。

## Alternatives Considered
1. 僅依 ADR-003 提示，不新增檢核點（拒絕，難以落實）。
2. 只新增 CHECKLIST，不要求 ADR（拒絕，提案缺失）。
3. 將規範提升至 CHARTER（拒絕，超出組織層級需求）。

## References
- [003-governance-docs-update.md](003-governance-docs-update.md)
- [PRINCIPLES.md](../../PRINCIPLES.md)
- [Implementation-principle.md](../../Implementation-principle.md)
- [2026-01-17-governance-docs-process-gap.md](../COE/2026-01-17-governance-docs-process-gap.md)
