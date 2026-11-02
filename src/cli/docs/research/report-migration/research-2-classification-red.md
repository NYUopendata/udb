# 研2 v1.4 分類代碼 RED

狀態：ROOT_VALID_RED_PASS。Root 逐讀十二案、核 setup/test/contract/JUnit SHA 及實 runner assertion failure 後核准填充。只修改本 slice setup，readonly oracle、原 view、shared bootstrap 不變；attempt1 SQL bundle 保留為分類代碼審查失敗證據，未執行。下列 hash 保留 RED 時點；核准狀態更新不冒充原快照。實 DB 前必須驗 canonical COMBO ID 唯一及中文 DATA_NAME 未變，不以 SQL 字串測試宣稱 consumer 驗收。

來源分類與 consumer 代碼分離：公立/私立 → Public/Private（COMBO ID 為 PUBLIC/PRIVATE）；一般大學/宗教研修學院/技專校院 → Reg/Rel/Tech。只更新 SYS_B_UNIVERSITY、MTL 的指定分類欄及 COMBO.DATA_ID；校名、中文 DATA_NAME 不變，不新增重複 combo。單一112學校清單含162校，無 Air；未知分類拒絕，不虛構來源 Air。

R16 十二案：六個設立別×學校類別組合完整字典比對（校名內含分類文字仍不變）；三個未知分類拒絕；重複校碼拒絕；指定 SQL 欄位與禁止校名/DATA_NAME 改寫；bundle 寫入 overlay 並符合 consumer Public/Private uppercase 與 Reg/Rel/Tech 篩選。正常可呼叫 stub 回傳空集合/空 SQL；append_bundle 接受 school_rows 但未實作分類行為。

cwd `/home/cys/core/projects/udb-research`，PYTHONPATH=/home/cys/.local/lib/python3.10/site-packages：

```sh
python3 -m py_compile src/cli/tools/acceptance/acceptance_db/research_derived_bootstrap.py src/cli/tests/python/test_research_derived_classification.py
/home/cys/core/projects/Agent/.venv/bin/python -m pytest src/cli/tests/python/test_research_derived_classification.py --collect-only -q
/home/cys/core/projects/Agent/.venv/bin/python -m pytest src/cli/tests/python/test_research_derived_classification.py -vv --junitxml=/tmp/research-2-classification-red/results.xml
```

Compile/discovery exit0，12 tests；實 runner exit1，JUnit 12 failures、0 errors、0 skipped。失敗皆 assertion 或 DID NOT RAISE，沒有介面缺失或環境失敗。完整 discovery.log、runner.log、results.xml 位於 `/tmp/research-2-classification-red/`。

|快照|SHA256|
|---|---|
|research_derived_bootstrap.py|5627a4d087336b5809477a0e4fc262b5340c016dea11fa3838799eadd8a75e19|
|test_research_derived_classification.py|31cb0b333c92bb2cc099b54aebc43047995d73cdf04c0fdf678daab6b0290dec|
|research-2.contract.yaml v1.4|4dc86ab69e1267bb2c180f7fd8d1cc556b259810a9a2ef968a4d27f52e24a958|
|results.xml|97eb1f3591adc54c3b19a0544c55b781b5e2ff736983de501256a9a305d15fb4|
|runner.log|576ab63d4319f2fc1cb602ca10229481b6a89a73618913959632ad4d61f94a10|

填充後須另產 attempt2，重新審六 SQL 與 manifest；不能沿用 attempt1 核准或建立 DB。四校名稱版本差異、105–111 教師缺資料及 formal reference NOT_RUN 均保留。
