# Reverse／root cause／條件守則

Version: 0.1.0；2026-10-01；contract-review；scope STAT accommodation only。

| Gap／legacy fact | Contract action | Test action |
| --- | --- | --- |
| 5rows merged source、flat reader | existing normalizer 5×17 materialized matrix，17flat headers，no data transform | exact headermatrix／cellchecksum／headers missing/duplicate |
| 校8/9 same table different grade | readonly source profiles，7stage batch，一plan／transaction | mixedprofiles329→329、zero dedup、singlecommit |
| raw沒有semester／filename推grade | contract explicit semester1 and gradeN/1 metadata，禁止隱藏推論 | profile validation／mixedperiodreject／gradepreserve |
| 每numeric TryParse0、percentdoublemeaning risk | allow parenthesis/thousands/decimalpoint/sign，int invalid0，percentno divide/recompute | 1,000／2.0／2.5／(3)／overflow／percent sign failure及round4 |
| County CITY firstkey可能空、缺正式seed | QueryService DTO，missingempty／unavailablefailstop；realCITYseed須補 | lookup predicates／source field errors／real parity待seed |
| Source校區重複schoolID | preserve eachsource rowcounty／grade，do notdedup | sameIDdifferentCounty兩列persist |
| production21columns主鍵而legacy沒有RPTSEQ | existingSEQport transaction推連續RPTSEQ | exact21schema／crossrunkeys |

| Guard | apply/skip與理由 |
| --- | --- |
| materialized header matrix | apply：5×17mergedheader，現有preprocessor materialize後literal對齊 |
| verification-only totals | apply：own/rent/outside小計只校驗male+female；ratio為persistedsource值，公式僅verification、不rewrite |
| derived summary | skip：一target、无獨立summary；重複校區不能匯總成school |
| identifier/text parity | apply：existingUniversityCode、CountyRegex legacy、varcharcodes；source144/143IDs全在147real schoollist |
| container config precedence | apply：isolatedrun-dir localoverride、Testenvironment，sourceJSON/MSSQL/parity同樣seed |
| scientific numeric | skip：legacy本樣本notscientific；e文字依原TryParse無AllowExponent而0 |
| multi-source one table | apply：校8/9一個Seedgenericbatch一plan一次Commit |
| unknownlookup | apply：county查無legacy空保留，reference不足不能假造production parity；master缺失拒絕 |

Baseline：助學金closeout後CLI594、Python64、build green。sourcehash/sourceheaders/counts見source-facts。正式DB100:1433、本地14334均不可達，已詢問user正式CITY/GIVE_GEGREE資料／readonly連線。這是驗收dependency缺口，獨立contract/tests/stages可繼續，不能標CLI_DONE。

目前reference狀態以0.2 amendment為準：使用者已授權simulatedCITY，完整source驗收可執行；舊缺口/pending說明為amendment前歷史，正式reference仍NOT_RUN。
