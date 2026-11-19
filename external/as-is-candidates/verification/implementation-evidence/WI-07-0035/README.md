# 適用集合調整：重新加入裁定與現有實作邊界

## 本輪已確認

使用者在 2026-11-19 裁定：某校表冊移除後重新加入時，該表冊**重新列為未開始**。舊檢核結果與備註保留為歷史，不復用為目前完成；受影響學校的適用集合版本更新，原核章失效。其他未異動表冊、學校與期別不受影響。已回填 `review/decisions-applicability-changes.md`、`review/02-requirements-and-flow.md` 與 `review/05-review-decisions.md`。

較早的 `decisions-applicability-changes.md` 曾寫「重新上傳立即鎖定」，與後來使用者允許截止前重傳、刪單檔及修改檢核的裁定衝突。本輪改以 `review/decisions-signature-replacement.md` 為準；重新上傳不觸發鎖定。

## 現行產品碼對照

| 邊界 | 已查到的現況 | 對後續實作的影響 |
| --- | --- | --- |
| HTTP 與授權 | `ReportConfigsController` 的 PATCH 只更新 `ReportConfig` 顯示設定；`VerificationOperation` 沒有適用集合調整能力。 | 不能把 PATCH 當成學校適用集合調整，須有獨立的管理能力、資源範圍與命令入口。 |
| 初始建置 | `SqlInitialSchoolAssignmentRepository` 建立第 1 版 `SchoolApplicabilityRevision`／`Member`，並將 `CurrentApplicabilityRevision` 指向 1。 | 目前沒有後續版本的寫入流程；建立表冊設定不會自動改寫學校分母。 |
| 資料模型 | migration 005 有版本化適用集合與目前指標；migration 001 的 `ReportCheck` 以校期表冊為唯一，歷史回報另存。 | 重新加入須保留舊歷史，同時使目前檢核成為未開始；不能直接復用舊 `COMPLETED`。 |
| 進度與核章 | 進度／總表讀取以目前適用集合指標計算；`SchoolVerification` 另有核章要求版本與目前證據指標。 | 集合換版、檢核重置、核章失效及稽核必須使用一致的提交邊界，避免新分母搭配舊有效核章。 |

靜態檢索 `src/verification/src` 未找到後續適用集合版本的寫入入口；`SchoolApplicabilityRevision`／`Member` 的產品 INSERT 目前僅在 `SqlInitialSchoolAssignmentRepository`。此結論限本輪檢視的 repository HEAD，不代表正式部署環境或 legacy 系統狀態。

## 下一個可實作切片

先定義獨立的管理命令與授權契約，並以「甲校新增一表、移除唯一未完成表、移除全部、移除後重新加入」四個代表情境建立隔離驗證。SQL 寫入需在同一交易中確認期程與目前版本、保存新集合與成員、處理重新加入的目前檢核、推進受影響校核章要求並留下管理確認與稽核；不得更動未受影響學校，亦不得改寫舊集合及回報歷史。重送與核章上傳並行需序列化對帳。

本輪是規格裁定回填及產品碼缺口查證。API 測試專案的 `dotnet build --no-restore` 與 `dotnet test --no-restore` 通過，原始輸出存於 `verification-logs.tar.gz`；這只證明現有程式在本次文件變更後仍可建置及回歸，不證明適用集合調整已實作。沒有新增 API 或 SQL 寫入；正式資料庫仍維持唯讀。期程調整、重開、第二階段任務粒度、正式 IdentityServer 接合、業務驗收與獨立複核仍未完成，WI-07 維持 PARTIAL。
