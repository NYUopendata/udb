# 同表冊同期只保留最新 Draft 批次

## Metadata

- item_type: `adr`
- status: `accepted`
- date: `2026-12-02`
- decision: `同原始表／年度／學期／來源／報表鍵的多個未發布批次，只保留 BATCH_ID 最大者，其餘 Draft 刪除`
- owner: 使用者（決策）／Claude（記錄）
- source:
  - 使用者 2026-12-02：「目前有多批次的表是那些？ 只留最新的批次」；確認分組表後回「好」
  - 使用者 2026-12-03：學20-1「留最新」（保留 1160、刪除 1144）
  - 執行紀錄：`/home/cys/external/plan-work/匯入資料/11511/批次匯入第三批/F_只留最新批次_紀錄.md`
- supersedes: 第二批決策 D1（`/home/cys/external/plan-work/匯入資料/11511/1120校庫第二次/批次試做/A1_決策紀錄.md`）
- depends_on: [2026-12-01 第三批決策](2026-12-01-third-batch-personnel-stat-batch-rollout.md)

## Context

第二批決策 D1（2026-11-23）規定：同一表冊、同一期的多個未發布批次並存保留，發布時再選定批次。第二批、第三批匯入後，正式庫中同一表同一期有 2～4 個 Draft 並存，審核者模式（看 ACTIVE=N）會混入多批資料。

## Decision

1. 分組條件：原始表＋YEAR＋SEMESTER＋DATA_SOURCE＋報表鍵集合。每組保留 BATCH_ID 最大的 Draft，其餘 Draft 連同 MAT、子表、明細、事件、批次列一併刪除。
2. 已 Published／Superseded 的批次不在範圍內（104～151 試做批次）。
3. 刪除流程：每批一份 DEL，在交易內逐表以列數防呆，並核對 Y 不變。先在隔離庫演練通過，正式庫再拍 before 快照，逐批演練回滾並比對，接著提交並比對。隔離庫用完即刪。
4. 判定上有疑問的批次（如學20-1 的 1144）先保留，由使用者逐案決定。

## Consequences

- 2026-12-02～12-03 已在正式庫刪除 58 批（1001～1146 範圍中的舊 Draft），每組只剩一個 Draft，ACTIVE 全部是 N。
- 被取代的批次無法再拿來比對；只剩快照雜湊與 plan-work 紀錄可供追溯。
- 之後同期重新匯入時，舊 Draft 是否立即刪除，仍需使用者逐次下令；本決策不授權自動刪除。
- 發布仍依 D7（同表冊／年度／學期／來源至多一個 Published），需另行下令。

## Downstream Impact

- 審核者模式多批 Draft 混入的問題（第二批摩擦 #59），在目前資料上因只剩一批而消失；機制本身未改。
- 第二批 `批次匯入/*/sql/DEL_刪除第一批_*.sql`（49 份）不刪 MAT，已不適用。
