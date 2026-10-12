# 教15 Gate 1 來源與目標盤點

狀態：2026-10-12 唯讀盤點，**業務裁定完成、契約鎖定**；尚未執行前處理、RED 或匯入。Worktree `/home/cys/core/projects/udb-teacher`、分支 `refactor/teacher`、盤點起點 `d5fbe7f8a`，起點 worktree 乾淨。原始 Excel 唯讀；正式 `HEIP_114_PRODUCTION` 僅執行 `SELECT`，零寫入。可重現的[唯讀查核程式](oracle/gate1_readonly.py)與[結果](gate1-readonly-summary.json)保存欄位、索引、參照及逐值統計，不含資料庫憑證。

2026-10-12 於 HEAD `e88a4a11b` 重跑同一唯讀查核，來源 SHA、正式 schema、147 校參照與正式 882 筆對帳的完整 JSON 與盤點快照相同。教16 已在此 worktree 提交，其[校鍵決策](../teacher-part-time-not-rehire-reasons/decision-record.md)是教16 本表的核定事項，不能替代教15 裁定。

## 來源版本

[進度清單](../inventory.json)列教15 為 `INVENTORY_PENDING_CONTRACT`，有 112、113、114 年共七個候選工作表，114 平面檔的 profile 仍為 `CANDIDATE_NOT_APPROVED`。112 平面檔還有「總計」欄；113 有後續修正與彙整版本。以下只盤點 114 的兩份候選，未擅自擴大年度。

| 114 候選 | 工作表及資料列 | SHA-256 | 觀察 |
| --- | --- | --- | --- |
| `11410/資訊公開/教育部/人事室/教15.兼任教師聘任情形.xlsx` | `工作表1`，148×11；第 1 列表頭、第 2–148 列 147 校 | `494c45288f94d18e919ddc801a873b5cb84a4be489531276b4ede23b65a5603c` | 一列一校，六個明細計數欄 |
| `11410/資訊公開/教育部/人事室/1141208---提供高教司及校庫---公開教9、14、15、16、17、18計6表冊.xlsx` | `114-教15`，175×17；第 1–4 列標題／多層表頭、第 5–151 列 147 校、第 152–175 列統計說明 | `202417b6e6dde8fedc0d45e6697d5d8685e8d11a413c7d77ab00e91fc8914eef` | 六明細之外另有不予再聘、再聘、新聘及聘任總數的三類小計 |

兩份候選按學校代碼比對，兩邊各 147 個不重複校碼、無缺校或多校；六個明細欄的 **147×6＝882 格逐值零差**。平面檔六欄無空白、非整數或負數，計數範圍 0–1041，均在 SQL `int` 範圍內。公告各列四組小計及 `D=B+C` 均一致，小計範圍 0–1514。平面檔的六欄依序為「具本職不予再聘」「未具本職不予再聘」「具本職再聘」「未具本職再聘」「具本職新聘」「未具本職新聘」；公告對應第 7、8、10、11、13、14 欄（1-based）。使用者核定平面檔為原件，公告的小計與說明僅供版本對照。

## 舊程式實際路徑

`ImportExcel/AgentMain.cs` 的教15 `button9_Click_1` 呼叫 `Procedure.OpenData.Teacher.Moe.PartTimeTeacherRecruitment` → `PartTimeTeacherRecruitmentProcessor` → `FrmPartTimeTeacherRecruitment` → `SirdPartTimeTeacherRecruitment` 的 `CreatePartTimeTeacherRecruitmentCommandHandler`、`Situation`、`BatchInsertPartTimeTeacherRecruitmentCommandHandler`。每校六欄展開六筆，`situation` 為 `fired`／`rehired`／`new`，`major_job` 為 `Y`／`N`；`serial_number=1`、新列 `ACTIVE=N`，`data_source` 由檔名推測，未命中則預設 `MOE`。舊 `Count.FromString` 用 `int.TryParse`，無效數值會成為 0；該路徑未呼叫 `Count.Validate()`。未見既存同值忽略或來源重列判定，直接 bulk insert。

名稱相近的 `AgentMain` `button149_Click` 指向另一條 `MoePartTimeTeacherEmploymentSituation`，目標表為 `MOE_PART_TIME_TEACHER_EMPLOYMENT_SITUATION`，有學期、前期及不再續聘理由等不同欄位；這不是教15 `button9_Click_1` 的執行路徑。

舊 `UniversityInfo.FromString` 使用 `UniversityQueryService.Find(id, false)`。`Find(false)` 對同校碼取清單首筆；清單 SQL 只按 `UNIVERSITY_ID` 排序，對同碼多鍵未建立可依賴的選擇規則。舊 DataTable 寫 `TRX_USER_KEY`，正式目標欄名實為 `trx_user`，新 CLI 應依正式 schema 做明確欄位對應。

## 正式庫唯讀事實

`dbo.sird_part_time_teacher_recruitment` 有 12 個 NOT NULL 欄，`rpt_seq int identity` 為 PK；唯一鍵為 `(serial_number, year, data_source, university_key, situation, major_job)`，無 default 或 FK。`count int`、`year int`，`trx_user varchar(12)`。正式 114 年有 **882 筆**，`MOE`、`ACTIVE=Y`、`serial_number=1` 各 882 筆；147 校×六組，業務鍵不重複。按校碼連接參照後，與平面原件六欄 **882 筆計數零差**；此對照不代表新 CLI 已匯入。

校碼 `0007` 是參照例外：來源校名為「國立陽明交通大學」。`SYS_B_UNIVERSITY` 同碼同名有兩個 `ACTIVE=Y` 的鍵：現行 `UNIVERSITY_KEY=00001820B2E6`、`IS_OLD=N`；舊鍵 `0000000A4983`、`IS_OLD=Y`，兩者 `UNIVERSITY_SERIAL_KEY=1`。正式教15 114 的六筆都使用舊鍵 `0000000A4983`，計數仍與來源相符。若重匯改用現行鍵，資料庫唯一鍵不會擋下這六筆新業務鍵，會造成同校碼雙鍵資料。因此參照鍵處理必須在實作前裁定並納入隔離驗收；不可只以校碼計數零差掩蓋這個差異。

對全部 147 個來源校碼做正式參照唯讀查詢，每碼恰有一筆 `ACTIVE=Y` 且 `IS_OLD=N` 的現行參照，無缺漏或多個現行鍵；其他 146 校亦均符合。此結果不能消除 `0007` 正式既存六筆使用舊鍵的重匯衝突。

## 核定結果

四項使用者裁定見[決策紀錄](decision-record.md)，完整行為見[鎖定契約](contract-candidate.md)。特別是 `0007` **使用現行鍵**，舊鍵既存整批拒絕並匯出衝突清單；正式更正另案。正式庫仍僅 SELECT。
