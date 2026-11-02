# 校14 共用正規化與原件驗收

核准114第三次高教74列／222網址、技專73列／219網址。兩份原件均為6文字欄，共用JSON／Python整理為固定10欄；另核准受控7欄來源保留PURCHASE2。6欄來源明示PURCHASE2不存在，不產生第四筆；7欄明空則保留OptionalBlank。所有原列、894個原格（含表頭）、來源型別與處置完整對帳。

CLI僅讀固定10文字欄與必填manifest／config／來源雜湊，沒有原格式或byte-copy回退。basename分類、全檔學校查詢後年度檢查、URL業務展開、每筆clock與append契約保留。原始header／sourceValues另以manifest綁定後傳遞至報告，問題資料保留原6／7欄、原文及順序，不輸出技術欄；URL順序依已驗presence，不按固定欄重新排序。

獨立原件expected直接對JSON12／SQL13每欄每序及全URL報告明細。兩來源各JSON完整before／after、兩輪append及真CHECK回滾重試均通過；隔離14383保留1,324筆既存資料，最終2,647筆／SEQ2,647，schema、PK、參照與原資料不變。

147校網址全部採明示skip，報告441筆明細為NotEvaluated，不宣稱可達。受控localhost另由7欄原Excel→共用Python→真CLI→JSON／Excel驗證200、403、404、redirect、timeout、invalid與optional blank及完整原列。晚發生report競態保留KEEP檔、匯入success及ReportExportFailed，不要求重跑匯入；HTTP測試前後2,647筆／SEQ完全相同。

31個有效C# RED原測試不變而GREEN；10個Python既有text-only控制PASS。最終3,343個.NET通過、1個既有未執行，Python665個＋28個subtests通過，另3個原件丟列／重列／同集合換值控制通過。Roslyn40個type／7個stage binding／700個call、errors=[]；runtime與assembly SHA gate在SQL及HTTP前。既有basename test的臨時路徑／manifest fixture已適配，新31個測試未改。

正式資料庫零連線。nonidentity、hexkey−1 RPT_SEQ與合成參照仍是離線設定，未驗正式schema／部署。

- [契約](../../../../contracts/school-sird-opendata-website-list.contract.yaml)
- [HTTP／報告規則](../http-report-contract-2026-10-06.md)
- [Expected](expected-graph.json)
- [交付紀錄](completion-receipt.json)
- [封存與SHA](evidence-archive.json)
- [原件驗收](reproduce/run_acceptance.py)
- [受控HTTP驗收](reproduce/run_http_probe.py)

前處理使用 `tools/excel/normalize_excel.py --source <原始Excel> --config config/school-normalization.headers.json --out <新目錄>`；兩真來源mapping為`school-sird-opendata-website-list-hedb-114`／`-tvedb-114`，受控七欄為`-controlled-seven-114`。CLI使用`sird-opendata-website-list import --file <固定平面Excel> --manifest <manifest.json> --target json --output <新JSON> --report-output <新報告.xlsx>`；離線驗收明示`--skip-url-checks`，正常使用預設檢查HTTP。

實作已提交 `f8e62362dbbc3ba0f2872d189134f1b7d96a878a`。completion receipt 與封存雜湊代表實作提交前的驗收快照；本次僅回填實際 commit，未改動驗收程式與結果。
