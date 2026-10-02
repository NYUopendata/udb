# 財2-8 Seed 與契約流程評估

- Pipeline shape：部分有效。Seed固定七binding，仍須審查stage內行為；本張以Rules102→102／Shape102→714及Roslyn constructor位置證明分工。
- Typed boundary：本張有效。七個具名decimal來源business record分離raw／target／persistence；兩校完整records測試保護欄位、來源識別與順序。
- Contract traceability：本張有效。2.0契約／C01–C13 QA先於compiled red；使用者核准SQL配號刻意偏差，沒有沿用前張百分比捨入決策。
- Shortcut prevention：部分有效。沿既有Seed／QueryService／Commit port，僅增加adapter私有配號投影；scoped架構PASS不代表HP01全域helper治理完成。
- Error localization／fail-stop：受測範圍有效。required、lookup、year、金額及跨列issues順序保留；後列來源失敗不commit，後列materialization／bulk失敗完整rows與SEQ回滾。
- Acceptance strength：本張有效。before重複匯入失敗、after兩輪1428列通過；獨立oracle比較十三欄、兩sums、schema、keys／SEQ、JSON與日期。第五位fixture補足整數corpus限制。
- Seed API usability：不需修改Seed或共用抽象。重複出現的配號／schema問題位於persistence，shared allocator容量仍另批。

跨slice注意：reference存在、符合lookup predicate、取得非空key是三種不同事實。完整source coverage須核來源代碼是否存在reference；既有predicate排除時應逐碼記錄原因及原resolver結果，不能藉驗收新增非空key規則。本張三碼缺CURRENT，保留空key；其餘未知代碼不可僅以空key parity掩蓋reference缺漏。

本次重審SOP五項guardrail，apply／skip見sop-review；既有SOP已要求source coverage與legacy predicate，因此未新增全域規則。Python環境問題與coverage檢查錯誤皆已修復，無持續未解closeout異常。證據見acceptance.md與architecture.md。
