# 校10／11新隔離庫驗收計畫

新容器候選udb-acceptance-school1011-20261006、127.0.0.1:14375、IPWEB_SCHOOL1011_20261006。SQL產物/tmp/udb-school1011-evidence/bootstrap-reviewed，bootstrap-summary SHA a35343e7d3efd034a08e64df2c7c7e8ecc7a3550bef5a00c561ba87c2cd9799c。僅執行operation的00/01/02/03/90，不執行04、不reset舊DB。

目標16欄與ERD型別／nullable／decimal18,2對齊，PK RPT_SEQ nonidentity為離線overlay；146來源學校union、113/1=RPTMST1131皆synthetic，不代表正式metadata／reference。預置sentinel0/key1/NOW1；JSON3profile各1次零DB/SEQ寫入。兩輪依MOE134→HEDB748→TVEDB606分開workbook交易，各round1488，NOW1→1489→2977。每profile追加GENDER不得Female真CHECK，male-major先男後女，失敗需原有全部rows與SEQ不變；drop此測試constraint後retry本profile。三retry後NOW4465、總rows4465含sentinel。

runner school_sird_assistances_acceptance.py 使用原件獨立投影、legacy lexical Int32 oracle及6kind map，校10missingB明示0；原件全欄→normalized、JSON15plan欄、SQL16欄（clockwindow）、numeric sums與原C=A+B逐列；CP950中文原樣逐欄。比較schema/PK/reference before+after、原件SHA及sentinel不變。全部CLI lookup Opendata/Ulist env pin新loopback連線，不走預設設定。

所有失敗process exit/stdout/stderr/raw SQL及精確命令留存；root獨立oracle覆核後才記完成。正式schema、正式reference、兩份排除的校10來源均未驗。
