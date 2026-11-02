# 研2 Behavior RED — 審查包 v1.0

狀態：ROOT_VALID_RED_PASS。Root已逐讀23 tests/stub/full packet及JUnit 23fail/0error/0skip，核准原23案pure characterize/compare_rows fill。這是新的實際RED順序，不是補寫歷史TDD。以下hash保留原v1.0快照；v1.1新增collation/overflow另有RED gate，不以原23案核准代替。純Python工具不改.NET runtime，未連DB。

## 同一快照

|檔案|SHA256|
|---|---|
|tools/acceptance/research_derived_acceptance.py|343b488ea226c3292db03390fdbe0059dadbbb5d153b1fa0d579ef9916d7eaf1|
|tests/python/test_research_derived_acceptance.py|6028f8ce81d90dbb0ca5b0dadd78a958e6ded3fd4c2625e40a93ea18c710cfe3|
|docs/research/report-migration/research-2.contract.yaml|28aaebcfceae37d82d8a79ae198928b90223a1905888b7747db6847807cff1e3|

以上路徑相對src/cli。編譯命令在repo root執行、exit 0，stdout/stderr皆空：

```sh
python3 -m py_compile src/cli/tools/acceptance/research_derived_acceptance.py src/cli/tests/python/test_research_derived_acceptance.py
```

## Discovery 與實際 runner

```sh
/home/cys/core/projects/Agent/.venv/bin/python -m pytest src/cli/tests/python/test_research_derived_acceptance.py --collect-only -q
/home/cys/core/projects/Agent/.venv/bin/python -m pytest src/cli/tests/python/test_research_derived_acceptance.py -vv --junitxml=/tmp/research-2-behavior-red/results.xml
```

cwd=`/home/cys/core/projects/udb-research`。Discovery exit 0、23 tests，完整清單 `/tmp/research-2-behavior-red/discovery.log`。實際runner **exit 1**，23 failures、0 errors、0 skipped、0 unexpected passes。全stdout/stderr `/tmp/research-2-behavior-red/runner.log`（SHA256 `301e9eccdc882aa4e4ca8310ec30132e1d756b2bd2cbc45ec55660ad0c9d9d7d`）；逐案JUnit `/tmp/research-2-behavior-red/results.xml`（SHA256 `7a92114156a50db4e37e43552bf4264f1375c6420994d4b515190fa95e69a0d5`）。

另依test skill執行同檔，完整skill輸出 `/tmp/research-2-behavior-red/skill-events.jsonl`。外層skill命令exit 0不作PASS依據；真正pytest結果為failed。正式reference仍NOT_RUN。

## 預期案例及規則映射

所有test完整前綴為 `src/cli/tests/python/test_research_derived_acceptance.py::`。

|Test ID|展開數|規則|RED理由|
|---|---:|---|---|
|test_r01_only_three_a_buckets_across_units_and_sources|1|R01|應有完整15欄aggregate，stub空list|
|test_r02_r05_filters_keep_valid_control[air/missing_teacher/part_teacher/missing_combo/zero_subtotal/negative_subtotal]|6|R02,R05|每案應保留有效對照校，stub空list；未因期待空輸出假PASS|
|test_r03_r04_union_all_no_year_ranges_active_or_semester_equality|1|R03,R04|應有5個教師group投影，stub空list|
|test_r03_period_distinct_applies_only_to_integrated_source|1|R03|應有4/8教師數兩組，stub空list|
|test_r04_raw_active_remains_separate_groups|1|R04|應有N/Y兩組，stub空list|
|test_r06_sql_decimal_rounding[1-8-0.13 / 1-6-0.17 / 1--8--0.13 / 999999999999-7-142857142857.00]|4|R06|应有精確decimal結果，stub空list|
|test_r05_positive_subtotal_zero_denominator_is_error|1|R05|DID NOT RAISE ZeroDivisionError，屬行為缺漏assertion而非stub異常|
|test_r07_mtl_key_projection[Current-K1 / Merged-GROUP1 / None-K1 / missing-None]|4|R07|應有各key/null結果，stub空list|
|test_r07_mtl_duplicate_rows_preserve_multiplicity|1|R07|應有2列，stub空list|
|test_r08_full_column_comparison_detects_metadata_difference|1|R08|應回傳missing/unexpected明細，stub None|
|test_r08_comparison_detects_duplicate_loss|1|R08|應報missing一列，stub None|
|test_r08_comparison_ignores_order_not_values|1|R08|應matches true，stub None|

無collection/import/compile失敗；無NotImplementedError、故意runtime exception、skip或aborted案例。工具目前是inert stub，不能當可用交付，也不能commit失敗測試狀態。Root接受此RED後才能fill；後续CLI來源雙輪／rollback与view SQLcharacterization另設gate。
