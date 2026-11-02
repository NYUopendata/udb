# 研7隔離驗收依賴

候選新container：udb-acceptance-research7-20261005，endpoint127.0.0.1:14359，database IPWEB_RESEARCH7_20261005。不重用研6及其他既有container，不連正式資料庫。render後須root核對DDL/manifest才能建庫；下列是設計而非已執行結果。

| 物件 | Call-site與角色 | DDL與seed來源 | Reset與verification |
| --- | --- | --- | --- |
| SYS_B_UNIVERSITY | shared ReadSource active全校snapshot | 共用ERD與14來源ID聯集的明示SIM-key/模擬名稱；外加9H01/9T01/9N01/9X01邊界 | 初建；來源逐碼覆蓋、old及inactive控制 |
| SSYS_COMBOBOX_LIST | readonly build_type/university_type LEFT JOIN | baseline；來源目錄提供模擬學制，UNMAPPED使9N01 left join為null | 不重設，完整before/after |
| OPENDATA_B_SBRD_UNIVERSITY_MTL | readonly state LEFT JOIN | baseline view projection fixture，第一來源校Closed、9H01重複join | 不重設，SQL snapshot保留FirstOrDefault原語意 |
| sird_spin_out_and_cooperative_info | shared port main bulk | ERD14欄，identity(101,3)及CP950為明示overlay | bootstrap空表，之後含category1 sentinel；两輪不reset，逐欄/筆數/合計 |
| sird_spin_out_and_cooperative_employees | shared port child bulk，同transaction | ERD9欄，identity(1001,7) overlay | 同上；child CHECK真失敗兩表rollback+retry |
| SYS_SEQ | baseline，runtime不配號 | renderer固定SEQ_RPT0 | 全程完整reference不變 |
| SYS_B_PERIOD/SYS_RPT_MST/SYS_SYSTEM_DET | baseline readiness，非本slice runtime依賴 | shared renderer baseline | bootstrap存在，完整reference不變 |

所有source及模擬補零列分開計數。正式schema/identity/collation NOT_VERIFIED；正式reference NOT_RUN。DDL來源與DataTable/record/contract/schema逐欄一致性僅在已明示的離線authority範圍成立。

驗收順序為DB_NAME／空表／逐欄schema/reference，五種錯schema拒絕並復原，植入既有category1見證列，14 JSON前後DB/reference不變，兩輪14 Excel追加（不reset），child真CHECK失敗保持兩表/reference、移除故障後retry。numeric sums除主count/investment/feedback外，四種employees分別核數值，不以JSON作SQL expected。
