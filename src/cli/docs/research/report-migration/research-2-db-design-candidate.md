# 研2 DB adapter／bundle 候選 v0.1

狀態：ROOT_DIRECTION_APPROVED，逐段contract/QA→RED→fill/render；不是run核准。Pure verifier已fill/green，reader/source已有14案RED核准；SQL尚未render、未建立container。

## 資源及安全

新增專屬`udb-acceptance-research-derived-20261003`，預留127.0.0.1:14348，DB `IPWEB_RESEARCH_DERIVED_20261003`；不reuse/reset研1或其他容器。長期工具不硬編這些值，只接受顯式loopback endpoint、expected DB、container、受保護localsettings；先驗Docker binding及DB_NAME才讀資料。CLI子程序明示隔離connection環境覆寫；不用formal fallback，不輸出credentials。

唯讀adapter僅持有固定八物件＋原view SELECT清單，回傳snapshot給pure oracle與實view15欄作multiset比較；不接受任意SQL參數。DDL、真教師分母staging及失敗注入屬獨立驗收setup責任，不能藏入readonly adapter。沿用研1已測IsolatedSql transport安全邊界，不另寫一套連線secret處理。

## Bundle 邊界

依repo ERD建立本slice真實column型別/順序，表冊raw RPT_SEQ僅明示IDENTITY(101,3) offline overlay。SYS_B_UNIVERSITY／SYS_RPT_MST／SSYS_COMBOBOX_LIST及三teacher表採所需完整ERD，不將老師來源metadata未知欄誤認正式資料。MTL為隔離本地表，模擬原跨庫view輸出，絕不創建連到IP_114_PRODUCTION的view。原研2 CREATE VIEW SQL原文保留（只移除Markdown包裝），hash綁定，不修業務邏輯。

00/01/02/03/90與bootstrap-summary遵operations白名單，明列每個來源DDL、產物hash及overlay假設。所有SQL完成後交root逐檔審查才准run.py。90＋import前schema gate須查真DB collation/CP950、identity、15欄view schema、reference與原view定義hash。

## 112 source profile 與教師分母

使用coverage packet三原檔＋單一112會計清單（SHA cf905969...），school key/period key為明示simulated value。學校名稱及分類取完整112清單，絕不按研2輸出逐校修reference；保留1042/1052/1084/1185的metadata mismatch為未完成。

經費整份667列走已交付normalize_excel/research profile→研1CLI→DB，不新增研2importer或subset協定。Derived verifier比較明示112 cohort，其他年度必須分別報教師missing，不靜默宣稱全歷史通過。97個raw不同校碼有12個不在112清單，詳contract列碼；全數不屬112 cohort。保持原CLI fallback '-'、以source逐列coverage列示，不能補假歷史key或弱化研1既有failclosed驗收工具。

教師原檔59,742列先驗hash、17header、physicalblank與formula限制；Full及Part分別按112校碼加總，保留原檔加總receipt。可建立明示view-input fixture rows（各校regular一列），REGULAR/COUNT/年度/學期來源已由legacy handler證實，其他view不讀欄位一律標technical fixture；不是教師migration交付，不聲稱原17欄完整匯入。兩舊teacher表此profile保持空，另synthetic characterization覆蓋UNION multiplicity。

## 後續 QA／驗收

Adapter RED：非loopback／DB不符／container binding不符拒絕；固定SELECT無write；全15欄/Decimal/null/duplicates保真；連線誤設不得query。

Source/bundle RED：hash/header/空列/公式fail closed；教師Full獨立聚合不取derived output；112清單完整78校且4校名稱差異不被忽略；source/subset provenance；產物SQLhash/原viewhash/identityoverlay。

真SQLcharacterization：33純運算cases對SQL實查，CI Current/full/trailing spaces、decimalmidpoint/overflow、零分母、MTL及period multiplicity；每個synthetic case獨立transaction rollback，不改原view。

真來源：保留sentinel與全部既有rows；相同raw兩輪noreset，研1raw15欄/12桶/sequence先核，再比較112衍生8數值識別欄與完整15欄，metadata mismatch單獨保留。二輪不能照抄一輪經費預期：raw append使subtotal累加、teacher固定不重seed；mean必須對累加subtotal重新除算/round，而不是將已round的一輪mean直接乘2。真正bulk失敗後raw/SEQ/derived snapshot全回復，再同source retry，identity gap不當錯誤。

正式參照NOT_RUN；105–111教師missing；未經root/user裁定完整驗收不得CLI_DONE或縮74校自降標準。
