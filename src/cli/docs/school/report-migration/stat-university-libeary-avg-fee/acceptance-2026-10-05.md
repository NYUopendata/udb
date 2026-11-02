# 校6資料驗收

本輪指定114統計處原件147校、15欄，10個numeric欄依YEAR114對應112→CURRENT、111→NEARLY_1、110→NEARLY_2，來源近三年平均直接保留。每次147列，未重新計算平均。來源1617個numeric全General整數且NPOI zh-TW一致；原件/copy SHA前後不變。112/113來源與綜合workbook排除。

163.NET＋14Python全有效assertion RED經root核准後fill，原stub/test snapshots/IDs/SHA與完整log/exit/TRX封存；C#token等價排版後full solution2079pass/1既有skip（5 unique TRX），Python390pass＋28subtests。真Roslyn29types/7bindings/276calls/0error，Expected SHA `159204cb315331dfbe8270d709ac85900d11827485c01c2e1d5aeea2e44027f1` 未變。

隔離環境：`udb-acceptance-school6-20261005`、`IPWEB_SCHOOL6_20261005`、`127.0.0.1:14372`。21欄依歷史ERD，7numeric(18,0) nullable、3學生數int NOT NULL、YEAR int、PK RPT_SEQ；僅identity(101,3)為離線overlay。147來源校及額外duplicate參照全synthetic，正式schema/identity/reference未驗。

- JSON147列，逐21欄與10合計由獨立XML oracle核對，readonly references且DB/SEQ前後不變。
- 兩輪no-reset各新增147列，SEQ1→148→295，既存sentinel與第一輪列保持不變。
- 真CHECK拒STAT讓bulk失敗，既存295列與SEQ295全回滾不變；identity空號可接受。移除本次constraint後retry147列，final442含sentinel、SEQ442。
- keys與identity分開驗；audit均在process時間窗內；schema/PK/identity定義/reference前後不變。
- 重用Public原義query於校6新庫再驗inactive、old仍接受；missing空、duplicate返回兩者之一且Trim、SQL injection樣參數不命中。無ORDER BY，因此不承諾特定首筆。

Root獨立用openpyxl直接原件以114 year－2／－3／－4重算JSON與三SQL成功批次，21欄、10sum、keys/clock、full rollback／schema/reference/identity/PK/sentinel、final442／SEQ442全部PASS；script/result納封存。

[receipt](acceptance-receipt.json)、[封存manifest](evidence/manifest.json)為證據入口；工作證據`/tmp/udb-school6-evidence`含rawSQL/process/log/JSON/snapshots。

核准差異：base header/empty/source shape與numeric18範圍structured guard、atomic SEQ與bulk、ReadSource materialize query及每列clock；原件numeric profile限General Int32整數，text cell business parser仍保7費用decimal固定styles/AwayFromZero0與3counts同styles。.0可而非零小數count拒絕，缺numeric預設0與present blank失敗分開，unknown dynamic header不猜年。

正式部署／发布、其他來源與正式DB驗收不在完成範圍；全程未連正式DB、未reset舊庫、未push。
