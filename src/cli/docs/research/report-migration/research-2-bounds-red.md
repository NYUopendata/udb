# 研2 teacher source bounds RED

Root追加要求：原檔教師COUNT單值與聚合值皆int32有效範圍；原Legacy Count有TryParse失敗預設0，本驗收來源reader不模擬此silence，明示failclosed。契約R13已載，原14案仍已核准。

新增 `test_r13_teacher_int32_bounds_fail_closed[counts0/counts1/counts2]`：負數、單值2147483648、組內2147483647+1。三案皆DID NOT RAISE ValueError；stub可呼叫，0error/skip，無不相關失敗。

Compile同命令`python3 -m py_compile`兩檔exit0；Agent .venv pytest指定`src/cli/tests/python/test_research_derived_sources.py -k int32_bounds --collect-only -q` exit0，3/17collected（原14案明示deselected）。相同檔案/filter加`-vv --junitxml=/tmp/research-2-bounds-red/results.xml`真runner exit1。環境PYTHONPATH=/home/cys/.local/lib/python3.10/site-packages，cwd研究worktree。完整discovery.log/runner.log/results.xml均於`/tmp/research-2-bounds-red/`。

|快照|SHA256|
|---|---|
|research_derived_acceptance.py stub|2a6619e8fb078e3a5007f92f226160314491fd409c2fd982130e34a7c8ae0546|
|test_research_derived_sources.py|77183aea12b4dcb42b6a423e6c2609a25d2081f875efcb4db9dd66f9c00c7ff9|
|research-2.contract.yaml|b48f97f84b6bcc2edc2a5875ebe7c7d3b64bdc6e2229875cac31fc4ab0f12193|
|results.xml|2c6ff68e310aedb5d0dc6c3b09038df20f2d4fb1f5ed0277d9738ad805505891|
|runner.log|d6c218deb9f6f8786da71febcb2a28362108b66495605469b3ab940aee269250|

狀態：ROOT_VALID_RED_PASS。Root已讀3案test/runner並核對test/stub/JUnit SHA，實際DID NOT RAISE且無環境錯誤，核准連同原14案fill。未DB、未bundle、未commit。
