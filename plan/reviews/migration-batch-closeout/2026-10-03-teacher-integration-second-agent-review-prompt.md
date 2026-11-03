# 教1-2 migration 最終 review

請以 code review 角度檢查首張教1-2，先列 findings／severity／精確路徑與行號；無 findings 亦須列剩餘風險。此批尚未stage或commit；不含其他22張表冊。

## 邊界

- `ImportExcel/OpenData/Teacher/FrmStatTeacherIntegation.cs` → 新 `teacher-stat-teacher-integration import` 七階段、17→22 mapping。
- 正式 authority：`src/cli/docs/contracts/teacher-stat-teacher-integration.contract.yaml` v1.0.5、narrative、教師 test-design。
- runtime：CLI `Teacher/`、`CommandLine/StatTeacherIntegrationCommand.cs`、Period QueryService、4個 teacher persistence files、Contracts/Teacher；Program 僅加route。
- normalization：orchestrator metadata profile/3schema/dispatch test，仍只有normalize_excel入口。
- 長期tests：teacher rule/reader/provenance/schema/pipeline/period/command/output/date/architecture + pure report oracle；不包含此次task date/count/port/identity常數。
- 證據與盤點：`src/cli/docs/teacher/report-migration/`，來源JSON hash＋header；`.local` runner/DB/生成Excel不commit。

## 已驗證

- fresh Roslyn r5：0errors、教師7實際bindings、shared support、Rules pure，root架構PASS_WITH_CONDITIONS。
- Unit1305／Functional205／Architecture37／Analyzer9／Integration本機64＋真Period SQL1／Python223 PASS。
- 真來源58,098×17 lexical、JSON22、SQL22；同DB兩輪append116,196列，首輪與sentinel全欄不變。
- PART1 147×68＝9,996 cells、原view D5–D23 147×19＝2,793 cells，第一轮1倍、第二轮2倍全相符。
- 真CHECK bulk fail、CP950容量bulk fail、未知school/period null，四案例rows＋SEQ rollback；2列retry PASS及中文150bytes邊界。
- `isolated-acceptance.json` 含精確receipt/runner hashes，正式reference NOT_RUN。`git diff --check` PASS；stage/hook/commit仍待review後。

## 刻意差異與限制

- 使用者批准3rank只轉換本次新列，不UPDATE歷史、不ACTIVE發布。
- shared Current/non-old/active/unique不同legacy current:false/first；lookup snapshot提前改變error precedence，contract明列。
- normalization exact17 schema；reader只physical Blank停止，超寬fail而非trim。
- manifest驗三方hash/absolute original path，JSON新路徑CreateNew，來源唯讀。
- RPT_SEQ用DBidentity，與業務SEQ獨立；7001/7及CP950為明示offlineoverlay，不宣稱formal。
- 首輪CLI stdout未保存：Unicode reader修正後唯讀recovery比對全資料，不重匯、不reset；receipt坦列限制。

## Review重点

1. 合約→Rules/Shape/Prepare/SQL22欄等價、approvedrank與現有view關係。
2. provenance與readonly lookup邊界、transaction rollback、identity正確性。
3. 長期測試是否混入任務操作；原始來源是否受到任何寫入。
4. 報表68 numeric欄是否全覆蓋；正式reference及模擬schema限制是否清楚。
5. 通過後才scoped stage、hook、commit；不要推定其他22張已完成。
