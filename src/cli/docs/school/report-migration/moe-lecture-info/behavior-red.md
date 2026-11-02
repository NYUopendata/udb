# 校4 Behavior RED

原Gate B經root核對於fill前通過；不是事後重建RED。

鎖定來源快照與66個.NET theory-expanded IDs、逐test failure message、SHA-256：[外部證據](/tmp/udb-school4-evidence/red-review.json)。所有.NET cases實际執行，66 assertion failure／0 pass／0 skip；Python normalizer 6 assertion failure／0 pass／0 skip。

| 命令 | 原始stdout/stderr | process exit | 機器結果 |
| --- | --- | --- | --- |
| `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore` | `/tmp/udb-school4-evidence/red-build.log` | 0 | 0 compiler errors |
| `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --no-build --list-tests --filter FullyQualifiedName~MoeLectureInfoTests` | `/tmp/udb-school4-evidence/red-discovery.log` | 0 | 全66案例 |
| `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --no-build --filter FullyQualifiedName~MoeLectureInfoTests --logger 'trx;LogFileName=school4-red.trx' --results-directory /tmp/udb-school4-evidence/red` | `/tmp/udb-school4-evidence/red-tests.log` | 1 | `red/school4-red.trx` |
| `/tmp/udb-school12-relocate-venv/bin/python -m pytest src/cli/tests/python/test_normalize_moe_lecture_info.py --collect-only -q` | `/tmp/udb-school4-evidence/python-discovery.log` | 0 | 6案例 |
| `/tmp/udb-school12-relocate-venv/bin/python -m pytest src/cli/tests/python/test_normalize_moe_lecture_info.py -q --junitxml=/tmp/udb-school4-evidence/python-red.xml` | `/tmp/udb-school4-evidence/python-red.log` | 1 | `python-red.xml` |

契約對照：System/Subject/Course_mapping → 原始映射與unknown passthrough；Source_path → full-path最後命中；Int32/Invalid_count/Absent_count/Numeric → 整數與physical presence；Dedup/First_retained/All_noncurrent → accepted-only及first-period；Header/Invalid_source → 結構與manifest；Read_original_ID/Current_query → no PadLeft、lookup authority；Shape/Prepare/Table → 一列映射與17欄；Json →無DB side effect與保留既有產物；Sql_preview/Schema_guard/CP950 → guard、byte limit、SEQ與bulk；Command → fail closed入口；Python → byte copy及檔案保護。

Current query單元測試驗證Dapper命令及parameter，真實SQL current/old/inactive/missing/exact-ID結果仍須D/E隔離MSSQL驗收；不能以mock取代。

增量diagnostics 4cases及exact query 3cases另依[修訂](diagnostic-amendment.md)通過review後fill；原件oracle 6個Python assertion RED亦由root核准。完整個別logs、TRX/JUnit、snapshots及SHA在封存包。
