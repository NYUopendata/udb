# 學1-1／學2-1 Draft 批次匯入補強（候選）

> 2026-10-13 狀態：CLI補強已依使用者要求撤回，歷史證據保留。本文以下為當時候選設計及執行歷史，不代表目前CLI能力。批次參數、identity補強、境外生學期與GRADE變更已一併復原；DB schema、批次、raw與event未回退。復原版恢復舊RPT_SEQ換算假設，目前暫停正式匯入，不能以本歷史SOP重跑。封存位置：`/home/cys/external/plan-work/匯入資料/11510/修正/統計處/CLI復原證據_20261013`。


依 2026-10-12 使用者已確認的批次設計與「開始，工具與 step 記錄 SOP」要求。
範圍為既有共用 CLI 的學1-1與學2-1批次寫入；不實作發布、不改 view、不調整既有 UK。

## Contract

- 既有命令增加可選 --batch-key，為正 bigint，僅 mssql 適用；未指定維持舊路徑。
- ImportRequest 增加可選 BatchKey；原 WritePlan 與 JSON artifact 不變。
- 指定批號時，允許學1-1純Normal或學2-1純Graduate／MinorGraduate／DoubleMajorGraduate；兩表冊不可混批，均ACTIVE=N、非空且業務鍵不重複。
- 批次內重複檢查沿用現有 UK 的業務欄位（去除每列新配發的 STAT_STUDENT_KEY），包含 DEPARTMENT_NAME；不能只用科系代碼合併不同名稱。
- 批次須已存在，Normal對應864、畢業生對應866，狀態Draft；原始表參照須符合實際共用raw。
- 每列期間須與 batch 年度／學期對應，任何錯誤拒絕整批。
- 鎖定批次直到交易完成，拒絕已有 raw 或 ImportCompleted 的批次，防止重複及並行重匯。
- raw 帶入 BATCH_KEY；SEQ_RPT 配號、raw 寫入、ImportCompleted（Draft → Draft）、batch 更新資訊同一交易。
- ImportCompleted 的操作者記錄為 ipweb-import，原因記錄實際匯入筆數。
- Create（Initial → Draft）由此次作業的參數化 SQL 建立，主表與事件同一交易。
- 資料驗證另留證據並追加 ValidationPassed；維持 Draft，不自動送審或核准。

## Test plan

先完成可執行失敗的案例，再填充實作。
1. 負數／零批號在配號與寫入前拒絕。
2. 未支援狀態、Normal與畢業生混批、非ACTIVE=N、空資料、同批業務鍵重複拒絕。
3. 有批號時 bulk 每列的 BATCH_KEY 正確；無批號維持原 schema。
4. 批次檢查失敗不配號、不 bulk、不提交；event 失敗不得 commit。
5. 既有 StatStudentStatistics 回歸測試。
6. SQL 交易演練涵蓋不存在、已公開、期間不符、重複批次；確保原資料與公開 view 不變。
7. 正式匯入後以新連線逐值對照預覽 artifact，核對筆數與批號；舊 batch 9 與公開 view 不變。

## Migration / rollback

屬 optional CLI 補強，程式可回退；新批次資料有追溯義務，不自行刪除。
新增 batch-key 模式依賴已建立的三表欄位。未指定時保持既有行為，避免影響其他表冊。
執行證據依使用者要求置於 external/plan-work/匯入資料/11510/修正/統計處/ 對應表冊資料夾。


## 2026-10-12 實測差異（待使用者仲裁）

正式 HEIP_114_PRODUCTION.STAT_STUDENT_STATISTICS.RPT_SEQ 的 is_identity=1。
既有主契約 persistence_correction_20261001 卻描述 nonidentity 與 key 換算。
本次沒有更改既有配號／SqlBulkCopy identity 行為；新批次 13 業務資料吻合、狀態 Draft。
主鍵驗證因上述差異中止，禁止自動標記 ValidationPassed。
已提供兩案：保留正式 IDENTITY 並修正契約／驗證；或先停在 Draft 另行檢討。

## 2026-10-12 使用者仲裁結果與 identity 修正

使用者明確確認：「RPT_SEQ不是減1, 是sql server的identity自動編號沒有錯」。
RPT_SEQ 由 SQL Server IDENTITY 產生；MSSQL bulk 不提供此欄位，不與 STAT_STUDENT_KEY 換算。
STAT_STUDENT_KEY 繼續由 SEQ_RPT 配發；JSON RptSeq 僅為既有 placeholder。
此為 two-way 程式局部修正，不修改 schema 或既有資料；共用的學2-1 persistence 同步適用。
測試案例改依此已確認契約：一般與超過 int 上限的 hex key 均原樣傳遞，bulk 不含 RPT_SEQ；保留批次、交易與欄位回歸。
批次 13 重驗完整業務資料、identity metadata、主鍵唯一性、批號、ACTIVE 及公開摘要後才追加 ValidationPassed；保留 ValidationFailed。
舊 ERD／測試庫若未帶 identity，不能當成正式等價 schema；本次不改造其他測試庫。
已閱讀 UDB CHARTER、PRINCIPLES、Implementation-principle；家目錄治理 runtime／核心政策與 state 缺失，未宣稱檢查通過。

## 仲裁後執行證據

identity-red.log：4 fail／15 pass；identity-green.log：32 pass（含 SQL rollback probe 3 項）。
identity重新驗證證據.json：批次 13 的 19,284 筆重驗通過，保留 ValidationFailed 後追加 ValidationPassed；仍 Draft／ACTIVE=N，原公開 batch 9 不變。
上述檔案均位於既定學1-1外部作業資料夾；未重新匯入、未發布、未 commit。

## 2026-10-12 學2-1補強候選（主agent已審閱）

依使用者開始剩餘表冊自動化之授權；候選scope/testplan已經主agent checkpoint審閱。
外部完整來源與補登設計：`/home/cys/external/plan-work/匯入資料/11510/修正/統計處/學2-1/補登預覽與實作計畫.md`。

- 學2-1純Graduate／MinorGraduate／DoubleMajorGraduate分支對應表冊866；Normal分支繼續864。混合Normal/Graduate或未知status拒絕。
- 兩分支均非空、ACTIVE=N、無同批業務鍵重複；依實際表冊驗證Draft、raw與期間，不以檔名推測scope。
- 本次學2-1來源113/2、51,636列；不是114/1。學2-2僅衍生輸出，不建獨立raw批次。
- 新增graduate成功與mixed拒絕RED案例，並以SQL rollback覆蓋866/113/2成功及864/867/錯期/已公開/占用拒絕、event失敗回滾。所有Normal回歸繼續通過。
- Identity、原事件與發布限制維持；ImportCompleted原因改描述unpublished rows，避免把Graduate誤標為Normal。
- 屬two-way局部補強；暫不改UK、控制表schema或view。

## 學2-1執行證據

RED1 fail/11 pass；31單元回歸、3學2-1 SQL rollback、3學1-1 SQL回歸通過。來源113/2，8,606列→51,636候選逐值核對通過；基準補登35～43共447,956筆；修正batch54／51,636筆已新連線驗證並追加ValidationPassed，仍Draft/ACTIVE=N。舊raw及三公開view摘要不變。證據位於既定學2-1資料夾的修正匯入進度.md與修正匯入執行證據.json；主agent各checkpoint已審閱，未commit、未發布、未改view。
