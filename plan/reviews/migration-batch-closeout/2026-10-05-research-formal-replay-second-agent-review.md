# 研究類正式參照隔離重播獨立審查

> 現行判定：指定最新來源驗收通過。原審查對重複匯入的阻擋結論已由文末「核准條件修正」取代；原始事實與證據不變。

## Findings（修正前審查）

**BLOCKED_RESEARCH6_7_REPEAT_IMPORT_UNIQUE_CONSTRAINT**。研6／研7四個指定來源首次匯入均與原件依契約轉換後一致，但第二次匯入全部遭正式主表 unique index 拒絕。現有 append 契約、固定 serial_number=1 與固定 ID 無法同時滿足該正式唯一性限制；不能宣告本次 migration 正式驗收全數通過。

- 主表 `uk_sird_spin_out_and_cooperative_info`：`serial_number, year, id, data_source, university_key, category`。
- 子表 `uk_sird_spin_out_and_cooperative_employees`：`serial_number, info_id, employees`。
- 四次重複匯入皆 exit 2，訊息指向主表 unique index；全部資料表及 SYS_SEQ 前後相同，沒有部分寫入。
- 本批未修改 runtime、unique index、原件或產品契約，也未以更改序號、去重或刪除方式繞過阻擋。

證據審查本身通過；此結論不等於 migration 驗收通過。

## 驗收結果

| 範圍 | 指定113年度 profiles | JSON與首次匯入全值 | 無重置第二輪 | 真 CHECK rollback及retry |
|---|---:|---|---|---|
| 研1／研2共用raw入口 | 2 | PASS | PASS | PASS |
| 研3 | 2 | PASS | PASS | PASS |
| 研4 | 2 | PASS | PASS | PASS |
| 研5 | 2 | PASS | PASS | PASS |
| 研6 | 2 | PASS | BLOCKED，完整rollback | PASS，子表CHECK |
| 研7 | 2 | PASS | BLOCKED，完整rollback | PASS，子表CHECK |

共12個指定來源首次通過，8個來源雙輪通過；36筆成功執行紀錄、4次 unique 拒絕及6組 CHECK rollback／retry 與收據一致。

## 獨立核對方式

1. 重新讀原件 SHA、normalized SHA 及原始值 parity；透過各 slice 既有來源 oracle 重建期望值，核對 JSON artifact 與保存的全部 target 欄位。研4使用既有15位有效數字轉換，研5使用既有int32 numeric規則，另重算轉換 evidence。
2. 以唯讀 SQL 重新擷取每個成功批次的 identity 範圍，全部欄位逐值與保存 rows artifact 相同；並驗證業務 key、每輪序號增量、DB identity、audit timestamp 與程序區間。
3. JSON before／after相同；SQL各輪非目標資料表與參照 hash不變。每個成功批次在最終庫仍逐值存在；最終全部表筆數及 hash 再與 final-state 比對。
4. CHECK失敗與unique失敗的exit、錯誤constraint／index名稱及全表／SYS_SEQ before＝after均核對；各成功retry再按原件驗證。
5. 兩次resume的資料狀態與前次after連續，binary hashes一致，先前證據未覆寫。研4首次oracle準備失敗保留，未以清庫重跑消除證據。
6. 重新從隔離庫capture十表的columns、PK、unique metadata及三份reference原始bytes，與正式SELECT snapshot一致。正式擷取54條查詢均為SELECT；bootstrap bytes SHA與manifest一致。
7. 正式summary列出的363個artifact SHA及operations result SHA全部相符。

## 最終隔離庫

隔離目的庫 `IPWEB_RESEARCH_REAL_20261005`，loopback `127.0.0.1:14363`。

| 目標表 | 最終列數 |
|---|---:|
| SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT | 4,836 |
| SIRD_RESEARCH_AUTHORIZATION_STATISTICS | 2,149 |
| SIRD_INTELLECTUAL_PROPERTY_STATISTICS | 11,572 |
| SIRD_TEACHER_RESEARCH_SPONSOR | 463,491 |
| sird_spin_out_and_cooperative_info | 408 |
| sird_spin_out_and_cooperative_employees | 1,632 |

三份reference列數為206／1,029／196，原始bytes及最終hash不變；`SEQ_RPT=482048`。DB identity可能因失敗配置產生空洞，未宣稱identity計數器rollback。

## 範圍與限制

- 僅12個指定113年度來源；歷史來源的既有模擬驗收仍為獨立證據，不能推稱正式參照全歷史通過。
- 原查詢與 FirstOrDefault 保留，僅證明本snapshot執行結果，不保證跨server或未來版本第一筆順序穩定。
- SYS_B_UNIVERSITY一個reference trigger未複製；MTL採view projection table；SYS_SEQ由0起始。已核欄位、PK、unique與reference bytes，不代表完整正式環境行為複製。
- 正式來源僅讀，reviewer只查隔離庫。未執行正式匯入、部署、commit或push；教師分母與呈現校名不屬本次raw匯入gate。
- operations表名驗證僅允許新增ASCII小寫，仍拒絕引號、分號、點號與換行等非法token，未擴大任意SQL輸入。

## 文件一致性複核（修正前）

已重讀清單 YAML／Markdown、formal-readonly 後續說明、formal-replay 驗收文件與機器摘要、operations README 及本輪review prompt。清單頂層與研6／研7狀態均標示BLOCKED，next_action指向重複匯入語意決策；正式snapshot與既有模擬驗收分開，不將原17／14份模擬來源通過推稱正式schema雙輪通過。

研3技專61列／高教62列、研4檔名111但資料年度113及研7所選版本的敘述與來源證據一致。驗收文件的review相對連結可解析。未發現將本批未提交變更誤稱已提交、或將整體結果誤稱全數PASS的文字；既有commit僅用於既有離線成果。兩項重匯處理方案仍明標待核定，未改contracts／runtime。

operations README與識別字修正一致，並明示建庫成功不等於表冊驗收通過。文件一致性無新增阻擋finding；實際阻擋仍為本文件首節的研6／研7正式unique衝突。

## 本地證據

受保護目錄：`src/cli/.local/research-formal-replay-20261005/`。

- `independent-review.py`：唯讀逐值review腳本；分別以預設、`--research5`、`--spin-blocked`執行。
- `independent-review-partial.json`、`independent-review-research5.json`、`independent-review-spin-blocked.json`：分段review收據。
- `independent-final-state-review.py`及`independent-final-state-review.json`：最終live全表hash、schema／reference bytes與363個artifact雜湊複核。
- `replay/`、`replay-resumed/`、`replay-final/`：保留三次執行與resume evidence。最終receipt為success=false，不以診斷腳本exit 0冒稱驗收成功。

## 核准條件修正

使用者已核准研6／研7以「首次匯入與原件一致，重複匯入拒絕且完整回滾」驗收。依本審查已核實的12份首次全值一致、研6／研7四次unique拒絕及全state不變，這四項改判保護機制驗證PASS，原BLOCKED結論不再適用。此為主agent依使用者決定修正判定，未宣稱第二位agent重新執行驗收。

## 核准修正後的獨立提交審查

**PASS_WITH_DISCLOSED_LIMITS，無阻擋finding。** 第二位reviewer已重讀本次git diff及未追蹤文件，核對使用者核准的amendment、研6／研7契約1.0.1、現行summary、清單及驗收敘述一致。此輪重新檢查證據完整性與核准gate適用性，未重新執行匯入。

- 核准條件僅改研6／研7的重複匯入驗收：首次全值一致，重複拒絕並完整rollback。原append、固定業務欄位與正式unique約束均保留，不增加upsert、刪除或去重；其他表冊gate不變。
- 本輪再次計算原363個artifact SHA，全數與現行summary所保留雜湊相符。原始最終receipt仍為success=false及BLOCKED；CLI exit 2與錯誤、原始資料及回滾證據未改寫。summary另記originalAssessmentStatus與acceptanceAmendment，現行PASS為依新核准gate重評，不冒稱第二次新增成功。
- 契約metadata已將舊candidate SHA標示為1.0.0歷史review，新增1.0.1修正入口；舊模擬fixture雙輪結果明標歷史，不作正式環境重複append要求。
- 目前14個變更檔案均屬operations大小寫識別字修正、對應測試／README、正式唯讀與重播文件、清單、兩契約及review。未納入本地snapshot、bootstrap SQL、connection settings或原始SQL rows；未發現C# runtime／原件變更或憑證值。安全字串掃描命中的run.py僅為既有隨機密碼產生及變數引用，非明文憑證。
- 正式snapshot12個最新113年度profiles的限制、FirstOrDefault非穩定排序、reference trigger省略、MTL projection及SYS_SEQ隔離0起點均繼續揭露；不擴稱完整歷史、正式寫入或部署通過。

本次build／test、最後stage清單與hook檢查由主agent執行；本review不代替其最終提交gate，reviewer未自行stage／commit／push。

契約1.0.1與formal-replay/2026-10-05-repeat-import-amendment.yaml承載現行條件；原CLI exit 2、success=false收據及363個證據hash完整保留。8份雙輪新增成功及4份重複拒絕成功仍分列，未變更runtime、unique約束、原件或正式資料。最新12份來源通過，不延伸為全部歷史來源、正式匯入或部署完成。
