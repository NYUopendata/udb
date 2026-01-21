# COE - Agent 協作學習方法與邊界（Refactor → CI Fail → COE Loop）

日期: 2026-01-17  
範圍: 本次重構後 CI 失敗與修復的協作流程  
目的: 將可重用的學習方法、決策邊界、與自動化方向沉澱為可泛化流程

## 背景與歷程摘要
- 完成重構後，CI 出現建置/測試失敗與相依警告。
- 建立 COE 流程並反覆驗證：收集證據、修復、再驗證。
- 引入「成功但含警告」的審視節點，補上決策記錄與追蹤。
- 反覆檢查流程可行性，轉為可重用的模型與方法。

## Goal（目標）
- 讓 CI 穩定可重現，並可追溯修復過程。
- 形成可泛化的學習方法與決策模型。
- 明確人與 agent 的邊界、責任與中斷時的處置。

## Success（成功）
- 目標工作流通過，且證據完整（run 資訊、raw log、對應 commit/ref）。
- 若存在警告，完成「是否修復/接受」的決策紀錄與後續追蹤。
- COE 完整記錄根因、解法、預防與可重用模式。

## Failure（失敗）
- CI 仍失敗或結果不穩定，且未達到可重現狀態。
- 缺少關鍵證據或無法定位根因。
- 無決策邊界，導致重複嘗試或無限循環。

## Enforcement（強制執行）
- CI 失敗即啟動 COE 流程，持續迭代直到修復或升級風險通知人為介入。
- 未經人員明確決策不得停止或跳過 COE 流程。

## Learning Method（學習方法）
1. 觀察問題與影響範圍，確認目標工作流。
2. 收集證據（run ID、raw log、對應 commit/ref）。
3. 驗證版本一致性與變更是否被正確佈署。
4. 分類失敗類型（基礎設施、相依、建置、測試、設定）。
5. 選擇行動：重試或修復；必要時同步更新流程文件。
6. 驗證修復成效，若成功仍需審視警告。
7. 記錄根因與解法，形成可重用規則與預防措施。
8. 反思：檢查是否有流程缺口與可自動化之處。

## 人與 Agent 邊界與決策
- 人的責任:
  - 決定範圍/優先順序、風險接受度、例外政策與停止條件。
  - 處理跨團隊溝通或影響面擴大時的裁決。
- Agent 的責任:
  - 證據蒐集、初步分類、提出修復方案並執行。
  - 追蹤迭代狀態、更新 COE、整理可重用模式。
- 中斷處理:
  - 遇到 human interrupt，agent 先停止變更，摘要現況與已蒐集證據，
    取得下一步決策後才繼續。

## Decision Table

| Condition | Owner | Action | Next State | Record |
| --- | --- | --- | --- | --- |
| 需求或範圍不清 | Human | 釐清目標與邊界 | Scoping | 決策紀錄 |
| CI 失敗且有 raw log | Agent | 分類根因並提出修復 | Fixing | 根因與方案 |
| CI 成功但有警告 | Human+Agent | 決定修復或接受 | WarningReview | 決策與追蹤 |
| 連續失敗超過上限 | Human | 決定升級或暫停 | Escalated | 升級紀錄 |
| 發生中斷 | Human+Agent | 暫停、摘要、重啟 | WaitingHuman | 中斷紀錄 |
| 政策或風險變更 | Human | 更新規範與門檻 | Scoping | 政策紀錄 |

## State Machine

```mermaid
stateDiagram-v2
  [*] --> Scoping
  Scoping --> EvidenceCaptured: scope confirmed
  EvidenceCaptured --> Fixing: deterministic failure
  EvidenceCaptured --> RetestPending: infra or flake
  Fixing --> Validating: changes applied
  RetestPending --> Validating: rerun requested
  Validating --> WarningReview: success with warnings
  WarningReview --> Closed: warning accepted
  WarningReview --> Fixing: warning needs fix
  Validating --> Closed: success
  Validating --> EvidenceCaptured: failure persists
  Scoping --> WaitingHuman: interrupt
  WaitingHuman --> Scoping: decision provided
  Closed --> [*]
```

## Process（泛化流程）
1. 釐清範圍與成功/失敗定義，確認人與 agent 邊界。
2. 更新變更並觸發 CI，保存 run 資訊與 raw log。
3. 驗證版本一致性，避免錯用舊變更。
4. 失敗時分類根因，選擇重試或修復。
5. 修復後再驗證，直到成功或觸發升級條件。
6. 成功後審視警告並做出決策。
7. 更新 COE：根因、解法、預防、可重用模式。

## Automation（改進方向）
- 自動擷取 run 資訊與 raw log，降低遺漏風險。
- 自動比對 commit/ref，避免誤用舊版。
- 自動標記常見警告並指向既有解法或決策。
- 自動產生 COE 模板與迭代紀錄摘要。
- 自動檢核中斷狀態，提示人/agent 下一步決策。

## 相關文件
- [README.md](README.md)
- [coe-agent-general-process.md](coe-agent-general-process.md)
- [2026-01-17-windows-tests-loop-models.md](2026-01-17-windows-tests-loop-models.md)
