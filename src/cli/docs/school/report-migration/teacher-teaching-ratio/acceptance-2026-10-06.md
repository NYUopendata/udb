# 校17專兼任教師授課比率隔離驗收

四份原件各自 append：技職base147列、技職修正8列、高教113下74列、高教114上73列。每列形成1主表／4明細，保 FullRequired、FullElective、PartRequired、PartElective 順序。修正8的business IDs與base重疊，本輪不overlay、不去重、**不稱合併最新修正dataset**。兩技職檔皆TVEDB，高教HEDB。148所synthetic school references及113/2、114/1 synthetic SYS_B_PERIOD；正式schema／identity／reference未驗。

原件 bytecopy 保原SHA。真NPOI2.7.0 zh-TW對604個raw XML比例值及1208個allocation的最终target精度比對通過：比例乘100、2dp AwayFromZero，逐profile sums為10542.51/4157.49/209835、580.86/219.14/7296、5575.07/1824.93/131795、5502.20/1797.80/134806。SQL及root oracle直接讀原件XML decimal，不以binaryfloat或worker產物替代來源。

## 保留行為與新增邊界

既有year/semester parser、nonnegative Int32 counts、ratio accepted syntax、v3 ACTIVE/nonold resolver及period查詢優先序保持；與legacy CURRENT首道filter、Count.TryParse0、Percent語法等差異明列於契約，並未宣稱全部legacy等價。ApplyBusinessRules改Effect，不移動query。optional --manifest保bare-file能力，驗bytes/SHA/完整path，再按originalpath分類；JSON不覆寫來源、manifest或existing檔。

JSON主表11／明細9欄，SQL主12／明細10欄（多trx_date）。SQL精確schema、兩張表各identity(1,1)／last_value容量、CP950實際byte及exact roundtrip、decimal(10,2)不默默round，兩DataTable與values全部materialize後才任一Bulk。兩表同交易、共用單批yyyy/MM/dd HH:mm:ss clock。JSON provider以request Target/DryRun判斷，保舊writePlan.DryRun=false相容與原artifact欄位。

**雙identity為synthetic overlay，正式metadata未驗；nonidentity targets不支援。** 本地plan RptSeq0..N−1與SQL自動identity分開。沒有SYS_SEQ配置，SEQ全程0；readiness不以MAX(rpt_seq)推進identity，不reseed補rollback gap。

## 來源分類更正與同庫續跑

最初A的技職MOE推論在technical_base JSON147列實測不符。未改的完整path regex「技.*專」從目錄技職司跨至檔名專兼任命中，實際TVEDB；修正8亦同。Root親核後僅更正契約profile事實／oracle，runtime／Expected未改；原A/lock保存，新hash另列reviewed-clarification-lock.json。首次`acceptance`保留oracle mismatch，不列業務RED。

同庫`acceptance-resume`先驗live state完全等原sentinel（兩表各1、identity1、SEQ0）及原refs/schema，未重bootstrap／未重插sentinel。四份JSON皆不改DB，兩輪noreset加各profile一次retry共12成功批。主表907列、明細3625列（各含sentinel），final identity1209/4833，SEQ0。

四次第二表最後列真CHECK使第一表已Bulk後整批回滾；兩表rows及SEQ不變，但兩identity如實消耗：605/2417→752/3005、899/3593→907/3625、915/3657→989/3953、1063/4249→1136/4541。移除CHECK後同庫retry，不reset／reseed。Root獨立原XML核JSON11/9、SQL12/10、所有sums／source classification／12批／4rollback與identitygaps／refs／schema／PK／pins／sentinels全部PASS。

## RED、驗證及限制

历史missing-type compile失敗不是有效RED，保historical_sequence_gap。原三test檔13案例鎖SHA、control GREEN；隔離可編譯stub13個全xUnit assertionRED，build0/discovery0/test1，之後current13 GREEN完成remediation，不能倒填原testfirst。原SQL兩case僅fixture metadata能力升級，原assertions不變。

本輪新增78.NET全xUnit assertionRED＋11Pythonfail/0error，root核後才fill。最終.NET2864pass/1既有skip、Python483main+28subtests=511JUnit、真Roslyn46types/7bindings/559calls/0errors。manifest exception包裝修正、tool-layout只补新normalizer入口有原log，未放寬測試。Expected鎖原樣，provider與source classification兩次reviewed clarification鏈另存。

原始course-network row81缺counts、formula/cache、多sheet projection仍deferred；既有course-network功能未刪。所有候選並非本輪都驗收，完整sourceaudit可查。正式DB零連線／零寫入，未push。[Receipt](acceptance-receipt.json)、[root review](root-independent-review.json)、[證據manifest](evidence/manifest.json)。
