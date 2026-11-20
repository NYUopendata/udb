# 接手順序與必要決策

**在同一個本機工作目錄接續。** 分支上有未推送提交，工作目錄還有本輪新增而未追蹤的程式、fixture、SQL 與證據。僅 clone 遠端分支會遺漏這些成果。先讀 [worklog](worklog.md) 與 [goal](goal.md)，再核對下列入口。

1. 在專案根目錄讀 AGENTS.md、CHARTER.md、PRINCIPLES.md。執行 git status --short --branch、git rev-parse HEAD、git log -1 --format=%B。用 state.specification.inputs 核對規格，檢查 rounds 最後一筆的 commit_checkpoint。本次交接時為 WI-06-0061、COMMIT_BLOCKED、resolved_commit 為 null。若 HEAD 已前進，先查 trailer 與實際內容，避免重做。
2. 從本輪最新 CSR 清單找 SqlStageRepository，核對建立期程、請求重送、稽核與交易案例。使用既有新版分析器，位置為 implementation-evidence/WI-18-0022/analyzers 下的 csr、ctr。再依最新診斷修復其他檔案。已確認業務決策不用重問。測試問題先保存完整原碼、來源與雜湊，再按業務目的拆分。以並行、截止、跨校授權、證據缺漏及交易失敗等情境判讀品質。
3. 回到 WI-06 的核心交付，逐一核對實際 DI、FORM／RESULT 的讀寫、歷史與核章證據，以及具資料的升版與回退。用 local-db 的 guard 確認測試目標。除本輪自有 fixture 外，保留既有資料與工作目錄。不要將 core/evidence/ulist-115-first-import/、external/import/、view/ulist-115-first-import/ 混入提交。SETUP-0001 的提交例外只屬該輪。

| 主題 | 已裁定的實作邊界 |
|---|---|
| 領域設計 | 一期表冊檢核作業是一個 aggregate。聚合根封裝開始、檢核、核章、截止關閉的行為，內部模型各負其責。報表走查詢投影。以 legacy 辨識職責及等價規則。 |
| 資料 | 優先沿用 FORM 作主表，延伸 RESULT 與必要欄位。逐項說明新表解決的缺口，採 UDB 命名、UK、不設 FK。資料重複須補正並建立適當 UK。實際修改 FORM 時遞增既有 serial，並留意全校進度查詢效能。 |
| 角色與階段 | 學校、表冊資料提供者、作業小組、系統管理者。第一階段學校檢核並核章；第二階段由作業小組檢核，學校不參與，不要求核章。按預定日期公開。四個排除項為 QcTeacherExpertiseController、QcTExpertiseErrorController、QcPublishedController、QcPublishedErrorController。 |
| 檢核與進度 | 學校全部適用表冊完成才可下載核章檔。全零紅、進行中黃、全部完成且具有效核章綠；無適用表冊顯示「無需檢核」。允許撤回與批次部分成功。資料單位另行提供補正資料，僅異動學校重驗。 |
| 核章 | 以較新的裁定為準。截止前可反覆覆蓋，改檢核立即使原核章失效。可刪單檔，缺必要檔即未完成。刪內容留摘要與刪除紀錄。未刪的歷史檔永久保留至另訂規則，可讀者為原校、作業小組與管理者。檔案限制沿用已查證的 legacy 規格。 |
| 期程與適用表冊 | 管理者可提前 Close，未完成維持未完成。解鎖立即使原核章失效，期限跟隨期程，無管理者提前重鎖操作。期中新增或重新加入的表冊從未開始計，移除保留歷史並退出分母，其他表冊結果保留。受影響學校須重新核章，已鎖定者由管理者確認解鎖。 |
| 整合 | API 優先，依 Google API 指引，登入沿用 IdentityServer。UI 參考 legacy。外部服務位址依 ulist.web routing 方式由容器注入，評估 Event／EventBus 解耦。寄信限測試帳號。 |

決策原文及取代關係請查 [核章覆蓋](../../review/decisions-signature-replacement.md)、[解鎖](../../review/decisions-admin-unlock.md)、[適用表冊](../../review/decisions-applicability-changes.md)、[進度與關閉](../../review/decisions-progress-and-close.md)、[撤回與批次](../../review/decisions-withdrawal-and-batch.md)、[聚合職責](../../review/aggregate-design/responsibility-map.md)。棕地遷移知識位於 /home/cys/core/research/core/knowledge，架構糾正另見 /home/cys/core/research/core/COE/2026-11-19-udb-verification-aggregate-overengineering.md。
