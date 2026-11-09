# 境外生批次匯入補強（候選）

> 2026-10-13 狀態：CLI補強已依使用者要求撤回，歷史證據保留。本文以下為當時候選設計及執行歷史，不代表目前CLI能力。批次參數、identity補強、境外生學期與GRADE變更已一併復原；DB schema、批次、raw與event未回退。復原版恢復舊RPT_SEQ換算假設，目前暫停正式匯入，不能以本歷史SOP重跑。封存位置：`/home/cys/external/plan-work/匯入資料/11510/修正/統計處/CLI復原證據_20261013`。


2026-10-12；依使用者明確仲裁與本次修正SOP，SQL回滾與本次正式匯入已驗收；仍為候選context，不自行宣告正式core真相。

## 範圍與契約

共用STAT_FOREIGN_STUDENT_STATISTICS：967代表學3-1～4/PERCENTAGE/N；969代表學3-5/NATION/G；965代表學3-7/NATION非G。各次匯入一profile一期間，只有Draft，ACTIVE=N。
既有資料基準按已審閱24組補登；歷史graduate含106年的PERCENTAGE/G仍保原樣，不改成新NATION。
RPT_SEQ由SQL identity產生，不由FOREIGN_STUDENT_KEY換算。後者保留SEQ_RPT。
--batch-key正bigint且僅MSSQL；未帶時維持既有流程但仍遵循identity/currentN修正。
可選來源「學期」欄承接legacy來源語意，合法0/1/2，未填維持1；無新增年度/學期CLI選項。
來源年度保留；本次學3-5原114錯置由外部衍生轉置改113/0並保存原年度/manifest，不全域減一年。
修正後科系代碼唯一映射DEPARTMENT_ID；修正前只供追溯。

## 測試計畫

- current N、graduate G、bygrade原191，以及來源113/0解析和非法學期結構化錯誤。
- identity bulk不提供RPT_SEQ，SEQ_RPT鍵無減一範圍限制。
- 3profile各自單批；混profile、重複business key、空資料、公開raw、零負批號、非Draft、错表冊/期間/參照、既有匯入拒絕。
- Validate在配號前；raw、事件、sequence同交易，event失敗全部回滾。
- 完整来源JSON逐值核對，再SQL回滾實寫/重試/錯條件；正式提交後新連線驗證全業務欄位與舊公開摘要。
- 基準演練固定rollback，對3113065列24組、原batch/event/其他raw及公开输出前後hash核對；新連線確認。

## 證據

外部工作目錄：/home/cys/external/plan-work/匯入資料/11510/修正/統計處。
學3各資料夾中的補登預覽與待確認事項.md保存原話、完整契約/測試計畫和checkpoint。
學3-1~4/foreign-red.log：11失敗78通過；foreign-batch-red.log：12失敗1通過。
學3-1~4/foreign-green.log：102單元通過；另16整合通過，三profile SQL能力各3/3通過、0略過。

## 可逆性與治理

程式補強可回退；新增BATCH_KEY與資料回填屬one-way資料形狀變更，採rollback演練、主agentcheckpoint、正式交易與新連線複查。只PK/UK，不加FK/CHECK。保持現有view/静態table、不發布，13/54/79等既有批次受保護。
已讀home及repo治理，home指定治理工具/政策路徑缺失沿用已記錄限制，未宣稱通過。原有dirty工作保留，不commit。

2026-10-12驗證邊界核准：不刷新静態表，兩個非公開_SQLVIEW只比對definition hash及原raw逐值不變，實際公開view/static仍逐值hash。v2在交易前中斷保留receipt；v3重新演練，commit僅可用同hash已通過v3。DMV缺VIEW SERVER STATE，未據空結果宣稱其他session閒置。

## 2026-10-12 本次驗收與完成證據

- 同hash v3基準rollback與正式commit皆完成；24群組3,113,065列補登104～127、24 BaselineImported。before／交易內／同連線／新連線原值及公開快照完全一致，無錯配、遺漏。
- SQL能力三profile各3/3：全量22業務欄位逐值、identity、事件、錯batch/report/year/semester/status/rawref、重匯拒絕、event失敗raw與SEQ回滾。原102單元＋16整合無需重跑。
- 學3-1~4：149／967／114/1／144,630列；學3-5：150／969／113/0／52,896列；學3-7：151／965／114/1／291,240列。合計488,766列，三份皆verified_draft_import、Draft/ACTIVE=N，事件僅Create Initial→Draft、ImportCompleted、ValidationPassed。
- 各次正式receipt驗證before==after，保護所有既有raw、控制資料、公開view/static及definition。final新連線txn0、全N/筆數與raw hash一致；學3-7完成同時保護已完成149/150及13/54/79。
- source/import/artifact hash與完整63檔runtime manifest保存於各表SQL能力驗證manifest.json及修正匯入執行證據.json，CLI前再次核對。Cli SHA256：b0be4e6753e7d0a8b878427ea828e8ba9c0192af20fbba73644703786b59ca91。
- 操作安全補強：Create key及prepared receipt先落盤再commit；ValidationPassed與batch更新同交易，commit後立即記結果；後續例外先新連線確認Passed避免矛盾Failed，不強制重匯。
- root SOP與匯入進度清單、各表修正匯入進度.md包含完整工具／step／證據。首次錯Ulist的預覽失敗、baseline首輪SQL alias失敗及v2交易前中斷均保留，不覆寫歷史。

未執行送審／核准／發布、static refresh或view轉material。使用者確認的局部補強已完成，本次code與context未commit。長tuple雜湊碰撞只是未證實效能觀察，沒有為此改寫runtime或擴張scope。
