# 校4 離線資料驗收計畫

root於2026-10-05核准：新container `udb-acceptance-school4-20261005`、database `IPWEB_SCHOOL4_20261005`、loopback `127.0.0.1:14370`。14370經ss確認未使用，既有school2/3已停止但保留，不碰其他container。只使用本機既有MSSQL2022 image，不下載、不連正式庫。

唯讀產生SQL包 `/tmp/udb-school4-evidence/bootstrap-reviewed`；manifest與scope定義四個原件、實際period及synthetic refs。runner僅apply00/01/02/03/90，不apply04、不reset、不重用庫。

目標17欄依歷史ERD，明示RPT_SEQ IDENTITY(101,3)與所有VARCHAR CP950 Chinese_Taiwan_Stroke_CI_AS overlay；複合PK(RPT_SEQ,LECTURE_INFO_KEY)。參照SYS_B_UNIVERSITY及OPENDATA_B_SBRD_UNIVERSITY_MTL來自143個來源代碼合成，不是真實狀態。另synthetic SBRD_UNIVERSITY_MTL供legacy名稱診斷。projection STATE以NVARCHAR25合成overlay覆蓋完整.NET whitespace query驗證，不能視為正式snapshot。

參照分支固定選前五來源代碼作noncurrent、old、inactive、missing projection、trimCurrent。另非来源ABC1使用Unicode whitespace+current，驗證ABC1接受、abc1／全形／尾空白拒絕，保留原join collation。名稱reference含Current尾空白、Reg尾空白、小寫reg拒絕，另CaseName正常返回。schema/reference before/after保留完整快照。

先確認DDL、identity、PK、collation，再插1筆既存sentinel。原件byte-copy與manifest保持唯讀。四profiles分別JSON預覽，原件獨立XML oracle推導accepted rows（不直接假設原始列數等於target）。JSON與SQL全17欄、三count合計、clock window、keys、identity均比較。連續兩輪不reset；每profile各自施CHECK真SQL bulk failure，證實完整既存資料及SEQ回滾、identity消耗，再解除本次constraint後retry。最後reference/schema/PK/identity定義不變、原件/normalized hashes不變；不宣稱正式資料發布。

使用 `/tmp/udb-school12-relocate-venv/bin/python src/cli/tools/acceptance/school_moe_lecture_info_acceptance.py replay ...` 單一runner順序執行，各step完整process argv/exit/stdout/stderr與資料snapshot保留，提供root獨立重算。
