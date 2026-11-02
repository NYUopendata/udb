# 校6 Behavior RED

Gate B候選：163.NET＋14Python全部assertion RED，build/discovery exit0、tests exit1；零pass/skip/abort，無NotImplementedException。實際stub/test snapshot及逐檔SHA位於`/tmp/udb-school6-evidence/red-snapshot/`，完整IDs與逐case訊息`red-review.json`；TRX在`red/*.trx`，Python機器結果`python-red.xml`。

全部原始stdout/stderr、實際process exit與命令：

- `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore` → `red-build.log/.exit`。
- `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --no-build --filter FullyQualifiedName~StatUniversityLibearyAvgFeeTests --list-tests` → `red-discovery.log/.exit`。
- 同test移除`--list-tests`，加`--logger trx --results-directory /tmp/udb-school6-evidence/red` → `red-tests.log/.exit`與TRX。
- `/tmp/udb-school12-relocate-venv/bin/python -m pytest src/cli/tests/python/test_normalize_stat_university_libeary_avg_fee.py src/cli/tests/python/test_school_stat_university_libeary_avg_fee_acceptance.py --collect-only -q`，以及`-q --junitxml=/tmp/udb-school6-evidence/python-red.xml` → `python-discovery`/`python-red` logs/exits。

規則對照：Dynamic_mapping_all_ten覆蓋10欄；Decimal_styles/invalid涵蓋7費用±half/括號/千分位/numeric18界限，Integer_fixed/invalid涵蓋3count .0/.5、overflow/empty；Absent/Unknown區分預設0與explicit blank；Metadata/Missing_YEAR/Zero_YEAR驗physical狀態而非先讀year；Source_averages禁止重算；Duplicate_each_YEAR/Source_path驗無dedup與最後source覆蓋；Read/Workbook驗PadLeft/firstsheet/blank/numeric/manifest/clock；Table/Schema/Sql/Commit/Importer驗21欄nullable/precision/atomic writer/七stage。

Python另以獨立oracle驗動態年度、取原平均、負half/default0與cell順序、資料比較拒絕差異；normalizer證明byte-copy/no-overwrite。重用校5已核准query不改碼，不宣稱本slice新query RED；D/E仍重新在校6離線DB做真query probes。

Root親核163.NET assertion failures、14Python/0error/skip、build/discovery0與tests1，15個actual snapshot/current SHA相同，B核可後才fill。排版保證C# tokens相同；C完整solution2079pass/1既有skip（5份unique TRX）、Python390pass/28subtests。真Roslyn29types/7bindings/276calls/0error，不修改Expected消除偏移。
