# 高教當期實習期間明細契約

來源115第一次高教學生類(X)學10，原件資料row4..2330共2327列；mapping由root獨立盤點，Python只選欄/別名/文字NULL→空字串，不再pivot或計算。沿原student-internship-situation契約，新增明示period-details-v1 profile，不改舊wide profiles。

標準十欄依序：學年度、學校代碼、學校名稱、學系代碼、學系名稱、學制名稱、實習期間、人次男、人次女、實習時數。CLI參數為--source-profile period-details-v1、--data-source HEDB、--manifest及--config；資料來源須與config.target.dataSource同為HEDB，不能由檔名猜。ReadSource只接受共用provenance驗證的標準輸出，原件只用於來源ledger校驗，不重新轉置/猜表頭。

ApplyBusinessRules沿既有year/校碼/系碼/系名/學制字串正規化及參照解析，按這五鍵聚合。期間值寒假實習、暑假實習、單一學期實習、學期期間實習、全學年分別對winter/summer/semester/in_semester/year。男、女各自checked整數合計；時數先decimal精確累加，再沿既有ParseTotalHour規則Round2 AwayFromZero並限decimal(10,2)。未出現期間的空集合為0；個別非法/缺值/負數仍沿本表strict拒絕，未知期間拒絕。聚合overflow整批拒絕，保留受影響完整來源群列。參照依此次import快取，不逐原列重複查詢。

每群產1主、10人次子、5時數子；預期1517主+15170人次+7585時數=24272。原Deterministic SHA ID（S20）/audit/append及三表交易不變；兩次匯入由unique約束拒絕、完整rollback，不做upsert。正式identity/schema及隔離SQL驗收由root負責。hours原件binary64尾數保留到CLI精度處理，不另設Python捨入。

七階段Expected Graph：ReadSource（共用provenance與固定10欄）→Validate（標準欄與非空批次）→ApplyBusinessRules（strict解析、參照快取、五鍵分期聚合、原群追溯）→ShapeTarget（既有1/10/5）→PrepareWrite（既有ID/link）→Commit（既有三表append交易）→ProjectResult。可定位錯誤預設輸出完整canonical列＋原件path/sheet/row/fullcells；零診斷不產空檔；批次錯誤不虛構原列，後續失敗保留已收集診斷及sourceGroups。

RED：多明細分期聚合/缺期間0/先加後捨入/快取、非法負數完整錯誤列、合計overflow錯誤原群。控制：舊wide行為、篡改provenance或HEDB來源宣告拒絕、後續交易失敗不捏造列錯誤。實件原件獨立oracle、SQL rollback/retry/duplicate由root驗收。不得以stub/編譯失敗代替behavior RED。
