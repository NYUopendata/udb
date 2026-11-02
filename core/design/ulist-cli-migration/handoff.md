# Handoff

## 當前邊界

整體目標active。I1～I7已完成完整import validate／commit、五表ledger、重送／替換及結果恢復。另三命令尚未完成，不能標整體完成。最新見[實作進度](implementation-progress.md)、[交易設計](import-commit.md)及[I7證據](evidence/implementation-import-commit.json)。前一commit為`000c85022`，本批SHA由git log取得。

最新不可退化條件：正式DB只允許唯讀取schema與基準，所有初始化、寫入、功能驗收只在獨立Docker容器。Python不做公函補值；CLI QueryService先找最新年度、再限定SECOND，缺SECOND不得回退舊年度；一次讀完整清單、記憶體比對。Python必須先去前後空白，再NULL→「-」，保留中間空白與原文。每校恰好一Y、其他N；無Y或多Y列整校問題。

原始資料13檔、12表的Python回放已通過，20項Python測試；.NET246項一般測試使用xUnit＋NSubstitute，另有19項容器測試。I3校區來源比對容器驗收235列／149校：148校231列通過，元培TVEDB:5009的4列依使用者決定跳過公函自動補值，未核定Unresolved為0。另有3筆來源表示錯誤。這些資料問題要保留報告，不能改為0、猜Y、去重或漏列。

私有實測產物在`/tmp/ulist-acceptance-i2/normalized-trim`、`independent-verification-trim.json`、`latest-campus-baseline.json`及`campus-trim-approved-skip-comparison.json`；含來源資料，不得加入Git。舊normalized-v3/v4/v5及113基準屬中間證據，不作最新結果。

I4已取得26表415欄實體metadata、重建容器並回讀驗證。11項容器xUnit涵蓋配號並行／回滾／容量及精度／專長長度；不含完整import交易。numeric(18,0)實際SqlBulkCopy為1.25→1、1.50→2、-1.50→-2，後續結果必須保留原值及精度變化。SYS_SEQ配號保留Int32／12碼hex，需同連線外部交易；不是SQL SEQUENCE，沒有正式配號值快照。私有證據為`schema-write-final.json`及同名前綴TRX目錄；此11個容器測試未在I5重跑，不能當本輪新DB驗收。

I5全量package／關聯報告：`/tmp/ulist-acceptance-i2/cli-package-legacy-relations.json`。107,074來源紀錄、107,032標準列、2,441,092格hash及fingerprint一致，所有父參照與未修改的legacy關聯方法一致。706學院、106,310列關聯成立，722列父資料缺漏（系440、院281、校1）。5筆重用學系父參照；58筆舊教師ID去重拒絕為使用者已取消的行為，全部獨立保留。沒有跑完整欄位／業務規則、WRONG寫入或DB；722不是最終匯入拒絕總數。

新增來源接收及關聯服務已可直接作後續import輸入，不重建另一套reader。StandardImportPackageReader已核對4產物hash、scope、source coordinates、disposition守恆與semantic／batch hash，保留前處理拒絕Origins。測試用LegacyOracle擴為26份純類別；PackageReplay只在tests、不屬第五個產品命令。

## I6候選歷史證據與需保留的規則

- 私有完整CLI回放為`/tmp/ulist-acceptance-i2/import-validation-i6-rules.json`及同名前綴`-results/`，後者含可開啟的import-result.xlsx、JSON、reference-snapshot.json、campus-comparison.json。早期i6及i6-final是中間證據，最新使用rules版本。
- 107,074來源：106,248 Accepted、15既有父參照、769列級拒絕、3前處理拒絕及39標題說明。正常教師89,059、學制WRONG491、教師WRONG215、legacy issue候選181；結果診斷共1,253。I6當時尚未寫DB；I7已實寫相同候選數量，不能以舊I6報告當作新收據。
- 正式庫只SELECT期間／學制／CITY（1／39／22），匯出`import-references-114.json`供新容器。技專有重複字典碼，原Public回第一筆；I6保留首筆及全候選診斷，沒有全面拒絕。原SQL沒有ORDER BY，不能宣稱跨環境順序完全等價。結果快照與hash必須併入後續receipt／重送身份。
- 校區來源比對仍148校通過，但候選經legacy非空外部ID重用後又發現5065馬偕兩筆同0、唯一Y在後筆。兩筆列CampusProjectionDeliveryInvariant待修正，未核定skip，不需為實作等候修資料。元培5009四筆皆保留skip原因；其父候選重用不表示刪來源。
- 原Location.Create對空ID產新Guid；新版用每筆來源保留同樣獨立性，不能把空ID全合併。教師永遠每列獨立；學校／學系／行政單位／非空校區ID沿用首筆父資料並保留代表參照。
- 候選值字典僅為SQL投影；Domain規則已拆TeacherImportQuality、CampusImportQuality、OrganizationContactQuality、UniversityImportQuality等具名Apply。學制單位類別缺欄在標準值為空，不能猜一般系所；正常教師未使用的電話等仍依legacy填「-」。
- ImportStorageContract使用內嵌實體metadata檢查長度／必要欄位／decimal範圍；16筆小數儲存精度調整保留訊息。不可把前處理3筆或WRONG無法容納的資料硬塞資料庫。新交易須用同一candidate schema驗證，保留未投影列的receipt。
- 全表映射與Form分支尚未執行原WinForms逐值oracle；下一批容器寫入需加獨立字面expected／原純類別對照與新連線DB逐欄驗證，不只計數。不要把I5僅關聯等價擴張成I6全欄位等價。

## I7最新交接

- 私有完整提交與新連線核對：`/tmp/ulist-acceptance-i2/import-commit-i7-final.json`及其`-results/`；19項容器測試為`commit-synthetic-i7-archive.json`及同名前綴TRX。早期i7／fields／synthetic-v2/v3/final屬中間證據，採上述最新檔。
- 全量107,074來源守恆、200,963目標記錄，exit2／Committed=true；89,059教師來源欄位、9,256學制decimal及所有issue欄位已獨立核對。原公開學校保留，原命令重送無重插或配號，元培4筆原因保留。本批未查正式DB。
- 完整import入口仍在ImportValidationCommand類別，mode已支援validate／commit。新CommitImportService先Find收據再Prepare；SqlImportBatchStore固定17表、外部交易配號／SqlBulkCopy、應用鎖及五表ledger。不得繞過此路徑另寫入。
- 操作fingerprint固定scope／套件／baseline選項／skip集合，replace只是前提；實際字典、校區及規則hash存receipt。重送不重取現在字典；有issue的原批重送仍exit2。
- 報告archive與資料同交易，提交成功才發布七檔；同內容結果目錄不改寫，不同內容回CommittedReportPending／exit5。archive損壞也保留已提交狀態。提交回應不明會另連線讀收據；不能確定時Committed=null。尚未作SQL COMMIT瞬間網路中斷注入，不宣稱該場景已驗收。
- 後續命令應用ULIST_IMPORT_SELECTION＋ULIST_IMPORT_ROW_MAP挑本期資料；替換保留舊資料，不能只依年度／section掃全部修訂。teacher key仍是每列獨立，不新增跨期主檔。
- 已驗收正常候選逐欄寫入及四種WRONG實寫；全量只對上述教師／學制／issue做直接來源逐值核對，不把它擴張成原WinForms全欄位oracle。其餘業務等價證據與QA總結仍待補。

## P6 QA審查結果

受審基準`c8bcbd6d5`。最新判定見[QA審查](qa-readiness-review.md)：有條件開始WI00及WI01明確的建置／primitive範圍；P6當時6項發現尚未關閉；I1～I7已按相依工作實作及補證，後續需作逐項QA結案。先處理當批會用到的規則處置、sidecar／身份契約、提交狀態與具體案例，再進入對應寫入工作。

本次修正資源盤點認知：19表及書冊View已有ERD封存，但表DDL未帶IDENTITY，不能直接當完整實體相容證據。受審文件中的缺件描述保留供QA追溯，下一輪依QA-03／05修訂；不再要求提供已存在的View。

## P7 最新執行方向

使用者指定先達成邏輯與功能等價。下一輪先讀[等價優先原則](code-priority-decisions.md)：逐批對照legacy固定行為，已明確指定的調整逐項列例外；其他業務修正延後。QA缺口在對應功能實作前處理，不要求全部後續設計完成才開始第一批，不重新詢問已確認事項。P6審查commit為`e22d6267f`；P7當時只更新方向與驗收基準；產品最新狀態見I7。

## 下一步

1. 先讀[程式碼優先與已確認決定](code-priority-decisions.md)、[primitive設計](primitive-design.md)及[decisions.md](decisions.md)。文件只參考，不能以格式表的必填或排除覆蓋legacy執行程式。P4相反推論已撤回。
2. 開始WI06 expertise-diff：逐路讀原Form／SqlExecute，固定NULL真值、多筆歷史配對與QC欄位expected；以當期selection／row map選批次，公開baseline明示並保存hash。
3. 接WI07 create-material-view與WI08 creat-book；import交易已可直接復用其批次／來源映射。先固定[acceptance-plan.md](acceptance-plan.md)的獨立expected，不拿計數代替逐值或渲染驗收。
4. 四命令固定為import、expertise-diff、create-material-view、creat-book，明示first／second／third；section與BatchId不同。每筆教師獨立、不去重、不建跨期人員主檔。
5. 教師差異直接比較基礎表與上一期公開baseline；已查程式未依賴Teacher Query。不要重新加入人工QC停用重建或校稿／正式選項gate。
6. 不分系0年限保留匯入issue；對外錯誤查詢另按Additional／系名／Comment篩選。不能改寫為匯入一律允許0。
7. 每批更新worklog／handoff、selective stage與atomic coding commit，不使用plan skill。

### I5續作需保留的原碼細節

- `UlistAppService.AddUniversity`及`College.AddDepartment`對重複父ID保留首筆；來源Rows仍全部留存，ReusesExistingParent明示後續列所指的代表列。不能把規劃中的泛稱「身份歧義」擴大成與原碼相反的整組拒絕。
- `FrmRptQueryImport.AddTeacherRow`會依JobTitle將Type改成President／V_President，後面主管檢查使用改過的Type；不要在遷移時無意修正這個順序。
- 原Form的學院教師品質檢查寫在`if Type==Manager`內的`if Type==Teacher`，實際不會進入；學院主管姓名錯誤會重複產兩筆。共用primitive的quality不能不分角色全部轉成SBR_IMPORT_ERROR。
- 目前Application關聯只判父參照；typed欄位拒絕可先傳入rejectedBeforeRelations，使子列不能借用已拒絕的父列。行政教師只掛學校，原碼不要求行政單位先存在。
- 全量三筆前處理拒絕及元培四筆核定補值跳過都要進最後結果；不能用是否出現在正常候選表推算來源總筆數。

## 可重現的本輪檢查

```sh
python3 core/design/ulist-cli-migration/scripts/validate_documents.py --repo . --verify-input-hashes
git log --oneline -3 -- core/design/ulist-cli-migration
```

檢查通過：96筆來源hash（含4份下載原檔）、19表metadata、180個格式欄位映射、12張單列表頭、section契約、文件連結及64個planned CaseId。這是文件檢查；`evidence/document-validation.json`明示product_implementation_tested=false、docker_acceptance_executed=false。

## 優先補足的資源

- 受控DDL已完成26表；參照快照與容器seed已完成，I7完整commit與receipt已接線。小數及專長長度已有實體／容器證據，不能無聲捨入或截字。
- 技專單位類別缺值的實際reader行為；不得依格式猜類別或新增人員ID必填。
- 上一期公開baseline的實際年度、section與hash；WRONG期間映射。
- 已有[ULISTBOOK_UNIVERSITY_LIST封存](../../../Docs/ERD/IP_114_PRODUCTION/views/ULISTBOOK_UNIVERSITY_LIST.md)，待核對年度／section參數化及校序字典；GemBox版本／授權及中文字型環境另查。
- 115檔名格式仍是114.09.24內容，不能當作115學校清單已更新的證據。

以上屬查證工作，沒有重新開放已回答的業務決定。缺項只阻塞相依的產品驗收，不阻塞獨立工作。

## 保留與限制

- 實作已獲使用者「完成」指示；可修改規劃所列新CLI、Python、隔離Docker及必要獨立建置／測試。本批含上述範圍，未推送。正式DB僅可唯讀取schema與基準；功能驗收全部用容器。
- 保留既有`stash@{0}`、其他未追蹤測試、三份規格、`external/import/`及本輪外部出現的`scripts/expertise*`；後者不是本批檔案，不stage或修改。
- 下載原檔與連結在[format-reference.md](format-reference.md)，hash在`evidence/format-definition.json`；網路來源不修改。
- `/home/cys/external/plan-work`唯讀；不將教師資料列或憑證加入Git。
- 來源collector需要openpyxl／xlrd；盤點使用的xlrd在`/tmp/ulist-planning-python`。正式converter用明確profile，不沿用header heuristic。
- EDMX不是正式庫schema；已唯讀查過26表metadata、書冊View定義及校區基準，未查未封存排程；書冊仍須按QA-05參數化及驗收，不以Teacher Query公開View替代。
