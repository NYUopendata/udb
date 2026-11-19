# 沿用 FORM 的設定更新 API

本輪交付 LegacyConsolidatedSql 模式的 PATCH reportConfigs：依既有 updateMask 契約調整顯示順序。API 域名、身分及權限仍沿用現有設定與授權；沒有另建更新 API 或新資料表。

## 寫入與資料責任

LegacyConsolidatedUpdateRepository 協調交易，依 Create/Close 相同期程鎖順序取得期程再鎖 FORM。重新讀取當前版本，檢查 ETag、不可變 report/section；沒有選取 displayOrder 或值不變時不寫入。LegacyFormUpdateWriter 在同一交易更新 DISPLAY_ORDER、UPDATED_AT_UTC、既有 QA_OPENDATA_STAT_SERIAL_KEY+1、TRX 欄，並追加 FORM_LOG 完整快照與 actor、前後 rowversion。serial 到上限時失敗，不環繞。表冊狀態、學校適用集合、核章狀態均不在本命令修改範圍。

LOG 既有 CLOSE_REASON 表達關閉原因，設定更新保持 NULL，避免塞入假的關閉原因。新版約束允許 TRX_MODE=Update、完整 actor/trace/前後版本與新設定快照的這種紀錄；既有建立、關閉及未知 legacy 稽核分支保留。沒有新增欄位或資料表。CREATE_TIME 未知的 legacy 列仍為未知，不補猜。

## 隔離資料庫升版

legacy-form-update-audit-upgrade.py 只連固定容器 VerificationLegacyConsolidated；以 migration applock 與交易完成約束、版本 marker、schema fingerprint，先核對前版及輸入雜湊。migration.log 首次 APPLIED，migration-replay.log ALREADY_APPLIED。schema.json 核對新指紋，仍31表、0外鍵。原有 SQL feature 檔不覆寫。

失敗時升版交易 rollback；成功後不自動降版刪除稽核。回退程式時應停用此更新接線、保留新增稽核，不能直接套回不允許設定更新稽核的舊約束。

## 驗證情境

- 真實 HTTP PATCH（設定式 DI，SQL 儲存）：成功改排序、serial從1到2、當前ROW_VERSION與FORM_LOG對應；建立時間及狀態保持原值。
- updateMask沒有選取排序：即使body提供值，回應不變，版本／serial／LOG不變。
- 同版本兩筆併發更新：一筆成功、一筆409，保存勝出值，只增加一次serial與稽核。
- 稽核trigger故障：HTTP500且no-store，不洩露SQL故障內容；FORM排序、serial、版本與LOG全部回滾。
- 嘗試改不可變階段：HTTP400，沒有資料變更。
- 原有更新API契約測試：遮罩、授權、版本及錯誤映射回歸。

原本「更新尚未支援應503」測試已被功能取代，完整原碼保留於 ../test-problem-sources/WI-06-0054；那是舊階段正確的期待，沒有將其標成壞測試。新增情境一案一目的、先動作後斷言，沒有增加窮舉欄位矩陣。未額外執行實作前RED，不能把舊測試或先前失敗假稱為本輪RED證據。

## 命令

- dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet：exit0，build.log。
- python3 src/verification/tools/run_consolidated_sql_tests.py：exit0，sql.log，包含新情境與既有Create/Close/取號/故障回滾；所有自有fixture清理並完成schema核對。
- dotnet test src/verification/tests/IP.Verification.Api.Tests/IP.Verification.Api.Tests.csproj --no-restore -m:1 --verbosity quiet --filter 'FullyQualifiedName~ReportConfigUpdate'：exit0，api-update-tests.log。
- dotnet build /tmp/wi0654-analyzer/Target.csproj -m:1 --verbosity quiet -p:UseSharedCompilation=false：exit0，analyzer.log，範圍包含新writer/repository及HTTP測試，參考analyzer-scope.csproj，套用既有新版CSR/CTR。
- 完整API使用api-analyzers.targets Rebuild：exit1，api-analyzer.log；人工維護API來源沒有診斷，仍只有前輪記錄的protobuf生成描述符CSR003，不能宣稱全API通過。最後恢復正常build。

## 尚未驗收

HTTP使用真正ASP.NET middleware及SQL，但IdentitySession與grants是替身，沒有正式IdentityServer接合或業務獨立複核。此成果是可驗證的設定更新，不是整體WI-06或遷移完成。正式資料唯讀、未部署、未push。接下來接續階段設定與期程操作在舊表增強模式的完整流程；生成碼診斷仍保留為未完成條件。
