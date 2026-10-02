# 學20／21 職責修正 contract 與 QA

2026-10-02；範圍只含兩現有七階段pipeline及五table，不含使用者排除的SIRD校外實習。

Rules輸出每source一列、來源context、校／學制readonly lookup、原穩定business Id與具名counts/hours；不得建Equity/Item/Internship/Gender分類集合。Shape按既有source-major順序建主1+權益8／主1+counts10+hours5，平坦明細以ParentIndex表達關聯。Prepare只一次轉技術RptSeq/serial/audit與parent.Id連結，不做SelectMany、分類或補零。所有zero仍保留。

Id留Rules：它是已核准source-intrinsic自然業務identity，非資料庫allocator／placeholder，與學校學制reference keys、audit及目標序號無關；原SHA256 UTF8 trim、12 uppercase hex、70／50上限及原failure次序不變。stage private實作足以完成，不需要public helper或擴充Seed。兩現有SYS_SYSTEM_DET消費者共用family-owned readonly QueryDTO介面是既有query port收斂，無跨領域通用helper；SQLexact NAME、TOP1／ORDER BY SYSTEM_DET_KEY、noACTIVE、Key AND Id required、trimName/Key/Id不變。不新增codefallback。

學20捕捉既有學21resolver的structured issues並轉自己的issue，保留code/message/row/field；避免UnexpectedImportFailure，此為已確認錯誤修正，不修改共享resolver例外型別。query非OOM失敗原Unavailable，OOM不吞。school lookup先於numeric；originalRaw requiredvalues先執行。

counts仍逗號移除、Integer、nonnegative INT；hours仍Number、不支援科學/百分比、nonnegative、兩位AwayFromZero；新增rounding後DECIMAL(10,2)上限99999999.99，.994可／.995拒，超界原row/field InvalidTotalHour。保留originalstats十值先parse再五hours，避免改failurepriority。來源推定保留原五mode及regex優先次序，不因dual-source驗收刪MOE/STAT/ACCOUNTING。

Commit保留原五MAX(rpt_seq)+1 SQL／table guard／transaction／Bulk順序，offset addition checked，所有DataTables先完成才第一次Bulk，零新增SEQ使用。五table model／DataTable／DDL全NOTNULL；Institution department_name VARCHAR(100)；Situation department_name NVARCHAR(150)，industry NVARCHAR(100)。先逐欄比較原JSON與actualDB codepoints後決定NFKC適用；不得泛化所有中文NVARCHAR。JSON schema、欄位與有效資料exact。

compiled-red：以actualApply→Shape→Prepare驗具名sourcegrain/flat父子count及全分類、zero、兩parent；query用actualDapper DbConnection驗SQL/params/blankKey-orId/TOP1/OOM；late第五hour超界及共用resolverfailure在Prepare前停止；五offsetoverflow/合法offset與第二／第三DataTable長度錯必須零Bulk；實際第二及第三Bulk共同rollback。讀者與Seed runtime/engine不變。

完整baseline raw/normalized全lexicalcells、四profiles全JSON及五tableDB/schema/sequence先保留；fill後freshRoslyn及獨立架構PASS才全CLI/Python/build。兩輪全欄/ID/parentassociation/numeric桶與五schema驗收，missingSchool/System與actualBulk完整快照，referencefinally還原。正式SYS_SYSTEM_DET NOT_RUN，採使用者授權既有fixture；source新hash留pins，不覆蓋歷史provenance。

QA補強：Seedtrace Rules1/1→Shape1/9→Prepare9/9；Situation1/1→1/16→16/16。兩parent所有8/10/5值互異含0，固定known SHA／trim／中文業名及70/50邊界；numeric-invalid仍優先IdtooLong。五hour各測format／max .994/.995，早countinvalid優先晚hourinvalid。Situation對NotFound/Unavailable逐code/message/row/field及OOM；SYSDET Key或Id單方blank皆NotFound，TOP1不跳過無效first。五offset逐集合晚行及所有後續DataTablelatevalue例外零Bulk。

原fullsource actualDB已確認Institution department_name17列codepoint變化（CP950 compatibility字形轉換）；Situation0。修正限定Institution Shape的DepartmentName NFKC，保留Rules raw normalizedname及business Id的原SHA輸入，Id／父子鍵exact不變；原raw/normalized lexical不改，Situation／industry不NFKC。afterJSON僅此欄已declaredNFKC可差，其餘everyfield exact；fullsourceDBafter不得沿用loss例外。編譯red新增compatibility字形/全形＋originalhash Id golden反例。before17差異pinindex/id/source/result/count，afterNFKC原全sourcepin獨立對。
