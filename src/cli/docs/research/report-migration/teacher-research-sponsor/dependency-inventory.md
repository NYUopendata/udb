# 研5隔離驗收依賴

本表使用者核准研5專用模擬參照、IDENTITY(101,3)、Chinese_Taiwan_Stroke_CI_AS。正式schema及當日正式reference未驗證。使用`core/operations/import-acceptance-db/run.py`建立全新容器，不reset其他資源；本輪兩次成功重播間絕不清空。

| 物件 | 角色與call-site | DDL／seed來源 | Reset／驗證 |
| --- | --- | --- | --- |
| SYS_B_UNIVERSITY | 真正readonly依賴，GetUniversityKeyByNormalizedId | 共用bootstrap DDL；两原檔125校產生明示UT-code模擬key | 初建一次；核exact code、active、nonold，兩輪間不改 |
| SYS_SEQ | SQL adapter透過DapperSysSequenceService使用SEQ_RPT | 共用bootstrap DDL/初值0 | 初建一次；每輪delta=目標列數、失敗回滾 |
| SIRD_TEACHER_RESEARCH_SPONSOR | 本表write target | HEIP ERD 20欄；明示identity overlay | 全新庫初始空；保留既存sentinel、兩輪append、真CHECK失敗回滾 |
| OPENDATA_B_SBRD_UNIVERSITY_MTL | 共用baseline readiness；本表不以此查key | 共用bootstrap模擬projection | 不作正式現校身份證據；驗證1195非Current仍可查來源master |
| SYS_B_PERIOD、SSYS_COMBOBOX_LIST、SYS_SYSTEM_DET | baseline readiness，非本表call-site | 共用bootstrap | renderer smoke，不宣稱本表業務用到 |

標準renderer產生schema/seed/verification與hash；slice renderer僅以授權overlay補本地DDL欠缺的identity，記錄base hash與overlay hash。驗收operation驗證所輸入SQL/manifest，再建新database；local settings唯讀交CLI且不可提交。

schema三方：DDL／SQL sys.columns核type、byte length、nullable、ordinal；DataTable／record以20欄名稱、型別、長度、nullable核對。nvarchar lengths使用UTF-16單位／SQL bytes×2；varchar CP950。TRX_DATE為varchar19、yyyy/MM/dd HH:mm:ss。

Source到DB oracle獨立重讀原Excel與XMLnumeric，不把CLI JSON當expected。逐欄核business值、keys、identity、批次timestamp；按year/director/sponsor以wide integer合計，原始檔hash前後不變。這是指定兩來源的離線證據，不等於校級每師平均或全部歷史年度驗收。
