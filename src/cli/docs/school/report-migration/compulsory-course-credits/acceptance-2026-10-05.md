# 校2 離線驗收紀錄

範圍：`udb-school`／`refactor/school`，11410第三次目錄內的113學年度高教與技專原件。契約0.1.0與Expected Graph於填充前由root依本輪自主監控授權鎖定。

| 來源 | 每次列數 | 必修學分合計 | 選修學分合計 |
| --- | ---: | ---: | ---: |
| 高教 | 11,496 | 188,487.60 | 243,450.10 |
| 技專 | 7,061 | 196,857.00 | 156,909.49 |

每來源JSON預覽一次、SQL保留既存資料連續匯入兩次；兩輪共37,114筆。再分別施加SQL CHECK constraint造成真bulk失敗，核對既存所有列及SEQ完全不變，解除constraint後各重試一次。最終55,671筆業務資料＋1筆sentinel，SEQ_RPT=55,672。identity(101,3)與業務序號分離；兩次失敗identity有空號，未補回。

獨立驗收工具直接讀原件XML及唯讀reference snapshot推導expected，不拿CLI JSON當expected。逐列18欄核對包括DBNull/字串/decimal、來源判定、報期、學制、學校、audit defaults、business key、identity；逐列timestamp在CLI process時間窗內。JSON前後DB整體資料與SEQ相同。

校2保留學制名稱／代碼實體順序last wins、缺少學校強制ISCED為「-」、舊學系代碼NULL、明確空學分解析失敗、缺格學分0、每次append；NVARCHAR保留內部NBSP及相容字。高教數值scale0/1、技專scale2，本批沒有decimal捨入。

環境：container `udb-acceptance-school2-20261005`，ID `20c47c37f119e6189d07c64b5b8760f16e923fa79e98560511d01d0eb6ef0b98`，loopback `127.0.0.1:14367`，database `IPWEB_SCHOOL2_20261005`。新建庫僅套用00/01/02/03/90；未執行04 reset。其他既有container IDs未變。

隔離DDL源自歷史ERD，identity為明示fixture overlay；核對18欄名稱、型別、長度、numeric(10,2)、NULL、identity、PK及實際collation，首尾一致。SYS_B_UNIVERSITY、OPENDATA projection、SYS_SYSTEM_DET及SYS_RPT_MST前後一致；學校與學制為來源衍生synthetic資料，學制刻意ACTIVE=N驗證legacy無ACTIVE條件。正式schema／identity／reference未驗證，未連正式DB，未部署。

驗證：build成功；.NET 1,704 passed／1 skipped，Python342 passed。32個.NET原始test-first RED與2個Python oracle增量RED經root審查後才fill；12個.NET guard及normalizer測試為regression，見[Behavior RED](behavior-red.md)。新Roslyn semantic scan：27 types、7 stages、283 calls、0 errors；Expected未修改。

[機器收據](acceptance-receipt.json)、[來源](source-facts.json)、[封存清單](evidence/manifest.json)。封存含完整runner logs/TRX/JUnit、stub快照、schema/reference、每批結果、失敗前後狀態、CLI process logs與SHA；不包含連線憑證。完成範圍不延伸到其他來源、正式匯入或發布。
