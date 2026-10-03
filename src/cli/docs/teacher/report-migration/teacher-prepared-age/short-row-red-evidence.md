# 極短列追加 RED

原20案證據及snapshot保留 `red-evidence.json` 與 `.local/teacher-prepared-age-red/`，root已核准。候選0.0.2只追加一個2欄row，要求 age索引前明確ValueError，避免16欄short case無法識別IndexError。

新21案test SHA `84ec4db3dd81c5d4fb32a06b627b7669a2b0240bd72913584dfe26eac61dd2f2`；stub仍 `b266061222fa221738cdc337718803d586c875cac53e9fdd59f72416df19b782`。原20案未更動行為或預期，未fill。

`.local/teacher-prepared-age-short-red/` 保存 compile/discovery/red 的完整指令、stdout/stderr、source hashes、JUnit及兩檔snapshot。compile exit0、discovery21 exit0、runner exit1；實際21案皆失敗，17內容AssertionError、4預期ValueError未拋出。新增 case為 `test_extremely_short_row_is_rejected_before_age_index_access`，failure `DID NOT RAISE ValueError`，不是IndexError/import/compile error。
