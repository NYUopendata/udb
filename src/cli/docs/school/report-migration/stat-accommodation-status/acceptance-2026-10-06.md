# 校8／9隔離驗收

2026-10-06 root A–E全部核可。來源TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx SHA91d333b6f64e07ea3e9817daab3d364fefd6f154b4e2ac3b829d6eb5ed1c2045；「校8 」166列gradeN、「校9」163列grade1，合計329列、144學校union、22縣市。限定這兩個114 profiles，其他來源未驗。

新loopback container udb-acceptance-school89-20261006，127.0.0.1:14374，DB IPWEB_SCHOOL89_20261006。僅bootstrap00/01/02/03/90；21col nonidentity overlay、144school/22CITY/master114/1皆synthetic。正式schema/reference未驗，不宣稱正式identity定論。

三次JSON（combined329、166、163）逐20plan欄相同且DB/SEQ不變；combined連續兩轮329且noreset，SEQ1→330→659。combined第二profile真CHECK失敗完整rollback，retry329至988；校8真CHECK rollback/retry166至1154；校9同163至1317。五成功SQL批次逐21欄／原件8numeric／43county-grade buckets／key與RPT_SEQ/clock均吻合，既存sentinel不變；final1317含sentinel／SEQ1317。

Runner實際oracle為student/report-migration/stage-role-audit-2026-10-01/accommodation/verify-acceptance.py，使用zipfile＋ElementTree；openpyxl僅建立synthetic reference workbook。原17欄XML→normalized lexical exact。Root另以openpyxl自行映射重算，numeric接受同IEEE754表示而identifier/text exact，沒有重用runner oracle。

root-independent-review.py/json驗完整schema/PK/nonidentity、references前後不變、3JSON/5SQL/3rollback與來源SHA。Runner原有metadata前後assert但未輸出after檔，本輪隨後同container/DB readonly補schema-after.json、pk-after.json與raw SQL，未reset亦未變finalstate。config-pin-receipt如實為post-execution source/settings verification，不是runtime env capture；root親讀兩connection override同env指新庫。原allocator三ADO probes独立於DB鏈，末合法key與negative NOW拒絕已驗。

.NET2173pass/1既有skip、Python414pass＋runner layout4pass、Roslyn34/7/345/0。歷史test-first缺口、本輪重建補救、唯一Expected namespace勘誤均保留。參見[RED](behavior-red.md)、[A](gate-a-review.md)、[receipt](acceptance-receipt.json)、[封存](evidence/manifest.json)。
