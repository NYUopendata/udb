# 研2 v1.1 追加 Behavior RED

狀態：ROOT_VALID_RED_PASS。Root已核對10case/stub/sql_mean、JUnit10fail/0error/0skip、compile/discovery0、runner1及source/log/XML SHA，核准追加R09/R10純運算fill。以下hash保留RED快照。原23案例gate有效。未連DB。

同快照SHA256：

- stub `src/cli/tools/acceptance/research_derived_acceptance.py`：`75666c424b93299f9c06ca59883da33c7d7cb60d92441dee0e9811409fc47e51`
- test `src/cli/tests/python/test_research_derived_acceptance.py`：`19f13d6921fb1f7175e3768f5d2129579f20af308e37c4abcedebd21747c7204`
- contract v1.1：`beca3ab1ce82ab09d5d28e0255bf9cddd7417e8f45edd40cb73cd92126edcb83`

`sql_mean`已存在並正常回傳None；不是AttributeError或NotImplementedError。

cwd `/home/cys/core/projects/udb-research`：

```sh
python3 -m py_compile src/cli/tools/acceptance/research_derived_acceptance.py src/cli/tests/python/test_research_derived_acceptance.py
/home/cys/core/projects/Agent/.venv/bin/python -m pytest src/cli/tests/python/test_research_derived_acceptance.py -k 'r09 or r10' --collect-only -q
/home/cys/core/projects/Agent/.venv/bin/python -m pytest src/cli/tests/python/test_research_derived_acceptance.py -k 'r09 or r10' -vv --junitxml=/tmp/research-2-extension-red/results.xml
```

Compile exit0；discovery exit0、10/33收集（23個已核base刻意filter）。實際runner exit1、10failures/0errors/0skips。R09六案因空list不等於預期完整列而assert失敗；R10四案為DID NOT RAISE OverflowError，不是非预期runtime error。無意外PASS。

全stdout/stderr：`/tmp/research-2-extension-red/runner.log`，SHA `a27a8e41e42c8b270454608e0d36232abed6f7d0a75c3ffd876ba4113a6ea60b`。逐案JUnit：`/tmp/research-2-extension-red/results.xml`，SHA `ce578bff2eb5e2d432552114dfb9384d7c41eb1c7e6c01fa99cffb952164d989`。全部精確ID在`/tmp/research-2-extension-red/discovery.log`。

|規則|精確test ID（檔案前綴省略）|例數|
|---|---|---:|
|R09|test_r09_ascii_ci_and_sql_space_padding[current_lower/full_lower/raw_key_padding/teacher_key_case_padding/period_key_case_padding/mtl_id_padding]|6|
|R10|test_r10_sum_int_teacher_overflow|1|
|R10|test_r10_decimal_operand_cast_overflow[subtotal0-1/subtotal1-teacher1]|2|
|R10|test_r10_decimal_result_overflow|1|

支援域明示為offline ASCII CI token、SQL U+0020尾空白；非完整Chinese collation等價。SQL實庫邊界characterization、decimal38 SUM與optimizer error-order尚未測，不列為PASS。此gate仍不是來源、DB或完成核准。
