# STUDB 在學生統計 staged final review

Verdict：**PASS；0 findings**。獨立只讀審查，不修改 runtime／DB、不委派、不讀下一報表；本結論限本批。

- Staged 25 檔與 prompt 精確清單、index／工作檔 bytes、cached whitespace、SQL／secret safehook及 validation log SHA均吻合，temp未納入。三檔 runtime 最小修正符合先前 design／architecture gate：Year歸首 private Rules、來源八 literal counts保留、target固定code映射與八列展開歸 Shape、寬型別 key−1 checked／nonnegative 與完整 DataTable preBulk。未擴 Seed、query、CLI 或公共 helper。
- 獨立重跑 canonical both oracle／四個 Python adversarial：PASS。Source147×12 lexical／Year114／固定code、before／after 全 JSON1176、兩輪 DB2352 全13欄、canonical DDL／model／DataTable／probe、八 numeric buckets、1062 zero rows及 SEQ均 exact。
- 另取 `/tmp/studb-student-independent-final-live` 唯讀快照：完整 target／schema／SYS_SEQ三 hash與 after exact；149校完整資料、reference完整schema及主鍵 hash符合原證據。UNIVERSITY_KEY 恢復 NVARCHAR(12)，PK_SYS_B_UNIVERSITY為 UNIVERSITY_KEY／UNIVERSITY_SERIAL_KEY 兩欄 ASC CLUSTERED；target CHECK0，NOW2352>MAX2351。
- 七個實際負向 outcomes／error及 stage prefixes與 rollback證據一致。Actual Bulk CHECK失敗及 late allocator overflow停於 Commit，overflow臨時 baseline／current三快照 exact、finally restore回正常 after三快照。Late Shape為來源最後 row148；lateInvalidInteger為兩列 fixture，不誇稱全來源負向。暫移 reference PK／widen欄位為驗收 fixture，首次被拒beforemutation與後續恢复重播均透明記錄，不屬 runtime／正式 DDL變更。
- 全 CLI1501／Python170／full build0 warnings、0 errors既有證據已核；不重跑整套 .NET。沿用25 compiled red（19 assertion failures／6 controls）、fresh semantic Roslyn零 errors及獨立 architecture PASS。

限制：正式 school reference **NOT_RUN**，149校source-derived；固定八學制原legacy codes，不需要HEIP／GIVE_GEGREE／模擬學位。保原TypeDescriptor quote→whitespace、signed／hex／optional0及已接受的lookup-before-count／CLI positive-year政策。正式SQL到位後須新隔離庫same-source重播；未簽全學生完成。

Canonical證據：`src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/studb-student/`；工作證據 `/tmp/student-studb-student-role-20261002`。
