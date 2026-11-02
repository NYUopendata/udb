# 研2 reader/source 實作及來源核查

狀態：ROOT_SOURCE_REVIEW_PASS。Root已讀reader/source及此包，test skill獨立18案PASS（`/tmp/research-source-root-green-20261003`），核准小型bundle overlay QA/RED→render候選，未准run。原33純運算、14 reader/source及3 bounds各自RED獲root核准後fill。未建新DB、未render bundle、未commit/push。

## 實作界線

DerivedReader委派既有IsolatedSql的endpoint/container/settings guard，再以DB_NAME核對。八物件讀取為固定SELECT；每個查詢使用 `SELECT COALESCE((... FOR JSON PATH,INCLUDE_NULL_VALUES),N'[]')`，空集合不因stdout空白假裝schema驗證成功，真正schema gate仍須另做。RAW.NT與view D6–D10先轉varchar(80)再Decimal；若transport返回float/non-string會failclosed。沒有新增任意SQL public reader或writer。

checked_rows核hash前後、精確header/width、公式、physical/text blank及blank後非空列；讀完關閉workbook。teacher_totals僅112 raw cohort，Full/Part分開，unsigned數字及單值/組int32限界，未知regular失敗。Failclosed與legacy TryParse失敗回0差異仍明示，不說所有legacy錯誤行為等價。

raw_expected只在本slice把缺school key投影為'-'再呼叫既有12桶oracle，原研1oracle檔未修改。

校碼zfill只聲明目前unsigned數字corpus，不擴稱所有legacy PadLeft字串等價。Tool layout已依root要求改required entrypoints subset並保留自動discovery逐一help，沒有以23個固定數量作跨worktree合併不變量。

## 驗證證據

最初50案green JUnit：`/tmp/research-2-source-green.xml`。追加一個**post-fill regression characterization**專查RAW.NT精確text/Decimal與COALESCE query（不是虛稱該案有先RED）。完整Python suite經test skill執行：`/tmp/research-2-source-fullgreen.log`，296 passed。

依root要求獨立檢查成熟transport，在既有`udb-acceptance-research-20261003`、127.0.0.1:14346、DB IPWEB_RESEARCH_20261003只執行3次SELECT：DB_NAME、scalar空JSON、REPLICATE中文長字串。結果：empty []、80,000個中文字逐字相同，UTF-8 SHA256 `fd5221a7a4f71886c6ef96ecef797ec37b31010eef36197ade48de6b0a8a1a3e`。寫入0，沒有DDL/reset/new container或formal connection。這只是transport檢查，不是研2view驗收。

## 實原檔經新reader重查

來源身分/hash見contract與coverage packet。三份原檔均前後SHA相同、header/型別界線通過：經費667、教師59,742、學校清單162。從raw年度112取唯一78校，教師聚合156列（Full/Part各78）；Full合計16,188、Part合計16,177。Full為研2實分母；Part保留供原view自行排除，不做新teacher importer。

經費預期raw8,004列，12個missing歷史校碼涉及23個原列／276個展開列，key='-'；112 cohort沒有缺碼。逐碼原列數：0026=2、0027=2、0034=2、1154=2、1166=5、1179=1、1184=1、1187=1、1190=2、1197=1、1281=2、1290=2。這些不是lookup已通過，亦不將105–111標完成。

112全78校numeric與4個metadata差異狀態不變；未將輸出回填參照，也未縮小74校scope。Formal reference NOT_RUN。下一gate為source/adapter review後小型bundle overlay QA/RED，生成6SQL+manifest再審，不直接run。
