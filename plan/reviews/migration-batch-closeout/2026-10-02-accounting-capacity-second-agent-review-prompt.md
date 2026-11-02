# Capacity batch final review

Review only; do not edit. Verify staged runtime, contracts, fixture tests, facts and board against `2026-10-02-accounting-capacity-review.md`. Scope is shared Int32 allocation and financial serial hardening; no other dirty paths belong to this batch.

Two runtime paths: `ISysSequenceService.cs` and `SqlFinancialSituationPersistence.cs` under CLI Infrastructure/Persistence. Contracts: shared-sys-sequence1.0, financial persistence2.1.1 and narratives/changelog. Three integration code files: LocalSqlDatabase, SequenceCapacitySqlTests, FinancialSituationCapacitySqlTests, plus LOCAL_SQL_TESTS.md. Evidence: board, capacity-facts and this review packet.

Compiled red5fail/2pass; independent postfill architecture gate PASS, 266 unchanged bindings; final sequential .NET1859pass/9skip/0fail, Python245pass, CLI/solution build0diagnostics, three financial source two-run parity22/21/100. First test run conflicted with source replay reset and was invalidated; final full sequential run passes. Check actual event files/TRX and graphs referenced by facts, not just narrative.

Check checked arithmetic timing before array/Bulk, unchanged query/locks/transaction/key formatting; local master opt-in, only owned GUID DB cleanup, self-contained schema/seed and durable cross-connection main17/LOG18 verification. Intentional deviations: invalid count/current rejected and zero count no UPDATE. Legacy allocator was also Int32 unchecked, not claimed overflow-safe. Existing task-coupled tests only reviewed, not removed/refactored. Final verdict and any blockers requested.
