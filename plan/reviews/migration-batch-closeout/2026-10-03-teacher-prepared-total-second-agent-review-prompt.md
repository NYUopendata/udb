# 教1-3 Commit 前獨立 Review

請以 code review 檢查本批行為、legacy 等價、測試缺漏及 stage 邊界，先列 findings（嚴重度、具體行號），無 findings 仍列剩餘限制。Reviewer 為 root；本檔不自行宣告最終批准。

## 批次

- 衍生表教1-3：沿已提交教1-2 importer，不新增 command、writer、C# runtime 或原始明細匯入。
- 純 `appointment_totals`：13 桶＋TOTAL，17欄 readonly rows，無 IO。
- 正式契約1.0.0 / narrative，原候選0.0.3保留為歷史；兩個來源profile不合併。
- 原 SQL view 僅建立於 teacher 隔離DB，既有target、SYS_SEQ與三reference完整hash不變。

## Legacy 對照

- `IP_Web.Domain.Teacher/ServiceLayer/StatUniversityRegularTeacherPreparedByTotalService.cs:56-79`：audit N / public Y，既有filters與排序不修改。
- `Docs/ERD/HEIP_114_PRODUCTION/views/OPENDATA_T_STAT_UNIVERSITY_REGULAR_TEACHER_PREPARE_BY_TOTAL_REPORT_VIEW.md`：原CREATE SQL hash與SELECT body保留，Full、非Air、MTL innerjoin、Period DISTINCT三欄與最後不含semester的group不改。
- 新 `src/cli/tools/acceptance/report_oracles/teacher_integration.py#appointment_totals` 是來源純oracle；不聲稱模擬所有SQL關聯。另6個顯式SQL型別/collation CTE案例驗characterization。

## 驗證

- 原九案真正 assertion RED，root核准後fill；PadLeft P10另真RED再修。三個 domain guard負例為補充characterization，不虛稱先RED。
- 本張13案與完整Python240案PASS；test skill實際runner exit0，本地完整events `src/cli/.local/teacher-prepared-total-final-green/`。
- fresh CLI build skill SUCCESS / 0 diagnostics，完整log `src/cli/.local/teacher-prepared-total-full-green/build-log.json`。
- 12 runtime source SHA與前張Roslyn證據一致，沿用7bindings/0diagnostics，不偽稱新scan。
- STAT279684cells、tech2016cells、view280×25 exact multiset / unique keys PASS；TOTAL83298代表既有兩批，未追加第三批。
- receipt SHA `d19657167d58371f8a62056a74db77566ada95d3513a471fe89304eb47c6eb1f`；追蹤摘要 `src/cli/docs/teacher/report-migration/teacher-prepared-total/isolated-acceptance.json`。
- Root另獨立live readonly重跑 source_expectations / actual view exact_rows、before==after==live snapshot皆PASS，另獨立13tests PASS。
- precise stage、cached diff check及hook結果補在 scope / review，不能只靠本prompt宣稱。

## 限制與偏差

- 新oracle具width/appointment guard只適用鎖定來源domain，不改legacy importer政策。
- 純oracle不包含lookup關聯；真fixture單期Current唯一，其他6case為原SQL唯讀characterization，NULL state在当前NOT NULL overlay不可產生。
- 首次pre-create因task fixture誤寫rank varchar（actual nvarchar）失敗；原attempt及tool traceback復原保存，未改schema或runtime。第二次先readonlyPASS才獲准CREATE。
- formalReference NOT_RUN、正式identity/collation未核；不發布ACTIVE，不更新歷史，無push。

精確 stage 清單依同目錄 `2026-10-03-teacher-prepared-total-scope.json`；請檢查沒有.local、原始Excel或其他線檔案混入。
