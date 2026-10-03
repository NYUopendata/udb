# 教1-4 獨立 Commit 前 Review

Reviewer root：請先列具體findings及嚴重度，核legacy不等價／測試缺口／stage污染；無findings仍說明限制。本檔不自行宣告最終放行。

## 精確行為

新增純15行 `appointment_age_totals`，先exact17 width guard，再映射10age labels及unknown0，按int碼委派教1-3既有14numeric分類。無C#runtime、command、writer、shared mechanics修改。

舊 `ImportExcel/OpenDataInputModel/Teacher/StatTeacherReportStatistics/AgeGroup.cs:24-51` 映射及default0；`ImportExcel/OpenData/Teacher/FrmStatTeacherIntegation.cs:250-252` 累積後直接Execute，`:76`寫Age.Id，未Validate。原Age VIEW共27欄、AGE_NAME CASE無ELSE→unknown NULL。原consumer `StatUniversityRegularTeacherPreparedByAgeService.cs:56-81` 的age filter與year/school排序不改。

## 驗證與證據

- 原20案RED root核准；追加2欄case後共21真RED也核准，compile/discovery成功、實JUnit assertion failure，snapshot分開不覆寫。鎖test SHA84ec4db3dd81c5d4fb32a06b627b7669a2b0240bd72913584dfe26eac61dd2f2。
- FullPython261 PASS，root獨立21 PASS；本slice fresh CLI build成功0diagnostics。完整events/buildlogs `.local/teacher-prepared-age-green/`，tracked `teacher-prepared-age/green-evidence.md`。
- 12runtime SHA與前張原Roslyn全相同，沿7bindings／0diagnostics，不稱fresh scan。
- STAT1177×68=80036、tech994×14=13916全比；raw摘要完整0未覆蓋。
- 原CREATE view在核准隔離庫建立，1929×27 exact multiset+含age唯一identity PASS，27006numeric+25077metadata；sys.columns實際27欄名/序別PASS。
- 7typed CTE：Current/missing/duplicate/null/historical MTL、兩semester、AGE0→AGE_NAME NULL，全27欄及multiplicity比對；只換原SELECT四source identifiers，可反向byte restore。
- 五表全列hashbefore==after，原116199raw+SEQ116198不變，原兩批TOTAL83298，無重匯/reset/ACTIVE發布。
- receipt SHA89c9e0d978e86581d94e8228e5d7ca9fcd9ae08caca72f9f3a30752ea2f0970f，tracked isolated-acceptance.json。

## 限制

正式reference及正式identity/collation未验；真fixture單期Current唯一lookup，其他是原SQLcharacterization。width/appointment guards為鎖定oracle domain，不改legacy importer政策。前張歷史限制仍保留，不因本張成功覆寫。

精確scoped staged files、cachedcheck、hook及build記錄在同目錄 `2026-10-03-teacher-prepared-age-scope.json`；不含.local/Excel/其他worktree。只在root final PASS後本地commit，不push。
