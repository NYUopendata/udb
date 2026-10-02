# 住宿驗收

2026-10-01；scope STAT校8／校9 114/1；referenceMode **simulated**；正式CITY reference **NOT_RUN**。使用者已明示授權；非正式代碼驗收簽核。

真實source166+163=329，normalized329，JSON329，第一次MSSQL329，第二次合計658；21欄逐列、43個(grade,county)數值bucket、987小計與329比例formula檢查、SEQ_RPT658／RptSeq0..657通過。JSON前後database/sequence不變。公式異常數見facts；source percentage保持原值，不用計算結果替換。

來源numeric `74.07` 與XML保留的 `74.069999999999993` 為同一IEEE-754 Excel值；oracle只在numeric欄接受同一binary值的文字表示，不使用容差、identifier/文字仍exact。寫入decimal(10,4)與source值Round4逐筆一致。

Schema：ERD21欄對DataModel reflection／DataTable／實際SQL型別、nullable、varchar長度、decimal10,4全對齊。147校真實來源seed，22CITY明示SIMCITY seed。expected lookup keys來自actualDB snapshot；fixture對CITY snapshot exact比對，不把固定UNI-/master/SIMCITY當成未來正式資料假設。

Red：原core27、integration2未填stage時失敗；填入後完整CLI最終618/618（Unit394、Integration38、Functional175、Architecture11）；Python70/70。獨立oracle4case先red，再numeric-representationcase先red，6cases green。Build0error；Roslyn本slice10checks PASS，main11/77對student34/238只證明executor/binding，不代表其他slice新完成逐role業務審查。

來源／normalized／DB逐列大型輸出與credential留/tmp，不提交。模擬reference與正式重播範圍见[正式替換流程](real-reference-replay.md)。第二人final review PASS，P2已關閉。

正式reference gate另核CITY source名稱覆盖；缺項real-mode INCOMPLETE、exit2，不用runtime空字串相等冒充完整reference。當前22名稱coveragecomplete、mode simulated，正式NOT_RUN。
