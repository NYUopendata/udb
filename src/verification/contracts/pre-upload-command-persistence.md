# 核章前 Respond／Withdraw 原子持久化

WI-08-0003，使用 [schema v8 核章歷史事實](signature-write-facts.md)及[核章前轉移規則](pre-upload-check-policy.md)。`IPreUploadCheckRepository`／`SqlPreUploadCheckRepository` 提供兩個操作共用的受控交易；此輪沒有 HTTP 路由或 DI 註冊，不能直接作為已完成授權的 API。

## 使用界線

每次呼叫（含成功重送）都必須先由後續 Application 命令驗證目前身分、學校與精確 Respond／Withdraw 能力。傳入 actor 只代表稽核輸入，Repository 不自行授予角色或代校權限。內部邊界拒絕無效 actor、資源名稱、canonical ETag、非 UUIDv4 requestId、缺回報資料版本／備註及撤回夾帶回報內容。HTTP 的備註長度及錯誤映射仍待入口接合。

已有成功核章者回 PostUploadPolicyRequired，未知歷史回 DataUnavailable；兩者均無修改。若 HasSubmittedSignature=false 卻存在已提交的核章觀測歷史，視為矛盾，不能放行。舊檔失效或當前指標為空不是解鎖證明。這些判斷不取代 WI-11／12／13 的上傳、管理者解鎖及來源異動流程。

## 交易與目前結果

1. 只開啟受防護的 VerificationMigration 容器連線，開始 Serializable 與 XACT_ABORT。
2. 依 First 期程 → First 表冊設定 → 校期 XLOCK → 個別表冊／完整集合／目前回報的順序取得鎖。校期鎖讓同校不同表的核章要求版本依序遞增；設定讀鎖與管理 Close 序列化。
3. 先在交易內查成功 receipt。相同保存中請求回原歷史結果，後續撤回、Close、截止或核章不會使原成功被重做；回應不表示現在狀態仍相同。
4. 新請求使用鎖後 SQL 時間、完整集合與目前回報，執行共用規則。學校已退出的表冊、未知／矛盾事實、過期版本、未開始／截止／Close、未完成項撤回，均不寫入。
5. Respond 追加不可變回報，記原文備註、實際 actor 及 UTC 時間，更新指定表冊目前參照與完成狀態。Withdraw 只清除目前參照並改 PENDING，保留原序號及歷史。兩者遞增校期要求版本，舊總表因此失效；其他表冊、學校及來源資料不變。
6. 同交易寫入 AuditEvent 與成功 receipt。稽核包含前後 ETag、目前回報參照、校期要求版本、實際 actor 與追蹤識別。receipt 回傳當時 ReportCheck、要求版本、actor 與提交作業時間，ETag 使用 SQL rowversion。
7. 稽核或 receipt 寫入若等待過久，commit 前再檢查鎖定期程的開始與截止；跨過截止則整次回滾。正常 commit 後回已知成功，不因晚到的取消改稱未提交。

SQL 逾時、deadlock、連線不可用映成持久化不可用，不內建重試；約束、資料完整性與程式錯誤保留為失敗。取消或故障若發生在 commit 前，交易處置回滾。若 commit 結果不明，不能自行推定零寫入或換新 requestId；應以相同請求及已保存結果對帳。

## 冪等及歷史格式

去重範圍包含 issuer、subject、操作、完整資源 name 與 requestId；校內另一帳號、不同 issuer、其他表冊及 Respond／Withdraw 各自隔離。payload hash 涵蓋 ETag 及回報的原始 dataRevision／comment；撤回只有 ETag。相同鍵不同內容回 RequestIdReused。

保存期由可信設定明確傳入，使用取得 receipt 鎖後重新讀取的 SQL 時間判斷，不能沿用等待前時間。到期 receipt 不能繞過目前版本；替換到期紀錄也屬同一交易，新命令失敗時保留原紀錄。沒有 requestId 仍受 ETag 與作業規則保護，但不承諾一般無限重送安全。

receipt 使用明確 FormatVersion=1，讀取時驗證主體、操作、資源、版本格式及結果狀態。損壞或不相容格式拒絕重放，也不覆寫或重新執行。WI-06 的舊低階 `SqlReportRepository` 沒有完整集合／核章規則，仍未註冊至 API；不得將它當替代入口。若出現該候選低階格式的歷史 receipt，新用例會保留並拒絕不相容結果，需明確對帳；不能改去重鍵來重做原本可能成功的請求。

## 驗證與尚缺成果

[本輪證據](../../../external/as-is-candidates/verification/implementation-evidence/WI-08-0003.json) 記錄有效 RED 與隔離 SQL 測試，包括：

- 一般／空備註回報 → 撤回 → 新回報；不可變歷史、實際 actor、序號、要求版本及其他目標保持。
- 目前集合、版本、期程、Close、核章歷史與矛盾證據拒絕時零變更。
- 同筆競爭只有一次提交、同請求重送一次歷史、同校不同表共同版本不遺失。
- 成功 receipt 在後續狀態改變後仍回原結果；操作／主體／issuer／目標隔離，等待 receipt 鎖期間到期、缺 requestId 與不相容格式。
- Respond／Withdraw 在稽核或 receipt 故障時全回滾與相同請求恢復；跨截止回滾、真實 SQL 逾時與取消後恢復。
- 測試以 READUNCOMMITTED 觀察尚未提交的要求版本，再取消等待稽核的交易，證明已發生更新仍會回滾。此查詢只存在測試，產品沒有髒讀。

測試使用合成資料與直接 Repository 入口；未測新 HTTP、正式 IdentityServer／授權來源、真正檔案上傳或管理解鎖競爭，亦未完成獨立複核與整體驗收。

下一步接精確授權的 Application 命令、備註／請求驗證與 HTTP／DI，並確認原生未曾核章事實如何供校級 Get／List 進度使用。目前進度讀取仍依原有核章證據介接，不能把本輪交易測試當作校方操作後完整三色流程已驗收。
