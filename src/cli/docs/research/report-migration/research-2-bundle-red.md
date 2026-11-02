# 研2 v1.3 bundle extension RED

狀態：SUPERSEDED_BOUNDARY_NOT_VALID_FOR_FILL。Root指出setup不應放入readonly驗收器，已核准移往獨立acceptance_db/research_derived_bootstrap.py；本包保留原6案歷史證據，但不能作新落點fill依據。新import/stub及全6檔hash guard將另重跑RED。

同快照：

|檔案|SHA256|
|---|---|
|research_derived_acceptance.py|b05e3ac9c45555bd341f32c5c109396c27a6646a874acf8aa7be1ef8a609be36|
|test_research_derived_bundle.py|88e62730585ea95c49a23fd1a9afddd72767be1e22cb602b1d865f13c31800c7|
|research-2.contract.yaml v1.3|afdeb3a466fd090369517f18630f92d3ffcbca3b7307e4672b24c83a76aca4d1|
|results.xml|a8996529dd69dd162074b2323ffba5540fed3cb2d9ce702408d63e30700f76ee|
|runner.log|00f638511ecc6e95c1caba2f07774dbefcf01c259b760741b8f73e357aa8b6ad|

cwd研究worktree。`python3 -m py_compile src/cli/tools/acceptance/research_derived_acceptance.py src/cli/tests/python/test_research_derived_bundle.py` exit0。Agent .venv Python、PYTHONPATH=/home/cys/.local/lib/python3.10/site-packages，pytest `src/cli/tests/python/test_research_derived_bundle.py --collect-only -q` exit0、6案；同檔`-vv --junitxml=/tmp/research-2-bundle-red/results.xml`真runner exit1。完整discovery.log/runner.log/results.xml均於`/tmp/research-2-bundle-red/`。

|R15案例|例數|RED原因|
|---|---:|---|
|extension_full_schema_original_view_and_manifest|1|None不是成功extension結果，assertion失敗|
|stale_base_hash_rejected_before_any_write[02/03/90]|3|DID NOT RAISE ValueError|
|stale_view_hash_rejected|1|DID NOT RAISE ValueError|
|repeated_extension_rejected|1|DID NOT RAISE ValueError|

6fail/0error/0skip、無意外PASS或環境失敗。完整teacher ERD、原view不改SQL、身份overlay與sequence獨立、teacher count fixture/provenance、所有六SQL hash刷新均在成功case。Render後實產物仍需root逐檔review才run。原view原檔SHA `e3ab3ed264a4735cd344e25b16a286840b73ad4d4f138295e24b4f33242b9391`。
