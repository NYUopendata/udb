# 教20-1 Gate5 收尾（2026-11-02）

完整solution與本輪相關Python驗證通過；主agent已核對最終TRX計數與SHA。[目前交接入口](handoff.md)與[主agent複核](parent-review-20261102.md)記錄完成範圍。沒有因測試通過而擴大正式寫入、完整view或教21整合範圍。

## 最終驗證

最終命令、stdout／stderr、exit及結果檔保存在 [evidence/gate5-20261102-r1](evidence/gate5-20261102-r1/summary.json)。

| 驗證 | 結果 |
| --- | --- |
| `dotnet build src/cli/IPWeb.AccountingImport.slnx -c Release -v:q` | exit 0，0 warnings／0 errors（增量建置） |
| 完整solution `dotnet test -c Release --no-build` | exit 0，2,194 passed／0 failed／2未執行 |
| Unit／Functional／Integration／Architecture／Analyzer | 1,879／205／64／37／9 passed |
| Python共用教20正規化＋兩份公開CLI排除追溯 | exit 0，3 passed／0 failed／0 skipped |

兩個未執行案例為既有 `PeriodSql`／`CurrentUniversityLookup` 專用SQL fixture未配置，並非本輪新增skip。教20本機真SQL隔離驗收另由Gate4完整證據支持。最終summary列出五份TRX與Python JUnit的SHA；不把缺少專用fixture的案例宣稱通過。

## 首次失敗及最小修復

首次Gate5 build成功（64 warnings／0 errors）；完整.NET測試為2,191 passed／3 failed／2未執行，原命令、log與TRX完整保留在 `evidence/gate5-20261102/`，沒有用後續結果覆寫。

三個失敗皆位於既有 `StatTeacherIntegrationImporterTests` 的valid／late-year／late-width案例。其fixture仍只寫舊版 `sourcePath/sourceSha/outputSha`，而runtime自 `cca397f00` 已要求完整manifest的schema、config、sheet、output、行列數、lineage、header、columns及checksum；因此在原待驗行為前即被來源追溯契約拒絕。

主agent審查後核准僅補測試fixture metadata：config SHA由實際fixture檔計算，cell matrix checksum由實際兩列的JSON payload依共用normalizer規則計算；所有原valid／late-year／late-width斷言保持不變，runtime不放寬。修復後重新build並跑完整.NET及本輪相關Python，得到上表結果。

## 文件與提交範圍

已更新教師inventory、checklist、總handoff及worklog，教20-1標為本機Unicode raw驗收通過、正式schema待辦；教20-2僅引用共用raw驗收，完整view仍NOT_RUN。兩份歷史blocked文件只在頂部新增目前狀態引用，保留原歷史內容。inventory中無關教11／12／13／17／19排版已恢復；教21維持本分支未整合狀態。

本批包含原已待續的教20命令／契約邊界／匯入與持久化／單元測試，加上Unicode schema guard、排除報告、追加測試及驗收證據；另有上述經主審核准的既有整合測試fixture修復。由主agent依coding流程建立scoped本地commit，沒有push或merge。本批實作與證據一併提交，識別見本文件git log與最終回報。
