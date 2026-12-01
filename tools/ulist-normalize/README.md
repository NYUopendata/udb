# 一覽表來源清洗與標準化

將高教與技專的 XLS／XLSX 來源整合為12張單列表頭的標準Excel，支援單一多工作表檔案及多份單工作表檔案。以明示profile識別來源，不猜測欄名、不去重、不改寫原檔。這是Python前處理；獨立CLI已實作匯入、錯誤Excel、教師差異與教師資料產製，整體驗收進度見[規劃導覽](../../core/design/ulist-cli-migration/index.md)。往年匯入前的人工調整由本目錄的`compensate_ulist.py`（額外補償）處理；Python不連線資料庫，上一期資料只來自CLI的唯讀校區比對報告。

## 操作

Python 3.10以上；使用獨立virtualenv安裝本目錄requirements.txt。從repository根目錄執行：

```sh
python3 tools/ulist-normalize/normalize_ulist.py --manifest /private/input.json --output /private/new-output
python3 -m unittest discover -s tools/ulist-normalize/tests -v
python3 tools/ulist-normalize/tests/verify_source_replay.py --manifest /private/input.json --output /private/new-output --report /private/verification.json
```

來源manifest含schema_version=`ulist.source-manifest.v1`、year、semester=1或2、section=`first`／`second`／`third`、batch_id及sources陣列。每個source明示id、provider（HEDB／TVEDB）、profile、path及sha256；單工作表檔案以table指定標準工作表名稱，省略table則讀取profile宣告的全部工作表，與XLS／XLSX格式無關。實際工作表集合須完整吻合宣告，不能多出或缺少工作表。相對路徑以manifest所在目錄解析。來源可只含一個單位，但該單位12張表都須提供，空表也須保留標題。不同來源版本須核對表頭及年度metadata，再建立相符profile。

輸出目錄不可已存在。結構不符不發布標準檔，暫存目錄只供診斷。exit 0表示轉換完成，2表示存在無法表示的資料列，3表示結構／來源錯誤，4表示技術失敗；exit 0不代表資料可成功入庫。

## 額外補償（compensate_ulist.py）

依2026-11-09使用者決定（decisions.md U19），把匯入前的人工調整移到標準化之後、CLI匯入之前；CLI不取代值，仍照原規則檢查。

```sh
ulist import --compare-campuses-only --input <標準化輸出>/standard.xlsx --config <Web.config> --report /private/campus.json --baseline-year <上一學年> --baseline-semester 1
python3 tools/ulist-normalize/compensate_ulist.py --package <標準化輸出> --campus-report /private/campus.json --output /private/new-compensated
```

資料庫已有本學年資料時，比對須明示`--baseline-year`，否則CLI找本學年SECOND而失敗。補償只接受同一份standard.xlsx產生的報告（SourceSha256核對），已補償的套件不能再補償。

- BlankContactToNone：學校、校區、學系、行政單位及三種主管表的電話區碼、電話號碼、傳真區碼、傳真號碼、電子郵件、網址為空白、`-`或NULL時填「無」；教師表不處理。
- BlankExtensionToNoExtension（2026-12-01）：校區、學系、行政單位及三種主管表的分機號碼為空白、`-`或NULL時填「無分機號碼」，與 114 以前公開資料一致（114 技專由人工整合檔補）；傳真分機不入庫，不處理；教師表不處理。
- BlankRemarkToDash（2026-12-01）：沿革、學制的備註空白時填「-」；學制系統補充空白且來源有此欄（高教）時填「-」，技專沒有此欄維持空白。與 114 以前公開資料一致。
- DeliveryFromPreviousPeriod：公函發送地空白時，填入CLI依上一期公開資料推得的Y／N。
- DeliveryFromPreviousPeriodByAddress：CLI無法確認的學校，逐列以學校＋校區名稱＋地址比對上一期，名稱對不上時改以學校＋地址唯一比對；補完後該校恰好一筆Y才填入，否則記DeliveryUnresolved並保留空白，匯入時CLI照常檢查。
- MainCampusFromPreviousPeriod：學校有校區列但沒有校本部時，以學校、校區名稱、地址（名稱對不上時僅用地址）比對上一期的校本部（CLI比對報告的Baseline含校區分類），唯一命中的那一列改為「校本部」；否則記MainCampusUnresolved。
- MainCampusAddedFromPreviousPeriod：來源完全沒有校區列的學校，以上一期唯一的校本部新增一列（名稱、地址、郵遞區號、縣市、第三級行政區、電話、傳真取自CLI報告的Baseline.Detail；校庫校區唯一識別碼為`-`；該校唯一校區即公函發送地Y）。新增列的provenance為source_sheet=`額外補償`、disposition=emitted，附compensation_origin；normalization-result的scanned／emitted同步加計。上一期沒有唯一校本部時記MainCampusRowsMissing，不補。行政可依學校官網核對新增列。
- CountyCodeFromCountyName（U25）：校區縣市別代碼不在上一期代碼集合時，依縣市別名稱補上一期用的代碼；名稱對不到時（5035 把第三級行政區「彰化市」填在縣市別名稱）改用上一期同校區（學校＋名稱＋地址，否則地址）的代碼，記為 CountyCodeFromPreviousCampus；仍對不到記 CountyCodeUnresolved，保留原值。

輸出是新的完整套件：重算semantic hash、provenance、content fingerprint與artifacts，可直接交給CLI。每筆補值寫入provenance的`compensations`，另有`compensation-log.json`／`.xlsx`供行政核對；manifest的`compensation`記錄補償前fingerprint與紀錄hash。

## 前後空白及NULL清洗規則

依使用者指定，先去除文字資料前後Unicode空白（含一般空白、全形空白、Tab與換行），保留中間空白；再將整格文字NULL（忽略大小寫）替換成`-`。純空白欄位清洗為空值，不變成0；非文字數值及空儲存格保留型別。「NULL研究室」不作子字串替換。清洗版本為`trim-whitespace-null-to-dash-v2`，適用所有來源資料欄位，不改標題或猜測欄名。原始值、型別、Excel格式仍保留於provenance；TrimWhitespace及NullTokenToDash按實際執行順序記錄，replacements計算異動儲存格數，by_rule分別計算各規則次數。

`-`是文字缺值標記，數值欄也保留它，讓整列可以交由CLI檢查。不得轉成0、不得視為合法學分／年限；CLI後續須使用原有數值primitive產生可定位錯誤。其餘無法解析的數值、XML非法控制字元及超過Excel容量的文字拒絕該列並保留原文，沒有截字。這項清洗是使用者明確要求的等價例外，SQL NULL比較規則維持原判準。

## 輸出與追溯

- `standard.xlsx`：固定12表、標準單列表頭；文字保持文字型別，數值以invariant文字表示以免Excel浮點截位，缺值標記仍是文字。
- `provenance.jsonl`：每個來源列都有紀錄，含原始值／格式、SourceRowId、未提供欄位、cleanings、issues、處置及對應標準列。未映射欄仍保留，清洗記錄可重建其清洗值。
- `normalization-errors.xlsx`：來源座標及表示錯誤，不包含教師原文。
- `normalization-result.json`：逐表列數守恆、清洗儲存格數、狀態及語意hash。
- `manifest.json`：期間／section／batch、來源及profile hash、清洗版本、缺值標記、逐表筆數與四項產物hash。

全部輸出包含來源資料，應放在受限的資料目錄，不能加入Git。CLI須將normalizer拒絕列併入最終結果與批次守恆，不可只讀standard.xlsx就宣稱所有來源列已處理。`declared_empty`目前表示標準檔零列，是否因全拒絕造成必須連同result判斷。

SourceRowId為provider、source id、原始sheet、1-based列號的UTF-8 compact JSON SHA-256；相同內容的兩列保有兩個身份。批次fingerprint不含BatchId，包含期間、section、清洗版本、標準契約hash、語意hash、provenance hash及排序後的profile資訊。原文變動即使清洗結果相同仍會改變fingerprint；同值來源列不因此合併。

語意hash以`ulist-semantic-v1\n`起始，依工作表順序和列序加入表名及除匯入批次外全部欄值。每個token依序為一個ASCII型別碼（s／i／d；null用n）、4-byte big-endian UTF-8長度、UTF-8值。decimal標記`-`仍使用欄位宣告型別d。批次hash以`ulist-batch-v1\n`起始，以相同token編碼依序加入year、semester、section、清洗版本、契約hash、語意hash、provenance hash，再按provider／source id排序加入各來源provider、id、profile、profile hash及標準表順序的表名。下游需遵循相同演算法，不能對Excel ZIP位元組當作語意相等。

獨立回放驗證器直接讀原始檔，另行算預期欄值、清洗結果、來源列身份與守恆，逐格比對標準檔及provenance；不載入converter作oracle。它驗證轉換，不驗證DB、業務規則、profile映射本身或書冊。

## 合成驗收資料重建

測試目錄中的兩個產生器只建立虛構資料，再執行正式normalizer，產物可用於.NET reader及容器測試；不讀取真實教師資料。

```sh
python3 tools/ulist-normalize/tests/build_special_text_fixture.py --output /private/new-special-text-package
# 僅重建BIFF測試資料需要；不是正式轉換器的執行依賴。
python3 -m pip install xlwt==1.3.0
python3 tools/ulist-normalize/tests/build_nonempty_fields_fixture.py --output /private/new-nonempty-fields-package
```

前者驗證五種特殊文字與獨立教師來源；後者用一份12表的高教BIFF檔，固定非空傳真分機、學系及學制分類。重建時核對semantic hash、content fingerprint與provenance，不要求Excel ZIP時間戳一致。Git內的`IntegrationTests/Fixtures`僅包含這些合成產物；真實來源及其轉換產物仍不得加入Git。
