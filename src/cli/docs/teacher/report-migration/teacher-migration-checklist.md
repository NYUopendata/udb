# 教職類 migration 盤點與順序

本看板為教職類工作分支的進度入口。機器可讀資料：[inventory.json](inventory.json)。
原統一 registry 的 exact category `教職類` 有 23 個暫定表冊身分、51 個提供單位／來源 profile；本清單依既有報表 view 補列教1-1，現為 24 個表冊身分。教1-1 沿用統計處整合教師明細，114 統計處 PART1 未見獨立 `1-1` 工作表，因此不新增來源 profile。其餘業務身分及 source binding 仍為 provisional／candidate。

## 範圍及狀態

- 2026-11-02 教20-1兩核定11410來源已完成Unicode raw隔離驗收：56,804候選、保全56,792既存並補72、兩輪及真SQL rollback/retry通過；正式schema/view/發布另案。[最新交接](teacher-actual-more-than-basic-hours/handoff.md)。教21的實作 `a64157369` 與交接 `ce81035ad` 已整合入本分支：92,896 raw 隔離驗收通過，正式 schema／既存字形處理與教21-1／教21-2完整 view 驗收另案。

- 教1-1至教1-5在110學年度後共用統計處整合教師明細 `STAT_TEACHER_INTEGATION_STATISTICS`；教1-1／1-2的 view 另保留110學年度前的舊表來源。共用 raw importer 已在正式 schema／參照快照的獨立驗收庫重播114原件58,098筆，完成新版前處理與原件對帳；此結果不替代各衍生報表驗收。[共源匯入驗收](teacher-integration/formal-sop-acceptance-2026-10-07.json)。
- 教1-2既有隔離驗收（`3c7c305ffa`）保留；教1-3全25欄（`43f889baf4`）及教1-4全27欄（`14933cc53b`）衍生驗收完成，三張皆root PASS_WITH_DISCLOSED_LIMITS。正式 schema 唯一索引使114原件重匯被拒且整筆 rollback；有效兩筆更正可重試。教1-5依使用者「以整合數據為基準」裁定，僅STAT `1-5` 摘要驗收把「專科」對到整合明細「副學士」；完整來源與正式參照快照 view 驗收已通過。[教1-5驗收](teacher-prepared-degree/formal-acceptance-2026-10-07.json)。
- 51 個 profile 示例皆已讀取：47 個直接 XLSX，4 個 XLS 經隔離 LibreOffice 暫存轉檔後讀取；記錄原檔 SHA-256、sheet、尺寸、首六列指紋。轉檔僅為盤點 preview，不作 source-to-DB 證據。
- 標記 X／不用匯／待補及跨年度候選全部保留，不把目錄最後一次當核准版本。
- 原始明細「專兼任教師整合數據」「專兼任教師明細表」作依賴線索；一覽表教師資料不在本輪 scope。
- 表頭 preview 不是核准 normalization mapping；每張實作前必須重新鎖完整 header matrix、data row policy 與版本。

## 順序

| 順序 | 暫定表冊 | 來源 profiles | 狀態 |
| --- | --- | --- | --- |
| 1 | 教1-1.專任教師數-以「系(所)」統計 | 0（共用整合明細） | 114原件→隔離view 4,113組／31欄全對帳PASS；共源raw已正式參照快照重播；無獨立摘要原件及完整契約，衍生報表formal未驗；[證據](teacher-department/isolated-view-verification-2026-10-07.json) |
| 2 | 教1-2.專任教師數-以「校」統計 | 1 | 共用raw importer正式參照快照重播PASS；view 147校29欄僅ACTIVE與正式已發布資料不同；表冊驗收另依契約收尾 |
| 3 | 教1-3.專任教師數-以「校(編制內外)」統計 | 2 | derived正式契約1.0／13案＋全Python240 PASS／SQL25欄PASS；root PASS_WITH_DISCLOSED_LIMITS，formal NOT_RUN |
| 4 | 教1-4.專任教師數-以「校(編制內外、年齡組別)」統計 | 2 | 真RED21→GREEN／全Python261／SQL27欄及7relations PASS；root PASS_WITH_DISCLOSED_LIMITS，formal NOT_RUN |
| 5 | 教1-5.專任教師數-以「校(編制內外、學位別)」統計 | 2 | 114來源範圍驗收PASS：STAT 471×68、技職426×14、整合明細58,098列、正式參照view 777×27；ACTIVE保留未發布N；[契約](../../contracts/teacher-prepared-degree.contract.yaml)與[驗收](teacher-prepared-degree/formal-acceptance-2026-10-07.json) |
| 6 | 教4-1.專任教師每週授課時數-以「系(所)」統計 | 2 | 114 技專／高教第三次原件，目標 `SIRD_TEACHER_STATISTICS` 逐人明細：JSON mapping／Python 前處理 PASS，CLI 七階段 PASS，原件獨立 oracle→平面／JSON→本機隔離 SQL `IPWEB_TEACHER_CLASS_HOUR_20261008` 81,682 列逐欄 0 差異，重匯拒絕、SQL rollback／retry、key 切換拒絕 PASS；正式 schema 唯讀、參照用已驗快照，正式庫 0 寫入。最終版 22 案補救 RED→GREEN 完成，舊 table 測試已還原且因 Identity 裁定取代；九批歷史測試檔有五批演進，`historical_sequence_gap` 保留。第二 reviewer 核准限定範圍 closeout；scoped commit `96ae06e99`（未推送）（既有實作 `d7ff6400e`、揭露 `16b3baf1d`）。[契約](teacher-class-hour/contract-candidate.md)／[驗收](teacher-class-hour/acceptance-evidence.md) |
| 7 | 教5.日間學制生師比-以「校」統計 | 1 | 114 單表摘要 raw 匯入完成本機隔離驗收：147 校原件→平面／JSON／SQL 逐欄 0 差異；正式 schema 唯讀、參照用已驗快照；真 SQL 故障 rollback／重試與重匯拒絕均 PASS。完整 Unit 1355、架構 37 PASS；正式庫 0 寫入。112／113 與衍生 view 另案。[契約](teacher-student-ratio/contract-candidate.md)／[驗收](teacher-student-ratio/acceptance-record.json) |
| 8 | 教6.近3學年度專任教師數增減比率-以「校」統計 | 1 | 114 統計處單表 raw：前處理 147 列逐格 0 差異、CLI JSON／隔離 SQL 逐欄 0 差異、重匯拒絕與真 SQL 故障 rollback／retry PASS；主 agent commit 前審查通過，實作與證據 commit `fc506ef58`（未推送）。正式 schema／參照唯讀，正式庫 0 寫入；112／113、衍生 view、發布另案。[契約](teacher-growth-rate/contract-candidate.md)／[驗收](teacher-growth-rate/acceptance-record.json) |
| 9 | 教7.專任教師升等通過人數及其通過比率-以「校」統計 | 2 | 113 學年度／11410 第三次技專＋高教 raw 隔離驗收 PASS；312 原列→1,248 raw、預置資料部分重匯及真 SQL rollback／retry PASS，正式庫 0 寫入；衍生 view 另案；主 agent 終審通過，實作與證據 commit `4f652c25a`（未推送）；[驗收](teacher-promotion/acceptance-record.json) |
| 10 | 教8.專、兼任輔導人員數-以「校」統計 | 3 | 已核定 113 學年度／11410 第三次技專＋高教兩份單表 raw；前處理、CLI 與本機隔離 SQL 驗收 PASS：原件 1,034 列逐欄零差、重匯全忽略、部分既存補缺、真 SQL rollback／retry、無效列逐列拒絕。正式庫 0 寫入；Gate 4 正式庫重查登入 18456，完整 `sys.*` 原始快照缺失，限制詳[驗收](teacher-employment-counselor/acceptance-record.json)。主 agent 終審通過，實作與證據 commit `be828820d`（未推送）；衍生 view、其他年度及發布另案。 |
| 11 | 教9. 私立學校編制內專任教師平均支給數額與公立學校支給數額比較表-以「校」統計 | 2 | 114 學年度／11410 12-18 第二次人事室單表 raw，100 原列→400 筆，獨立原件 oracle 與隔離 SQL 首匯／全重匯忽略／部分補缺／真 rollback-retry PASS；正式 `sys.*` 快照已保存，Gate 4 正式唯讀重試 SQL 18456，跨快照學校逐列同一性不能確認。正式庫 0 寫入，主 agent Gate 4 終審通過，實作與證據 commit `ec059b1fa`（未推送）；112／113、衍生 view 與發布另案。[驗收](teacher-private-inside-salary/acceptance-record.json) |
| 12 | 教10. 編制外專任教師平均支給數額與公立學校支給數額比較表-以「校」統計 | 3 | 114 學年度技職 12/09＋高教 12/22 修訂整包 raw，267 原列→1,068 筆；Gate 1–5 主審通過，獨立原件 oracle、隔離 SQL 首匯／重匯／補缺／0007 新鍵／異常處理／真 rollback-retry／跨來源交易獨立 PASS。實作與證據 scoped commit `00ac443ff`（未推送）；正式庫 0 寫入。112／113、衍生 view、正式匯入與發布另案。[契約](teacher-nonregular-salary/contract-candidate.md)／[驗收](teacher-nonregular-salary/gate4-acceptance-record.md) |
| 13 | 教11.編制外專任教師數及其比率-以「校」統計 (112學年度起) | 3 | 114 技職單表＋高教主檔／修正檔 raw：447 原列→441 筆，1195 三列排除；原件／平面／CLI JSON／本機隔離 SQL 逐列對帳 PASS，重匯忽略、部分補缺、異值拒絕及真 rollback／retry PASS；正式庫唯讀、零寫入。實作與證據 scoped commit `af4c98267`（未推送）；112／113、衍生 view、正式匯入及發布另案。[契約](teacher-nonregular-count/contract-candidate.md)／[驗收](teacher-nonregular-count/gate4-acceptance-record.md) |
| 14 | 教12. 學校學術主管不符合聘任資格統計表-以「校」統計 | 3 | 114 技職／高教後續平面檔 raw：11＋12 原列→23 筆；原件／Python 平面／CLI JSON／本機隔離 SQL 逐列對帳 PASS；全重匯忽略、部分補缺、空與非空備註異值整批拒絕、真 SQL rollback／retry PASS。實作與證據 scoped commit `51a46c150`（未推送）；正式 schema／參照唯讀，正式庫 0 寫入；112／113、衍生 view、正式匯入及發布另案。[契約](teacher-unqualified-acad-director/contract-candidate.md)／[驗收](teacher-unqualified-acad-director/gate4-acceptance-record.md) |
| 15 | 教13.私立學校兼任教師鐘點費-以「校」統計 | 5 | 114 技職／高教後續平面檔 raw：198 原列→792 筆；原件／Python 平面／CLI JSON／本機隔離 SQL 逐列逐欄零差，全重匯忽略、部分補缺、異值與重鍵拒絕、真 SQL rollback／retry PASS。實作與證據 scoped commit `a76b7b2f1`（未推送）；正式 schema／參照僅 SELECT、正式庫零寫入；112／113、衍生 view、正式匯入及發布另案。[契約](teacher-part-time-hourly-fare/contract-candidate.md)／[驗收](teacher-part-time-hourly-fare/gate4-acceptance-record.md) |
| 16 | 教14.公立學校、政府機關(構)退休再任私立學校人數-以「校」統計 | 1 | 114 人事室核定獨立平面原件 raw：100 原列→300 筆；原件／Python 平面／CLI JSON／本機隔離 SQL 逐列逐欄零差，同值重匯保留既存 Y、部分補列、異值與六種來源錯誤整批拒絕、真 SQL rollback／retry PASS。實作與證據 scoped commit `28c2f45f9`（未推送）；1141208 整包公告僅版本對照；正式 schema／參照僅 SELECT、正式庫零寫入。112／113、衍生 view、正式匯入及發布另案。[契約](teacher-working-after-retirement/contract-candidate.md)／[驗收](teacher-working-after-retirement/gate4-isolated-replay-record.md) |
| 17 | 教15.兼任教師聘任情形-以「校」統計 | 1 | 114 人事室獨立平面檔 raw：147 原列→882 筆，原件／Python 平面／CLI JSON／本機隔離 SQL 逐鍵逐值零差；同值重匯保留既存 Y、部分補列、異值與來源錯誤整批拒絕、0007 舊鍵六筆衝突 CSV、真 SQL rollback／retry PASS。實作與證據 scoped commit `585755cff`（未推送）；正式 schema／149 校參照僅 SELECT，正式庫零寫入；正式 114 既存 0007 舊鍵六筆，使正式匯入整批拒絕，正式更正另案。112／113、衍生 view、正式匯入及發布未做。[契約](teacher-part-time-recruitment/contract-candidate.md)／[驗收](teacher-part-time-recruitment/gate4-isolated-acceptance.md) |
| 18 | 教16.兼任教師不予再聘理由-以「校」統計 | 1 | 114 人事室獨立平面檔 raw：147 原列→2,646 理由列；原件／Python 平面／CLI JSON／本機隔離 SQL 逐列逐欄零差，同值重匯保留既存 Y、部分補缺、異值與來源錯誤整批拒絕、0007 舊鍵 18 列衝突拒絕、真 SQL rollback／retry PASS。實作與證據 scoped commit `7c64b8c03`（未推送）；正式 schema／參照僅 SELECT、正式庫零寫入；正式 114 既存 0007 舊鍵，正式匯入須先另案更正。112／113、衍生 view、正式匯入及發布未驗。[契約](teacher-part-time-not-rehire-reasons/contract-candidate.md)／[驗收](teacher-part-time-not-rehire-reasons/gate4-isolated-acceptance-record.md) |
| 19 | 教17.私立學校調整學術研究加給情形-以「校」統計 | 2 | 11410 人事室獨立平面檔 raw：113 下／114 上各 100 列，200 原列→200 筆；原件／Python 平面／CLI JSON／本機隔離 SQL 逐列逐欄零差，正式 schema／期間及 100 個現行校鍵唯讀核對。既存 Y 同值重匯、部分補缺、三欄異值及舊鍵拒絕、來源／manifest 問題 CSV、真 SQL rollback／retry PASS。實作與證據 scoped commit `92c8b4b6f`（未推送）；正式庫零寫入。112／113 年來源、衍生 view、正式匯入與發布另案。[契約](teacher-academic-research-adjustment/contract-candidate.md)／[驗收](teacher-academic-research-adjustment/acceptance-record.json) |
| 20 | 教18.私立學校積欠教師薪資情形-以「校」統計 | 1 | 11410 人事室獨立平面檔 raw：100 原列→100 筆；原件／Python 平面／CLI JSON／本機隔離 SQL 逐列逐欄零差，同值重匯保留既存 Y、50 筆補列、五業務欄異值與 1036 舊鍵衝突整批拒絕、真 SQL rollback／retry PASS。問題 `.xlsx` 實讀與原件核對；實作與證據 scoped commit `4c27444cf`（未推送）；正式 schema／100 校參照僅 SELECT、正式庫零寫入。112／113、衍生 view、正式匯入與發布另案。[契約](teacher-private-university-back-pay/contract-candidate.md)／[驗收](teacher-private-university-back-pay/gate4-isolated-acceptance.md)／[交接](teacher-private-university-back-pay/handoff.md) |
| 21 | 教19.專任教師基本授課時數-以「校」統計 | 4 | 11410 技職司原始教19＋教育部第二次工作表2 raw：113 下／114 上，296 原列→1,184 四職級列；原件／Python 平面／CLI JSON／本機隔離 SQL 逐列逐欄 0 差，正式既存 1,176 列保留，`1148`／`1R04` 各新增四列、`0007` 舊鍵八列同值保留；重匯、完整群組補缺、異值／缺職級／雙鍵拒絕、真 SQL rollback／retry PASS。正式 schema／參照僅 SELECT、正式庫 0 寫入；實作與證據 scoped commit `d5a4605ff`（未推送）。112／113 年來源、11410 其他版本、衍生 view、正式匯入及發布另案；Gate4 計數覆寫史見驗收紀錄。[契約](teacher-basic-teach-hours/contract-candidate.md)／[隔離驗收](teacher-basic-teach-hours/gate4-isolated-replay-record.md)／[交接](teacher-basic-teach-hours/handoff.md) |
| 22 | 教20-1.專任教師實際授課時數大於規定職級之基本授課時數情形-以「系(所)」統計 | 4 | **114_UNICODE_ISOLATED_RAW_PASS_FORMAL_SCHEMA_PENDING**：兩核定11410來源25,953原列、四助教完整排除、56,804 raw；原件→共用Python→CLI JSON／Unicode隔離SQL逐值通過。既存56,792全欄保全＋72新增，第二輪0新增；舊鍵／異值／部分／雙鍵拒絕、真SQL rollback/retry通過。正式僅SELECT，正式varchar schema未變，完整view／正式匯入／發布另案。實作／證據本批一併提交，識別見git log。[契約](teacher-actual-more-than-basic-hours/contract-candidate.md)／[驗收](teacher-actual-more-than-basic-hours/gate4-unicode-acceptance-20261102.md)／[交接](teacher-actual-more-than-basic-hours/handoff.md) |
| 23 | 教20-2.專任教師實際授課時數大於規定職級之基本授課時數情形-以「校」統計 | 1（與教20-1 同本原件） | 依使用者決策跳過獨立匯入：共用教20-1 raw，校級 view 彙總；11210 原件 520 鍵四原因對同本系所聚合及正式 view 唯讀結果均零差，19 列／3 校名稱差異已記錄。衍生 view 完整驗收未做；教20-1的11410 Unicode raw隔離驗收已完成，仍不能代替本表完整view驗收。[共源決策](teacher-school-actual-more-than-basic-hours/shared-source-decision.md)／[唯讀證據](teacher-school-actual-more-than-basic-hours/gate1-readonly-evidence.json) |
| 24 | 教21-1.專任教師減授授課時數情形-以「系(所)」統計 | 4 | **114_UNICODE_ISOLATED_RAW_PASS_FORMAL_SCHEMA_PENDING**：11410 技職 4,208 與高教第二次 7,404 原列，八原因展開 92,896 raw；原件→平面→公開 CLI JSON→本機 `nvarchar(150)` 隔離 SQL 逐鍵逐值通過，同值／舊鍵／異值／rollback／retry 通過。正式庫僅 SELECT；正式 `varchar(150)`、既存 48 筆字形、兩個 view metadata 與正式匯入待另案處理。教21-2 共用此 raw 的校級 view，尚未驗收。[契約](teacher-reducing-teaching-hours/contract-candidate.md)／[隔離驗收](teacher-reducing-teaching-hours/gate4-unicode-acceptance.md)／[交接](teacher-reducing-teaching-hours/handoff.md) |

## 教1-1至教1-5的CLI實作關係

目前只有一個整合明細匯入指令 `teacher-stat-teacher-integration import`，寫入 `STAT_TEACHER_INTEGATION_STATISTICS`；沒有五個各自寫入的CLI指令。教1-2沿此匯入與既有校級view驗收；教1-3／1-4另有各自的報表契約、純oracle及隔離view驗收；教1-5的114統計處與技職來源及正式參照view已驗收；教1-1已完成114原件對既有系所級view的隔離逐欄核對，但尚無獨立報表契約或完整migration驗收。共用raw匯入不能替代各報表的逐表驗收。

## 第一張：教1-2 的來源邊界

114 統計處 `TO平台PART1_114學年公開指標資料_(教師類).xlsx`／`1-2` 為 155×73，前六列含標題、單位及四層維度表頭。不能直接套用舊單列表頭校級教師 importer。

唯讀核對 `plan-work/語法/第一階段.sql` 238–250 行：教1-1、1-2、1-3、1-4、1-5、教2、教3 共用 `STAT_TEACHER_INTEGATION_STATISTICS` 的啟用 SQL。`FrmStatTeacherIntegation.Execute` 實際寫同表，讀 `專兼任教師整合數據.xlsx` 的 17 欄 flat source；該來源實讀 58,099 列（含表頭），SHA 見 inventory。

已進一步找到 `OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_STATISTICS_REPORT_VIEW` 與 `StatUniversityRegularTeacherService` 消費端：110 年後以整合表 `REGULAR='Full'` 依校、年度、學期、ACTIVE 聚合，詳見 [first-slice-review.md](first-slice-review.md)。使用者已核准三項職級轉換納入本次新列 Rules；不更新歷史資料或 ACTIVE。教1-2 已對照 PART1 全68numeric欄及原view D5–D23，見 [隔離驗收摘要](teacher-integration/isolated-acceptance.json)。其他共源表冊仍需逐張契約與衍生報表驗證，不新增重複 raw importer。

## SOP 對齊與狀態限制

本分支的[共用 migration SOP](../../shared-workbook-normalization/migration-sop.md)已與 school 工作目錄對齊。共用整合教師來源已完成JSON mapping、共用Python前處理、CLI匯入及原始Excel獨立對帳；正式參照快照的重匯語意與舊模擬庫不同，依正式唯一索引拒絕重複並回滾。教1-5已依整合明細權威及限定的STAT比較投影驗收；其他表冊仍各自判定，不以共源匯入完成代替。

## 門檻

每張依[共用 migration SOP](../../shared-workbook-normalization/migration-sop.md)的契約、骨架與有效 RED、JSON mapping／共用 Python 前處理、實作與架構驗證、原件獨立對帳及資料驗收、交付關卡逐項判定。任何 business decision 未定不可自行選值；本次盤點不等同任何 CLI_DONE。
