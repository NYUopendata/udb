# STUDB 休／退學 artifact identity Contract／QA review

日期：2026-10-01。只審查本批 contract、QA 與既有錯誤原因，不修改 runtime。

**結論：PASS，可進入修正。** 無需新增架構、helper 或 persistence 流程。

兩個 JsonPersistence 原本輸出住宿的 schema 字串，與休／退學的 table、write plan 不符。兩份 contract 0.2.0 明載各自 `ipweb.student.studb-suspension-status.persistence-artifact.v1`／`ipweb.student.studb-dropout-status.persistence-artifact.v1`，變更目的與範圍清楚；source＋simulated reference PASS 與正式 reference NOT_RUN 分列，沒有將歷史模擬驗收升格正式驗收。

`StudbArtifactIdentityTests` 直接執行兩個 JSON persistence、讀取真正 serialized artifact 並比對 exact schema、hasDatabaseSideEffects=false；此測試觀察公開 artifact 行為，能辨識兩份原本的複製錯誤。`/tmp/studb-artifact-red.log` 已確認成功編譯後兩案皆在 schema Assert.Equal 失敗，actual 均為住宿字串，屬有效 red。

填充限兩 schema 字串；兩份來源獨立 oracle 加 exact artifact.schema assertion，單獨重播原始來源 JSON 並核對完整 write-plan rows 與 DB／SEQ 無變動，再重跑既有兩個完整 DB oracle。fresh Roslyn、full CLI／Python／build 必須在改動後完成，最後另做 closeout review；本 PASS 不代表這些驗收已執行。

既有七 roles、lookup、型別转换、MSSQL schema／計算／transaction 不在本批變更範圍。oracle 原有 strip 行為亦不於此批修改；不能因本次 identity review 宣稱其 lexical guard 已補齊。無阻擋 contract／QA finding。
