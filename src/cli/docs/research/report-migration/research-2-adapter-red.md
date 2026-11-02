# 研2 v1.2 adapter/source Behavior RED

狀態：ROOT_VALID_RED_PASS。Root已讀14case/callable stub及JUnit14fail/0error/skip，核准此14案fill。原33純運算已green不重做。以下hash保留原RED快照。未連DB／未產生SQL。此包不包含尚未測試的bundle overlay/render；教師int32 bounds另外追加3案RED。

|快照|SHA256|
|---|---|
|src/cli/tools/acceptance/research_derived_acceptance.py|2a6619e8fb078e3a5007f92f226160314491fd409c2fd982130e34a7c8ae0546|
|src/cli/tests/python/test_research_derived_sources.py|298d10ae7415a96d087f357427e822814e048e7cf4530f7e684e35e8ad9f773b|
|research-2.contract.yaml v1.2|0150d8720058d449d68cd47c873ecd3bfb6f322a35688891fa5dc20feb106177|
|/tmp/research-2-adapter-red/runner.log|3e49e8026b24042dab7b9f272b526f78345050044909e8dd7c9019a99aad2b95|
|/tmp/research-2-adapter-red/results.xml|e6334d28b7092dd3936428ad4f8a677961cb559b35b8bc8da5937d411f23564f|

cwd研究worktree。Compile exit0：

```sh
python3 -m py_compile src/cli/tools/acceptance/research_derived_acceptance.py src/cli/tests/python/test_research_derived_sources.py
```

Discovery與runner：

```sh
PYTHONPATH=/home/cys/.local/lib/python3.10/site-packages /home/cys/core/projects/Agent/.venv/bin/python -m pytest src/cli/tests/python/test_research_derived_sources.py --collect-only -q
PYTHONPATH=/home/cys/.local/lib/python3.10/site-packages /home/cys/core/projects/Agent/.venv/bin/python -m pytest src/cli/tests/python/test_research_derived_sources.py -vv --junitxml=/tmp/research-2-adapter-red/results.xml
```

Discovery `/tmp/research-2-adapter-red/discovery.log` exit0、14案完整收集；實際runner exit1，14fail/0error/0skip。全部是期待非空結果與empty stub不等或DID NOT RAISE ValueError；沒有AttributeError／NotImplementedError／外部環境錯誤或意外PASS。

|規則|測試群|例數|
|---|---|---:|
|R11|database_mismatch_stops_before_snapshot、delegates_explicit_target_then_fixed_eight_reads、view_decimal_null_and_duplicate_rows_preserved|3|
|R12|checked_source_preserves_rows_and_trailing_physical_blank|1|
|R12|invalid_source_fails_closed[hash/header/formula/inline_blank/interior_physical_blank/width]|6|
|R13|teacher_cohort_and_regular_are_independent_of_output、ambiguous_teacher_values_rejected[row0/row1]|3|
|R14|missing_historical_reference_uses_legacy_dash|1|

R11安全明示委派成熟transport，再核DB_NAME才讀八物件。測試double不冒稱真endpoint測試；endpoint/container/credential guards沿研1既有長期tests，全suite會再跑。固定view SELECT將decimal欄轉varchar後Decimal解碼，避免float。R14僅本slice明示fallback projection，不修改研1oracle。Root接受此RED後才fill。
