# Thesis：獨立 acceptance oracle 工具 review

日期：2026-10-02。範圍：thesis/verify-acceptance.py、capture-db.py、source-manifests.json 與 test_thesis_role_acceptance_oracle.py 七個 adversarial cases。只讀 source／exports，未執行 importer、寫入 harness 或 DB mutation。

## Findings／verdict

**Tool code gate及完整 after oracle PASS — 無阻擋 finding。** 初次code review時After DB尚未完成；其後已獨立重跑全部來源／before-after／兩輪DB／schema oracle（見末段）。Actual負向與finalstagedcloseout尚待，不宣稱finalcloseout PASS。

## 核對重點

- Oracle 不引用 runtime model／parser。OpenXML lexical raw cells／normalized matrix exact；兩 current config 的 manifest field sets 與 repository pins exact，只容 portable paths／generated time，source／normalized SHA、sheet／range／headers／transforms 不可自述替換。TVEDB trailing blank grouping 以既有 pinned source/header處理，沒有修改 raw lexical data。
- 獨立 literal METRICS 表維持 A／A1／A2／A3／B／C1／C2／C3／D／E／F／G／H 13 tuples，原 source-major／zero保留。B／D／H 才 fraction乘100，含%直接百分比值；blank0、scientific、>100與round3 HALF_UP對非負值等價於 AwayFromZero。Decimal localcontext避免binary float rounding，round後SQL10,3容量檢查。不得任意改成 Int32 或百分比100上限。
- Name-first lookup按原TOP1／ORDER先選，key blank才code fallback；blank code略過，code順位不得覆寫有效name。Actual reference snapshots提供school／system keys，不從新runtime target倒推期望。
- Whole artifact schema與writePlan metadata／masterRows／detailRows逐項exact，before與after均由raw source重建，並非只把before當正確答案。Local temporary master links／indices／13 measures與mode順序全部核對。
- Actual business keys獨立計算：master global index `14*i+1`、detail parent與position `14*parent+position+2`，實際父key取 `14*parent+1`；跨兩profiles及兩round不重設，捕捉同值detail錯掛parent。Master16／detail7所有SQL欄 exact sets／values，不容缺欄／bucket swap；RptSeq各自連續，SEQ為兩表合计，per-DataItem sums是額外guard而非逐列比對替代。
- Canonical production DDL解析後exact對actual SQL type／nullable／byte length／precision／scale／order，再對model／DataTableCLR/nullability及string lengths；兩表全NOTNULL。SQL varchar/nvarchar不以共同String型別混同，decimal10,3不能只驗值不驗scale。
- capture-db.py固定兩表，identifier／phase guards、環境SQLCMDPASSWORD、sqlcmd -b且驗JSON；SELECT * INCLUDE_NULL_VALUES ORDER BY RptSeq與完整sys.columns／metadata exports，沒有匯入／reset／mutation能力。實際密碼不輸出、不放argv。

## 獨立驗證與限制

獨立執行七個 Python adversarial tests：**7／7 PASS**，涵蓋百分比格式／上界round、name優先／blank-first fallback、parent mutation、同總和bucket swap／missing column、錯sourcepins、schema nullability／scale。沒有以compile失敗或mock rowcount作oracle通過依據。

另直接用此工具functions對保留baseline唯讀重算：HEDB3667／TVEDB949 raw-normalized lexical／sourcepins及whole before writePlan全部PASS；before actual exports **master4616／detail60008** 逐列所有欄／businesskeys／parentlinks全部PASS。未執行main要求的after兩輪分支，也未把原before驗證升格after結果。

After完整oracle仍需schema16/7、master9232/detail120016／SEQ129248、whole before/afterexact與allparentlinks。Actual第二Bulkconstraint failure jointrollback、school／system scope missing fail-stop／reference restore及finalstagedbytes／liveDB核對須後续handoff，不能以本tool gate代替。TRX_DATE目前驗格式，固定clock行為由unit controls承接。正式reference仍NOT_RUN，actual source-derived fixture與任意正式reference／collation的一般化驗收不同。

## 同日 after 完整 oracle 複審

After exports完成後，獨立執行本工具 `--workdir /tmp/student-thesis-role-20261002`，exit0；stdout JSON與run-dir acceptance-facts.json完全相同。Before master4616／detail60008／SEQ64624、after两輪master9232／detail120016／SEQ129248，13 numeric sums、完整欄／ordinalkeys／parentlinks及schema16/7全PASS。來源pins／raw-normalizedlexical及before/afterwholeplan仍exact。

**完整來源／after oracle PASS；final closeout尚未簽。** Actual第二Bulk／缺school／缺system負向仍在主 agent runner進行，此補審不查正在mutate的liveDB，不reset或寫入，不以after正向結果推斷負向已通過。待negative完整快照／restore與stagedhandoff，再final獨立核對。
