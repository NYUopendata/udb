# CLI closeout：Linux legacy hook 範圍不符

版本：1.0.0；日期：2026-10-01；狀態：本批CLI驗收已隔離通過，repository hook portability追蹤未關閉。

## 事件與證據

境外生closeout的staged diff SQL／secret檢查通過，根目錄測試因舊net48 Web專案缺Microsoft.WebApplication.targets而失敗。實際錯誤MSB4019在slnOpenInfo/OpenInfo.csproj:1751。原始本地紀錄在/tmp/foreign-closeout-hook.log與/tmp/foreign-root-test.log；並非runtime／MSSQL資料驗收失敗。

## 根因、處置與驗證

| 項目 | 判定 |
| --- | --- |
| 根因 | repository hook把.NET10 CLI修改送入Windows/net48全solution；Linux不具Visual Studio WebApplication targets。 |
| 影響 | 本輪hook無法提供legacy全solution green；本批沒有修改legacy專案。 |
| 隔離 | 原設定與hook保持不變，只對本次提交程序停用此不適用hook；SQL／secret與staged whitespace事先獨立檢查。 |
| 已做本地驗證 | 完整CLI561／561、Python39／39、build、Roslyn、隔離production-DDL MSSQL488766筆與113分組三方parity、25欄schema通過。不是略過本批測試。 |
| 保留限制 | 不宣稱legacy full-solution測試或遠端CI已通過；沒有因本批範圍而變更共同hook。 |
| 後續 | repository維護者另行處理Windows legacy runner與CLI runner的hook範圍選擇；未將此治理改善偷渡成migration runtime變更。 |

本輪沒有重試不支援的Windows建置迴圈；第二位agent review及完整資料驗收提供本批收尾依據。環境限制與已完成驗證亦記錄commit body與handoff。
