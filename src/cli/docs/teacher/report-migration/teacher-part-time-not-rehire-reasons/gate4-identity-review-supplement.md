# 教16 Gate 4 identity 與 CSV 複核

2026-10-12 對現存七個本機 allowlist 庫做後置 SELECT 快照，沒有清庫、重跑匯入或修改資料。查 `sys.identity_columns.last_value`、`COUNT(*)`、`COUNT(DISTINCT rpt_seq)`、`MIN/MAX(rpt_seq)`；七庫 identity seed/increment 都為 1。機器摘要見 `evidence/gate4-identity-supplement.json`，產生腳本 `oracle/identity_gate4.py`。

| 隔離庫 | 列數／distinct ID | MIN–MAX `rpt_seq` | `last_value` | 判讀 |
| --- | ---: | ---: | ---: | --- |
| MAIN | 2646／2646 | 1–2646 | 2646 | 首匯、同值重匯後現況 |
| YBOOT | 2646／2646 | 1–2646 | 2646 | 既存 Y 保留後現況 |
| PARTIAL | 2646／2646 | 1–2646 | 2646 | 半數補缺後現況 |
| DIFF | 1／1 | 1 | 1 | 異值拒絕後現況與預置列數一致 |
| OLDKEY | 18／18 | 1–18 | 18 | 舊鍵拒絕後現況與預置列數一致 |
| FAULT | 2646／2646 | 19–2664 | 2664 | 故障後重試有 18 個空號；已確認無故障交易資料列殘留 |
| SOURCE | 0／0 | NULL | NULL | 來源及輸出路徑錯誤後仍是空表 |

原始 Gate 4 執行紀錄有各情境的**資料列 SHA／列數前後值**，但當時未擷取 identity 前後值。因此這份補充只能證明**目前** identity 狀態、唯一性與最後一次資料快照列數一致；DIFF、OLDKEY、SOURCE 的歷史 identity 前後相等，及 FAULT 空號的逐步形成，均不能當作已直接觀測的結論。SQL Server 交易失敗可消耗 identity，FAULT 的 1–18 空號容許且不代表遺留資料。

錯誤 CSV 在本機逐格核對，沒有把完整來源資料納入 Git：

- `oldkey.errors.csv`：1 列，原列 8、校碼 `0007`、欄名「學校代碼」、原值 `0007`；原因同時含現行鍵 `00001820B2E6`、舊鍵 `0000000A4983`、既存 18 筆及整批拒絕。CSV SHA-256 `bf75ad1b5d385688b4c8a7e904dbdcdf9537b16e140958f4e86c1bb2878ac73e`。
- `negative-multi_invalid.errors.csv`：5 列；原列 2 的四個理由欄依序為空白、`1.5`、`-1`、`2147483648`，各為 SQL int 範圍非負整數錯誤；原列 3 的「總計」合成值 `999999` 被判為與 18 理由之和不符。欄名、原列、原因及穩定排序均與預期一致。CSV SHA-256 `c59e775735680c62e1cdef75ca2945ba7d7e97cc832f268a824ef8b848a8a120`。

正式庫仍為 SELECT only，正式寫入 0；未進 Gate 5。
