# Contract 1.1.0：缺校與歧義零寫入

使用者2026-10-05核准：1個符合來源master使用；0個或多個皆明示錯誤，整批不寫入。這取代1.0.0的legacy缺校「-」。保留原contract.yaml及expected-graph.json為歷史，不覆寫。現行權威contract-1.1.0.yaml，expected-graph-1.1.0.json。

QuerySingleOrDefault多筆例外不得當成missing；ReadSource依来源列/學校代碼回報歧義，其他DB故障另碼。七stage、資料型別與依賴不變，屬行為修訂；新版Expected結構應相同，只有contract版本/hash不同。補缺校／多筆／一般故障及純數字補零／英數保留的測試，仍在骨架取得RED後再填充。

主agent已審Gate2：40項39RED/1控制PASS、28型別/7binding/0偏移，核准本最小修訂RED後繼續第二輪。
