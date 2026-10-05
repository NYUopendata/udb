# 校8／9新隔離庫驗收

待root核准新container udb-acceptance-school89-20261006／127.0.0.1:14374／IPWEB_SCHOOL89_20261006；port無listener。SQL包 /tmp/udb-school89-evidence/bootstrap-reviewed，manifest SHA b8f8d3ce6f878f20c460f1bf0c594a5be5dc508972d2c7b79b14168a56228fe5。目標21欄與歷史ERD一致、RPT_SEQ nonidentity PK離線設定；正式metadata未驗。144來源學校union、22CITY與114/1=RPTMST1141全部synthetic，第一county inactive驗無active查詢。

使用core/operations/import-acceptance-db/run.py新容器執行00/01/02/03/90，絕不04/reset。預置sentinel RPT_SEQ0/key1/NOW1。重用現行normalizer兩mapping與既有独立XML oracle（same source SHA及numeric/decimal parser），源17欄lexical、JSON20欄、SQL21欄含batch clock完整比較；schema/PK/nonidentity/reference前後不變。來源原件及normalized manifest/hash保持。

combined與各profile JSON共3次，零DB/SEQ變動；combined329連續兩輪，SEQ1→330→659；combined第二profile grade1真CHECK失败，驗第一profile亦回滾，retry329後SEQ988；個別校8真CHECK rollback/retry166至1154、校9rollback/retry163至1317。final1317含sentinel／SEQ1317。全程same DB noreset。late-key terminal邊界另用獨立unit/allocator probe驗，不修改此鏈SYS_SEQ或舊rows。

ConnectionStrings Opendata/Ulist環境變數均只指新loopbackDB，不走預設正式參照庫。runner僅重用已核獨立oracle做解析及project_rows，不重寫數值語意；root以openpyxl重算各profile及combined 8numeric/43countygrade buckets，真CHECK訊息、rollback前後、JSON/SQL、SEQ/key/clock均須審查。
