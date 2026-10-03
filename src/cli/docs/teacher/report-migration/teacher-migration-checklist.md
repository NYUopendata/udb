# 教職類 migration 盤點與順序

本看板為教職類工作分支的進度入口。機器可讀資料：[inventory.json](inventory.json)。
來源為統一 registry 的 exact category `教職類`；23 個暫定表冊身分、51 個提供單位／來源 profile，不是 51 張獨立表冊。業務身分及 source binding 仍為 provisional／candidate。

## 範圍及狀態

- 盤點基線的 23 項均無既有新 .NET CLI target 引用；教1-2完成實作及隔離雙輪／rollback／retry，本地commit `3c7c305ffa`；教1-3完成衍生契約與SQL全25欄驗收，本地commit `43f889baf4`，兩張皆root最終PASS_WITH_DISCLOSED_LIMITS。其餘21項仍待各自SOP，下一張教1-4。正式 reference 未連線，不把隔離驗收等同正式驗收。
- 51 個 profile 示例皆已讀取：47 個直接 XLSX，4 個 XLS 經隔離 LibreOffice 暫存轉檔後讀取；記錄原檔 SHA-256、sheet、尺寸、首六列指紋。轉檔僅為盤點 preview，不作 source-to-DB 證據。
- 標記 X／不用匯／待補及跨年度候選全部保留，不把目錄最後一次當核准版本。
- 原始明細「專兼任教師整合數據」「專兼任教師明細表」作依賴線索；一覽表教師資料不在本輪 scope。
- 表頭 preview 不是核准 normalization mapping；每張實作前必須重新鎖完整 header matrix、data row policy 與版本。

## 順序

| 順序 | 暫定表冊 | 來源 profiles | 狀態 |
| --- | --- | --- | --- |
| 1 | 教1-2.專任教師數-以「校」統計 | 1 | CLI_DONE（隔離）／3c7c305ffa／formal未驗 |
| 2 | 教1-3.專任教師數-以「校(編制內外)」統計 | 2 | derived正式契約1.0／13案＋全Python240 PASS／SQL25欄PASS；root PASS_WITH_DISCLOSED_LIMITS，formal NOT_RUN |
| 3 | 教1-4.專任教師數-以「校(編制內外、年齡組別)」統計 | 2 | 真RED21→GREEN／全Python261／SQL27欄及7relations PASS；root PASS_WITH_DISCLOSED_LIMITS，formal NOT_RUN |
| 4 | 教1-5.專任教師數-以「校(編制內外、學位別)」統計 | 2 | 待契約／來源版本核定 |
| 5 | 教4-1.專任教師每週授課時數-以「系(所)」統計 | 2 | 待契約／來源版本核定 |
| 6 | 教5.日間學制生師比-以「校」統計 | 1 | 待契約／來源版本核定 |
| 7 | 教6.近3學年度專任教師數增減比率-以「校」統計 | 1 | 待契約／來源版本核定 |
| 8 | 教7.專任教師升等通過人數及其通過比率-以「校」統計 | 2 | 待契約／來源版本核定 |
| 9 | 教8.專、兼任輔導人員數-以「校」統計 | 3 | 待契約／來源版本核定 |
| 10 | 教9. 私立學校編制內專任教師平均支給數額與公立學校支給數額比較表-以「校」統計 | 2 | 待契約／來源版本核定 |
| 11 | 教10. 編制外專任教師平均支給數額與公立學校支給數額比較表-以「校」統計 | 3 | 待契約／來源版本核定 |
| 12 | 教11.編制外專任教師數及其比率-以「校」統計 (112學年度起) | 3 | 待契約／來源版本核定 |
| 13 | 教12. 學校學術主管不符合聘任資格統計表-以「校」統計 | 3 | 待契約／來源版本核定 |
| 14 | 教13.私立學校兼任教師鐘點費-以「校」統計 | 5 | 待契約／來源版本核定 |
| 15 | 教14.公立學校、政府機關(構)退休再任私立學校人數-以「校」統計 | 1 | 待契約／來源版本核定 |
| 16 | 教15.兼任教師聘任情形-以「校」統計 | 1 | 待契約／來源版本核定 |
| 17 | 教16.兼任教師不予再聘理由-以「校」統計 | 1 | 待契約／來源版本核定 |
| 18 | 教17.私立學校調整學術研究加給情形-以「校」統計 | 2 | 待契約／來源版本核定 |
| 19 | 教18.私立學校積欠教師薪資情形-以「校」統計 | 1 | 待契約／來源版本核定 |
| 20 | 教19.專任教師基本授課時數-以「校」統計 | 4 | 待契約／來源版本核定 |
| 21 | 教20-1.專任教師實際授課時數大於規定職級之基本授課時數情形-以「系(所)」統計 | 4 | 待契約／來源版本核定 |
| 22 | 教20-2.專任教師實際授課時數大於規定職級之基本授課時數情形-以「校」統計 | 1 | 待契約／來源版本核定 |
| 23 | 教21-1.專任教師減授授課時數情形-以「系(所)」統計 | 4 | 待契約／來源版本核定 |

## 第一張：教1-2 的來源邊界

114 統計處 `TO平台PART1_114學年公開指標資料_(教師類).xlsx`／`1-2` 為 155×73，前六列含標題、單位及四層維度表頭。不能直接套用舊單列表頭校級教師 importer。

唯讀核對 `plan-work/語法/第一階段.sql` 238–250 行：教1-1、1-2、1-3、1-4、1-5、教2、教3 共用 `STAT_TEACHER_INTEGATION_STATISTICS` 的啟用 SQL。`FrmStatTeacherIntegation.Execute` 實際寫同表，讀 `專兼任教師整合數據.xlsx` 的 17 欄 flat source；該來源實讀 58,099 列（含表頭），SHA 見 inventory。

已進一步找到 `OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_STATISTICS_REPORT_VIEW` 與 `StatUniversityRegularTeacherService` 消費端：110 年後以整合表 `REGULAR='Full'` 依校、年度、學期、ACTIVE 聚合，詳見 [first-slice-review.md](first-slice-review.md)。使用者已核准三項職級轉換納入本次新列 Rules；不更新歷史資料或 ACTIVE。教1-2 已對照 PART1 全68numeric欄及原view D5–D23，見 [隔離驗收摘要](teacher-integration/isolated-acceptance.json)。其他共源表冊仍需逐張契約與衍生報表驗證，不新增重複 raw importer。

## SOP 版本限制

本分支含 SOP 1.19.0；本批已完整對照會計工作目錄的 1.20.0。差異為 identity 規則：若 DB 欄位為 IDENTITY 且 bulk 未 KeepIdentity，由 DB 產生，不得從 SYS_SEQ 業務 key 反算；兩輪／回滾分別驗 business sequence 與 identity，identity 缺號不判資料回滾失敗。ERD 未列 identity 時標 metadata 未核實，不臆定實庫非 identity。

## 門檻

每張依序：reverse／failure baseline → contract + narrative + root cause matrix → QA review → red → fill → Roslyn conformance → green → schema + dependency inventory + bootstrap → source／JSON／隔離 MSSQL 雙輪與 rollback → 獨立 review → scoped commit → worklog／handoff。任何 business decision 未定不可自行選值；本次盤點不等同任何 CLI_DONE。
