# Handoff

## 當前邊界

I44（2026-11-03）：使用者指定本機部署，已安裝`/home/cys/.local/bin/ulist`，PATH可直接呼叫。`/home/cys/.local/share/udb/ulist/current`指向`releases/c5339927c95ca787f07aff1e42d11fe811c73861`；版本化目錄保留deployment.json及全部檔案hash。主程式與I43容器驗收hash相同；62個產物hash、七命令help及七項缺參數拒絕皆由工作樹外驗證。產品程式未改，未重跑一般／容器全套測試，沿用I43證據；正式DB未存取、未建表，未設定連線。詳[本機部署證據](evidence/deployment-local-i44.json)。

I43（2026-11-03）：完成指定批次`remove`／`approve`，只需batch、mode及connection-env；年度／學期／section讀取批次主檔。使用者核定approve正常業務與目前選定教師整理資料，WRONG／錯誤／QC／CHECK_STATUS不變。新增操作收據表，原三張核心表不變；詳[批次命令與DDL](batch-lifecycle.md)。472一般／119新容器測試通過，Release build／publish零警告錯誤，容器移除已驗證，正式DB未存取。見[I43證據](evidence/implementation-batch-lifecycle-i43.json)。

升級先安裝002操作紀錄DDL；remove保留歷史收據／對照，以操作收據作永久移除標記。不得手動清除後重用BatchId。所有測試僅容器，正式DB未存取；本批完成atomic commit，不push。完整範圍與退出碼以命令設計文件為準。

I42（2026-11-03）：使用者確認維持SELECTION的年度／學期／section／來源欄位後，已建立[三張批次核心表建表SQL與SOP](../../operations/database/ulist/README.md)。不修改業務表、不整併錯誤表；核心DDL與既有schema一致，正式資料庫未建表或變更。

I42驗收完成：463一般／103新容器測試通過，Release build／publish零警告錯誤。交付的唯讀檢視SQL實跑確認22欄、8個主鍵欄位、2個FK；建表中途失敗及衝突物件保護通過，容器移除已驗證。詳[I42證據](evidence/implementation-batch-core-i42.json)。

I41（2026-11-03）：使用者核定兩來源都輸出分校／彙總／內部報表；獨立`export-errors`已接通一次唯讀批次查詢、16種舊欄位報表及補充來源／拒絕原值／封存網址報表。463一般／100新容器測試通過，真正CLI以唯讀帳號匯出，資料庫hash及HTTP請求數不變。詳[命令與驗收](error-export.md)、[證據](evidence/implementation-error-export-i41.json)。最新13檔149校全量回放尚未重跑。

I40（2026-11-03）：[報表欄位契約與Excel輸出器](error-export.md)完成；16種／214欄由test-only原模型逐欄比對，459一般測試（新增24項）、Release build／publish通過。query、批次隔離、補充拒絕報表、分檔與export-errors入口尚未實作；本批未跑DB／容器驗收，技專分校範圍仍待使用者答覆。見[I40證據](evidence/implementation-error-workbook-i40.json)。

I39（2026-11-03）：已完成[行政錯誤輸出盤點與設計](error-export.md)，追到16種報表、214個欄位位置及原SQL；正式庫僅唯讀取得缺少5表共64欄metadata。舊版分校／彙總只處理高教，技專範圍已詢問；新版query、拒絕來源補充與真正CLI驗收仍待完成。

I38（2026-11-03）：獨立行政檢核Excel命令已記錄為[ULIST-REPORT-01](../../../external/issues/ulist-error-report-command-inventory-issue.md)，狀態needs_inventory。先完整盤點舊查詢、工作表／欄位、分檔及新版拒絕來源，再設計與實作；export-errors僅為暫定名稱，目前匯入結果Excel尚未等同舊行政報表。

I37（2026-11-03）：使用者指定將剩餘三組規則暫時擱置，已記錄於[ULIST-DEFERRED-01](../../../external/issues/ulist-all-departments-not-recruiting-issue.md)、[ULIST-DEFERRED-02](../../../external/issues/ulist-administrative-manager-count-issue.md)、[ULIST-DEFERRED-03](../../../external/issues/ulist-failed-teachers-mandatory-review-issue.md)。保留未完成狀態，待使用者明確指示才恢復；QA-01、B07／B09與最新全量回放不在本次擱置範圍。

最新I36已完成全欄HTML編碼拒絕與完整編碼補強，435一般／96容器測試通過；見[I36證據](evidence/implementation-html-encoding-i36.json)及末段。I35學院欄位規則保留。I34每校師資規則保留。I32院主管修正保留。I31網址檢查、I30校本部修正保留，I29字型可用；QA-01完整來源資格、B07／B09逐頁驗收與最新全量回放仍未完成。

最近產品變更I25已完成OpenXML書冊adapter、跨校交錯快照修正及同容器四個實際CLI命令至完整DOCX內容驗收。64案例62已證／1部分／1未證，剩B07／B09實際PMingLiU及逐頁版面；新版GemBox授權已不需要。348一般／77新容器測試通過，Python27項沿用I19，完整標準套件沿用I14而未重跑Python。正式庫未存取。前一commit為`52496412d`，本批SHA由git log取得；詳[I25證據](evidence/implementation-book-docx.json)及本頁末段。

最新不可退化條件：正式DB只允許唯讀取schema與基準，所有初始化、寫入、功能驗收只在獨立Docker容器。Python不做公函補值；CLI QueryService先找最新年度、再限定SECOND，缺SECOND不得回退舊年度；一次讀完整清單、記憶體比對。Python必須先去前後空白，再NULL→「-」，保留中間空白與原文。每校恰好一Y、其他N；無Y或多Y列整校問題。

原始資料13檔、12表的完整Python回放最新為I14。I25實跑77項新容器xUnit與348項一般測試，全部通過且容器移除已驗證；Python27項沿用I19。I3校區來源比對容器驗收235列／149校：148校231列通過，元培TVEDB:5009的4列依使用者決定跳過公函自動補值，未核定Unresolved為0。另有3筆來源表示錯誤。這些資料問題要保留報告，不能改為0、猜Y、去重或漏列。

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

## I8最新交接

- 最新完整回放：`/tmp/ulist-acceptance-i2/expertise-full-i8-v4.json`及其`-expertise/`；27項容器測試：`expertise-synthetic-i8-final.json`及同名前綴TRX；一般259項測試／build／publish：`/tmp/ulist-i8-verify-v4.log`。v1／v2為fixture／資源失敗，v3為診斷慢查詢後刻意停止，不作最終驗收。
- 全量89,274教師／主管來源、83,011歷史投影，89,313配對中18,317差異寫QC，五個業務欄位及重複基數與獨立SQL一致；70,996排除保留原因，沒有儲存拒絕。保留人工QC、report唯讀、pending報告恢復及重送不增列／配號皆已驗證。
- 產品QueryService批次SQL依native collation配對；Domain只接受相等事實並套NULL真值。SQL不要求先有Teacher Query；當期只用選定批次，不能重新加入ACTIVE=N gate。歷史以公開學校period＋Teacher IMPORT_TYPE判定，不新增teacher ACTIVE gate。
- 投影身份含參與join的RPT_SEQ，不能退回只用TeacherKey。多版本／多歷史全部保留；WRONG不DISTINCT，不用無用的跨校院系join擴張。HIS_EXPERTISE／UNIT超容量拒絕該pair，不截字。
- 操作身份含request／兩側hash／rules；commit fresh snapshot再次核對，同import共用交易鎖。`--operation`直接恢復原receipt，不重讀現在基準；`--baseline-snapshot`可選pin是CLI實際BaselineHash，不是快照檔hash或自訂名稱。
- 公開基準`expertise-baseline-113-second.json`由正式來源九個固定SELECT取得，只含比較必要欄位；無寫入或正式功能驗收。容器補合成必要欄位及serial，回讀所有擷取欄位及重複次數。這不是正式RPT_SEQ／serial完整備份，也不宣稱來源九結果集為原子快照。
- 查詢錯估基數的實際plan證據後加入RECOMPILE／HASH JOIN／MAXDOP 2；全量驗收85.495秒，不承諾SLA。避免同時啟動大量SQL測試容器；runner限制3g容器／1536MB SQL記憶體。
- I7更正：test-import-commit.py的name被教師姓名覆蓋，原容器移除宣稱無效。I8已依用途核對後清理，證據`container-cleanup-i8.json`；既有I7資料核對不受影響，歷史source hash不重寫。現兩個runner確認容器消失後才寫Passed報告，本批皆成功清理。
- 完整legacy WinForms、COMMIT瞬間斷線及全部QA結案仍未完成；下一步WI07／WI08，不能宣稱四命令已完成。

## I9最新交接

- 最新完整回放為`/tmp/ulist-acceptance-i2/material-full-i9-final.json`及其`-material/`；37項容器測試為`material-synthetic-i9-accepted.json`與同名前綴TRX；一般284項測試／build／publish為`/tmp/ulist-i9-verify-scoped.log`。容器均確認移除。
- 89,274教師／主管來源全部有處置，69,778產製、19,415排除、81儲存拒絕。原SQL21個業務欄位與重複基數／業務排序一致；原WinForms UI未執行。最終新容器也逐筆核對223校區縣市代碼。
- 本次修正Python Big5 varchar參照匯出：SQL端先CAST nvarchar。後續使用`import-references-unicode-114.json`及`material-references-unicode-i9.json`；舊`import-references-114.json`有CITY亂碼，I6～I8與I9 scoped中間回放不能證明高教校區縣市碼。詳[更正紀錄](reference-unicode-correction.md)，不要改寫歷史hash或把舊fixture再當驗收基準。
- 三路原碼資格不同；系聘職級LEFT JOIN可缺／停用，院聘及行政聘須啟用。不同字典標籤須保留全部投影及診斷，不引入任選或歧義整批拒絕。多學制只判資格；來源與實際聘任不合併。
- 產品SQL已拆分來源保留及主投影，採集合字典／學制資格與HASH JOIN；學校IMPORT_TYPE／period年度學期篩選有有效RED→GREEN。不要回到重複APPLY掃描或遺漏scope條件。
- material三表ledger與目標／配號同交易；--snapshot使用ContentHash，--replace-operation只替換selection，--operation恢復原archive。下游必須使用selection＋row map＋provider，不能掃全部歷史資料或改人工公開狀態。
- I9失敗紀錄保留：first／diagnostic為Big5 fixture；unicode／batch為產品慢查詢；scoped通過教師欄位但仍用舊CITY；final才是修正CITY並完成校區對帳的最終回放。剩餘COMMIT網路故障驗收不可冒稱完成。
- 下一步creat-book：已初讀ExportDoc，原GemBox.Document25.3.30.1365／PMingLiU／A4／10校一檔；版本、外部授權與中文字型須查證。不得抄出原硬編碼授權key。已有soffice與Noto CJK，尚未證明可取代原字型；先完成獨立BookModel／查詢再處理相依渲染驗收。

## I10最新交接

- 最新私有全量是`/tmp/ulist-acceptance-i2/book-full-query-i10-diagnostic.json`及其`-book/`，包含原SQL期望集、snapshot及BookModel；first是驗收範圍未對齊的失敗紀錄。149校規劃15檔，全部使用到的查詢／顯示欄位與重複基數核對通過。沒有產出完整書冊DOCX，report明示document_rendered=false。
- 43項容器測試：`book-synthetic-i10-final.json`及其TRX；312項一般測試與build／publish：`/tmp/ulist-i10-accepted-verify.log`。兩個容器已確認移除。私有參照`book-references-i10.json`包含7／79／35筆三表字典，只以正式SELECT取得。
- QueryService一次批次七結果集；SQL資產在Sql/Book，依原View／ExportDoc參數化並限制selection／row map。不要把原GetCollege只回仍招生學院的呼叫範圍誤改成所有預取院主管都要列書冊；207筆未使用預取列已從驗收範圍釐清，完整BookModel仍逐欄核對。
- Display.Apply三個具名物件保留原碼，包括一碼分機補0、校區分機「-」顯示#-、五種職稱移除代理前綴；學院依COLLEGE_KEY排序，「不分院」SEQ99無作用。文書建議不能覆蓋這些程式行為。
- 產品Documents專案用GemBox.Document2026.10.123，外部license env與字型目錄；缺資源不連DB／不發布半套結果。FREE-LIMITED-KEY只用小型合成結構測試，沒有用分檔繞過授權限制。尚未完成實際字型／長內容／跨頁渲染。
- 兩項使用者文字問題待回覆：PMingLiU字型檔或Windows字型目錄位置；新版GemBox授權設定檔或環境變數名稱。不要要求把key貼在對話。舊程式四處是同一把key，新版拒絕；字型搜尋只有Noto等，不能當新細明體已可用。
- 額外研究：私有`/tmp/ulist-i10-legacy-probe-path`指向測試程式；舊net30套件直接在.NET10存檔先缺System.IO.Packaging，補10.0.2後已用原授權成功存301段合成DOCX。該探測只在私人csproj抑制NU1701，產品沒有抑制。可繼續評估作legacy OOXML oracle或版型遷移以避免新授權依賴；未完成驗證前不得把它稱為支援完整產品。暫時license.txt已刪除，不能輸出舊原始碼的授權literal。
- BookReplay是只給容器的測試程式，非第五個產品命令；檢查loopback、固定測試DB與book-query用途標記。完整runner是test-book-query.py，先跑import，再比較原碼直接抽出的SQL，正式DB不參與驗收。
- 下一步：完成授權／字型可行路徑及DOCX端到端；其餘import欄位對照、COMMIT acknowledgment斷線注入、四命令與既有CLI獨立建置／QA結案仍可獨立前進。不能只因兩項問題未回覆就停止所有工作，也不能標整體完成。

## P6 QA審查結果

受審基準`c8bcbd6d5`。最新判定見[QA審查](qa-readiness-review.md)：有條件開始WI00及WI01明確的建置／primitive範圍；P6當時6項發現尚未關閉；I1～I7已按相依工作實作及補證，後續需作逐項QA結案。先處理當批會用到的規則處置、sidecar／身份契約、提交狀態與具體案例，再進入對應寫入工作。

本次修正資源盤點認知：19表及書冊View已有ERD封存，但表DDL未帶IDENTITY，不能直接當完整實體相容證據。受審文件中的缺件描述保留供QA追溯，下一輪依QA-03／05修訂；不再要求提供已存在的View。

## P7 最新執行方向

使用者指定先達成邏輯與功能等價。下一輪先讀[等價優先原則](code-priority-decisions.md)：逐批對照legacy固定行為，已明確指定的調整逐項列例外；其他業務修正延後。QA缺口在對應功能實作前處理，不要求全部後續設計完成才開始第一批，不重新詢問已確認事項。P6審查commit為`e22d6267f`；P7當時只更新方向與驗收基準；產品最新狀態見I10。

## 下一步

1. 先讀[程式碼優先與已確認決定](code-priority-decisions.md)、[primitive設計](primitive-design.md)及[decisions.md](decisions.md)。文件只參考，不能以格式表的必填或排除覆蓋legacy執行程式。P4相反推論已撤回。
2. WI06 expertise-diff已完成本批驗收；維持上述SQL／NULL／pair身份與恢復契約。不要因後續投影而改變教師比較基準。
3. 完成WI08的完整DOCX與渲染，並接WI09總驗收；書冊查詢／內容已有證據，後續不要重做reader或略過尚未完成項目。先固定[acceptance-plan.md](acceptance-plan.md)的獨立expected，不拿計數代替逐值或渲染驗收。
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
- I8已封存113學期1 SECOND比較基準；後續重新驗收需明示scope並保留hash，WRONG使用同一公開基準，不沿用硬編碼日期。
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

## I11最新交接

- commit網路故障缺口已有合成容器證據；舊I7～I10的「尚未注入」是當時限制，本節及[I11證據](evidence/implementation-commit-network.json)取代目前進度。I10 commit為`3c9bf49a0`。
- 最新`/tmp/ulist-acceptance-i2/commit-network-i11-all-stores.json`與同名前綴TRX、`/tmp/ulist-i11-network-all-stores.log`：52通過、0失敗0略過，含3個store×3故障；容器已清除。first為46項中間結果。沒有產品程式變更；312一般測試為I10既有結果，本批未重跑。
- CommitFaultProxy只在tests，禁止移入產品或對正式庫使用；不輸出封包／憑證。TM_COMMIT_XACT攔截前／完整server response攔截後／後者加拒絕重連，測試逐一assert實際注入。另直連容器驗證持久收據、列數、配號及不重建archive。
- 仍未完成整套CLI程序斷線測試；目前支持store恢復，CLI未知狀態映射僅靜態核對。不要將store測試擴張為四命令完整端到端驗收。
- 下一步可獨立處理CLI殘留NotImplemented訊息（import缺--mode）、其餘原碼欄位對照與獨立建置；書冊兩項資源問題仍待使用者回覆，舊GemBox探測路徑見I10，不要反覆詢問或擅自替換字型。

## I12最新交接

- I11 commit `bce8d1a77`。本批修正import缺參數的舊NotImplemented出口；不影響有效import、比較或DB交易。312一般測試、build／publish已重跑通過，log `/tmp/ulist-i12-verify.log`。RED在`/tmp/ulist-i12-import-dispatch-red.log`。
- 兩套CLI以互不包含對方source的私有快照建置／發佈。`/tmp/ulist-i12-existing-cli-path`及`/tmp/ulist-i12-product-path`記錄位置。舊CLI以I11 HEAD已追蹤檔封存，沒有帶入其他未追蹤測試；203既有警告、0錯誤，選定UnitTests2666／ArchitectureTests152／AnalyzerTests9通過，TRX在`/tmp/ulist-i12-existing-cli-trx`。其餘測試未執行。
- 新Ulist只有CliHost帶入本批尚待commit的修正，其他是I11 HEAD；保留標準contract／schema JSON兩項非CLI資產。`/tmp/ulist-i12-product-isolation.log`是--locked-mode參數用錯的失敗，`-v2.log`才是locked restore加publish及四help／缺參數驗收。
- [I12證據](evidence/implementation-independent-build.json)有來源及產物hash。沒有DB存取，52項容器結果沿用I11；無理由不需重跑。獨立建置缺口已補，剩餘為完整書冊渲染、其餘import欄位等價、四命令完整回放與QA結案。

## I13最新交接

- I12 commit `6c5bd7aa6`。正常／WRONG的欄位原碼oracle與全量DB核對已補足；本批沒有產品業務變更。314一般測試、build／publish通過，`/tmp/ulist-i13-verify-final.log`。52容器xUnit為I11歷史結果，本批未重跑。
- 最新純欄位期望：`/tmp/ulist-acceptance-i2/projection-i13-final/`的verification.json、expected-business-rows.jsonl及空mismatches.jsonl；200782候選、3471921欄值、0未解釋差異、0oracle例外。資料含原文，不進Git。
- 最新完整容器：`/tmp/ulist-acceptance-i2/import-projection-i13-final.json`與其-results/，log `/tmp/ulist-i13-container-final.log`。實際3271139欄值、16小數儲存變化、來源107074、總寫入200963。容器已移除。first容器也通過，最後只去除多印null的stdout再回放。
- 原方法擷取器在tests/IPWeb.Ulist.LegacyOracle，verify.sh先跑--check。生成檔不是重新翻譯規則；只有記憶體儲存格／clock／已封存字典的測試轉接。ProjectionReplay非產品命令、不支援DB連線；test-import-projection.py只包隔離容器runner。
- 相容差異嚴格明列：N09單引號39格；空外部教師ID211筆；元培已核定skip且delivery=null時1筆DB候選保持NULL。公函expected來自campus-comparison而非candidate欄位，不能改回循環期望。第一次全量1個差異是NULL/empty測試轉接差異，未因此改產品。
- 原碼投影不判來源資格／父關聯，generated鍵也不作字面相等；仍依I5／I7既有證據。181 issue僅報告對DB，父report的original_issue_rows_verified_by_parent_runner指這項，不是原Form完整quality oracle；總report仍明示all_fields_vs_legacy_verified=false避免擴張。
- 下一步可作同一容器的import→expertise-diff→create-material-view→book查詢整合與QA適用案例盤點。完整DOCX／渲染仍缺授權與PMingLiU資源，問題先前已問、無回覆；不要反覆重問或把Noto當已核准替代。

## I14最新交接

- I13 commit `048a36c9d`。同容器三個寫入命令與BookModel串接已通過；不是完整creat-book驗收。最新`/tmp/ulist-acceptance-i2/sequence-i14-final.json`、同名前綴-results／-expertise／-material／-book，log `/tmp/ulist-i14-sequence-final.log`；容器已移除。first使用舊package，且尚未凍結issue ledger；不要以first宣稱五表完整不變。
- 本輪從`input.json`重新轉換至`normalized-i14-replay`，不使用舊input-with-campus。20項Python測試在`/tmp/ulist-i14-python-tests.log`；獨立回放`normalization-i14-independent.json`、產品接收`package-i14-replay.json`皆通過。新舊manifest只有artifacts hash不同，semantic SHA為`41bf9c4d23e89523a45e8b1fadeae8aee9b2f6a7e880d3216978a635e986ac6f`。後續優先使用新套件。
- runner先凍結當批所有有row map的目標表與五張ledger，包括1,253筆ULIST_IMPORT_ISSUE；每階段及跨命令重送後核對。歷史fixture不在本期row map，不誤判為本期資料變動。SSYS14／ORAGAN79／EDU35一次初始化，material／book helper新增seed_references=False僅給共享fixture使用，獨立runner預設True保留。
- 同批200,963匯入、18,317QC、69,778教師產製；final sequence100289058。QC18318與TeacherQuery69779各包含一筆人工fixture，不是重複寫入。跨命令重送仍2／0／2，報告與資料不改。元培4來源skip理由保留，馬偕2筆仍拒絕；沒有新增學校skip。
- 本批沒有產品業務變更；314一般／52容器xUnit沿用I13／I11，不冒稱重跑。原碼投影I13期望集由hash鎖定，3,271,139存庫欄值再次核對；仍不證明全部原Form品質判斷。
- 下一步可先作64個CaseId與6個QA發現的具體證據映射，補真正未覆蓋的行為；原有case名稱多未帶CaseId，不能僅以測試總數結案。書冊授權／字型問題已問未答，不重問；另外唯讀檢查plan-work的49份DOCX皆沒有word/fonts內嵌字型。舊GemBox可在.NET10存301段的私人探測仍只是研究；可評估避免強制新版授權的等價產出路徑，但不得把現有證據當完整書冊驗收。

## I15最新交接

- I14 commit `824ae5e52`。本輪只改tests與驗收runner，產品程式無差異。319一般測試、build／publish最新為`/tmp/ulist-i15-verify-accepted.log`；verify-final是測試使用錯誤簡史欄名導致的失敗，不當最終通過。初次quality-initial的代理旗標「測試值」超過nvarchar(1)也保留。mutation log證明少一筆學院主管姓名錯誤會被新測試抓到，產品已還原。
- 全量期望`/tmp/ulist-acceptance-i2/projection-quality-i15-first/`，Quality為106954正常物件／69原錯誤／2郵遞＋110專長例外／181期望／0差異，另有58教師獨立列例外。一般欄位仍200782列／3471921格通過；expected-business-rows hash與I13相同。新增expected-quality-issues.jsonl及quality-mismatches.json（空陣列）。
- 完整新容器`/tmp/ulist-acceptance-i2/import-quality-i15-first.json`及-results/，log `/tmp/ulist-i15-quality-container-first.log`。181筆錯誤七項組合、來源與DataKey完整多重集合相等；原正常／WRONG3271139存庫欄值也通過，容器已移除。沒有正式DB存取。52合成容器xUnit未重跑。
- generator原樣擷取整個逐校迴圈，先AddTeacherRow改Role再品質檢查。只執行該迴圈，不執行原allocator、GetPeriod SQL、bulk、外層catch或UI。LegacyQuality.Adapter建立舊物件、將生成鍵映回來源；針對真正相同TeacherId的舊拒絕補回獨立教師，其他舊拒絕仍失敗。
- QualityComparison只提供已選定正常物件的來源欄位，不能把這份品質oracle拿來反證來源資格。tests/Shared/QualityComparison.cs由UnitTests與ProjectionReplay連結，不進產品。六碼及35字期望獨立計算，原語意錯誤與核定差異分別計數。現可關閉「181 issue只有報告對DB」的缺口，不能要求下輪再重做。
- test-import-projection.py對含Quality的新oracle額外核對存庫錯誤；舊I13 oracle相容但original_quality=null。後續連續驗收應使用新oracle目錄；I14歷史證據本來未包含這段，不能回寫其hash。
- 尚未完成64個CaseId／6項QA發現的總映射。下一輪先辨別已覆蓋、部分、缺證據；補真正缺少的反例，不依綠燈總數結案。完整DOCX與渲染仍未驗收；授權／字型問題此前已問，保留I10舊GemBox可存301段探測與I14的49份DOCX未內嵌字型查核，不反覆索取同資料。


## I16最新交接

- 對照表`qa-case-evidence.md`是64案例的最新審查，42已證／21部分／1未證。不得把22項剩餘案例重寫成已完成。下一步優先N09、R03／R07／R09／R14、D04；再核對D06的產品目標限制與測試工具marker差異，不能直接改正式資料庫或靠runner保護宣稱產品保護。
- I17更正I16的報告故障判讀：原store先建archive才bulk，原failReport=true已觸發報告故障，沒有被教師寫入遮蔽。I16新增callback／訊息及全部目標與ledger斷言仍有效，但不能宣稱原分支未被執行。
- 最新執行：`/tmp/ulist-i16-python-final.log`27項、`/tmp/ulist-i16-verify.log`322項及build／publish；`/tmp/ulist-acceptance-i2/container-qa-i16-first.json`與同名前綴TRX為52項整合測試，cleanup verified。首份Python log為測試reader漏尾端空欄的失敗，已保留並修正；沒有產品變更。
- I14完整原始重播／I15品質對照／I12獨立建置共39份私有產物hash本輪重核一致，明細在`/tmp/ulist-i16-prior-evidence-check.json`。未重新執行全量或DOCX，不因此擴張結論。
- QA-02／03原設計缺口解除；QA-01／04／05／06保留具體未結事項。書冊字型／授權仍只阻止依賴它們的完整DOCX及渲染，獨立QA可繼續；不要重複詢問已問未答的同一資源問題。
- 選擇性提交本批3個測試檔與規劃目錄的審查／進度／證據，不納入其他未追蹤檔、不push。下一輪從git log讀本批SHA。


## I17最新交接

- 17項仍未完整證明：R10／R11／R14、D06／D07／D09／D10、M02／M05、B02～B09。先核對實際原碼與需求再補反例，勿將測試工具的隔離marker誤當產品guard；使用者只授權正式SELECT、驗收只可容器，這個操作限制不自動代表未來產品CLI只能連容器。
- N09合成套件在IntegrationTests/Fixtures/special-text-package，由tools/ulist-normalize/tests/build_special_text_fixture.py實際生成，含五種特殊姓名、七筆資料，非真實來源。結果Excel只放來源追溯，不複製姓名；此設計已明確測試。
- R03順序不變前提是父ID唯一；原碼重複父ID仍首筆代表。產生鍵與錯誤流水token無固定順序契約，比對全部其餘業務值及關係、處置與問題重複基數。
- I16「報告失敗被教師寫入遮蔽」已更正：buildReport先於bulk，原測試可觸發。I16測試改善仍保留，但別再引用舊錯誤結論。
- 新增一般測試12項，總334；容器新增鍵碰撞與特殊文字2項，總54。最新私有證據container-qa-i17-second.json／同名前綴TRX；first只有nullable編譯失敗、沒有執行測試，已清除容器。一般verify與Python log均為/tmp/ulist-i17-*。
- 本批產品無變更、未存取正式庫、未重跑完整資料或DOCX。全量仍以I14／I15為準；元培不擴張成整校跳過。不得重問已問未答的相同書冊資源問題，尚有獨立QA可完成。


## I18最新交接

- 剩14項：R14、D06／D07／D09／D10、M02、B02～B09。完整DOCX／字型渲染仍未驗收，勿重問已問未答的相同資源問題；繼續可獨立執行的QA。
- 文件差異來源：format-cells.json的表9／10／11第5列要求離職排除，表3第5列要求校外教學排除，目錄第4列及表4第7列為對內招生／特殊專班等。原碼三路AddTeacher及AreaType未排除；書冊原ExportDoc依STATUS篩選。DocumentOnlyRuleTests以固定非空反例並執行原碼投影，不能改成遵循文件刪列。
- M05鍵碰撞在第3個配發鍵，113 SECOND人工列、舊selection保留；TVEDB／all替換競爭是不同operation、相同資料。測試沒有宣稱不同即時快照都可通過fresh檢查。
- 私有最終證據：/tmp/ulist-acceptance-i2/container-qa-i18-first.json與同名前綴TRX（57項）；/tmp/ulist-i18-verify.log（341項、build／publish）；integration-build-second.log為循序建置成功。最初integration-build.log只有deps.json被另一build占用的失敗，之後不要同時build共用obj／bin的專案。
- R14後續應固定非空行政傳真分機及系所／學制分類的完整標準套件鏈路。原AddUnit不讀傳真分機，AddDepartment不讀分類且忽略FaxExtension；AddEduSystem才將Additional／SchoolSystemType存入學制。先核對這些實際原碼，不能因標準表有欄就自行新增DB映射。
- 本批只有3個測試檔及QA文件／證據；產品程式不變，未查正式庫、未重跑Python／全量／DOCX。選擇性atomic commit，不push，其他未追蹤工作檔及stash維持原狀。


## I19最新交接

- 剩12項：D06／D07／D09／D10、M02、B02／B03／B04／B06／B07／B08／B09。B05已測4個選定批次與舊批／錯年度，不再列為未證；完整DOCX仍未完成。
- IntegrationTests/Fixtures/nonempty-fields-package是合成高教BIFF經真正Python清洗後的4資料列套件。生成器build_nonempty_fields_fixture.py需測試專用xlwt==1.3.0，已於轉換器README記重建命令；產品requirements未改。非空欄位在provenance保留raw，行政與學系傳真分機不誤蓋電話分機，學系分類不虛造DB投影，學制分類依原碼存庫。
- BookDatabaseTests新增114 first／second／third＋113 third＋舊批共存；原Administrators SQL會有字典LEFT JOIN全空列，以及仍合法的後備主管。不能把空字典列當跨批資料，亦不能因此把實際主管名單改成空。兩次測試誤假設失敗有紀錄，產品未改。
- 最終私有/tmp/ulist-acceptance-i2/container-qa-i19-third.json及同名前綴TRX為59項全通過、cleanup verified；first／second各58通過1失敗，已清理，僅留失敗證據。一般/tmp/ulist-i19-verify-first.log為344項與build／publish通過；Python27項，fixture二次重建三個比對均true。
- 下一輪核對D06是驗收工具隔離限制或產品契約，勿自行把未來產品限制為只能連容器；D07需要跨年／provider／批次範圍外前後資料核對；D09／D10需要CLI進程出口；M02先查原ORDER BY的同值契約，不憑記憶加排序。書冊資源已問未答，不重問；仍可獨立做QA。
- 選擇性提交本批測試、合成fixture及文件；正式庫未存取、真實資料未入Git、未重跑全量或DOCX。其他未追蹤工作與stash保持原狀，不push。


## I20最新交接

- 剩10項：D06／D07、M02、B02／B03／B04／B06／B07／B08／B09。D09／D10已由import真實進程的磁碟及COMMIT網路故障補足，QA-04列明契約缺口解除。不要把此結論擴張成另外兩命令的全量CLI故障驗收；它們原有三store×三故障證據仍有效。
- ImportCliProcessDatabaseTests啟動本輪publish的CLI，runner私有目錄及ULIST_CONTAINER_CLI_DLL讓測試不使用舊artifact；連線只由child env提供。新版test-full-schema.py報告多cli_publish_exit_code及cli_sha256，仍不接受正式連線，只建立自身loopback容器。
- D09移除SYS_B_PERIOD後仍能從收據恢復，明確排除重新prepare。恢復前後的全dbo列hash以移除後狀態比較；不把這個fixture操作誤稱產品刪基準。D10 TMPDIR檔案故障不留下資料；真TCP三模式均有實際退出碼／Committed狀態及新連線查核。
- 最新/tmp/ulist-acceptance-i2/container-qa-i20-third.json及同名前綴TRX為64項全通過、cleanup verified。second同為64通過但尚無刪基準斷言；first新增5案在fixture初始化因缺必填欄失敗，59既有案通過、容器已清除。一般/tmp/ulist-i20-verify.log為344項及build／publish。
- 下一步D06先分辨操作限制與產品契約：使用者限定本次資料庫驗收只在容器，並未要求未來產品只能連容器，不自行加這種產品限制。仍需證明錯schema拒絕及測試工具錯目標保護。D07需預置跨年／provider／批次範圍外資料前後核對。M02查原ORDER BY同值契約再補順序測試。
- 書冊授權／字型已問未答，不重問相同問題；先完成獨立QA。正式庫未存取、真實資料未加入Git，沒有全量／DOCX重播。選擇性提交本批runner、進程測試及證據文件，不push，其他工作檔與stash維持原狀。


## I21最新交接

- 剩8項：D07，以及B02／B03／B04／B06／B07／B08／B09。D06已釐清操作限制並有目標／marker／缺表反例；M02已執行原SQL排序比較，不再要求原碼未指定的同序先後。
- ContainerDatabaseTests抽出OpenAsync(string)供測試直接驗錯目標；原無參數入口仍讀runner私人設定再走同一guard。錯目標在Open前拒絕，marker暫移／恢復只在已驗證容器；產品沒有新增容器限定。
- 缺表案真CLI回3／ImportRejected，SqlBulkCopy缺目的表的InvalidOperationException.InnerException為SQL208。first誤期待4，新增直接driver型別斷言後second全通過。所有dbo資料／ledger／配號在表名還原後相等，正常重送成功。沒有宣稱SQL IDENTITY消耗回復。
- MaterialOrderingDatabaseTests以複製進測試output的expected/teacher-material.sql執行舊SQL；僅移除Python參數DECLARE，改SqlParameter，沒有複製新版查詢。原九欄排序相同、同序群組20欄多重集合相同；職級10／2、中文姓名、同名獨立教師與穩定再讀均已測。
- 最新/tmp/ulist-acceptance-i2/container-qa-i21-second.json及同名前綴TRX為70通過、cleanup verified；first是69通過1錯預期，亦已清除。一般/tmp/ulist-i21-verify.log為344項與build／publish；沒有Python／全量／DOCX重跑。
- 下一步D07應在同容器預置不同年度、不同provider與舊批，核對全部既有目標／ledger列逐欄或語意多重集合仍在；新批會新增列，不能拿全表前後hash必須完全相同作錯誤判準。若替換同scope舊批，只允許該selection切換，舊業務列／archive不改；SYS_SEQ依法增加另核對。
- 書冊授權／字型已問未答，勿重問相同問題；依I10私有legacy GemBox探測可繼續評估相容路徑，但不抑制產品NU1701、不用替代字型冒稱渲染完成。正式庫未存取、不push、其他工作檔與stash保留。

## I22最新交接

- I21 commit為`c38174de9`（上輪commentary曾誤植，已更正）。D07已補足，剩7項全為書冊：B02／B03／B04／B06／B07／B08／B09；完整DOCX與渲染仍未驗收，不宣稱整體完成。
- ImportCliProcessDatabaseTests新增6批合成歷史：113 third TVEDB、114 third HEDB、114 first TVEDB、114學期2 third TVEDB、114學期1 third TVEDB舊選定批，以及113 first HEDB拒絕批。由既有Prepared fixture改scope／來源並重建候選與相符period，不宣稱這些安排資料全部經Excel reader；真正CLI新批仍讀固定special-text-package。
- Snapshot抽出CaptureRows，舊hash案例沿用完全相同的全列序列化。新案比較每張dbo表全部舊列及重複基數、封存binary、NULL與timestamp；增量依新收據核對。只有指定selection改批次，SEQ_RPT增加合法候選數；其餘5個selection、另一計數列與配號設定全欄不變。拒絕替換、成功、重送及七報告hash都有真進程／DB斷言。
- 最終/tmp/ulist-acceptance-i2/container-qa-i22-second.json及同名前綴TRX為71通過、cleanup verified。first為70通過1失敗：誤把7資料列當全部來源，實際provenance有12標題＋7資料共19列；已修正並保留失敗證據。兩次容器皆已移除。一般344項／Python27項未重跑，分別沿用I21／I19；整合build及runner重新publish成功。
- 下一步查書冊剩餘情境與既有授權／字型相容方案。I10舊GemBox在.NET10存301段只是私人研究，不能當完整四命令驗收；不抑制產品NU1701、不用替代字型或免費拆檔冒充完成。資源問題已問未答，不重問相同問題。
- 沒有正式DB存取、真實資料未入Git、沒有全量原始資料或DOCX重播。只提交本批測試及證據／進度／交接文件，不push，其他未追蹤檔與stash保留。

## I23最新交接

- 前一commit為`842155ea8`。B06已由實際creat-book進程補足；剩6項B02／B03／B04／B07／B08／B09都涉及實際DOCX或渲染，不能將資源錯誤已測當成完整書冊可產出。
- BookCliDependencyDatabaseTests使用既有BookDatabaseTests合成批與fresh publish CLI。必要選校字典UNIVERSITY_TYPE／BUILD_TYPE各缺一時，依原SQL INNER JOIN回EmptyScope／exit3、來源校仍1；沒有自行加另一套字典fallback。缺校區表SQL208、缺ORAGAN_RELATION.SEQ SQL207均exit4；缺授權／字型exit3明確訊息。六案全dbo列hash與配號／ledger不變，沒有DOCX、結果或暫存目錄。
- 只為SQL失敗路徑設定明示測試layout DejaVu Sans，使用現有/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf及FREE-LIMITED-KEY。六案全在Render之前結束，沒有分拆文件逃避限制；產品預設仍PMingLiU，完整授權與字型資源未解除。測試需要此開放字型，未把字型檔加Git；hash記於摘要。
- 最新/tmp/ulist-acceptance-i2/container-qa-i23-first.json與同名前綴TRX為77通過、cleanup verified。整合build零警告錯誤、runner重新publish成功；一般344項沿用I21、Python27項沿用I19。沒有失敗迭代、全量或DOCX重播。
- ImportCliProcessDatabaseTests只把Snapshot改internal供新測試重用，其他行為不改。acceptance-plan將B06原固定View條件釐清為已實作參數化SQL所需表／欄位與字典，依原碼保持EmptyScope語意，沒有新增View部署。
- 仍缺完整書冊有效授權與PMingLiU資源，先前已詢問，不重問。I10舊GemBox特定API探測可以供後續相容研究，但不能直接宣布整套產品已可用或任意壓掉NU1701。未存取正式庫、不push，其他工作檔與stash維持原狀。

## I24最新交接

- 本輪是實際相容性研究進度，非等待。HEAD起點`27d8c2c32`；6個書冊案例仍未完成，不因私人產出而調整58／5／1。
- `/tmp/ulist-i24-compat-path`指向700私人目錄。原樣編譯目前GemBoxBookRenderer對舊版：NU1701＋CS0246 FontFile；記錄在/tmp/ulist-i24-original-adapter-build.log。改為只擷取ValidateLayout、CreateDocument、CollegeNumber原樣內容後可編譯，仍保留NU1701警告，沒有產品NoWarn。
- 私人Probe.csproj用GemBox.Document25.3.30.1365＋System.IO.Packaging10.0.2，參照當時Application／Domain Release DLL。Program.cs讀原授權暫存檔與I14完整BookModel，15份／149校存檔成功。原授權0600暫存檔已刪除，不得輸出原ExportDoc.cs SetLicense literal。
- books/是真實內容，700目錄／600檔案，不加入Git。verify.py對比模型完整文字與表格、欄序及換行；verification.json為ResearchOnlyContentVerified：714表、48076格、466300文字字元。15檔都指定PMingLiU、無嵌入字型，沒有實際渲染。完整來源是/tmp/ulist-acceptance-i2/sequence-i14-final-book/model/book-model.json，hash與implementation-command-sequence.json一致。
- 下一步應消除新商業授權這個自行加入的相依：現有DocumentFormat.OpenXml3.5.1已可用，可實作OpenXmlBookRenderer並以原格式／本輪DOCX作內容及OOXML對照，保留既有BookModel與分檔／原子發布。不得將舊net30套件直接放產品或掩蓋NU1701。可先用合成完整版型生成不含個資的樣式／範本資產，再以OpenXML產生同內容；不要從真實書冊複製資料到Git。
- 原使用者沒有指定商業license-env參數；它是目前實作選擇。若移除GemBox依賴，應同步釐清資源／CLI參數與B06測例，不能保留不再生效的授權要求。指定PMingLiU的DOCX產檔與實際渲染分開；不替換字型或以XML宣告冒充B07／B09完成。需實際字型才能作最終視覺驗收，已問未答不重問。
- 產品程式未改、無DB存取；沒有重跑77容器／344一般／27Python。只提交研究摘要與導航／交接，不push，其他工作檔與stash保留。

## I25：實際DOCX產檔、快照修正與四命令連續驗收

- 前一commit為`52496412d`。書冊改用既有DocumentFormat.OpenXml 3.5.1，保留原BookModel、10校分檔、PMingLiU宣告、A4及原版型。移除新增GemBox授權／主機字型前提與舊參數，manifest為ulist.book-result.v2，FontRenderingVerified=false。產品不降用net30、不抑制相容性警告；發布前清空本專案既有publish目錄，避免殘留已移除元件。
- 舊元件以無個資的11校合成模型產生獨立XML基準，含兩檔、多校區、空值、特殊文字、長校院系名、同名學院及中文十一標號。新版body內容／格式／分節對照及OpenXmlValidator通過。首次對照發現末段缺空pPr、table-style的tblLayout不符schema，修正後通過；fixture與資產hash可追溯，真實書冊未加入Git。
- 全量first停在第2檔故障marker未出現，未保留該子程序狀態，不推定其原因。second新增診斷確認exit6／BookSnapshotChanged：2,479主管列的跨校交錯順序不同，所有逐校順序與多重集合、BookModel文件內容均相同。診斷摘要另有nested Values造成的TypeError，已修正，從已保存兩份快照獨立重算確認根因。
- BookSnapshotTableOrder.Apply對六個子清單穩定按學校鍵分組，保留校內SQL順序及重複次數；Universities出版順序不動，仍一次SQL批次。school-groups.v1納入規則hash。回歸先得到有效1失敗／2通過，再實作轉綠；更早一輪另有fixture缺聯絡欄的失敗，未當成產品缺陷。一般348項及最新77項新容器測試全部通過，Release build／publish零警告錯誤。
- 最終third重用I14標準套件，107,074來源在同一新容器真正執行四命令。正常／WRONG的200,782記錄及3,271,139存庫值對原碼一致；181品質問題對原Form及核定差異，正常集合仍由候選提供。專長QC18,317、教師查詢69,778，保留既有品質及拒絕資料。
- 真正creat-book以唯讀帳號與固定快照：第2檔EIO、exit4／BookFailed／false，先確認第1份已存在，清除暫存且無成品；移除攔截器後同命令exit0，產15份／149校、714表／48,076格／466,300文字字元，內容／順序／對齊／分節及manifest hash一致。既有結果回exit3且檔案不變。三個寫入命令跨階段重送exit2／0／2、報告及匯入目標／全部五ledger不變；容器已確認移除。
- Python27項沿用I19，清洗及逐格回放沿用I14，本批未重新清洗。正式庫未存取、沒有正式寫入。元培TVEDB:5009四列只略過公函補值；馬偕未核定跳過。第一次與第二次失敗容器也已清除，私人紀錄保留。
- B02／B03／B04／B08補足，64案例為62已證／1部分／1未證；剩B07／B09的實際PMingLiU與逐頁版面，整體目標仍active。新版商業授權問題已取消，字型問題已問未答、不重問。詳[I25證據](evidence/implementation-book-docx.json)。本批更新worklog／handoff並atomic commit，不push，其他工作檔及stash保留。

I25交接檔：`/tmp/ulist-acceptance-i2/sequence-i25-third.json`與`sequence-i25-third-book/docx/`為成功完整命令／書冊；first、second為失敗，不作成功驗收。second的`-book/snapshot-diagnostic/`保存兩次快照的安全摘要與跨校分組比較。`container-qa-i25-second.json`及同名前綴TRX為最新77項；`/tmp/ulist-i25-verify-third.log`為348項。合成基準可從UnitTests/Fixtures/book-legacy-layout的README／provenance追溯；`/tmp/ulist-i25-template-path`與`/tmp/ulist-i25-offline-path`指向私人研究程式，不作產品命令。原授權暫存已刪除，禁止打印ExportDoc的SetLicense值。

下一輪不必重做已通過的內容及交易驗收。先核對是否取得實際PMingLiU與預定文字處理器，再完成B07／B09舊／新版逐頁比較、長姓名／簡史／多頁表格、聯絡欄與孤章。沒有資源時保留未完成狀態；不以XML設定或未核定字型替代視覺證據。不得重新要求新版GemBox授權，也不得在正式DB作功能測試。仍不push、不使用plan skill或subagent。

## I26：完成狀態與外部資源查核

- 上一goal turn的I25屬實質進展，commit為`ecac05582`。本輪沒有新增功能或驗收通過項目，不把狀態重述算成進展。
- 核對I25的46份來源、8個發佈組件、44份私人證據hash，全部一致；四命令報告Passed、容器清除及DOCX內容核對仍有效。沒有重跑已通過測試、沒有資料庫存取或產品變更。
- 本機LibreOffice 7.3.7.2可用，實際fc-list仍無PMingLiU／新細明體。剩B07／B09需要實際字型與舊／新版逐頁比較；不可用替代字型或XML宣告結案。原字型位置問題已提出，本輪不重問；GemBox授權已不需要。
- 沒有活躍驗收程序可等待，也沒有可在缺字型時完成剩餘視覺判準的安全操作。整體目標仍未完成。為避免將歷史commit誤認成goal turn邊界，本輪從首次有明確紀錄的資源阻塞稽核開始計數（1）；若同一外部缺口連續三個goal turn仍成立且無法推進，依goal規則標記blocked。
- [本輪查核](evidence/completion-resource-audit-i26.json)保存範圍。下一輪只確認是否有新字型位置／可存取渲染環境；若沒有，不重跑全量DB、不新增無關功能、不重問相同問題。不push，不動其他工作檔或stash。

## I27／I28：外部資源阻塞確認與交接

I27、I28均無新增功能或驗收進展。兩次實際fc-list確認仍無PMingLiU，未收到新的字型位置或可存取渲染環境；tracked工作樹沒有其他變更。連同I26已連續三個goal turn確認同一外部缺口，符合blocked門檻，不能以狀態文件更新算成產品進展。

剩B07／B09必須使用實際字型進行舊／新版逐頁比較。現有348一般、77容器測試、149校15份DOCX及62已證案例保持；本輪不重跑、不存取資料庫、不改產品。目標未完成，依規則標記blocked，停止無意義的重複確認。字型問題已提出，不重問；GemBox授權不再需要。

恢復條件是取得先前詢問的可用字型位置或具備該字型的可存取渲染環境，再執行長姓名／簡史／多頁表格、缺字截字、聯絡欄及孤章檢查。不可改用其他字型或縮小完成定義。[阻塞稽核證據](evidence/completion-resource-blocked-i28.json)保留I27／I28觀察；無正式庫寫入、不push，其他工作檔與stash保留。

## I29：下載並確認 PMingLiU 字型

使用者指示「下載」後，已從原微軟 HKSCS2004 套件的 Internet Archive 封存取得檔案；原微軟下載連結目前回傳404。套件SHA-256與[Fontist公式](https://github.com/fontist/formulas/blob/v5/Formulas/mingliu.yml)一致，只解壓字型，未執行安裝程式。

- 私有資源目錄：`/home/cys/.local/share/udb/ulist/font-resources/hkscs2004-6.90`；`fonts/MINGLIU.TTC`的第1號face為PMingLiU（新細明體），內部版本6.90。另保留`MINGLIUB.TTC`的ExtB字型。
- 渲染程序需設定`FONTCONFIG_FILE=/home/cys/.local/share/udb/ulist/font-resources/hkscs2004-6.90/fonts.conf`。實際`fc-match PMingLiU`已命中上述TTC第1號face；沒有變更全域字型安裝，不能再以未帶此設定的`fc-list`判定資源不存在。
- 原程式只指定字型名稱，未鎖版本；本次取得6.90，不宣稱與舊操作主機的字型檔完全相同。下載來源、套件／字型hash及內部metadata見[下載證據](evidence/font-resource-download-i29.json)。EXE／TTC保留在repository外，不加入Git。
- I28的缺字型資源條件已解除；B07／B09仍待實際渲染與舊／新版逐頁檢查，本次沒有新增頁面驗收結論，也未更動產品的`FontRenderingVerified=false`。現有62已證／1部分／1未證不變。
- 本批僅下載、字型辨識與交接文件更新，未存取資料庫、未重跑功能測試、不push。下一步使用上述環境設定及既有私有DOCX，驗證長姓名／簡史／多頁表格、缺字截字、聯絡欄與孤章。

## I30：核定新增有效校本部檢查

- 使用者明示「新版的新增校本部有效檢查，驗證可用則移除舊流程使用的方式」。新增`MainCampusCanNotBeEmpty.Apply`（UL-R04），每校可匯入校區至少一筆分類0（本部／校本部）。空集合、僅分校、未知分類或校本部被拒時產生一筆校級「無校本部」品質問題；公函Y不等於校本部，校本部為N仍可通過，允許多筆校本部。
- Application按學校關聯分組呼叫，使用已預取的候選清單，不新增DB查詢；錯誤以學校來源定位，DATA_KEY空、SYS_B_UNIVERSITY_AREA／U_AREA／ERROR_ADDRESS，進入SBR_IMPORT_ERROR及結果Excel。沿用品質問題可匯入的既有處置，不改成整校拒絕。被拒的學校不產生孤兒錯誤。
- 新版已移除保留舊失效判斷的相容處理及「不應報無校本部」斷言。legacy原碼與生成的原迴圈保留歷史基準；oracle另從原Organization校區物件獨立判斷，列ApprovedMainCampusRequired，不呼叫新版規則計算期望。
- 驗收含有／無校本部、空集合、拒絕校區、跨校隔離、多筆校本部、分類與公函旗標獨立，以及容器中的錯誤表／Excel／重送。360項一般測試、79項全新容器測試及Release build／publish通過，零警告零錯誤，容器移除已確認。執行結果及失敗迭代見[I30證據](evidence/implementation-main-campus-i30.json)。原全量181個品質問題屬I25以前證據，本批未重跑13份原始資料或149校全量；不得沿用舊數字當成本版新結果。
- 正式DB未存取；全部DB驗收只在新建loopback容器。原始輸入、使用者開啟Excel的lock檔與其他工作檔不動；不push。既有收據／封存報告不回寫，舊批重送仍取原結果；要對既有來源套用新規則，使用validate或依既有修訂批流程重新匯入。
- 下一輪：本項核定修正與其他格式差異分開。QA-01完整來源選入資格的獨立證據、B07／B09逐頁版面仍待處理，不因本批完成宣稱整體完成。PMingLiU已於I29可用，不再列為缺資源。

## I31：全部網址欄位可達性檢查

- 使用者明確要求「網址可達性，所有的url都需要被檢驗」。完整import的validate與首次commit納入學校／行政單位／學系全部網址欄位，包括後續拒絕來源；純校區比較不當作完整匯入。每個欄位保留結果，相同正規URL僅共用網路觀察。
- 新增不可變HttpWebsiteAddress、純規則UrlMustBeReachable.Apply（UL-R23）、IUrlAccessibilityProbe與HTTP adapter。Prepare在寫入交易前完成，預設8併發、每網址連同redirect共10秒、最多5次redirect；不額外存取DB。僅HTTP／HTTPS，正常驗憑證、不送應用程式帳密、不存Cookie。空／無／-／NULL列NotProvided，不冒充成功。
- 結果Excel新增UrlChecks，JSON同步保存來源、HTTP碼、最終URL、錯誤分類與時間；失敗進Issues／ledger，有正常目標者另進SBR_IMPORT_ERROR。拒絕來源不製造孤兒鍵。既有7檔封存不增檔，同批重送與報告恢復不重查網路；舊收據不回寫。
- 一般382項、全新容器81項、獨立Python產物檢查6項全部通過；Release build／publish零警告零錯誤，容器移除已確認。HTTP驗收使用受控本機伺服器；真正CLI以不轉送的本機代理處理合成網址。新案例R20～R22使清單為67項（65已證／1部分／1未證）。[I31證據](evidence/implementation-url-accessibility-i31.json)及[規則](url-accessibility.md)保留細節。
- 完整驗收runner同步支援UrlChecks及來源覆蓋對帳，舊品質oracle另核對核定URL錯誤數量，其他原錯誤仍須逐值相等。本批未重跑13來源／149校四命令全量或實連所有真實網站；不能宣稱真實網站全部可達。表示錯誤而無法產生標準列的儲存格仍是前處理拒絕，不聲稱完成網路檢查。
- 正式DB未存取、不push；保留其他工作檔與Excel lock。下一輪可使用新validate取得真實輸入的當下網址清單，提交仍限獨立容器驗收；QA-01完整來源資格、B07／B09逐頁版面與其他未核定格式差異仍未結案。

## I32：院主管獨立依招生狀態檢查

- 使用者明確指定「學院內仍有一個學系且沒有停招、學院不是不分院、沒有主管時回報學院無任何學院主管」，並指示修正。UL-R06改用所屬可匯入學系中是否有STATUS=Y學制；不依賴系主管缺漏，也不套系主管的單位類別篩選。已有院主管、全停招、不分院或沒有可用學制時不產此錯誤；缺學制仍有原本的獨立問題。
- Application使用已建立的院→系→學制關聯，在記憶體彙整，不新增DB查詢；CollegeManagerCanNotBeEmpty.Apply保留純規則介面，參數改名hasRecruitingDepartment。系主管規則、主管角色分類及其他品質條件不改。
- 每院一筆Quality，來源與DATA_KEY指向學院，維持SYS_B_COL_TEA／C_MANAGER／ERROR_COL_M及「學院無任何學院主管」。容器驗證SBR_IMPORT_ERROR、ledger、Excel定位與同批重送不新增；舊收據不回寫，新validate或依修訂批流程才套用新規則。
- Legacy原始碼與自動擷取迴圈保持不變。測試adapter從舊College物件獨立判斷，將新增錯誤列ApprovedCollegeManagerRecruitingDepartment；不使用新版規則產expected，不宣稱與原缺系主管旗標完全相同。
- 有效RED重現系主管已齊仍漏院主管；初版跨院fixture外部ID超長造成測試資料被拒，改為短ID後再取得正確RED。修正後394一般測試、85全新容器測試與Release build／publish通過，零警告零錯誤，容器已移除。新增12個一般案例、4個容器案例；R08更新，67案例總數不變。詳[I32證據](evidence/implementation-college-manager-i32.json)。
- 本批未存取正式資料庫、未重跑13來源／149校四命令全量或真實網址連線；其他未核定規則不擴張。保留無關工作檔，不push。下一輪仍有QA-01完整來源資格、B07／B09逐頁版面與最新全量回放；不將本批測試當整體結案。若測例失敗先定位來源／關聯／規則，不修改舊原碼或預期來迎合新版；任何正式寫入需求不在本輪界線內。

## I33：重核業務規則與剩餘清單

以I32 commit `8c988e538`重新比對使用者列出的11組規則及網址要求。結論為6組已有實作、6組文字／程式落差；其中院主管已修正、系主管已有條件式實作，不能再列整組未做。先前漏列的「學校本身為學院時兩個學院欄位應填無」補入部分落差；現況能保留無，但沒有依校名強制檢查。行政12位不是上限，錯誤教師仍比較前期，不保證一律入QC。

[完整清單](business-rule-review-i33.md)保留每項程式依據，另列B07／B09、QA-01及最新全量回放4件驗收工作。67案例數與I32的394一般／85容器通過維持原證據，不將其換算為全部文字規則完成。本輪僅靜態比對及文件更新，未重跑產品測試、未存取資料庫或真實網站、未改業務規則；文件連結與輸入hash另驗。下一輪從清單選定具體差異後按核定範圍實作；正式DB禁止寫入，資料庫驗收限容器。無關工作檔保留，本批atomic commit、不push。

## I34：每校至少一名師資

- 使用者選定「每校至少一名師資」要求實作。新增純規則UniversityTeacherCanNotBeEmpty.Apply（UL-R24）；三種教師表成功保留的Teacher任一存在即通過，主管／校長角色、WRONG及拒絕列不計。已接受但有品質issue、尚未公開ACTIVE=N的教師仍計入；不新增專兼任、離職或停招篩選，不改教師來源獨立規則。
- Application從已通過父關聯閉合檢查的正常教師候選，依來源關聯解析後的SchoolSourceRowId建立集合，一次彙整三路；同外部校碼不同provider不混合，不新增任何DB查詢。被拒學校不製造孤兒校級問題。
- 無師資時每校一筆「學校無任何師資」，Quality／SYS_B_TEACHER／U_TEACHER／ERROR_TEACHER，DATA_KEY空、UNIVERSITY_KEY為該校，進入SBR_IMPORT_ERROR、ledger與Excel。保留正常學校寫入，沒有新增整校拒絕。同批重送沿用archive，不重複錯誤；舊收據不回寫。
- 原Form及生成原迴圈不改；獨立oracle從舊Organization的三路聘任物件檢查Teacher，新增ApprovedUniversityTeacherRequired。原空子集合的8筆錯誤保留，另計校本部與師資各1筆，共10筆，不修改舊答案。
- 新增9個一般及5個容器案例。有效RED為4失敗／5通過；實作後403一般、90全新容器、Release build／publish全部通過，零警告零錯誤且容器移除已確認。覆蓋三路任一、只有主管、WRONG／拒絕、品質問題仍計入、跨校／provider與拒絕學校，以及存庫／Excel／重送。詳[I34證據](evidence/implementation-university-teacher-i34.json)。
- 驗收新增R23，總68案例（66已證／1部分／1未證）；業務比對清單改為7組已有實作／5組落差，另4件驗收收尾。本輪未重跑13來源／149校四命令全量、真實網站或其他新增規則。正式DB未存取；無關工作檔保留，不push。
- 下一輪從剩餘5組具體規則逐項核定，或處理QA-01、B07／B09及最新全量回放。失敗須保留原輸入與分類原因，不能修改舊碼預期迎合新版；所有資料庫功能驗收仍限容器，正式寫入不在授權範圍。

## I35：學校本身為學院的欄位檢查

- 使用者指定「做學校本身為學院時」。新增純規則CollegeSchoolFieldsMustBeNone.Apply（UL-R25），沿用舊AddUniversityRow產生的UNIVERSITY_SORT；含學院為Col，含專科則覆蓋為Tra，不新增另一套校名分類。
- 每個正常衍生學院的「校庫學院唯一識別碼」及「學院名稱」皆須為「無」；單欄或雙欄不符、空值或-都產一筆品質問題。原值、學院由學系首筆衍生的既有代表規則及關聯保留；不自動改名、合併或把教師移到其他學院。
- 錯誤為Quality／SYS_B_COLLEGE／U_COLLEGE／ERROR_COL，DATA_KEY指向該學院、UNIVERSITY_KEY指向所屬學校，來源定位代表學系列。同步寫入SBR_IMPORT_ERROR、ledger及Excel；重送沿用封存結果，不回寫舊收據。不新增DB查詢，缺學院仍由原校級規則處理。
- 原Form及生成原迴圈不改；oracle讀原AddUniversityRow的分類及舊College物件，另列ApprovedCollegeSchoolFields核定差異。正常集合來源仍由候選提供，不宣稱解除QA-01。
- 新增12個一般與5個容器案例。最初10個情境有效RED為6失敗／4通過，實作後通過，另補-與多學院／跨校案例。完整415一般、95新容器測試通過；Release build／publish零警告零錯誤。首次容器測試有新增測試區域變數同名的CS0136編譯錯誤，修正後完整重跑通過；失敗log保留。成功容器清除已確認，詳[I35證據](evidence/implementation-college-school-i35.json)。
- 驗收新增R24，總69案例（67已證／1部分／1未證）；業務清單為8組已有實作／4組落差。未重跑13來源／149校四命令全量或全部真實網址，正式資料庫未存取。未使用plan skill、未修改無關工作檔、不push。
- 下一輪剩全校不可皆停招、12位主管與去年人數、全欄HTML檢查、失敗教師全部送檢；另有QA-01、B07／B09及最新全量回放。失敗保留輸入、產物與分類原因；缺少必要來源證據或容器目標無法確認時停止相依階段，所有DB驗收僅限容器。

## I36：全欄位HTML編碼拒絕

- 使用者選擇剩餘第3項，並明確核定補齊完整編碼：&amp;、&nbsp;、&#123;、&#x4E00;。原式前綴排除導致的漏檢已另加完整形式，保留原片段判斷；詳[規則契約](html-encoding.md)。新增HtmlEncodingMustBeAbsent.Apply（UL-R26），不解碼／改寫原文。
- CLI在轉型、關聯選取及重用父列前掃描所有標準欄位；逐欄列錯，命中來源直接Rejected，不產該列正常或WRONG業務候選。子列沿用既有父關聯拒絕路徑。錯誤進入ledger與Excel，不虛造無業務鍵拒絕列的SBR_IMPORT_ERROR；一般&及標籤本身不受本編碼規則拒絕，其他規則仍適用。
- 新增20個一般情境（其中一個逐一驗12表255欄）及1個真正CLI容器案例。有效RED為13失敗／6通過。首次實作後有1個測試fixture錯誤：沿革表為空；補合成沿革列後255欄全部驗過，另補重用來源不能略過。完整435一般、96容器測試通過，Release build／publish零警告零錯誤，成功容器移除已確認。
- 合成來源產生器新增HTML模式，真正normalizer輸出標準Excel保留編碼；原模式semantic hash核對不變。CLI validate全庫不變，commit驗4個拒絕教師來源、5欄錯誤與1名合法教師，來源座標及Excel正確；重送全庫／報告hash與網路請求次數不變。所有網路測試限定本機端點。Python產品清洗邏輯未改，不把HTML業務規則搬入Python。
- 原legacy與正常候選品質oracle未改；新來源拒絕規則另以明示輸入／預期及CLI實測證明，不宣稱QA-01全量來源資格已解除。驗收新增R25，總70案例（68已證／1部分／1未證），業務清單9組已有實作／3組落差。詳[I36證據](evidence/implementation-html-encoding-i36.json)。
- 正式DB未存取；未重跑13份／149校四命令、全部真實網址或書冊渲染。原已提交receipt不回寫，無關工作檔不動，不push。維持每批atomic commit及交接。
- 下一輪剩不可全校學系皆停招、12位主管及去年人數比較、失敗教師一律送檢；另有QA-01、B07／B09與最新全量回放。測試失敗保留輸入及證據後分類修正；必要來源證據不足或無法確認容器目標時停止相依階段，正式寫入仍禁止。

## I37：三組剩餘規則暫時擱置

I37（2026-11-03）：使用者指定將剩餘三組規則暫時擱置，已記錄於[ULIST-DEFERRED-01](../../../external/issues/ulist-all-departments-not-recruiting-issue.md)、[ULIST-DEFERRED-02](../../../external/issues/ulist-administrative-manager-count-issue.md)、[ULIST-DEFERRED-03](../../../external/issues/ulist-failed-teachers-mandatory-review-issue.md)。保留未完成狀態，待使用者明確指示才恢復；QA-01、B07／B09與最新全量回放不在本次擱置範圍。

本輪只新增issue及更新索引、規則清單與交接，不修改產品行為或既有驗收證據。最新產品測試仍為I36的435一般／96容器通過，未在本輪重跑；本輪核對文件連結、狀態與git diff。未存取資料庫，不push，無關工作檔保留。

## I38：記錄獨立錯誤報表命令與先行盤點

I38（2026-11-03）：獨立行政檢核Excel命令已記錄為[ULIST-REPORT-01](../../../external/issues/ulist-error-report-command-inventory-issue.md)，狀態needs_inventory。先完整盤點舊查詢、工作表／欄位、分檔及新版拒絕來源，再設計與實作；export-errors僅為暫定名稱，目前匯入結果Excel尚未等同舊行政報表。

本批只完成紀錄，未實作命令或完成全部盤點。issue列出舊輸出入口、SQL／模型、檔案組織、scope與批次、新版拒絕來源的原值取得及驗收基準；須區分舊宣告類別與實際輸出分支。既有三組規則仍擱置，報表追溯不等於恢復全部失敗教師入QC，寄信亦不納入。

已同步external/issues索引、遷移大綱與交接；本輪驗證文件連結及git diff，不修改產品或資料庫、不重跑產品測試，不push。最新產品證據維持I36的435一般／96容器通過；後續盤點與實作各自更新worklog、handoff及原子提交。
