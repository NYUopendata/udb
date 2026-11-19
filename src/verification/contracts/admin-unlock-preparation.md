# WI-12 管理解鎖接合準備

本文件依 [Q03 裁定](../../../external/as-is-candidates/verification/review/decisions-admin-unlock.md) 分析接合位置。下表保留基線提交 `f23f4184fa1f5419b1e97d9d9dd2af0a1375a37c` 的原始缺口；隔離實作與測試已分別記於 WI-12-0002～0008 的證據。正式身分、儲存、業務驗收與獨立複核仍未完成，不能以本文件代替正式放行。

## 既有程式的實際界線

| 位置 | 已有行為 | WI-12 必須接合的責任 |
|---|---|---|
| `Application/Authorization/AccessModels.cs`、`ResourceAuthorizer.cs`、`VerificationTarget.cs` | 有精準資源授權與四類業務角色，尚無解鎖操作／資源 | 加入管理能力及解鎖資源解析；同一有效指派須同時符合角色、操作與精準校期範圍。不能只因非學校角色就授權。 |
| `Application/PreUploadReportCheckPolicy.cs` | `HasEverSubmitted=true` 回 PostUploadPolicyRequired | 保留首次上傳前規則，另接核章後的有效解鎖判定；不能把歷史上已核章改回「未曾上傳」。 |
| `Infrastructure/SqlPreUploadCheckRepository.cs` | 回報／撤回在一致交易中讀取期程、設定、校期、表冊與版本；更新校期要求時仍限定 HasSubmittedSignature=0 | 在同一寫入交易讀取有效解鎖，限定單表或整校；寫入後保留校期歷史事實與其他表冊完成，不以清空核章指標當修改許可。 |
| `Infrastructure/SqlBatchItemExecutor.cs` | 每筆沿用 ExecuteWithinTransactionAsync，維持部分成功與逐筆結果 | 批次必須共用核章後檢核規則；不能因排入批次較早就保留過期或已消耗的解鎖。 |
| `Infrastructure/SqlSignatureSubmissionRepository.cs` | Inspect／Commit 遇已上傳校期會回 PostUploadPolicyRequired；原成功 Attempt 可先回放回執 | 開放具新核章要求的再次上傳；完整核章與解鎖消耗在同一交易。舊成功請求重送只能回原歷史結果，不能滿足新要求或消耗後來的解鎖。 |
| `Infrastructure/SqlNativeSignatureEvidenceVerifier.cs`、進度讀取 | 驗證精確觀測的不可變核章及實體檔案，再判斷本次核章是否滿足 | 解鎖後建立與新要求一致的失效觀測，不能拿舊已提交證據假造新版本有效核章；立即失效後，全表完成者應顯示待核章黃色。 |
| `Infrastructure/Migrations/008-school-submission-history.sql` | HasSubmittedSignature 為是否曾提交的持久事實，不可被解鎖重設 | 新解鎖不能把此欄改為0或將未知null當作未提交。 |
| `Infrastructure/Migrations/011-signature-submission.sql` | 同校期／RequirementRevision 的提交唯一；Attempt 唯一 | Q03 已要求解鎖立即建立新核章義務，可用新 RequirementRevision 支援未修改也重新核章；不必以刪除舊提交或放寬唯一性繞過。 |

上述路徑均位於 `src/verification/src/`。精確檔案雜湊見[本輪證據](../../../external/as-is-candidates/verification/implementation-evidence/WI-12-0001.json)。

Legacy 對照限既有四個 Qa Controller 及必要依賴：回報清單曾以 `HasSignatureFile` 隱藏編輯入口；核章刪檔可影響 HAVE_FILE。這些是現況缺陷證據，不作新解鎖機制。參見[已走查 V04／S04](../../../external/as-is-candidates/verification/review/01-legacy-contracts.md)。四個 Qc Controller 仍排除，不新增分析範圍。

## 交易與資料設計

解鎖紀錄採既有 API 候選資源 `S/unlockGrants/{grant}`，UI 使用「解除鎖定」。建立僅接受精準範圍、原因、目前校期 etag 及可選 requestId；操作者、時間、狀態、有效期限由伺服器決定。Get／List 讀目前狀態及歷史，無 Revoke／Delete 操作。

一次建立成功須在同一交易保存：指定範圍的解鎖紀錄、校期新核章要求、對應的失效觀測、校期版本、實際管理操作者稽核與冪等回執。完成數及個別回報內容不因解鎖而變更。舊總表版本隨新要求失效；保存中的舊要求上傳必須在最終提交重新驗證後拒絕。

解鎖紀錄至少需識別校期、單表／整校範圍、原因、建立者／時間、建立時核章要求、期程參照與後續消耗的核章提交。有效期限從同一交易讀取的目前 First 期程推導；建立時的截止時間只能作稽核資料，不能永遠當有效期限。消耗是不可逆的歷史事實，不因期程延長而重新有效。

沿用既有 stage → configs → school 的鎖定順序。解鎖、核章後回報／批次項目及再次上傳都以校期寫入鎖序列化；子項、解鎖與去重資料在其後讀取。提交前再次檢查目前授權與截止，避免稽核或儲存延遲跨過截止仍成功。

再次上傳仍先驗全校全部適用表冊完成、目前 summaryEtag／要求版本及整組檔案可讀。成功提交新核章、更新有效證據並消耗當時仍有效的校期解鎖；其他期別、學校及後來新建的解鎖不受影響。主資料或稽核失敗須回滾所有領域效果；已存檔案沿用 WI-11 清單與重送機制對帳。

## 必須驗證的具體情境

| 情境 | 判準 |
|---|---|
| 甲校 P1 已綠，管理者解鎖 R1，尚未修改 | 表冊完成數與歷史不變、舊核章立即失效、進度黃、新總表版本；P2 與乙校不變。 |
| 單表與整校解鎖後，校方單筆或批次修改 | 解鎖指定原核章失效與稽核範圍；截止前原本有權的表冊仍可改，解鎖不增加也不限制表冊操作權。管理者不能代填，Close／截止仍拒絕。 |
| 不修改直接取得新總表並重新核章上傳 | 新要求成功提交，原解鎖全部消耗；舊 grant 不再放大權限。校方在截止前仍可依原表冊權限修改，修改後核章立即失效。 |
| 解鎖建立成功重送；或解鎖後重送舊核章的成功請求 | 前者不再加一輪要求；後者回原歷史回執但不恢復舊核章、不消耗新解鎖。 |
| 已核章後刪除組內單檔，再請求管理解鎖 | 刪檔使進度退回未完成；不得以舊核章建立新 grant。重新上傳完整檔案組後，才可依有效完成狀態建立。 |
| 合法延長／縮短期程；核章已消耗的解鎖再遇期程延長 | 未消耗解鎖跟隨新截止，截止時零寫入；已消耗者不恢復。調整期程入口的授權與重開限制另受 Q01 約束。 |
| 解鎖與上傳同時；最後稽核失敗或程序中斷 | 序列化版本判斷，舊快照不能跨新要求提交；回應遺失先查持久結果，不多解鎖、不重複完成。 |
| 嘗試撤銷、刪除解鎖紀錄或提前重新鎖定 | 無此對外變更操作，沒有旁路狀態 PATCH，歷史及原核章失效事實不受影響。 |

此表為接合情境清單；實際已驗範圍以各輪證據及測試結果為準。Q03 已解除；WI-11 歷史檔讀權／保留、正式身分／儲存、Q01 期程調整資格與獨立複核的限制仍保留在各自交付位置。
