# 校13 共用正規化與原件驗收

核准範圍為114第三次高教623列、技專727列。共用 JSON／Python輸出固定13欄，原1,350列完整保留；CLI按既有順序查詢學校、解析日期／年度、產生diagnostics，再排除技專38列（秘書32、其他3、顧問3），每輪共1,312筆。

原件資料格均為文字。`numericFormats: {}`明示禁止數值資料格，不猜測數值日期；原文字五碼OADate與既有regex／substring日期語意仍在CLI業務。缺格與明確空格由presence区分，所有原列原格、表頭、空白停止列與去向保存在manifest／報告；新CLI僅接受固定13文字欄與必填來源/config/output追溯，不接受歷史byte-copy manifest。

原始Excel獨立expected直接核對JSON17／SQL18全部欄位及順序，含1350列原值與角色排除原因。兩來源各JSON完整before／after、兩輪append、真CHECK回滾重試，另合成all-filtered JSON／SQL空批次均通過。隔離14377保留3,937筆既存資料，最終7,873筆／SEQ7,873；原資料、參照、schema及PK不變。每批clock、全域hexkey−1 RPT_SEQ及nullable語意保留。

27個C#與10個Python有效RED先於fill；其中一個lookup測試修正NSubstitute空字串預設為明確null，保留原RED、首次GREEN失敗及舊reader補證。補證首跑incremental build未重編CLI而意外PASS，完整保留且不算RED；再次實際舊reader編譯取得單案assertion RED。最終3,312個.NET測試通過、1個既有未執行，Python665個與28個subtests通過，另3個原件丟列／重列／同集合換值控制通過。Roslyn32個type／7個stage binding／542個call、errors=[]；runtime與assembly SHA gate在SQL之前。

正式資料庫未連線。nonidentity、參照資料仍為離線overlay與模擬，不代表正式schema或正式匯入已驗。

- [契約](../../../../contracts/school-sird-director-and-supervisor-list.contract.yaml)
- [Expected](expected-graph.json)
- [交付紀錄](completion-receipt.json)
- [封存與SHA](evidence-archive.json)
- [獨立驗收程式](reproduce/run_acceptance.py)

前處理使用 `tools/excel/normalize_excel.py --source <原始Excel> --config config/school-normalization.headers.json --out <新目錄>`；兩來源分別選明確`school-sird-director-and-supervisor-list-hedb-114`與`-tvedb-114` mapping、工作表1／2。CLI使用`sird-director-and-supervisor-list import --file <固定平面Excel> --manifest <manifest.json> --target json --output <新JSON>`。

實作已提交 `4120740bff7034928efea86b3b6b81d05e3eac0b`。completion receipt 與封存雜湊代表實作提交前的驗收快照；本次僅回填實際 commit，未改動驗收程式與結果。
