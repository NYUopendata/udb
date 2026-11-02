# 研7骨架與有效RED

Gate1 root核可候選後鎖contract，尚未填新業務。新四stage及command Run均NotImplementedException；Importer只接Seed七stage。鎖前runtime/tests/contract/Expected SHA見skeleton-lock.json；共享研6reader/query/persistence無修改。

- Build collect：`python3 /home/cys/.codex/skills/build/scripts/build.py collect --repo /home/cys/core/projects/udb-research --catalog /tmp/research7-build-catalog.json --target research7`；`/tmp/research7-build-collect.json`。
- Build execute相同repo/catalog/target：status success，`/tmp/research7-skeleton-build.json`；骨架unused參數與既有nullable warnings保留，無編譯error。
- RED：`python3 /home/cys/.codex/skills/test/scripts/test.py run --repo /home/cys/core/projects/udb-research --state-root /tmp/research7-red-state --type dotnet --project src/cli/tests/IPWeb.ResearchImport.Cooperative.Tests/IPWeb.ResearchImport.Cooperative.Tests.csproj`。`/tmp/research7-red.log`，79實際測試、63 FAIL、16 PASS、0 skip；內部dotnet exit1，wrapper exit0不代表GREEN。FAIL為NotImplementedException或pipeline投影其錯誤；例如Source_company_produces_one_parent_four_ordered_children_with_exact_money尚無Rules實作；Unknown_school_has_exact_public_source_location_and_no_write預期UniversityNotFound卻收到CooperativeValidateStage skeleton；Warning_survives_later_numeric_failure_in_same_rules_stage因新stage尚未處理沒有warning。16 PASS是共享reader安全拒絕、既有persistence collision、常數／介面控制組，非研7業務已完成。
- 研6控制：同test skill、project SpinOut.Tests，`/tmp/research7-control.log`，67 PASS／0 FAIL／0 skip。
- Roslyn：正式reproduce/collect.py從三project實際MSBuild取得Compile/ReferencePath/Analyzer/defines/lang，`/tmp/research7-skeleton-inputs`；ExecutionScanner→`/tmp/research7-skeleton-roslyn.json`。architecture.py skeleton比對獨立Expected，型別／七泛型binding／唯一executor、definition皆無偏移；skeleton-graph.json保留完整facts。

Expected來源是先鎖contract，不由Observed反推。待root Gate2 review Expected與骨架後才填充。
