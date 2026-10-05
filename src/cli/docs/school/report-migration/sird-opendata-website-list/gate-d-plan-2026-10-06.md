# 校14新隔離庫 Gate D

候選容器 `udb-acceptance-school14-20261006`、`127.0.0.1:14378`、`IPWEB_SCHOOL14_20261006`。render 位於 `/tmp/udb-school14-evidence/bootstrap-reviewed`，bootstrap-summary SHA256 `6ea98c3a777062d851c4af91ca4f1aa23d0855088c64f27adb81e907966de7b3`。尚未建庫或套SQL。00/01/02/03/90各一次，只限新空庫，02含DROP不得重跑；04不執行、不reset。

Target 13欄、4int/9NVARCHAR、全部NOT NULL、單RPT_SEQ PK、nonidentity明示技術overlay。metadata長度以UTF16 bytes核對。147個synthetic學校reference，查詢unfiltered／首筆trimkey；shared renderer附combo/current支持表皆unused，`114/1=UNUSED1141` period/master亦unused，不宣稱來源學期、不讀master。正式schema/reference仍未驗。

HEDB74→222、TVEDB73→219，原件→normalized bytecopy→JSON12→SQL13全欄；保原URL字元、年度/類別counts、basenames分類。每workbook outcome有1個URL_ACCESSIBILITY_NOT_EVALUATED診斷，本次無HTTP請求亦無問題xlsx輸出，不宣稱UI旁路等價；既有來源/問題檔唯讀。

兩輪不清庫：NOW1→442→883；每profile真CHECK拒最後展開row的RPT_SEQ，全舊rows與SEQ exact rollback；移constraint後整本retry，兩retry後1324列含sentinel0/key1、NOW1324。每展開row各取clock一次（unit可控clock明確測呼叫/不同秒），SQL逐列時間落在process window內；相同秒字串合法，不誤以所有相同秒證明單clock。新RptSeq=globalhexkey−1，schema/PK/refs/sentinel/pins前後保全。

Runner `src/cli/tools/acceptance/school_sird_opendata_website_list_acceptance.py`，2JSON/6成功SQL/2預期rollback。每次CLI前pin Opendata/Ulist至新loopback DB，私密settings不封存，SQL/process命令與exit/stdout/stderr及snapshots保存後root獨立source oracle。root核可D與C完成後才啟動新容器。
