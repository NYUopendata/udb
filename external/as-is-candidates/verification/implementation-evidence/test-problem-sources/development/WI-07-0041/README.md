# 保留測試問題原始碼

`InitialSchoolAssignmentSqlTests.ApplicabilityHttp.before-json-equality.cs.txt` 是 WI-07-0041 第一次 GREEN 前的原始測試檔。當時 HTTP 第一次寫入與重送的 JSON 文字完全一致，但測試以 `Assert.Equal(JsonElement, JsonElement)` 比較不同 `JsonDocument` 的元素，導致假失敗。已改為比較兩個回應的原始 JSON 文字。保留此檔供後續分析測試案例錯誤特徵；不得以此次測試通過數量推論品質。

`InitialSchoolAssignmentSqlTests.ApplicabilityHttp.before-ctr002.cs.txt` 是分析器第一次指出 CTR002 前的原始測試檔。HTTP helper 在每次動作內先斷言，外層測試隨後再次呼叫 API 或查 SQL，形成隱含的「動作 → 斷言 → 動作 → 斷言」。修正後 helper 只取得回應，外層先完成觀測再集中斷言，不豁免規則。
