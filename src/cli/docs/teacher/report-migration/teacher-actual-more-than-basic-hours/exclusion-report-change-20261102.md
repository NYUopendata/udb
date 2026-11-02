# 教20-1 排除原列追溯補齊

狀態：**契約責任釐清與 RED 計畫，待主 agent 審查；尚未修改 runtime。** 本次發現原契約要求保留四個助教排除原列及原因，但 Python 僅保留原列結構，CLI僅輸出排除總數。這是既有契約收尾缺口，四職級／排除規則、來源及有效群數均不變。

最小輸出修訂：公開 CLI JSON 的成功回應新增 `excludedRows`；每項固定 `dataSource`、`sourceRowNumber`、未改寫的完整 `originalCells`、`reason`（助教不在核准四職級範圍）。json及mssql回應都輸出；MOE無排除時為空陣列。原 `totals.excluded` 保持與清單筆數相同；成功排除不產生錯誤CSV。Python仍只做結構轉換，不承接業務排除。

先在本機全新Unicode隔離庫bootstrap唯讀參照，重建原件→共用Python平面；使用現有公開CLI產出兩份JSON（只讀lookup、零寫入）。獨立openpyxl直接讀核定原件助教列為expected，不重用CLI Rank或mapping邏輯。兩個pytest案例須分別assert公開JSON含技職四列的原列號、全部原格、來源及原因，以及MOE空陣列；現實作缺 `excludedRows`，以明確assertion RED留完整命令、source SHA、log/JUnit，不以JSON key lookup例外當RED。主 agent審查後才最小調整ResultJson與呼叫端，不新增公開helper、不用反射private方法。

GREEN後Gate4每次json／mssql輸出皆對同一獨立expected核對，且全來源ledger涵蓋所有原列的有效聚合／排除去向（確切兩來源總原列為5,456＋20,497＝25,953，不以筆數代替逐列核對）。完整原列ledger與JSON只存忽略目錄；repo保存hash、數量與差異摘要。
