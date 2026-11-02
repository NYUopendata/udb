# 校16董事會成員三親等任職人數隔離驗收

選11310高教司flat43列／year113／人數sum34與11410技職司目錄mixed flat60列／year114／sum151。後者含一般大學17、宗教研修學院3、技專40，不依目錄改值；source grain為school/year，各workbook獨立交易，union83。原件固定MOE是legacy command規則，無學期，不推原件年度／學期。真NPOI2.7.0 zh-TW Formatter對openpyxl630格相等；normalized bytecopy保原SHA與數值樣式。舊版本flat、多sheet第一sheet學校清單／title／formula原始件不屬本輪驗收。

先Year `^\d+$` 再Int32.Parse（0允許），再ACTIVE Y list exact Pad4 first lookup但非CURRENT，Count.TryParse失敗0／負數保留，最後Year／University Validate：missing／empty key／old school skip並回報nonblocking診斷；raw key不Trim，whitespace非empty。Count.Validate不呼叫。整本全被filter合法0plan。來源與查詢規則未沿用校13CURRENT或校15master／sequence。

JSON9個plan欄含本地RptSeq0..N−1、不含trx_date；SQL10欄真lower_case。舊ordinal TRX_USER_KEY落第9欄trx_user，新shared name mapping直接用trx_user。serial_number1、data_sourceMOE、activeN、Robot／serial1。clock整批一次，`yyyy/MM/dd HH:mm:ss` VARCHAR19。

## Identity驗收overlay及正式限制

ERD無正式identity證據。本次新DB採明示 **synthetic IDENTITY(1,1)**；runtime精確要求此identity與10欄／5int／5CP950varchar／單PK，nonidentity target不支援並failstop。正式schema／identity／reference尚未驗，不宣稱正式metadata已核實。**沒有businesskey、HAVE_DATA、masterlookup或SEQ配置**。

Readiness讀sys.identity_columns seed／increment／last_value，用long檢Int32容量，不從MAX(rpt_seq)推序號；末Int32Max可用、下一非空批拒絕，terminal空plan不消耗。JSON／DataTable本地RptSeq與DB generated identity刻意區分。

新14380私有#School16IdentityProbe真sharedBulk supplied0／999→generated1／2，證明default不KeepIdentity；before==after正式target[]／SEQ0／identity lastnull。root核probe才做E。純驗收probe不證明正式identity。

## 同庫重播、rollback及獨立覆核

IPWEB_SCHOOL16_20261006／127.0.0.1:14380，新00／01／02／03／90各一次、未用04／reset。83synthetic reference與unused113/1 sharedseed（runtime不查master）。哨兵identity1，不寫SEQ。原件43/60與synthetic missing校1列分別JSON核9欄；六成功SQL批核10欄／year113與114／sums34與151／單批slashclock，兩輪不清庫。

真lateCHECK失敗rows及SEQ原樣，但identity **不回滾**：高教207→250（43個gap），mixed293→353（60個gap）；retry分別251與354起，不reseed／reset補洞。最後310列含哨兵、identity413、SEQ全程0。空SQL missing校probe前後rows／identity／SEQ完全不變，原diagnostic stdout保存。refs／schema／PK／pins／sourceSHA／sentinel均前後相符。

Root獨立openpyxl oracle核2原件43/60、sum34/151、JSON9／SQL10逐欄、6success batches、rollback與identitygap、retry、final310/413/SEQ0、empty／schema／PK／refs／pins／sentinel全部PASS。

## 驗證與證據

新slice先106.NET全xUnit assertionRED（95unit／5functional／6integration）與9Pythonfail，build0／discovery0後root核可fill。初期stub補IStage顯式wrapper是編譯準備，不當業務RED。最後.NET2786pass／1既有skip、Python472main+28subtests=500JUnit，真Roslyn31types／7bindings／279calls／0errors；contract／Expected不漂移，tests僅排版。Runner standalone layout4pass。

CLI assembly preflight的ipweb-import.dll候選不存在即退出且未碰DB；隨即固定實存IPWeb.AccountingImport.Cli.dll，非業務RED，不重建庫。完整logs／exits／TRX／SHA／snapshot／probe／root script在[封存](evidence/manifest.json)。[Receipt](acceptance-receipt.json)、[root review](root-independent-review.json)、[RED](behavior-red.md)。production零連線，未push。
