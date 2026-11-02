# 研6骨架、有效RED與Expected審查

Contract 1.0.0先鎖版 SHA `a78c031817c6cee89d8a7abcbd7eb8cfbf6f6513979addbc290268451d546736`；Gate1 root receipt為 `root-contract-review.md`。本階段業務stage/query/command/provider均 NotImplementedException，僅資料型別、Seed編排與入口接線。

- Build：`python3 /home/cys/.codex/skills/build/scripts/build.py collect --repo /home/cys/core/projects/udb-research --catalog /tmp/research6-build-catalog.json --target research6`，exit0，receipt `/tmp/research6-build-collect.json`。
- Build execute 同repo/catalog/target，exit0，`/tmp/research6-skeleton-build2.json`，SUCCESS，build log `/tmp/build-log-tg7snj8_.json`。
- RED：`python3 /home/cys/.codex/skills/test/scripts/test.py run --repo /home/cys/core/projects/udb-research --state-root /tmp/research6-red-state-final --type dotnet --project src/cli/tests/IPWeb.ResearchImport.SpinOut.Tests/IPWeb.ResearchImport.SpinOut.Tests.csproj`；skill process exit0，但內部dotnet runner exit1、primary_verification failed、tests_passed false。實際58執行、57FAIL、1PASS（Seed接口控制組）、0skip。保存 `/tmp/research6-red-final.log`，不可把wrapper exit0當GREEN。
- RED第一次53FAIL/5PASS曾發現4個collision拒絕測試缺精確error code，已加OutputInputCollision assertion重新執行；final 57FAIL是功能未填的有效RED，不是编譯失敗。
- Expected：`architecture.py expected` 由locked Contract宣告型別/七binding/edges exclusive-create，SHA `70ce52770d0db1cdcef6f10907a85af827c6c0837e71acb3fbc4df46c21185e7`。
- Roslyn：3個實際MSBuild Compile/ReferencePath/Analyzer/LangVersion/DefineConstants input位於 `/tmp/research6-skeleton-roslyn-inputs`；既有 `ExecutionScanner.csproj` 重新執行，`/tmp/research6-skeleton-roslyn.json`，semantic errors0。`architecture.py skeleton --roslyn ...` exit0，32 scope types、7bindings、34calls、差異0；`skeleton-graph.json` SHA `9e0dd482f85a90c9cb39d51075bbd37807ac6588d84140092e585b62ca278a63`。
- 骨架source hash snapshot：`/tmp/research6-skeleton-source-hashes.json`。

本階段尚無實作、Observed GREEN或資料驗收。Expected須root審查鎖定後才填充，不能將骨架semantic符合宣稱為實際業務或SQL驗收。

Root增補審點：date/merged拒絕、row width及unknown校Public ValidationIssue row/code/field已增加RED；SQL schema負向須真SQL，逐項列於sql-test-packet.md，不增加測試專用runtime抽象。最終補完整RED記錄見下。

最終完整RED：同test skill命令，state-root改`/tmp/research6-red-state-complete`，log `/tmp/research6-red-complete.log`；62項執行、61FAIL、1接口控制組PASS、0skip；內部dotnet exit1，wrapper exit0。新增case均因尚未填充而FAIL。Expected與骨架source未因本次test增補改動。
