# 研2 v1.3.1 獨立 setup RED

狀態：ROOT_VALID_RED_PASS。Root核新setup stub/tests/contract、SHA與9案真assertfail/0error，核准fill/green/render，未核准run。原research-2-bundle-red.md已標SUPERSEDED_BOUNDARY；沒有把舊hash或舊6案當新gate。Reader/oracle移除append_bundle，零artifact寫入；新落點 `src/cli/tools/acceptance/acceptance_db/research_derived_bootstrap.py` 沿既有setup套件，只處理generated artifacts，不execute SQL。

R15 QA：成功case檢完整teacher schema、原view SQL、fixture seed、90檢查與manifest；另明示00/01/04 bytes不變、upstream provenance保留。stale hash逐一涵蓋00/01/02/03/04/90共6例，任一失敗必須全目錄bytes不變；另view hash及重複extension2例。9例全部assertion失敗，0error/skip/意外PASS；None stub正常callable，無環境故障。

cwd研究worktree、PYTHONPATH=/home/cys/.local/lib/python3.10/site-packages：

```sh
python3 -m py_compile src/cli/tools/acceptance/acceptance_db/research_derived_bootstrap.py src/cli/tests/python/test_research_derived_bundle.py
/home/cys/core/projects/Agent/.venv/bin/python -m pytest src/cli/tests/python/test_research_derived_bundle.py --collect-only -q
/home/cys/core/projects/Agent/.venv/bin/python -m pytest src/cli/tests/python/test_research_derived_bundle.py -vv --junitxml=/tmp/research-2-setup-red/results.xml
```

Compile/discovery exit0、9 tests；實際runner exit1。完整discovery.log/runner.log/results.xml於`/tmp/research-2-setup-red/`。

|快照|SHA256|
|---|---|
|acceptance_db/research_derived_bootstrap.py|074c18efad623e2c81fd5cb655c62f61dfa11aa83b6a4b4b0da8c1de01c6a84e|
|test_research_derived_bundle.py|ac6386f56f5ef05c231abd8f3070e6f9eba044a1f220f0d4cc935751142cd81e|
|research-2.contract.yaml v1.3.1|e59f54ac1650b409688bf239d2164db9f96e4a243a34ee24b21b3d614e51b5b4|
|results.xml|30e426cd904f6d570d1cdd50f3e1a16cbec35399d188dd8155cc3501c26445d1|
|runner.log|c4af2d80e187463e0b444f82dcc457d65521b4778870fe7cac66883e715747c4|

此核准僅供fill/render候選，SQL產物6檔+manifest仍須rootreview後才run；尚未生成或啟DB。
