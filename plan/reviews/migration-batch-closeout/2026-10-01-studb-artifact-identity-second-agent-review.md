# STUDB 休／退學 artifact identity 獨立 closeout review

日期：2026-10-01。範圍：兩份 JSON artifact schema 修正、兩份 contract 0.2.0、serialized identity regression、兩份來源驗收 oracle 的 schema／lexical reader guards，以及本批重播證據。只 review，不改 production。

**Final verdict：PASS。無阻擋 findings。**

兩個 JsonPersistence 的 runtime diff 僅把誤用住宿的 schema 改為各自 `ipweb.student.studb-suspension-status.persistence-artifact.v1`／`ipweb.student.studb-dropout-status.persistence-artifact.v1`，與 contract 明載值相符。序列化內容與 type、stage roles、lookup、MSSQL transaction／數值均沒有改動；沒有新增業務 helper 或自行編排。

QA contract review 已先批准；兩案實際 serialized artifact identity 測試成功編譯後，在原住宿 schema 的 exact string assertion 有效 red，填充後 green。兩份完整驗收 oracle 也新增 exact artifact.schema assertion，避免只驗 write-plan 數值而忽略 artifact 身份。

後續 scope 補充僅針對兩 oracle 的 source-preservation 守則：workbook reader 移除 `str(v).strip()`，保留 lexical whitespace。兩個真實 workbook reader regression 先各自因空白被消除而 red，再 green，觀察到 ` 0012 `／` 20 ` 原樣。這符合既有 raw→normalized data 不變契約；legacy numeric parsing／reference key trimming 仍在其原本位置，沒有新增數值政策。reviewer 獨立跑 STUDB oracle 14 tests（休4、退6、在4）全 PASS。

實讀本批 JSON replay facts 與實際 artifact：休學631／退學633筆，schema 分別正確，hasDatabaseSideEffects=false；休學 DB／SEQ before=after=1262、退學 before=after=1266。兩份完整 oracle 重驗 raw→normalized、source→JSON→DB17欄、八數值桶、sequence／既有 failed-Bulk rollback 均 PASS；facts provenance hashes 與目前 evidence 實檔相符。沒有重做 MSSQL INSERT 混入額外批次。

兩份 fresh Roslyn 各九 checks PASS，source SHA 對目前檔案均有效；完整 CLI708（Unit455＋Integration46＋Functional187＋Architecture11＋Analyzer9）、Python84、build0 warnings／errors 的 logs 已核對。不能由此宣稱 legacy Linux 全 solution 或 remote CI 通過。

剩餘風險：兩批 HEIP reference 仍是使用者授權 simulated fixtures，正式 reference acceptance 保持 NOT_RUN。正式建置 SQL 到位後仍需新 DB／container、同份 source 與 actual reference snapshot keys 重播，不直接改現有資料 key。本批 PASS 不將模擬參照驗收升格正式驗收。
