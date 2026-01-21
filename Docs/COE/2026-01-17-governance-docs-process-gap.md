# COE - 治理文件變更流程未啟動

日期: 2026-01-17  
範圍: 治理文件（CHARTER/PRINCIPLES/Implementation-principle）更新  
狀態: 改善中（補齊流程與文件）

## 影響
- 治理文件變更未依正式流程提案與審閱，存在一致性與治理風險。
- 變更未經重疊/衝突比對，可能造成層級定義重複或矛盾。

## 症狀與訊息
- `PRINCIPLES.md`、`Implementation-principle.md` 已更新，但未啟動治理變更流程。
- 缺少 ADR/PR 審閱與重疊檢查紀錄。

## 證據
- 變更提交: `61dc1dcb7`（包含 `PRINCIPLES.md`、`Implementation-principle.md`）。
- 治理流程要求: `Docs/ADR/003-governance-docs-update.md`。
- ADR 索引未新增對應提案。

## 根因
- 未觸發治理文件變更流程（提案 + PR 審閱）。
- 缺少明確的檢核點與自動化提醒，導致流程遺漏。

## 處置
- 啟動 COE 流程並補齊治理變更提案文件（ADR）。
- 新增治理文件變更檢核點（Implementation-principle + CHECKLIST）。
- 補登重疊/衝突比對紀錄。
- 已以 PR 形式提交治理文件變更（PR #262，待審閱）。

## 重疊/衝突比對（本次）
- CHARTER: 未新增流程規範，無層級衝突。
- PRINCIPLES: 加入「CI 失敗啟動 COE 迴圈」原則。
- Implementation-principle: 作為 PRINCIPLES 的具體流程化補充，無矛盾，層級一致。

## 後續預防
- 治理文件變更需先提案（ADR）並以 PR 審閱。
- 變更時必做重疊/衝突比對並記錄結果。
- 將檢核點加入 CHECKLIST 與 Implementation-principle。

## 風險與升級
- 若未完成治理流程，需升級給人員決策是否暫停合併。

## 相關文件
- [README.md](README.md)
- [coe-agent-general-process.md](coe-agent-general-process.md)
- [2026-01-17-agent-collab-learning-method.md](2026-01-17-agent-collab-learning-method.md)
- [005-governance-docs-change-process-enforcement.md](../ADR/005-governance-docs-change-process-enforcement.md)
