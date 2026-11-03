# 教9 raw 匯入交接

工作目錄 `/home/cys/core/projects/udb-teacher`、分支 `refactor/teacher`。使用者核定 11410／12-18 第二次人事室教9單表 `工作表1`，資料為 114 學年度；本批只覆蓋 `dbo.MOE_TEACHER_AVG_SALARY` raw。來源 SHA、比率轉換、四職級字面、重匯與逐原列問題結果見[已鎖契約](contract-candidate.md)。衍生 view、其他年度、正式資料寫入與發布另案。

Gate 1／Gate 2 契約及有效 RED、Gate 3 實作與 Observed Graph 均經主 agent 審查。Gate 4 已完成本機隔離 SQL 並經主 agent 終審，實作與證據 commit `ec059b1fa` 已建立（未推送）；[驗收紀錄](acceptance-record.json)、[SHA 索引](acceptance-evidence.json)、[原件 oracle](oracle/verify_raw.py)、[隔離建庫](oracle/bootstrap_isolated.py)、[交易案例](oracle/replay_cases.py)及[SQL 實際查詢](oracle/scan_observed.py)可重播。公開 CLI 的 manifest→來源／參照驗證→SQL 交易路徑在隔離庫首匯、重匯、部分既存、故障／重試均已實跑。

核定原件 100 列展開 400 筆，首匯與獨立原件 oracle 的 13 個目標欄逐列逐欄雜湊相同；完整重匯新增 0、忽略 400，完整 raw 列雜湊與 `SEQ_RPT` 不變。已發布 `ACTIVE=Y` 的兩筆不同值在部分既存案例中保留，僅補 398 筆；同一原列 `issues` 顯示兩忽略、兩新增。SQL CHECK 故障後 400 筆回滾、零 raw 列、序號不變，解除故障重試 400 筆後再過 oracle。合成一個無效比率原列的邊界＋實際 SQL 案例拒絕四職級、寫入其餘 396 筆；公用 CLI 來源 SHA 篡改整批拒絕且隔離庫列數不變。Python 教9／教8正規化 8/8、C# unit 1,442/1,442、Architecture 37/37。

正式 `HEIP_Conn` 在 `2026-10-08T07:11:40.993735+00:00` 的唯讀重試回 SQL 18456；Gate 1 已保留正式 `sys.*` 完整原始快照與 206 校／100 校匹配摘要。隔離表 16 欄與索引逐欄等於該正式 schema 快照；隔離主檔取自先前已對正式 206 校全列雜湊核定的教8來源快照，當前 100 校也全部唯一匹配。教9正式摘要的五欄雜湊與教8全列雜湊欄位範圍不同，且未保存教9正式主檔逐列內容，因此不能聲稱兩次參照逐列完全相同，也無法列出特定欄位差異。正式庫零寫入。

逐原列 CLI JSON、前處理平面檔及變造 manifest 放在本工作目錄下被 `.gitignore` 忽略的 `.local/`；可追溯 SHA 見索引。所有可提交紀錄只保留摘要、方法、SQL 查詢、測試 log 與雜湊，不含資料庫憑證或逐校人事金額。Gate 5 `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore` 0 errors、13 既有警告；無啟用中的 pre-commit hook，staged whitespace 檢查通過。教9與必要共用 Python 變更已由主 agent scoped commit `ec059b1fa`；此段為 commit 後狀態收尾，封存的 [SHA 索引](acceptance-evidence.json)仍指向首個 commit 的驗收文件版本，故本收尾版的 handoff／acceptance 狀態欄不在該索引內。未 push、merge 或部署。
