# 學12-1批次匯入補強（候選）

> 2026-10-13 狀態：CLI補強已依使用者要求撤回，歷史證據保留。本文以下為當時候選設計及執行歷史，不代表目前CLI能力。批次參數、identity補強、境外生學期與GRADE變更已一併復原；DB schema、批次、raw與event未回退。復原版恢復舊RPT_SEQ換算假設，目前暫停正式匯入，不能以本歷史SOP重跑。封存位置：`/home/cys/external/plan-work/匯入資料/11510/修正/統計處/CLI復原證據_20261013`。


日期：2026-10-12。status：candidate；主agent已按使用者授權核對scope與checkpoint，尚未經人類審核成為正式core真相。程式未commit。

## 來源與範圍

使用者要求依已确认13步SOP自動處理剩餘表冊，由主agent監控關鍵步驟、subagent執行。外部完整spec/contract/testplan與正式DB查詢證據位於 `/home/cys/external/plan-work/匯入資料/11510/修正/統計處/學12-1/` 的 `補登預覽與候選計畫.md`、`盤點與補登預覽證據.json`。

學12-1為report878／StatDepartmentRegistrationRate，raw為STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS；契約context識別的Statistics後綴不直接當DB report_id。修正來源114年度，無semester欄，依既有契約固定semester1，8,023來源列、8,005公布候選、109列代碼更正；不公布18列依舊規則排除。

## 已確認規則

- 第一次接入先對既有106～114／1共75,451筆ACTIVE=Y資料，逐期間补登9個Published／BaselineImported；110年度DATA_SOURCE=MOE原值保留，其他STAT。
- raw新增nullable bigint BATCH_KEY。共用batch/event沿用；不新增FK/CHECK或改UK；歷史來源不明保留NULL，不能冒填本次Excel。
- CLI可選--batch-key僅接受MSSQL正bigint；batch必須既存Draft、report878、raw參照及唯一期間吻合；非空ACTIVE N，批次內業務鍵唯一，不得已有raw或ImportCompleted。
- 原SEQ_RPT只配置DEPARTMENT_REGISTRATION_KEY；SQL Server IDENTITY配置RPT_SEQ，bulk不提供RPT_SEQ，JSON RptSeq只是placeholder。依使用者明確identity仲裁及正式sys.columns证據取代舊hex減一規則。
- 配號／raw／ImportCompleted／batch metadata同交易；失敗全回滾。未給batchkey保留舊模式，不修改batch/event。
- 新批次Create Initial→Draft，匯入與驗證後仍Draft／ACTIVE N；本階段不送審、核准、發布。SQL view保留，公開查詢使用ACTIVE Y（view本身不篩，repository有篩）。

## 變更分類與驗證

CLI為two-way局部補強；nullable欄位與基準回填為one-way資料形狀變更，先完整rollback再commit／新連線驗證。整體material重整依使用者暫緩，不擴張本次範圍。已建批次有追溯義務，不自行刪除。

有效RED13 fail/1 pass後完成batch實作，65個單元/role回歸通過；追加3個SQL rollback共68 pass。覆蓋全量8,005逐欄核對、identity與識別碼唯一、缺批次／錯report／錯期／非Draft／occupied拒絕、重複匯入拒絕、event故障回滾與SEQ回復。來源轉置逐值核對零差，原來源不改。正式補登64～72／75,451筆已新連線驗證；後SQL測試完整基準快照相等。

主agent核對checkpoint3後正式匯入79／8,005筆，逐值與保護摘要通過；事件68 Create、69 ImportCompleted、70 ValidationPassed，仍Draft／ACTIVE=N，舊72 Published。checkpoint4已由主agent獨立核對。外部固定runtime版本與精確hash見正式匯入版本清單.json，不能拿整體工作目錄當已發版狀態。

## 治理對齊

已閱UDB CHARTER、PRINCIPLES、Implementation-principle及home指引；依data-integrity採交易、完整追溯、唯讀比對，不將外部候選當正式治理。home governance runtime/core政策與state缺失沿用既有紀錄，未宣稱該檢查通過。無治理核心改動。
