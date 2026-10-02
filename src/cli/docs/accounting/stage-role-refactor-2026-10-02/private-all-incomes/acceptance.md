# 財2-6／SH01-PrivateAllIncomes 驗收

範圍僅新 .NET `private-all-incomes import`；基線 `00306cdcaf322cd52c715c617fa483232067802d`，import／persistence contract 2.0.0。其他表冊不沿用本次完成判定。

## 來源與隔離

- 原始來源：`/home/cys/external/plan-work/115/會計處/(2階)(會計私立)財2-4、財2-6至財2-10_-_備查後資料0419.xlsx`，sheet `財2-6`；驗收後SHA256仍為 `4afde92c00242274c0fecb009f433f42ee45aed645855a77e5fa0bc14d831e63`。
- 共用normalization：102列、21欄，資料checksum `4ae04a6ec1165045a6ed3ea1ae9d27e9f8f9fcd68e08370f9a81b92094019338`；normalized檔SHA256 `5b355807f2d8fbe52e380e14ca006899700ec479298eaaeb999083bf5a29ffde`。無資料列特例transform。
- 使用core operation建立新容器 `udb-acceptance-accounting-incomes`，僅 `127.0.0.1:14338`、`IPWEB_ACCOUNTING_SH01_PRIVATE_ALL_INCOMES`；未寫正式DB。
- Lookup references來自既有formal snapshot，target DDL來自 `Docs/ERD/HEIP_114_PRODUCTION/tables/ACCOUNTING_PRIVATE_ALL_INCOMES.md`，不是本次live production schema擷取。八表readiness PASS，其中四表只屬bootstrap baseline。
- Bootstrap SQL SHA256 `f19b18033fe901557afdab2e83ef457653f99c9e6e33caf1172c2bb3e9ecb70c`；snapshot是既有受信來源，SQL hash不等於獨立payload來源證明。原始資料、seed與密碼不提交。

## Before／After

| 項目 | Before | After |
| --- | --- | --- |
| Rules／Shape trace | 102→816／816→816 | 102→102／102→816 |
| JSON資料及write plan | 基準 | 僅排除指定artifactPath後全同；DB0列／SEQ0 |
| SQL首輪 | 816列／SEQ816，14欄一致 | 816列／SEQ816，14欄一致 |
| SQL第二輪（中間不reset） | PK碰撞，回滾留816／816 | 1632列／SEQ1632，兩批14欄一致 |
| 首輪RPT_SEQ／NT／percent加總 | 332520／250401058／20400 | 相同 |
| 兩輪RPT_SEQ／NT／percent加總 | 未成功 | 1330896／500802116／40800 |
| TRX_DATE | 時鐘值 | 1632列皆19字、SQL可解析 |

刻意差異：SQL RPT_SEQ由同交易已配key減1產生、public trace反映正確粒度、百分比恢復使用者核准的legacy ToEven。正負1.225分別為1.22／-1.22；正負1.235為1.24／-1.24。真實corpus JSON相同不能推論所有midpoint前後相同；專門runtime及Python案例驗證核准差異。金額保留解析decimal、不round；TOTAL依來源原值作為第八類持久化，不重算也不刪除。

## Schema 與交易

15欄全部NOT NULL；九個字串長度依ERD：六個12、兩個1、一個19，逐欄值見facts。DataModel constructor、欄名／欄序／CLR type／nullable metadata與DataTable相符；SQL NT為DECIMAL(15,5)，percent為DECIMAL(12,4)。CLR decimal不是SQL容量證明；sys.columns另外核對precision／scale。

兩個本批真實SQL測試皆實際執行，以全部欄位row JSON及SYS_SEQ比較前後：第二列學校key超長使materialization失敗；另一案例在真實配號後僅替換最後key製造既有PK衝突，SqlException 2627／2601且先前bulk及配號共同回滾。Adapter邊界測試另外使用fake allocator，不宣稱解決共用allocator既有unchecked Int32容量問題。

## 驗證與重現

[acceptance-facts.json](acceptance-facts.json) 保存before／after摘要及native TRX hash；[architecture.md](architecture.md) 保存fresh Roslyn與獨立架構審查。Compiled red：.NET10項預期失敗、Python2項預期失敗；full green：.NET1659 passed／0 failed／1 skipped，Python230 passed。Skip只為舊學生formal lookup未設連線；本批與RelatedRatio共四個SQL rollback均Passed。Build PASS，fresh Roslyn0 errors、七binding不變。

測試入口為test skill；指定兩個隔離config作 `IPWEB_PRIVATE_ALL_INCOMES_TEST_CONNECTION` 及 `IPWEB_RELATED_RATIO_TEST_CONNECTION`，不把密碼放命令列。Native TRX在 `src/cli/.local/accounting-sh01-private-all-incomes/trx`；runner events見facts。全套測試包含worktree既有未提交學生／report測試，不把它們納入本批commit。

`plan/reviews/migration-batch-closeout/2026-10-02-private-all-incomes-bootstrap.py` 產出bootstrap後，依 `core/operations/import-acceptance-db/README.md` 建立固定隔離庫。`2026-10-02-private-all-incomes-replay.py --phase after --reset` 只在起始清除此批target及歸零SEQ，兩輪之間不reset。Before證據來自基線DLL，不可用after DLL重寫。

## 剩餘範圍

下一張為PrivateCurrentExpenditure／財2-7，必須另走完整SOP。共用allocator容量由shared_cli_infrastructure_maintainer先建立獨立contract及真實SQL邊界red後處理；HP01／QL01／MT01／DOC01尚未完成。本次不推送遠端、不擴大rounding修正到其他表冊。
