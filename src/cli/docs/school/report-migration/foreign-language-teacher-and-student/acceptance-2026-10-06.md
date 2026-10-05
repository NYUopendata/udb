# 校15全外語授課學程隔離驗收

11410第三次113年度來源：HEDB268列14欄／46校、TVEDB168列11欄／26校，共72校union。各workbook獨立交易，first sheet bytecopy，不合併去重；兩原件無學期。真NPOI2.7.0 zh-TW對openpyxl5625cells完全相等，HEDB1608個numeric General counts、其餘文字@；技專全部1848data文字@、無空值/formula/merged。

高教學制代碼查詢，學制班別名稱不是legacy學制名稱，不alias；技專學制名稱查詢，兩teacher欄原件不存在，保legacy int model defaults0且manifest legacyDefaultFields明示，不當source欄實值。學制code/name若同時存在依physical順序覆蓋，sixInt32與lookup錯誤順序按physical cells；rawyear整本解析後Distinct，113/0113不合併，每rawyear固定master semester1。Input semester無論上/下均不改此legacy查詢，不推定source學期。

Public學校lookup unfiltered first key.Trim/miss空；system code/name也是unfiltered first Trim/miss空，master ACTIVE=Y、first key不Trim/miss空。JSON18無runtimeTRX_DATE或businesskey；SQL19 mixed包含8int、DATA_SOURCE NVARCHAR12、9VARCHAR CP950、真正DATETIME。每row取clock並截subsecond，符合legacy whole-second字串送DATETIME的結果。

## 唯一明示CP950不可逆投影

HEDB Excel row139「理工學院大數據科學國際學士班」原有U+F9E4/U+F969，source/normalized/JSON/DataTable全保原字。SQL預期「理工學院大數據科學國際學士班」（U+7406/U+6578）；兩字bytes B27A/BCC6。僅此department欄兩codepoints准許best-fit，其餘不可逆字元failstop，不做NFKC或資料修正。每HEDB成功outcome 1個LegacyVarcharBestFitProjection診斷、TVEDB0。**不宣稱source→SQL Unicode全等價**。

新14379同庫私有#CP950Probe的System.Data.SqlClient package4.8.6 compatibility path（assembly4.6.1.6）、Microsoft.Data.SqlClient（assembly5.0.0.0）、真shared SqlAccountingDbContext.BulkInsert及SQLCAST都驗B27ABCC6→理數。target0rows/SEQ0 before==after，probe exit0；root核結果後才匯原件。此probe在net10.0執行，**正式.NET Framework4.8 legacy runtime NOT_RUN**，不能冒稱正式driver/runtime全等價。原probe output及兩字codepoints/bytes完整封存。

## 隔離SQL驗收與限制

IPWEB_SCHOOL15_20261006／127.0.0.1:14379新空庫00/01/02/03/90各一次，無04/reset。72synthetic學校、113/1=S15M1131 master、5code+5name獨立synthetic system seeds，不推code/name業務對應。正式schema/identity/reference未驗。

Legacy GetsysKey配置但keys完全未入target；本次單RptSeq PK nonidentity overlay以allocatedhexkey−1做全域RptSeq，是明示技術差異，不宣稱legacy每批自增等價，不發明businesskey欄。NOW>=maxRptSeq+1是此overlay collision readiness；SEQ+bulk同whole-workbook transaction。

兩正常JSON全18plan欄，六成功SQL全19欄逐值，其中上述唯一投影另列source/DB差異。六sums HEDB2452/2624/3268/3271/1110/807；TVEDB842/976/1486/1229/0/0。雙輪NOW1→437→873，不清庫；每profile真CHECK拒最後新row，所有舊rows及SEQ exact rollback，移constraint後retry。最終1309列含sentinel0／NOW1309。DATETIME每row whole-second、processwindow、refs/system/master/schema/PK/pins/sentinel/六候選原件SHA前後保全。

Root獨立openpyxl oracle核268/168、rawJSON18、SQL19唯一row139投影、sixsums/techdefault0、6batch/2rollback、DATETIME、refs/schema/PK/pins/sentinel/診斷全PASS。

## 測試及證據

124.NET assertionRED（123xUnit+1Received）與10Python failure先root核再fill，新slice無historicalremediation。Full final2680.NETpass/1既有skip、Python463main+28subtests=491JUnit，真Roslyn30types/7bindings/322calls/0errors對lockedExpected。Tests只whitespace formatting；C首次全綠後因VARCHAR-only CodePage metadata CASE修正而重跑c-final-*，原log保留。

[Receipt](acceptance-receipt.json)、[root review](root-independent-review.json)、[RED](behavior-red.md)、[封存](evidence/manifest.json)。正式DB零連線、不push；前兩批非本輪來源。
