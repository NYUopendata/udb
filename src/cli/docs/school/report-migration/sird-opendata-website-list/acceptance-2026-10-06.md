# 校14課程、採購及校務資訊公開網址驗收

範圍為114第三次HEDB74→222、TVEDB73→219，兩原件各自交易，147校union，僅第一實體sheet。六欄source→COURSE/PURCHASE/IR依實體位置展開，不合併／去重、不新增學期。真NPOI2.7.0 zh-TW與openpyxl全894cells逐格相等：882資料格全String:@、numeric/formula/merged0。兩來源URL全非空，最長161字元。[來源](source-facts-2026-10-06.json)。

原basename判HEDB/TVEDB/STAT最後符合者，父目錄不參與。Trim+Pad4查Public無ACTIVE/OLD/CURRENT條件、首key.Trim、miss空字串；整本lookup/URL整理先於YEAR signed Int32轉換。URL不改內文字元、不補scheme；三基本類空值補'-'、optional PURCHASE2空值保留；六／七欄完整profile是明示restriction。正式原件只六欄，optional2以synthetic unit驗證，不宣稱原件含此欄。

**HTTP可達性檢測與原件旁問題xlsx產製 deferred**：資料匯入範圍不宣稱完整UI等價。每次成功outcome及JSON plan有且只有1個URL_ACCESSIBILITY_NOT_EVALUATED診斷；本輪無HTTP請求，不以歷史問題檔當當前連線結果，沒有改寫原件或既有問題xlsx。12個候選/問題檔SHA全保持不變。

新loopback14378／IPWEB_SCHOOL14_20261006，SQL13欄（4int/9nvarchar、UTF16 bytes）、全NOT NULL、單RptSeq PK、nonidentity離線overlay。RptSeq=globalhexkey−1為明示技術差異，不宣稱legacy每批自增等價或正式identity已驗。SEQ與bulk同whole-workbook交易。147refs為合成資料；sharedrenderer附combo/current/114/1=UNUSED1141未供本CLI使用，不是來源學期或master依賴。正式schema/reference未驗。

2JSON逐12plan欄、6成功SQL逐13欄與year/category counts、URL Unicode/特殊字元、key/RptSeq一致。兩輪不清庫NOW1→442→883；兩profile各以真CHECK拒最後展開row，整批rows/SEQ exact rollback，移除constraint後retry，final1324列含sentinel0/key1與NOW1324。每展開row clock各取一次由可控unit斷言；SQL逐row在process時間窗內，相同秒合法，不誤以same-second推論單clock。Refs/schema/PK/pins/sentinel及既有rows前後保持。

Root獨立原件oracle核74/73→222/219、JSON12/SQL13全部URL字元、6batch/year/category/key/clock、2rollback及refs/schema/PK/pins/sentinel、每成功exactly1未跑HTTP診斷全PASS。

106.NET（98xUnit+8ReceivedCall）與9Python有效assertionRED先核再fill；新slice無historicalremediation。全suite2556.NETpass/1既有skip，Python453main+28subtests=481JUnit，真Roslyn30types/7bindings/281calls/0errors對lockedExpected；tests只whitespace formatting，未改assertions。Runner新增後layout4pass。

[Receipt](acceptance-receipt.json)、[root覆核](root-independent-review.json)、[RED](behavior-red.md)、[封存](evidence/manifest.json)。未連正式DB、不push，較早批次與問題檔不在匯入範圍。
