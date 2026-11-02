# 校5 Behavior RED

Gate B候選：82個.NET與14個Python cases全部因assertion失敗；零pass/skip/abort，build及discovery exit0，test process exit1。完整case IDs與錯誤：`/tmp/udb-school5-evidence/red-review.json`。同份stub及test實體snapshot：`exact-red-snapshot/`與逐檔`sha256.json`，皆尚未fill、無NotImplementedException。

初跑Prepare測試直接index空list，為無效RED；已先加count assertion，於fill前重跑build/discovery/test，精確82例全部assertion。初跑log與初snapshot保留，不冒稱有效。

證據根目錄 `/tmp/udb-school5-evidence/`：

- `.NET` build：`dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore` → `exact-red-build.log/.exit`。
- discovery：`dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --no-build --filter FullyQualifiedName~StatUniversityLibearyTests --list-tests` → `exact-red-discovery.log/.exit`。
- test：同上去`--list-tests`，加`--logger 'trx;LogFileName=red.trx' --results-directory /tmp/udb-school5-evidence/exact-red` → `exact-red-tests.log/.exit`與`exact-red/red.trx`。
- Python：`/tmp/udb-school12-relocate-venv/bin/python -m pytest src/cli/tests/python/test_normalize_stat_university_libeary.py src/cli/tests/python/test_school_stat_university_libeary_acceptance.py --collect-only -q`及`-q --junitxml=/tmp/udb-school5-evidence/python-red.xml` → `python-discovery`/`python-red` log/exit/XML。

Case規則對照：Every_item/Physical_item→23映射與順序；Duplicate/year→no filter/dedup及逐列年度；Source_path→最後命中；Int32/Invalid→signed範圍；Missing/Heterogeneous/Empty/Header/Blank_tail→完整profile guard；Read_PadLeft/First_sheet/clock/numeric/manifest→ReadSource；Shape/Prepare/Table→13欄/defaults；Query→Public無active/nonold首筆trim；Schema/Sql→atomic business key/bulk及schema guard；Commit/Importer→七stage；Python→byte copy保護及獨立oracle。

Root已親核82個TRX assertions及14個Python failure、零error/skip；16個current與snapshot SHA一致，核准Gate B後才fill。C既有測試不改弱化，82 cases GREEN。
