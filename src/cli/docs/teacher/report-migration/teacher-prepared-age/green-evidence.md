# 教1-4 GREEN 與架構

Root 核准原20案與追加2欄列共21案真正RED後，僅填入 `appointment_age_totals`。測試鎖SHA `84ec4db3dd81c5d4fb32a06b627b7669a2b0240bd72913584dfe26eac61dd2f2` 不變；填充oracle SHA `9d28d54ba81d28993b6d97b81b306004a1ba4687ca3e8d752e34596bbc942495`。

函式先驗17欄再取age欄，依legacy10個label映射int，未知合併0，再委派已交付 `appointment_totals`。舊分類函式與教1-3測試未改，沒有新writer或C#runtime。

Test skill fullPython261案、其中本slice21案PASS，runner exit0，261 passed in 4.68s；完整event保存 `.local/teacher-prepared-age-green/`。Root獨立test skill21案PASS，state-root `/tmp/teacher-age-root-green-20261003`，並審純15行diff通過。不以外層event exit0替代runner結果。

SQL須獨立核完整27欄、來源兩profile、關聯7案與五表snapshot，不因unit green宣告整張完成。正式reference NOT_RUN。

本slice fresh build skill成功、0diagnostics；log及diagnostics永久本地副本在 `.local/teacher-prepared-age-green/build-log.json` / `build-diagnostics.json`。原12個C#runtime sources SHA重核與教1-2 architecture-observed.json完全相同，沿既有7bindings/0diagnostics，不宣稱新的Roslyn scan。

SQL全27欄、實catalog序別、1929唯一identities、兩份summary格與7relationcases已通過；tracked摘要見 `isolated-acceptance.json`。receipt SHA `89c9e0d978e86581d94e8228e5d7ca9fcd9ae08caca72f9f3a30752ea2f0970f`，五表hash前後一致。
