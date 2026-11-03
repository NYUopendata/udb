# 教19 來源唯讀盤點（Gate 1，未核定）

日期：2026-10-13。**Gate 1 盤點完成；來源與業務決策見[決策紀錄](decision-record.md)，正式規則見[鎖定契約](contract-candidate.md)。**範圍是 `refactor/teacher` 的教19，不含教20、教21。所有來源位於 `/home/cys/external/plan-work/匯入資料/`，下列路徑均相對於此目錄；原件未修改。盤點以 `openpyxl` 讀 `.xlsx`，`.xls` 由 LibreOffice 轉入 `/tmp/teacher19-gate1-xls/` 後唯讀檢視；`.xls` 的值比對屬轉檔預覽，正式逐原件驗收仍待 Gate 4。

## 11410 來源候選

| 來源／工作表 | 原件 SHA-256 | 業務列與期間 | 四職級數值 |
| --- | --- | --- | --- |
| `11410/資訊公開/教育部/技職司/原始資料/(1階)教19~教21(技職悅音)-回填.xlsx`／`教19` | `5376ca612cad4c5a2ae0aad86fccfc9c683303c152f2dfffbd4fb90d9e23b1ec` | 第 6–152 列 147 筆；113 下 74、114 上 73；第 1–5 列為標題、雙層表頭及期間提示，第 153–163 列非資料 | 教授／副教授／助理教授／講師合計 1246／1399／1503／1659，皆整數，無空值 |
| `11410/資訊公開/教育部/技職司/教19.專任教師基本授課時數.xlsx`／`工作表1` | `eb6141821d996daf86a71b727851bffa9b8c19a824d4138015014f1318f155f2` | 第 2–148 列 147 筆；113 下 74、114 上 73 | 原始表第 6–152 列與平面表第 2–148 列按順序十欄逐格相同；無空值，無重複期間／校碼鍵 |
| `11410/資訊公開/教育部/第一次/教19.專任教師基本授課時數-以「校」統計.xlsx`／`工作表1` | `08099de43bc018edb9df19275f5e73406e7f7ceb3e5148a12467fb870266ce2e` | 第 2–150 列 149 筆；113/2 75、114/1 74 | 合計 1195／1335／1365／1495；8 筆含 `.5`；四欄無空值 |
| `11410/資訊公開/教育部/第二次/教19.專任教師基本授課時數-以「校」統計.xlsx`／`工作表2` | `f576f80fad35e4fad230f3ac283d4db82276486315d582807df0307b3fe80539` | 同上 | 同上；與第一次 148 個共同期間／校碼鍵的校名和四職級值均相同 |
| `11410/資訊公開/高教/第一次/114【校庫】教職類.xls`／`教10(下上)` | `fe62571eed7c31d278214bab0e5bc7aff6631dbdc16699b6ef0e639197f1aefb` | 第 4–152 列 149 筆；113/2 75、114/1 74 | 轉檔預覽三版逐鍵逐值相同；四欄無空值，8 筆含 `.5` |
| `11410/資訊公開/高教/第二次/114【校庫】教職類.xls`／`教10(下上)` | `f76fe679e4c6a0e9716abc0a6bbc7b38380b849c5972f7dbbcf05e3a83c735e2` | 同上 | 同上 |
| `11410/資訊公開/高教/第三次/114【校庫】教職類.xls`／`教10(下上)` | `2e29dc732ae903d5cce1d2cca4d2a803c6a71a95ba6ddc607734e31ed9453dad` | 同上 | 同上 |

教育部第一次與第二次的唯一期間／校碼鍵差異在原件第 65 列、`113/2`「馬偕學校財團法人馬偕醫學院」：第一次 `1195`，第二次 `1085`；四時數都是 `8/9/9/10`。高教校庫三版為 `1195`，因此與教育部第二次在此鍵不同；其餘 148 個共同鍵的校名和四時數相同。不能把教11 的個別校碼排除裁定套用到教19。

技職司 147 筆與教育部 149 筆使用不同校群；按期間與校碼比對沒有共同鍵，不可用兩方筆數或合計互相替代。技職司 `下/上` 和教育部／校庫 `2/1` 表示方式不同；舊 `Period.Transfer` 將 `下→2`、`上→1`，轉換是否作為本次 CLI 業務規則仍待契約核定。平面來源有十欄（另有設立別、學校類別），教育部與校庫八欄；校庫另有標題與雙層表頭。

## 舊行為與目標線索

舊公開入口 `ImportExcel/AgentMain.cs` 的 `button5_Click_2` 經 `Procedure.OpenData.Teacher.Moe.RegularTeacherTeachingHours` 到 `FrmRegularTeacherTeachingHours`。命令讀學年度、學期、學校代碼、聘書職級欄及教授／副教授／助理教授／講師四值；handler 查期間與學校，拆成四筆 `class/hours`，以 `ExecuteSqlBulkInsert` 寫 `dbo.sird_regular_teacher_teaching_hours`。查不到學校時舊 form 直接 `continue`；`decimal.Parse` 處理四值。這是既有行為描述，不構成新 CLI 可靜默丟列的核准。

`Docs/ERD/HEIP_114_PRODUCTION/tables/sird_regular_teacher_teaching_hours.md` 是 2026-02-12 靜態快照：`rpt_seq int` PK、`serial_number int`、`period_key/data_source/university_key varchar(12)`、`class varchar(30)`、`hours decimal(10,2)`、`active varchar(1)`、`trx_date varchar(19)`、`trx_user varchar(12)`、`trx_user_serial_key int`，均 `NOT NULL`。該快照未標 identity、自然鍵唯一約束、FK 或 default；2026-10-13 的正式庫唯讀查核如下。舊 view `OPENDATA_T_SIRD_UNIVERSITY_BASIC_TEACH_HOURS_REPORT_VIEW` 以 `period_key`、學校參照連接並依職級加總到四欄；衍生 view 驗收不在候選 raw 匯入內。

## 正式庫唯讀查核（2026-10-13 00:55 UTC）

從 `ImportExcel/App.config` 的 `HEIP_Conn` 於單次 Python 程序取連線參數，憑證未寫入文件或輸出；連線成功，`SELECT DB_NAME()` 回傳 `HEIP_114_PRODUCTION`。只執行 `SELECT`／`sys.*` 查詢，結束時 rollback 與關閉連線；正式資料寫入零。以下是當時快照，不作重匯核准。

可核查的[唯讀查核程式](oracle/gate1_formal_readonly.py)及[去識別聚合結果](formal-readonly-evidence.json)只含來源 SHA、schema／索引、期間、來源／職級聚合、差異校碼及布林值；不含連線字串、密碼或逐校時數。重跑命令（在 worktree 根目錄）為 `python3 src/cli/docs/teacher/report-migration/teacher-basic-teach-hours/oracle/gate1_formal_readonly.py > src/cli/docs/teacher/report-migration/teacher-basic-teach-hours/formal-readonly-evidence.json`。程式對 `sys.columns/sys.types`、`sys.indexes/sys.index_columns`、約束、`SYS_RPT_MST`、目標 raw 表聯結學校參照及 `sys.sql_modules` 執行唯讀查詢；精確 SQL 與參數見程式。2026-10-13 00:57 UTC 結果 JSON SHA-256 為 `aa67eff2e5cc6ed1484634fdf83a35d95a7e9a4a7cc4b63e1e8fc5fc928a3957`。

- `dbo.sird_regular_teacher_teaching_hours` 11 欄均 `NOT NULL`，`rpt_seq int IDENTITY` 為 clustered PK；唯一索引 `uk_sird_regular_teacher_teaching_hours` 依序為 `(serial_number, period_key, data_source, university_key, class)`。`hours decimal(10,2)`，無 default、FK 或 check constraint；字串欄 collation 為 `Chinese_Taiwan_Stroke_CI_AS`。
- `SYS_RPT_MST` 中 `113/2` 與 `114/1` 各有唯一一筆，當時鍵分別是 `00001F02B421`、`00002090C5F2`；CLI 應查詢而非硬編快照鍵。
- 教19 正式既存這兩期共 1,176 raw 列：`MOE` 592（每期 74 校×4 職級）、`TVEDB` 584（每期 73 校×4 職級），全部 `ACTIVE=Y`、`serial_number=1`。職級為 `Prof`、`Associate Prof`、`Assistant Prof`、`Lecturer`，各職級總數 294；沒有 `Instructor`。每個已存在的來源／期間／校鍵都有四職級，沒有不完整組。
- 與 11410 原件按期間、校碼、四時數比對：教育部**第二次** 149 校期列對正式 `MOE` 148 校期組，148 個共同組四值全同；唯來源 `113/2` 校碼 `1R04` 缺於正式。教育部第一次因 `1195/1085` 差異，僅 147 共同組全同，來源另有 `1195`、`1R04`，正式另有 `1085`。技職平面 147 校期列對正式 `TVEDB` 146 組，146 共同組四值全同；來源 `113/下` 校碼 `1148` 缺於正式。這些缺列的原因與應否匯入**未裁定**，不得因正式既存較少便自動略過來源列。
- 正式 `SYS_B_UNIVERSITY` 的候選來源校碼均有唯一 `ACTIVE=Y, IS_OLD=N` 參照，包含 `1195`、`1085`、`1R04`、`1148`；這四碼在查核時各有不同現行校鍵。正式 `MOE` 的 `0007` 在兩期各四列使用 `IS_OLD=Y` 舊校鍵，合計 8 列；其餘既存列所連參照為現行鍵。此舊鍵會影響以現行校鍵重匯的衝突判定，不能僅以唯一索引無衝突便新增另一組。
- 教育部第一次及第二次的 `0007` 原件第 8、83 列四值均為 `8/9/9/10`；正式兩期舊鍵各四列按職級逐值相同。這只證實當前快照為同值，沒有授權改鍵或增列。
- 舊 `ImportExcel/OpenDataInputModel/Shared/ContractRank.cs` 將「講師」轉成 `Instructor`，但正式既存 294 筆講師類別是 `Lecturer`；正式 view 定義的條件亦是 `class = 'Lecturer'`（唯讀定義 SHA-256 `516eac7cceea9da402d8fe6bbbd82aa68d61b8903e6ac179080b18feede23082`）。若照舊 handler 寫 `Instructor`，現行 view 的講師合計不會納入那些列。raw 職級映射與衍生 view 相容性必須在契約明定；目前 view 結果本身未驗收。

## 已裁定的原待決事項

1. 只核定 `11410` 包的技職司原始多層表和教育部第二次平面表；11210／11310、技職平面、教育部第一次和校庫三版不作本輪匯入。
2. 教育部第二次馬偕醫學院 `113/2` 用原件 `1085`；`1195` 僅作版本差異記錄，不替換原值。
3. `data_source` 對技職司為 `TVEDB`、教育部第二次為 `MOE`；真空白、非數、超 `decimal(10,2)` 或超兩位小數整批拒絕，不填零或捨入。
4. `MOE` 缺 `1R04`、`TVEDB` 缺 `1148`，來源列保留並在隔離驗收列為待新增；`0007` 同值舊鍵保留，異常整批拒絕。
5. 新 raw 講師類別採正式既存與 view 的 `Lecturer`。

## 同值舊鍵重匯政策（已核定，待隔離驗收）

針對來源 `0007`：在單一寫入交易內，以學校代碼查現行與舊 `UNIVERSITY_KEY`，按來源、期間及四職級列出兩種鍵的既存。若只有舊鍵且四職級完整、四時數全同，將四列視為同值既存並忽略，保留原 `ACTIVE`、稽核欄、identity 與舊鍵，回報 `legacy_key_same_value_ignored=4`；不得用現行鍵另增四列。若任一值不同、缺一職級、兩鍵皆有列或有多組舊鍵，整批拒絕並附來源原列、舊／現行鍵及衝突摘要；修正校鍵須另案核定。此規則仍待隔離 SQL 驗證，不得外推為對所有舊校鍵的通用政策。

Gate 2、Python mapping、CLI、隔離 SQL、正式庫寫入均未執行。
