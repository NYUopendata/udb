# 治理文件變更行動指南（Agent）

Goal
- 確保治理文件變更遵循正式審查流程、避免層級重疊/衝突、並可追溯。

Description
- 本指南定義變更 CHARTER、PRINCIPLES、Implementation-principle 時的必經流程。
- 流程為實作無關，重點放在證據、決策與人/agent 邊界。

Inputs
- 變更範圍與理由
- 目標治理文件（CHARTER/PRINCIPLES/Implementation-principle）
- 既有治理政策引用
- 重疊/衝突分析紀錄
- 審查決策與核准紀錄

Expected Outputs
- ADR 提案（含變更理由與決策）
- 重疊/衝突檢查紀錄（具體書面）
- PR 審查包（含範圍摘要）
- 決策紀錄（通過、退回或例外核准）
- 若流程被跳過或違反，需有 COE 紀錄

Gates
- Gate 1: 範圍確認與責任人指派（Human）
- Gate 2: ADR 已建立並引用
- Gate 3: 重疊/衝突檢查已記錄
- Gate 4: PR 審查包已完成
- Gate 5: 審查決策已記錄

Decision Table

| Condition | Owner | Action | Next State | Record |
| --- | --- | --- | --- | --- |
| 治理文件有變更 | Agent | 啟動治理變更流程 | Scoping | 範圍摘要 |
| 變更包含 CHARTER | Human | 確認組織級核准路徑 | Scoping | 核准計畫 |
| ADR 缺失 | Agent | 製作 ADR 提案 | ADRDrafted | ADR 參考 |
| 發現重疊/衝突 | Human+Agent | 解決或升級 | Resolving | 衝突紀錄 |
| 尚未建立 PR | Agent | 建立審查包 | PRReady | PR 摘要 |
| 審查退回 | Human+Agent | 修正或撤回 | Revising | 決策紀錄 |
| 申請例外 | Human | 決定是否同意 | ExceptionRequested | 例外紀錄 |
| 例外核准 | Human+Agent | 依例外流程執行並記錄 COE | ExceptionGranted | COE 紀錄 |
| 審查通過 | Human | 結案並更新狀態 | Closed | 決策紀錄 |

State Machine

```mermaid
stateDiagram-v2
  [*] --> Scoping
  Scoping --> ADRDrafted: ADR 已建立
  ADRDrafted --> OverlapChecked: 重疊檢查完成
  OverlapChecked --> PRReady: 審查包完成
  PRReady --> UnderReview: 審查開始
  UnderReview --> Revising: 需修正
  UnderReview --> Closed: 通過
  UnderReview --> Rejected: 拒絕
  Rejected --> Scoping: 重新定義範圍
  Revising --> PRReady: 修正完成
  Scoping --> ExceptionRequested: 需要例外
  ExceptionRequested --> ExceptionGranted: 人員核准
  ExceptionGranted --> Closed: 記錄並結案
  Closed --> [*]
```

Process
1. 識別治理文件變更，與人員確認範圍與責任歸屬。
2. 建立 ADR 提案並記錄變更理由與決策意圖。
3. 進行 CHARTER/PRINCIPLES/Implementation-principle 的重疊/衝突檢查。
4. 建立 PR 審查包，包含範圍摘要與證據。
5. 取得審查決策；若退回則修正再送審。
6. 若例外核准，需記錄 COE 並安排後續補正。
7. 結案並更新決策狀態。

Success
- ADR 存在、重疊檢查完成、審查完成且決策已記錄。
- 變更在各治理層級一致且無衝突。

Failure
- 治理文件變更無 ADR 或無審查紀錄。
- 重疊/衝突未解決或未記錄。
- 需人員核准時未取得同意就變更。

Forbidden
- 未取得組織級核准即變更 CHARTER。
- 跳過重疊/衝突檢查。
- 未有審查決策即合併。
- 把例外當作常態。

Exceptions
- 需有人員明確核准並記錄 COE。
- 需包含風險摘要與後續補正計畫。
