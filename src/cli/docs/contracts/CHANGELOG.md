# CLI Contracts Changelog

Document metadata:
- Version: 1.118.0
- Status: implemented
- Last updated: 2026-11-02
- Changelog:
  - 1.118.0 / 2026-11-02: Integrate teacher history and normalization 3.3; preserve all five profiles, teacher provenance and school projection artifact guards.
  - Teacher branch history (original branch-local versions; retained, not renumbered):
    - 1.108.0 / 2026-10-03: Formalize teacher prepared-age derived-report contract 1.0.0; age mapping composes existing rank buckets, retains unknown age0/NULL label and validates all27 view columns without a new importer.
    - 1.107.0 / 2026-10-03: Formalize teacher prepared-total derived-report contract 1.0.0 from approved candidate 0.0.3; pure 14-field oracle, exact 25-column SQL parity and unchanged importer. No new writer or raw reimport.
    - 1.106.0 / 2026-10-03: Accounting preprocessor 3.0.1 formally binds teacher metadata-only profile and four JSON schemas; complete manifest schema and validate real products without changing shared mechanics.
    - 1.105.0 / 2026-10-03 amendment: Teacher 1.0.5 explicitly projects integer YEAR/SEMESTER as varchar(11) for the readonly period string record; preserve order and Rules comparison.
    - 1.105.0 / 2026-10-03 amendment: Teacher 1.0.4 reuses shared ImportRequest/Seed support; absolute manifest source path, non-truncating normalized row reader and invariant 19-character audit date are required before correction red/fill.
    - 1.105.0 / 2026-10-03: Add teacher integration 1.0.0 mapping-review contract before red/fill; preserve legacy value/default/query behavior and scope approved canonical ranks to newly imported rows.
  - 1.117.0 / 2026-11-02: Integrate school and master histories; normalization 3.2 preserves school and research dispatch, shared source-oracle corrections, and both branches' acceptance boundaries.
  - School branch history (original branch-local versions; retained, not renumbered):
    - 1.105.0 / 2026-10-03: Lock school1-1 fees/charges contract before red and fill; retain text ranges, first-wins grain, shared-current university lookup with empty fallback, ordered school-system lookup, and independent DB identity assumption.
      - School0.5: acceptance-only independent raw-source oracle; process-bound replay/rollback evidence and guarded readonly local-Docker transport. Runtime behavior unchanged.
  - 1.116.0 / 2026-10-21: Integrate research and accounting histories; preserve source-oracle normalization, identity acceptance rules and research contracts.
  - Research branch history (original branch-local versions; retained, not renumbered):
    - 1.109.0 / 2026-10-05: Research authorization contract 1.0.1 locks two latest 11410 third-delivery profiles (data113), strict exact Int32 counts with structured InvalidCount, all-school snapshot and seven-stage/15-column transaction boundary; one-way original numeric to normalized text retains exact source lexical authority; offline schema/reference limits retained.
    - 1.108.0 / 2026-10-05: Research cooperative contract 1.0 locks category2, nine-column source profiles and seven Seed roles sharing the existing SpinOut read/query/persistence boundary; formal schema/reference remain unverified.
    - 1.107.0 / 2026-10-05: shared.university_lookup 3.0 removes presentation CURRENT eligibility for all source imports while retaining active/non-old master, existing four-character matching, DISTINCT candidates and per-report missing behavior. Exact-ID lookup is unchanged. Independent oracles and isolated SQL boundaries updated; historical formal evidence is not upgraded.
    - 1.106.0 / 2026-10-05: Research teacher-research-sponsor contract 1.1 locks seven stages, exact normalized-ID active/non-old source-school lookup, missing/ambiguous fail-before-write, Int32 warning semantics and nine-sponsor expansion. Historical 1.0 expected remains unchanged. Two real Excel profiles passed isolated twenty-column replay/rollback; formal schema/reference remain NOT_VERIFIED.
    - 1.105.0 / 2026-10-03: Research first-slice contract 1.2 binds original source identity through hash-verified normalization manifests, new-only JSON output, and provider-independent fifteen-column plans; root-reviewed 1.1 places readonly lookup snapshots in ReadSource. Shared normalization 3.1 adds research profile metadata without algorithm changes. Full green passed; isolated source/SQL acceptance remains pending.
  - 1.115.1 / 2026-10-03: Financial identity acceptance1.0.1 aligns current-school predicate and DISTINCT key/name ambiguity with runtime; owned SQL fixtures explicitly use Chinese_Taiwan_Stroke_CI_AS.
  - 1.115.0 / 2026-10-03: Financial identity acceptance1.0 and persistence2.2 define pre-state upsert/LOG validation, dual-mode identity SQL fixtures and readonly verifier v3; runtime unchanged.
  - 1.114.0 / 2026-10-03: Accounting identity-acceptance1.0 and four persistence3.0 restore database-owned identity, independent source oracles and identity-backed rollback fixtures; formal schema equivalence remains unclaimed.
  - 1.113.0 / 2026-10-02: Accounting test-delivery1.0 requires case-owned SQL fixtures, durable mixed commit and reusable source oracle without task dependencies.
  - 1.112.1 / 2026-10-02: Declare shared SYS_SEQ Int32 capacity and financial-situation serial overflow guards before implementation.
  - 1.112.0 / 2026-10-02: Runtime2.0 removes accounting lookup selector; cash-flow5.0 and tuition2.0 synchronize CLI options, direct Seed and report parser authority.
  - 1.111.0 / 2026-10-02: Financial-situation persistence2.1 schema constraints and complete mixed insert/log/update materialization.
  - 1.110.1 / 2026-10-02: Financial-situation persistence 2.0.1 preserves varchar audit date in query and LOG, without expanding schema scope.
  - 1.110.0 / 2026-10-02: Financial-situation 2.0 source-grain Rules/Shape contract and user-ratified current ACTIVE=N school-group upsert; persistence runtime unchanged.
  - 1.109.0 / 2026-10-02: Private-capital-expenditure import/persistence 2.0 source-grain Rules, Shape expansion, allocated SQL primary key and schema constraints.
  - 1.108.0 / 2026-10-02: Private-current-expenditure 2.0 proposed source-grain/Shape, approved ToEven and persistence/schema amendments before red-first.
  - 1.107.0 / 2026-10-02: Private-all-incomes 2.0 source-grain/Shape roles and persistence allocation/schema amendment before red-first.
  - 1.106.0 / 2026-10-02: Related-ratio 2.0.0 proposes source-grain Rules and Shape-owned expansion; explicit breaking intermediate trace counts, contract before red/fill.
  - 1.105.0 / 2026-10-02: Accounting runtime 1.2.2 declares ten readonly-query Rules stages Effect; metadata-only identity gate, no business or query changes.
  - 1.104.0 / 2026-10-02: Integrate master institutional-evaluation commands and history without dropping student migrations; retain separately approved normalized-ID lookup and move its verifier under tools/acceptance.
  - 1.103.0 / 2026-10-02: STUDB suspension0.3 role contract before fill; typed year ownership, true Shape capacity, checked adapter.
  - 1.102.0 / 2026-10-02: STUDB student statistics0.2 role contract before fill; source program payload and Shape fixed-code mapping.
  - 1.101.0 / 2026-10-02: STUDB dropout0.3.0 moves typed-source year invariant to Rules and adds Shape key capacity plus checked allocator before fill.
  - 1.100.0 / 2026-10-02: Foreign0.5.0 amends private business grammar, internal source header utility, signed legacy numbers, Shape capacity/representation, unsorted master and checked key before implementation.
  - 1.99.0 / 2026-10-02: Accommodation0.3.0 amends period role, Shape-owned target percent quantization/capacity and checked allocated sequence before implementation.
  - 1.98.0 / 2026-10-02: Assistance0.2.0 moves business period validation to Rules and adds checked allocated-key bounds before implementation.
  - 1.97.0 / 2026-10-02: Registration three-slice role, readonly period queries, numeric/text capacity and repeat-import sequence amendment before implementation.
  - 1.96.0 / 2026-10-02: Four existing SIRD contracts amend role/query boundaries, checked offsets and exact COUNT schema; only study department target text uses pinned NFKC.
  - 1.95.0 / 2026-10-02: Internship institution/situation contract1.2.0 role, query, capacity and materialization amendment.
  - 1.87.0 / 2026-10-01: Corrected suspension/dropout JSON artifact identity and added regression coverage.
  - 1.86.0 / 2026-10-01: Added in-student contract with faithful converter defaults, fixed eight legacy codes and zero-row preservation.
  - 1.85.0 / 2026-10-01: Added STUDB dropout contract after explicit source-header typo and broken alternate-entry supersession decisions; full eight-count canonical path reuses existing HEIP query port.
  - 1.84.0 / 2026-10-01: Added STUDB suspension contract with source-year113 metadata, strict counts, SYS_HEIP education lookup, explicit legacy sequence collision correction and user-authorized simulated-reference scope.
  - 1.83.0 / 2026-10-01: Accommodation 0.2 explicitly records user-authorized simulated CITY acceptance through existing bootstrap input; real-reference signoff remains NOT_RUN, with rebuild/replay migration boundary.
  - 1.82.0 / 2026-10-01: Added STAT accommodation contract with two source profiles, one Seed write boundary, numeric/lookup legacy rules and explicit official CITY seed prerequisite.
  - 1.81.0 / 2026-10-01: Added student SIRD_ASSISTANCES_FOR_STUDENT contract, explicit source, seven-role boundaries, numeric legacy semantics and acceptance dependency inventory.
  - 1.80.0 / 2026-06-05: Closed the student `STAT_STUDENT_RETENTION_RATE_STATISTICS` slice contract with shared bootstrap acceptance, container run-dir override, and exact write-plan / DB parity.
  - 1.79.0 / 2026-06-05: Added the student `STAT_STUDENT_RETENTION_RATE_STATISTICS` slice contract with grouped-header normalization, five-system row expansion, fixed `DATA_SOURCE=STUDB`, and the current lookup-auth acceptance blocker.
  - 1.78.0 / 2026-06-04: Closed the student graduate shared-slice contract with shared bootstrap acceptance, `113/2` period convergence, and derived `學2-2` university parity.
  - 1.77.0 / 2026-06-03: Added the student `STAT_DROP_OUT_STUDENT_STATISTICS` slice contract with normalized-workbook SOP, same-slice derived university summary, dual-period subtotal parity, and shared bootstrap acceptance facts.
  - 1.76.0 / 2026-06-03: Added the student `STAT_SUSPEND_STUDENT_STATISTICS` slice contract with normalized-workbook SOP, same-slice derived university summary, alphanumeric university-id preservation, and shared bootstrap acceptance facts.
  - 1.75.0 / 2026-06-02: Added the student `STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS` slice contract with normalized-workbook SOP, school-level no-website parity, feature-header aliasing, and shared bootstrap acceptance facts.
  - 1.74.0 / 2026-06-02: Added the student `STAT_SYSTEM_REGISTRATION_RATE_STATISTICS` slice contract with normalized-workbook SOP, legacy `WEB_SITE='-'` parity, 4-decimal rounding, and shared bootstrap acceptance facts.
  - 1.73.0 / 2026-06-02: Closed the student `STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS` slice contract with shared bootstrap acceptance, `UNI-1085` lookup restoration, and full write-plan / DB parity.
  - 1.72.0 / 2026-06-02: Added the student `STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS` slice contract with `學12-1` normalization, legacy published-row filtering, real-workbook JSON replay, and local scratch MSSQL acceptance bindings.
  - 1.71.0 / 2026-05-30: Added the student `STAT_FOREIGN_STUDENT_STATISTICS` slice contract with three-sheet aggregation, HEIP target bindings, scientific-notation percent parsing, and local scratch acceptance evidence.
  - 1.70.0 / 2026-05-30: Closed the student `SirdDelayGraduationStatistics` slice contract with acceptance DB bindings, HEDB merged-cell materialization evidence, `UNI-` bootstrap alignment, and dual-source JSON/MSSQL acceptance facts.
  - 1.69.0 / 2026-05-30: Added the student `SirdDelayGraduationStatistics` slice contract with dual-source normalization, 5-row HEDB grouped header flattening, Chinese STATUS → Y/N conversion, 10-factor expansion, COLLEGE_NAME correctness guard, and `SEQ_RPT` allocation bindings.
  - 1.68.0 / 2026-05-29: Added the student `SirdStudySituationStatistics` slice contract with dual-source normalization, merged-title matching, tail synthetic columns, 4-row study-kind expansion, and exact `SEQ_RPT` allocation bindings.
  - 1.67.0 / 2026-05-28: Added the student `SirdInternationalUniversityCooperation` slice contract with dual-source normalization, 4-row item expansion, decimal-string amount parsing, and exact `SEQ_RPT` allocation bindings.
  - 1.66.0 / 2026-05-28: Added the student `SirdJointDualDegreeStudentsStatistics` slice contract with dual-source normalization, exact single-table persistence, and legacy blank-field fallback bindings.
  - 1.65.0 / 2026-05-27: Added the student `SirdGraudatedMasterAndDoctorateThesis` slice contract with dual-source normalization, master/detail persistence, scientific-notation percentage parsing, and acceptance DB bindings.
  - 1.64.0 / 2026-05-27: Added the student `SirdCollegeGrandPeopleStatisticsAndDegreeInfo` slice contract with dual-source normalization, single-table persistence, and acceptance DB bindings.
  - 1.63.0 / 2026-05-27: Added the student `SirdParticipationStatisticscs` slice contract and extended the shared acceptance bootstrap contract with `SYS_RPT_MST` seed / verify support for `RPT_MST_KEY`-backed slices.
  - 1.62.0 / 2026-05-27: Added the student `學19` moe part-time assistant avg-salary slice contract with dual-source normalization, twelve-row expansion, exact `SEQ_RPT` allocation, and single-table persistence.
  - 1.61.0 / 2026-05-27: Added the student `學18` moe part-time assistant implementation slice contract with grouped-header normalization, NULL-to-zero coercion, and single-table persistence.
  - 1.60.0 / 2026-05-26: Added the student `學17` moe part-time assistant slice contract with dual-source normalization, single-table persistence, and acceptance DB bindings.
  - 1.59.0 / 2026-05-26: Added the student `學20` internship situation slice contract with dual-source normalization, three-table persistence, and acceptance DB bindings.
  - 1.58.0 / 2026-05-26: Closed the student `學21` internship institution slice with dual-source normalization, JSON/MSSQL acceptance evidence, and contract bindings.
  - 1.57.0 / 2026-05-26: Added shared bootstrap support for slice-level `SYS_SYSTEM_DET` seed overrides and Traditional Chinese acceptance DB collation.
  - 1.56.0 / 2026-05-26: Remediated the first student STAT slice to use Python normalization artifacts as the SOP primary path and added student normalization schemas.
  - 1.55.1 / 2026-05-25: Closed the first student STAT slice with Tier B production-equivalent acceptance DB parity sign-off and updated its contract bindings.
  - 1.55.0 / 2026-05-22: Added the first student STAT import contract for `學1-1 -> STAT_STUDENT_STATISTICS`.
  - 1.54.1 / 2026-05-21: Bound school17 shared bootstrap seed to the `UNI-` university key prefix after renderer-based MSSQL acceptance rerun.
  - 1.54.0 / 2026-05-21: Implemented the shared MSSQL acceptance DB bootstrap renderer and standardized generated bootstrap artifacts.
  - 1.53.0 / 2026-05-20: Added shared acceptance DB bootstrap contract and school17 acceptance DB dependency inventory bindings from the pilot findings.
  - 1.52.1 / 2026-05-20: Synced 校17 teacher-teaching-ratio import contract options with CLI behavior and bound additional quality guards required by the shared SOP.
  - 1.52.0 / 2026-05-20: Added 校17 school teacher-teaching-ratio import and dual-table persistence contracts.
  - Master branch history (original branch-local versions; retained, not renumbered):
    - 1.57.0 / 2026-09-01：新增 production 原子替換的全交易 rollback preview、新連線回復驗證、可恢復的 commit receipt、共享 sequence 判讀及 SQL Server stored procedure definition canonical 比對規則。
    - 1.56.0 / 2026-08-31：新增 production View 明示單一交易、rollback／commit 新連線 parity，以及 code page 950 `VARCHAR` 的 Unicode＋raw bytes 雙重驗證規則。
    - 1.55.0 / 2026-08-31：新增 G2 production candidate 的 live View 隔離前置條件；`ACTIVE=N` 寫入若仍會改變查詢輸出，必須在寫入前停止。
    - 1.54.0 / 2026-08-31：將校務評鑑正式寫入前置條件收斂為 Docker Test MSSQL 兩輪實寫、替換 rollback、清場與 teardown，並把 production 寫入移至獨立 G2。
    - 1.53.0 / 2026-08-31：新增 `tvedb-cycle2-1150626` 校務評鑑 profile、20 校 × 5 項差異批次規則，以及唯一啟用非舊校的學校查詢契約。
    - 1.52.1 / 2026-07-14：釐清校務評鑑的學校查詢應先正規化，再由 `UniversityQueryService` 精確解析，並移除錯誤的查詢策略選項。
    - 1.52.0 / 2026-07-13：新增校務評鑑 CLI 匯入契約、敘事連結、既有功能等價規則與驗收條件；驗收完成狀態尚待確認。
  - 1.51.2 / 2026-04-30: Added `ACCOUNTING_FINANCIAL_SITUATION_LOG` as an ERD SSOT entry in the financial situation table document.
  - 1.51.1 / 2026-04-30: Added `ACCOUNTING_FINANCIAL_RATIO` to the ERD-backed accounting MSSQL test database schema list.
  - 1.51.0 / 2026-04-30: Added ERD-backed QueryService support schema generation for the accounting MSSQL test database.
  - 1.50.0 / 2026-04-29: Added direct Seed-stage convergence for `web-address import` and removed its adapter stage wrappers.
  - 1.49.0 / 2026-04-29: Added direct Seed-stage convergence for `private-all-incomes import` and removed its adapter stage wrappers.
  - 1.48.0 / 2026-04-29: Added direct Seed-stage convergence for `private-capital-expenditure import` and removed its adapter stage wrappers.
  - 1.47.0 / 2026-04-29: Added direct Seed-stage convergence for `private-current-expenditure import` and removed its adapter stage wrappers.
  - 1.46.0 / 2026-04-29: Added direct Seed-stage convergence for `financial-situation import` and removed its adapter stage wrappers.
  - 1.45.0 / 2026-04-29: Added direct Seed-stage convergence for `related-ratio import` and removed its adapter stage wrappers.
  - 1.44.0 / 2026-04-29: Added direct Seed-stage convergence for `balance-of-payments import` and removed its adapter stage wrappers.
  - 1.43.0 / 2026-04-29: Added direct Seed-stage convergence for `balance-sheet import` and removed its adapter stage wrappers.
  - 1.42.0 / 2026-04-29: Added direct Seed-stage convergence for `tuitions-fees-income import` and removed its adapter stage wrappers.
  - 1.41.0 / 2026-04-29: Added direct Seed-stage convergence for `cash-flows import` and removed its adapter stage wrappers.
  - 1.40.0 / 2026-04-29: Removed remaining local legacy pipeline residue from `accounting.cli_runtime.environment` analyzer compatibility checks, wrapper naming, and transition-only tests.
  - 1.39.0 / 2026-04-29: Started direct Seed-stage convergence for `accounting.cli_runtime.environment` by removing local `IStage` and rebinding analyzer stage execution checks to `[Stage]`.
  - 1.38.0 / 2026-04-28: Added `Infrastructure.Seed.DataPipeline` adapter-mode adoption for `web-address import` and recorded local executor sunset cleanup.
  - 1.37.0 / 2026-04-28: Added `Infrastructure.Seed.DataPipeline` adapter-mode adoption for `private-all-incomes import`.
  - 1.36.0 / 2026-04-28: Added `Infrastructure.Seed.DataPipeline` adapter-mode adoption for `private-capital-expenditure import`.
  - 1.35.0 / 2026-04-28: Added `Infrastructure.Seed.DataPipeline` adapter-mode adoption for `private-current-expenditure import`.
  - 1.34.0 / 2026-04-28: Added `Infrastructure.Seed.DataPipeline` adapter-mode adoption for `cash-flows import`.
  - 1.33.0 / 2026-04-28: Added `Infrastructure.Seed.DataPipeline` adapter-mode adoption for `tuitions-fees-income import`.
  - 1.32.0 / 2026-04-28: Added `Infrastructure.Seed.DataPipeline` adapter-mode adoption for `balance-sheet import`.
  - 1.31.0 / 2026-04-28: Added `Infrastructure.Seed.DataPipeline` adapter-mode adoption for `balance-of-payments import`.
  - 1.30.0 / 2026-04-28: Added `Infrastructure.Seed.DataPipeline` adapter-mode adoption for `related-ratio import`.
  - 1.29.0 / 2026-04-27: Added `Infrastructure.Seed.DataPipeline` adapter-mode adoption for `financial-situation import` and documented legacy pipeline/test removal gates.
  - 1.28.0 / 2026-04-27: Added W4 `財2-9/114年全部畫面` private CPA audit source profile to the shared `ACCOUNTING_FINANCIAL_SITUATION` import contract.
  - 1.27.0 / 2026-04-24: Marked `ACCOUNTING_FINANCIAL_SITUATION` upsert persistence implemented with 113 update and 114 insert MSSQL acceptance evidence.
  - 1.26.0 / 2026-04-24: Added `ACCOUNTING_FINANCIAL_SITUATION` upsert contract amendment covering existing-row update, LOG snapshot persistence, and inserted-versus-updated result reporting.
  - 1.25.0 / 2026-04-24: Added shared CLI runtime environment contract covering profile selection, named connection resolution, and production readiness gating.
  - 1.24.0 / 2026-04-24: Marked W3 財2-10 balance-of-payments migration implemented with normalized-workbook MSSQL acceptance evidence.
  - 1.23.0 / 2026-04-24: Added W3 財2-10 balance-of-payments import and persistence contracts for the next migration step.
  - 1.22.0 / 2026-04-24: Marked W3 財2-8 private-capital-expenditure migration implemented with normalized-workbook MSSQL acceptance evidence.
  - 1.21.0 / 2026-04-24: Added W3 財2-8 private-capital-expenditure import and persistence contracts for the next migration step.
  - 1.20.0 / 2026-04-24: Marked W3 財2-7 private-current-expenditure migration implemented with normalized-workbook MSSQL acceptance evidence.
  - 1.19.0 / 2026-04-24: Added W3 財2-7 private-current-expenditure import and persistence contracts for the next migration step.
  - 1.18.0 / 2026-04-24: Marked W3 財2-6 private-all-incomes migration implemented with normalized-workbook MSSQL acceptance evidence.
  - 1.17.0 / 2026-04-24: Added W3 財2-6 private-all-incomes import and persistence contracts for the next migration step.
  - 1.16.0 / 2026-04-24: Marked shared W2 財1-6-113 and W2 財1-6-114 financial-situation migration implemented with dual MSSQL acceptance evidence.
  - 1.15.0 / 2026-04-24: Added shared W2 財1-6-113 and W2 財1-6-114 financial-situation import and persistence contracts for the next migration step.
  - 1.14.0 / 2026-04-24: Marked W2 財1-5 related-ratio migration implemented with real MSSQL acceptance evidence.
  - 1.13.0 / 2026-04-23: Added W2 財1-5 related-ratio import and persistence contracts for the next migration step.
  - 1.12.0 / 2026-04-23: Marked shared W2 財1-4 and W3 財2-4 web-address migration implemented with real MSSQL acceptance evidence.
  - 1.11.0 / 2026-04-23: Added shared W2 財1-4 and W3 財2-4 web-address import and persistence contracts for the next migration step.
  - 1.10.0 / 2026-04-23: Marked W1 財2-3 balance-sheet migration implemented with real MSSQL acceptance evidence.
  - 1.9.0 / 2026-04-23: Added W1 財2-3 balance-sheet import and persistence contracts for the next migration step.
  - 1.8.0 / 2026-04-23: Added W1 財2-2 tuitions-fees-income import and persistence contracts for the next migration step.
  - 1.7.0 / 2026-04-23: Added quality assurance review evidence, dry-run conflict guard, and mutation testing baseline for cash-flow CLI.
  - 1.6.0 / 2026-04-23: Added source-to-MSSQL value and numeric-sum acceptance verification for cash-flow persistence.
  - 1.5.0 / 2026-04-23: Added legacy equivalence corrections for cash-flow persistence and lookup behavior.
  - 1.4.1 / 2026-04-23: Tightened cash-flow persistence data model naming to exact ImportExcel/table column names.
  - 1.4.0 / 2026-04-23: Added cash-flow persistence port and report persistence contracts.
  - 1.3.0 / 2026-04-23: Added local accounting import MSSQL test database bootstrap contract.
  - 1.2.0 / 2026-04-23: Converted contract YAML to machine-only structure and moved human-readable semantics into narrative bindings.
  - 1.1.0 / 2026-04-23: Added related contract governance documents to the tracked version set.
  - 1.0.0 / 2026-04-23: Established the CLI contracts changelog.

This changelog tracks contract document versions under `src/cli/docs/contracts`.
Contract YAML changelog entries are structured as version, date, category,
change set, and binding reference. Human-readable details live here and in the
narrative binding documents.

## teacher.stat_teacher_integration.import

### 1.0.0 - 2026-10-03

教1-2依統計處17欄整合來源進22欄raw table，七階段Seed、ReadSource readonly snapshots與pure Rules、legacy default／first lookup保持。本次核准三rank canonicalization只作用於新列，不更新舊列、不發布ACTIVE。Identity與business sequence獨立，正式metadata未核；contract／QA mapping gate待審，尚非實作完成。

1.0.1：依root跨線review沿用既有--manifest，原source可讀及source/output SHA驗證先於reference IO；移除尚未實作的獨立original-source-path選項草案。學校採使用者統一Current/nonold/unique查詢決策，不保留舊current:false旁路；period仍保留first。

1.0.2：JSON output限新路徑、ReadSource preflight與FileMode.CreateNew共同防覆寫來源；兩provider共用Prepare固定欄，JSON明示完整22欄投影，隔離CP950/collation不升格formal。

1.0.3：root核准report-owned OpenXML reader，固定flat首列表頭與實體Blank停止；不沿用shared whitespace/metadata停止，先新增physicalblank／emptystring／formula red。
## school.fees_charges_standards.import

### 0.1.0 - 2026-10-03

Contract／QA review 後、red 前鎖定校1-1。ReadSource owns readonly source/reference DTO，Rules 純業務、Shape 容量與 VARCHAR YEAR、Prepare technical plan，Commit 單一 JSON/MSSQL port。兩 profile、文字費用、shared-current lookup 差異與 offline identity 假設明列；正式 schema／驗收尚未完成。

0.2.0 provenance amendment（追加 red 前）：既有 --manifest 為校1-1必填，ReadSource先驗原始sourcePath可讀及source/output SHA-256，再lookup；分類以原完整來源路徑而非normalized檔名。Root與research cross-review已核准此protocol。

0.3.0 review amendment（追加 red 前）：ReadSource effect clock沿immutable DTO傳遞；Prepare完整17欄provider-independent plan，SQL只替換實際business key。JSON output強制fresh+CreateNew防source覆寫；CP950離線collation假設與bootstrap核對明列。

Shared preprocessor 3.1.0（追加 red 前）：新增school schema dispatch，沿用同一normalize_excel與engine；不新增專屬腳本或資料轉換。

School0.4.0 clarification（追加red前）：legacy row.Cells physical Blank與顯示空白不同；readonly reader不以空字串／空白文字／formula終止，已觀察兩份來源皆無blank row。

## shared.acceptance_db.bootstrap

### 1.3.0 - 2026-05-27

Change type: minor, `RPT_MST` bootstrap extension.

- Added `SYS_RPT_MST` to the shared baseline reference tables so generated acceptance DBs can satisfy `RPT_MST_KEY` lookup dependencies without hand-edited SQL.
- Extended renderer seed / verify / lookup-smoke generation to cover `SYS_RPT_MST`, alongside the existing `SYS_B_PERIOD`, `SYS_SEQ`, `SYS_B_UNIVERSITY`, `SYS_SYSTEM_DET`, and view baseline.
- Recorded the first consuming slice as student participation (`SIRD_PARTICIPATION_STATISTICS`), which replays `113/2` source data through a seeded `RPTMST1132` acceptance row.

### 1.2.0 - 2026-05-26

Change type: minor, renderer capability extension.

- Added slice-level `acceptance_db.reference_seed_overrides.system_det_rows` so report slices can render deterministic local `SYS_SYSTEM_DET` lookup rows without hand-editing generated SQL.
- Updated generated create-database SQL to use `Chinese_Taiwan_Stroke_CI_AS`, preserving zh-TW `varchar` lookup values such as `SYS_SYSTEM_DET.SYSTEM_NAME`.

### 1.1.1 - 2026-05-21

Change type: patch, slice override support.

- Added renderer support for `acceptance_db.university_key_prefix`, defaulting to `UT-` while allowing school17 to bind `UNI-`.

### 1.1.0 - 2026-05-21

Change type: minor, implemented tooling.

- Implemented `src/cli/tools/bootstrap_acceptance_db.py` as the shared MSSQL acceptance DB bootstrap renderer.
- Added the shared `src/cli/tools/acceptance_db/university_seed.py` module so the accounting first-adopter wrapper and shared renderer use the same deterministic `學校清單` seed parser.
- Standardized generated artifacts: create-database SQL, shared reference schema SQL, slice target schema SQL, reference seed SQL, reset SQL, bootstrap verify SQL, optional local connection override, and `bootstrap-summary.json`.
- Required SHA-256 provenance for contracts, ERD sources, source workbooks, and generated non-secret outputs in the renderer summary; local connection override hashes are redacted because those files contain credentials.

### 1.0.0 - 2026-05-20

Change type: initial contract baseline.

- Added shared acceptance DB bootstrap governance for cross-report MSSQL acceptance.
- Declared shared baseline reference tables, including `SYS_B_UNIVERSITY`, `SYS_B_PERIOD`, `SYS_SEQ`, `SSYS_COMBOBOX_LIST`, `OPENDATA_B_SBRD_UNIVERSITY_MTL`, and `SYS_SYSTEM_DET`.
- Bound slice dependency inventory, bootstrap verification, planned tooling design, and evidence tier definitions.
- Bound semantic details to `narratives/shared-acceptance-db-bootstrap.md`.

## school.teacher_teaching_ratio.import

### 1.3.0 - 2026-05-21

Change type: patch, acceptance DB seed binding.

- Added `acceptance_db.university_key_prefix: UNI-` for school17 so generated `SYS_B_UNIVERSITY` seed matches the accepted school17 source replay artifact.
- Recorded the shared bootstrap renderer rerun against container DB `IPWEB_SCHOOL17_ACCEPTANCE_IT`, with `146 / 146` primary rows, `584 / 584` detail rows, matched numeric sums, and no verifier mismatches.

### 1.2.0 - 2026-05-20

Change type: minor, documentation/acceptance governance.

- Added acceptance DB dependency inventory bindings for the school17 pilot.
- Recorded `SYS_B_UNIVERSITY`, `SYS_B_PERIOD`, and the two SIRD target tables as actual current call-site dependencies.
- Recorded `SYS_SEQ`, `OPENDATA_B_SBRD_UNIVERSITY_MTL`, and `SYS_SYSTEM_DET` as shared baseline readiness dependencies that are not used by the current school17 call-site.
- Bound evidence tier wording to distinguish source-copy replay parity from mounted-source direct comparison.

### 1.1.0 - 2026-05-20

Change type: minor, backward compatible.

- Added optional `--university-lookup legacy|dapper` to the machine-readable command contract.
- Bound structured-failure command guards for invalid lookup mode and dry-run plus MSSQL target conflict.
- Bound JSON artifact provider, dual-table SQL commit, and dual-table fail-stop quality guards to the contract narrative.

### 1.0.0 - 2026-05-20

Change type: initial contract baseline.

- Added the 校17 CLI import contract for `SIRD_REGULAR_ADJUNCT_TEACHER_RATIO` and `SIRD_REGULAR_COURSE_TEACHING_ALLOCATION`.
- Bound ImportExcel reverse-analysis evidence from `FrmStatTeacherTeachingRatio`, `CreateTeacherTeachingRatioCommand`, and `BatchInsertTeacherTeachingRatioCommand`.
- Bound accepted source shapes for both legacy single-row headers and 156 course-network multi-row header blocks.
- Bound semantic details to `narratives/school-teacher-teaching-ratio.md`.

## student.stat_foreign_student_statistics.import

### 0.4.0 - 2026-10-01

Change type: restore existing seven-stage architecture.

- Moved target-row expansion to ShapeTarget; ApplyBusinessRules now returns one typed ruled object per source row and retains numeric/key validation.
- Removed the cross-role public helper API and duplicate outcome path; each stage owns its implementation.
- Split report-master SQL into QueryService/read-only DTO and retained the original predicate and lookup error mapping.
- Added role-cardinality, optional identity counts and resolver boundary regression checks. Historical live DB acceptance is not refreshed by these fixture tests.

### 0.3.0 - 2026-06-10

Change type: behavior fix with contract/test refresh.

- Restored legacy-equivalent `ForeignTotal` male/female persistence for `學3-7` (`StudentsByNationAndGrade`) instead of validating `合計` then dropping it.
- Updated sheet expansion binding to `學3-7: 1:10` and refreshed sequential acceptance projections to total `488766` (`RPT_SEQ=0..488765`, `SEQ_RPT.NOW_VALUE=488766`).
- Added acceptance bootstrap SQL renderer coverage for the foreign-student slice contract and SQL/Excel alignment assertions for by-grade rows.

### 0.2.0 - 2026-05-30

Change type: patch, acceptance closeout and normalization binding.

- Rebound the slice to use `normalize_student_excel.py` plus `student-normalization.headers.json` as the SOP primary path.
- Recorded the three-workbook sequential acceptance facts: `9642 -> 144630`, `6612 -> 52896`, `29124 -> 232992`, total `430518`.
- Bound shared bootstrap acceptance DB facts for `IPWEB_STAT_FOREIGN_STUDENT_IT`, including `UNI-` university keys, `RPTMST1141`, `RPT_SEQ=0..430517`, and `SEQ_RPT.NOW_VALUE=430518`.
- Recorded the production-DDL fix where MSSQL persistence must derive persisted `RPT_SEQ` from the allocated `SEQ_RPT` key range during sequential imports.

### 0.1.0 - 2026-05-30

Change type: initial contract baseline.

- Added the student foreign-student-statistics CLI import contract for `SRC-STAT-P3 / 學3-1~4, 學3-5, 學3-7 -> STAT_FOREIGN_STUDENT_STATISTICS`.
- Bound three-sheet aggregation, direct raw-workbook ingestion, HEIP target-table persistence, raw `GRADE` preservation, and scientific-notation percentage parsing.
- Recorded the current local scratch acceptance dependency set: `SYS_B_UNIVERSITY`, `SYS_RPT_MST`, `SYS_SEQ`, and `STAT_FOREIGN_STUDENT_STATISTICS`.
- Bound semantic details to `narratives/student-stat-foreign-student-statistics.md`.

## student.stat_department_registration_rate_statistics.import

### 0.1.0 - 2026-06-02

Change type: initial contract baseline.

- Added the student department-registration-rate CLI import contract for `SRC-STAT-P3 / 學12-1 -> STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS`.
- Bound the normalized-workbook SOP, raw compatibility path, legacy `Published == 1` filter, 2-decimal percent rounding parity, and named-entity preservation.
- Recorded current real-workbook JSON replay facts: `8023` source rows, `7991` prepared rows, `0` issues, with `18` unpublished rows and `14` active-university lookup misses for `UNIVERSITY_ID = 1085`.
- Bound the current acceptance state as `JSON_ACCEPTED` with local MSSQL still pending; the replay currently uses a temporary lookup DB with `UNI-<UNIVERSITY_ID>` plus `114/1 -> PERIOD-114-1`.

## student.stat_system_registration_rate_statistics.import

### 0.1.0 - 2026-06-02

Change type: initial contract baseline.

- Added the student system-registration-rate CLI import contract for `SRC-STAT-P3 / 學12-2 -> STAT_SYSTEM_REGISTRATION_RATE_STATISTICS`.
- Bound the normalized-workbook SOP, raw compatibility path, absence of Published filtering, fixed `WEB_SITE='-'`, and legacy 4-decimal percent rounding.
- Recorded shared bootstrap acceptance facts: `720` source rows, `720` prepared / committed rows, `IPWEB_STAT_SYSTEM_REG_RATE_IT`, `RPT_SEQ=0..719`, `SEQ_RPT.NOW_VALUE=720`, `146` distinct `UNIVERSITY_KEY`, `UNI-1085` rows=`5`, and ordered write-plan / DB parity.
- Bound semantic details to `narratives/student-stat-system-registration-rate-statistics.md`.

## student.stat_student_retention_rate_statistics.import

### 0.2.0 - 2026-06-05

Change type: acceptance closeout.

- Closed `學16 -> STAT_STUDENT_RETENTION_RATE_STATISTICS` with shared bootstrap acceptance DB `IPWEB_STAT_STUDENT_RETENTION_RATE_IT`.
- Recorded the accepted container-database path via generated bootstrap run-dir `appsettings.local.json`, replacing the earlier local lookup-auth failure.
- Bound final replay facts: `147 -> 301`, `139` distinct `UNIVERSITY_KEY`, `RPT_SEQ=0..300`, `SEQ_RPT.NOW_VALUE=301`, and ordered write-plan / DB parity.

### 0.1.0 - 2026-06-05

Change type: initial contract baseline.

- Added the student retention-rate CLI import contract for `SRC-STUDB-1141205 / 學16 -> STAT_STUDENT_RETENTION_RATE_STATISTICS`.
- Bound the grouped-header normalization path, five-system `(DNS, LEVEL, SYSTEM_ID)` expansion, and fixed `DATA_SOURCE = STUDB` to cover the legacy filename-inference bug.
- Recorded current real-workbook normalization facts: `147` data rows, `301` candidate system rows, and blocked local JSON replay due to lookup auth failure (`UniversityLookupUnavailable` / `Login failed for user 'sa'`).

## student.stat_university_registration_rate_statistics.import

### 0.1.0 - 2026-06-02

Change type: initial contract baseline.

- Added the student university-registration-rate CLI import contract for `SRC-STAT-P3 / 學12-3 -> STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS`.
- Bound the normalized-workbook SOP, raw compatibility path, absence of Published filtering, absence of `WEB_SITE` / `DNS` / `LEVEL`, and legacy-compatible 4-decimal percent persistence parity.
- Recorded shared bootstrap acceptance facts: `146` source rows, `146` prepared / committed rows, `IPWEB_STAT_UNIVERSITY_REG_RATE_IT`, `RPT_SEQ=0..145`, `SEQ_RPT.NOW_VALUE=146`, `146` distinct `UNIVERSITY_KEY`, `UNI-1085` rows=`1`, and ordered write-plan / DB parity.
- Bound semantic details to `narratives/student-stat-university-registration-rate-statistics.md`.

## student.stat_suspend_student_statistics.import

### 0.1.0 - 2026-06-03

Change type: initial contract baseline.

- Added the student suspend-student-statistics CLI import contract for `SRC-STAT-P2 / 學13 -> STAT_SUSPEND_STUDENT_STATISTICS`.
- Bound the normalized-workbook SOP, raw grouped-header compatibility path, same-slice derived `STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS`, and the rule that 學基庫 `休學(全)` remains verification-only context.
- Recorded shared bootstrap acceptance facts: `18986` source rows, `348092` prepared rows, `IPWEB_STAT_SUSPEND_STUDENT_IT`, detail `322762` rows, summary `25330` rows, `RPT_SEQ=0..322761 / 0..25329`, `SEQ_RPT.NOW_VALUE=348092`, `148` distinct `UNIVERSITY_KEY`, `summary_parity=0`, and dual-table ordered write-plan / DB parity.
- Bound semantic details to `narratives/student-stat-suspend-student-statistics.md`.

## student.stat_drop_out_student_statistics.import

### 0.1.0 - 2026-06-03

Change type: initial contract baseline.

- Added the student drop-out-student-statistics CLI import contract for `SRC-STAT-P2 / 學14 -> STAT_DROP_OUT_STUDENT_STATISTICS`.
- Bound the normalized-workbook SOP, raw grouped-header compatibility path, same-slice derived `STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS`, and the rule that `退學(全)` stays verification-only context.
- Recorded shared bootstrap acceptance facts: `38989` source rows, `545896` prepared rows, `IPWEB_STAT_DROP_OUT_STUDENT_IT`, detail `506857` rows, summary `39039` rows, `RPT_SEQ=0..506856 / 0..39038`, `SEQ_RPT.NOW_VALUE=545896`, `148` distinct `UNIVERSITY_KEY`, `2913` distinct `DEPARTMENT_ID`, `summary_parity=0`, raw subtotal parity, and dual-table ordered write-plan / DB parity.
- Bound semantic details to `narratives/student-stat-drop-out-student-statistics.md`.

## student.stat_student_statistics.import

### 1.1.0 - 2026-05-26

Change type: patch, normalization remediation.

- Rebound `學1-1` to use the Python preprocessor path (`src/cli/tools/normalize_student_excel.py` + `src/cli/config/student-normalization.headers.json`) as the SOP primary path.
- Kept reader-side raw STAT P3 header-block ingestion only as a compatibility path.
- Added student normalization schema bindings for config, batch result, manifest, and validation report artifacts.
- Recorded the normalized-workbook acceptance rerun with `9642` source rows, `19284` prepared rows, `19284` committed rows, `male_sum = 523821`, `female_sum = 533540`, and `SEQ_RPT = 19284`.

### 1.0.0 - 2026-05-22

Change type: initial contract baseline.

- Added the first student STAT migration contract for `SRC-STAT-P3 / 學1-1 -> STAT_STUDENT_STATISTICS`.
- Bound the STAT P3 raw header block aliases, `計=男+女` invariant, fixed `DATA_SOURCE=STAT`, fixed `STATUS=Normal`, and `學期=1` default.
- Recorded actual acceptance DB call-site dependencies: `SYS_B_UNIVERSITY`, `SYS_B_PERIOD`, `SYS_SEQ`, and `STAT_STUDENT_STATISTICS`; `SYS_SYSTEM_DET` is shared-baseline only for this slice.
- Bound semantic details to `narratives/student-stat-student-statistics.md`.

## student.stat_graduate_student_statistics.import

### 1.0.0 - 2026-06-04

Change type: initial contract baseline.

- Added the graduate shared-slice contract for `SRC-STAT-P3 / 學2-1 -> STAT_STUDENT_STATISTICS`.
- Bound the Python normalization mapping for grouped graduate headers, the raw grouped-header compatibility path, fixed `學期=2`, and six-row `Graduate / MinorGraduate / DoubleMajorGraduate` expansion.
- Recorded `學2-2` as a derived university-view verification context over the same committed raw rows instead of a second importer.
- Bound semantic details to `narratives/student-stat-graduate-student-statistics.md`.

## student.student_internship_institution.import

### 1.1.0 - 2026-05-26

Change type: patch, acceptance closeout and key hardening.

- Decoupled the slice deterministic business key from lookup seed values by hashing `education_system_name` instead of embedding `school_system_id`.
- Recorded dual-source acceptance evidence for HEDB `學21` (`3337 -> 30033`) and TVEDB `學21` (`3344 -> 30096`), including combined MSSQL verification of `6681` parent rows, `53448` detail rows, and matched numeric sums.
- Bound slice-specific `SYS_SYSTEM_DET` acceptance seeds and sequential `rpt_seq` offset behavior required for dual-source MSSQL convergence.

### 1.0.0 - 2026-05-26

Change type: initial contract baseline.

- Added the student internship institution CLI import contract for `SRC-HEDB-INTERNSHIP-20-21` and `SRC-TVEDB-INTERNSHIP-20-21` `學21 -> SIRD_STUDENT_INTERNSHIP_INSTITUTION` / `SIRD_STUDENT_INTERNSHIP_EQUITY`.
- Bound grouped-header normalization, `SYS_B_UNIVERSITY` and `SYS_SYSTEM_DET` lookup dependencies, dual-table persistence, and deterministic identifier policy.
- Bound semantic details to `narratives/student-internship-institution.md`.

## student.student_internship_situation.import

### 1.0.0 - 2026-05-26

Change type: initial contract baseline.

- Added the student internship situation CLI import contract for `SRC-HEDB-INTERNSHIP-20-21` and `SRC-TVEDB-INTERNSHIP-20-21` `學20 -> SIRD_STUDENT_INTERNSHIP_SITUATION` / `SIRD_STUDENT_INTERNSHIP_PERIOD_STATS` / `SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS`.
- Bound 4-row grouped-header normalization, `暑期` to `暑假` aliasing, `全學年實習` headcount semantics, three-table persistence, and deterministic identifier policy.
- Bound semantic details to `narratives/student-internship-situation.md`.

## student.sird_international_university_cooperation.import

### 1.0.0 - 2026-05-28

Change type: initial contract baseline.

- Added the student international university cooperation CLI import contract for `SRC-HEDB-STUDENT-1141201` and `SRC-TVEDB-STUDENT-1141201` `研8` / `學11 -> SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION`.
- Bound title-plus-grouped-header normalization, 4-row item expansion, decimal-like amount parsing, exact `SEQ_RPT` allocation, and minimal acceptance DB dependencies.
- Bound semantic details to `narratives/student-sird-international-university-cooperation.md`.

## student.moe_part_time_student_assistant.import

### 1.0.0 - 2026-05-26

Change type: initial contract baseline.

- Added the student moe part-time assistant CLI import contract for `SRC-HEDB-MOE-ASSISTANT-17` and `SRC-TVEDB-MOE-ASSISTANT-17` `學17 -> MOE_PART_TIME_STUDENT_ASSISTANT`.
- Bound title-row normalization, `學校統計處代碼` / long count-header aliasing, `AWARD` / `LABOR` row expansion, `SYS_B_UNIVERSITY` lookup, and `SEQ_RPT` key allocation.
- Bound semantic details to `narratives/student-moe-part-time-student-assistant.md`.

## student.moe_part_time_student_assistant_implementation.import

### 1.0.0 - 2026-05-27

Change type: initial contract baseline.

- Added the student moe part-time assistant implementation CLI import contract for `SRC-HEDB-MOE-ASSISTANT-18-19` and `SRC-TVEDB-MOE-ASSISTANT-17-19` `學18 -> MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION`.
- Bound 4-row grouped-header normalization, blank-year carry-forward, aggregate-row skipping, `NULL` / blank numeric coercion, five-row expansion, `SYS_B_UNIVERSITY` lookup, and `SEQ_RPT` / `rpt_seq` persistence behavior.
- Bound semantic details to `narratives/student-moe-part-time-student-assistant-implementation.md`.

## student.sird_participation_statistics.import

### 1.0.0 - 2026-05-27

Change type: initial contract baseline.

- Added the student participation CLI import contract for `SRC-HEDB-STUDENT-1141201` and `SRC-TVEDB-STUDENT-1141201` `學19/學15 -> SIRD_PARTICIPATION_STATISTICS`.
- Bound dual-source normalization, `SYS_RPT_MST` + dual-path `SYS_SYSTEM_DET` lookup dependencies, fixed `1 -> 4` participation row expansion, and exact `SEQ_RPT` / monotonic `rpt_seq` persistence behavior.
- Bound semantic details to `narratives/student-sird-participation-statistics.md`.

## student.sird_college_grand_people_statistics_and_degree_info.import

### 1.0.0 - 2026-05-27

Change type: initial contract baseline.

- Added the student college-grand CLI import contract for `SRC-HEDB-STUDENT-1141201` and `SRC-TVEDB-STUDENT-1141201` `學20-2/學2-3 -> SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO`.
- Bound five-row HEDB grouped-header normalization, TVEDB flat-header aliasing, dual-path `SYS_SYSTEM_DET` lookup, blank-fallback degree fields, short-name space removal, and exact `rpt_seq` offset persistence behavior.
- Bound semantic details to `narratives/student-sird-college-grand-people-statistics-and-degree-info.md`.

## student.sird_graudated_master_and_doctorate_thesis.import

### 1.0.0 - 2026-05-27

Change type: initial contract baseline.

- Added the student graudated-master-and-doctorate-thesis CLI import contract for `SRC-HEDB-STUDENT-1141201` and `SRC-TVEDB-STUDENT-1141201` `學20-3/學2-4 -> GraudatedMasterAndDoctorateThesisMaster/Detail`.
- Bound dual-source normalization, TVEDB synthetic blank `學籍分組`, name-first `SYS_SYSTEM_DET` lookup with code fallback, scientific-notation percentage parsing, and exact master/detail `RptSeq` offset persistence behavior.
- Bound semantic details to `narratives/student-sird-graudated-master-and-doctorate-thesis.md`.

## student.sird_continuing_education_and_exchange_students_statistics.import

### 1.0.0 - 2026-05-28

Change type: initial contract baseline.

- Added the student continuing-education-and-exchange CLI import contract for `SRC-HEDB-STUDENT-1141201` and `SRC-TVEDB-STUDENT-1141201` `學8(上下)/學5 -> SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS`.
- Bound dual-source normalization, HEDB code-first and TVEDB name-only `SYS_SYSTEM_DET` lookup, TVEDB trailing synthetic blank `學制代碼` / `單位類別`, two-row gender expansion, and exact `SEQ_RPT` / `RPT_SEQ` persistence behavior.
- Bound semantic details to `narratives/student-sird-continuing-education-and-exchange-students-statistics.md`.

## student.sird_joint_dual_degree_students_statistics.import

### 1.0.0 - 2026-05-28

Change type: initial contract baseline.

- Added the student joint-dual-degree CLI import contract for `SRC-HEDB-STUDENT-1141201` and `SRC-TVEDB-STUDENT-1141201` `學6(上下)/學9、10 -> SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS`.
- Bound dual-source normalization, HEDB materialized grouped-header matching, TVEDB country-column order preservation, code-first / name-fallback `SYS_SYSTEM_DET` lookup, exact `SEQ_RPT` / `RPT_SEQ` persistence behavior, and legacy blank `DepartmentId` / `CooperationName` fallback parity.
- Bound semantic details to `narratives/student-sird-joint-dual-degree-students-statistics.md`.

## student.sird_study_situation_statistics.import

### 1.0.0 - 2026-05-29

Change type: initial contract baseline.

- Added the student study-situation CLI import contract for `SRC-HEDB-STUDENT-1141201` and `SRC-TVEDB-STUDENT-1141201` `學9(上下)/學6、7、8 -> SIRD_STUDY_SITUATION_STATISTICS`.
- Bound dual-source normalization, HEDB merged-title materialization matching, TVEDB tail synthetic `學制代碼` / `單位類別`, 4-row `STUDEY_KIND` expansion, exact `SEQ_RPT` / `RPT_SEQ` persistence behavior, and slice-specific acceptance DB seed overrides.
- Bound semantic details to `narratives/student-sird-study-situation-statistics.md`.

## school.teacher_teaching_ratio.persistence

### 1.0.0 - 2026-05-20

Change type: initial contract baseline.

- Added dual-table persistence contract for 校17.
- Captured ERD-backed column order and the `trx_user` name-mapping correction required by CLI SqlBulkCopy.
- Bound semantic details to `narratives/school-teacher-teaching-ratio-persistence.md`.

<!-- Master branch history retained independently of student branch version numbering. -->
## evaluation.institutional_evaluation.import

### 0.7.0 - 2026-09-01

變更類型：向後相容的 production replacement gate 強化。

- G3／G4 正式 commit 前，受治理 SP DDL 與 100 筆新啟用、100 筆舊停用、200 筆 audit 必須在同一 production 明示交易完成 rollback preview。
- preview 交易內須證明 View 維持 73 列、20 個目標校符合新來源、53 個非目標校不變；回滾後同連線與新連線均須完全回復，且 SP 不得持久化。
- SQL Server stored definition 驗證保留 raw hash，canonical 比對只容許 `CREATE OR ALTER PROCEDURE` header 的伺服器正規化；其他差異一律停止。
- replacement 不配置新序號，共用 `SEQ_RPT` 漂移只作環境觀察，不得取代目標列、業務鍵、audit、View 與 transaction count 驗收。
- SQL `COMMIT` 成功後須立即保存「已提交、待驗證」receipt；後續新連線驗證失敗必須保留 `transaction_outcome=commit` 與交易內 hash，讓獨立 `verify` 可接續確認，不得改寫為未區分交易結果的一般失敗。
- `IE-20260831-1150626-TVEDB-CYCLE2-01` 已依「正式切換」核准完成 G3／G4 commit；操作器固定分離 preflight／commit／verify，正式結果為 100／100／200、View 73 列，並由獨立 process 新連線驗證。

### 0.6.0 - 2026-08-31

變更類型：向後相容的 production 交易與驗收強化。

- View 安全 DDL 必須獨立核准、先交易 `ROLLBACK` 預演，再於 `@@TRANCOUNT=1` 的單一明示交易提交，並以新連線驗證 definition 與輸出語意 parity。
- G2 提交後須以新連線驗證 100 筆來源順序、連續序號、aggregate 與 View 隔離。
- code page 950 `VARCHAR` 中文欄位必須同時通過 SQL Server 端 Unicode 轉換及原始 CP950 bytes 比對；不得只依 client 直接解碼。
- `IE-20260831-1150626-TVEDB-CYCLE2-01` 已完成 View 部署與 G2：候選 100 筆皆為 `ACTIVE=N`，`RPT_SEQ=3887–3986`，既有 active 365、log 20 與 View 73 列不變。

### 0.5.0 - 2026-08-31

變更類型：向後相容的 production 安全 gate 強化。

- G2 前必須以純 SELECT 證明 `ACTIVE=N` 候選寫入不會改變 live View 輸出。
- 若 View 未篩選有效列且候選 insert 會增加輸出群組，必須在 production 寫入前停止，另取 View DDL 決定。
- `IE-20260831-1150626-TVEDB-CYCLE2-01` 當時實證現行 View 會由 73 列變為 93 列，因此第一次 G2 雖獲核准仍在寫入前停止，production 副作用為 0。

### 0.4.0 - 2026-08-31

變更類型：向後相容的驗收與治理 gate 強化。

- 將 G1 定義為 Docker SQL Server `Test` profile 的隔離 MSSQL 寫入驗收，不得以 JSON artifact 或一般測試取代。
- G1 必須建立 365 筆舊有效基準、實寫 100 筆 `ACTIVE=N`、逐列比對、執行替換交易的 `ROLLBACK` 預覽、清除並完整重跑第二次。
- 正式資料庫候選列寫入改由獨立 G2 決定；G1 完成不得推定 G2 已核准。

### 0.3.0 - 2026-08-31

變更類型：向後相容的來源 profile 擴充。

- 新增 `--profile`，未指定時維持 `hedb-cycle3-114h2` 的既有行為。
- 新增 `tvedb-cycle2-1150626`：第二週期、113–117、`TVEDB`、20 校、每校五項，共 100 列。
- 綁定 69 筆「通過」、11 筆「有條件通過」與 20 筆 `-` 備註的來源分布。
- 校務評鑑學校查詢改為精確校碼、`ACTIVE='Y'`、非舊校且恰為單筆；零筆或多筆都不得建立寫入計畫。
- 將本批來源與唯讀資料庫 preflight 連結至 `IE-20260831-1150626-TVEDB-CYCLE2-01`；production MSSQL、發布及 View 修正仍受 G2–G4 管制。

### 0.2.0 - 2026-07-14

變更類型：契約修正。

- 以單一 `UniversityQueryService` 邊界取代錯誤的 `legacy|dapper` 查詢選項。
- 明定學校代碼須先正規化為四碼，再執行精確的參數化查詢；移除無佐證的啟用學校敘述。

### 0.1.0 - 2026-07-13

變更類型：初始遷移契約。

- 新增高等教育第三週期校務評鑑 CLI 匯入契約。
- 定義既有七欄來源配置、每校兩筆分類資料、學校查詢、`HEDB` 資料來源不變條件、目標預設值及 `SEQ_RPT` 配置。
- 將 JSON 無資料庫副作用的驗收條件與 20 筆 MSSQL 等價性驗收條件連結至 `narratives/institutional-evaluation.md`；來源活頁簿與驗收證據尚待確認。

## accounting.cli_runtime.environment

### 1.2.2 - 2026-10-02

- 十條會計 Rules stage 的唯讀 QueryService 依賴宣告 Effect，其餘角色不變。
- 僅 metadata 修正；要求十個 red、六十個 control、full-source identity 與 fresh semantic binding 比對。
- 不改查詢、展列、Seed 接線、交易與 CLI 選項；Shape／helper 等重整另批，正式來源重播不升格。

### 1.2.0 - 2026-04-29

Change type: minor, backward compatible.

- Removed the repository-local `IPWeb.AccountingImport.Contracts.Pipeline.IStage` contract from active report stage classes.
- Kept report stage behavior as `[Stage]`-attributed sealed classes with one public `Execute` method.
- Updated analyzer policy so `IPAC013` blocks direct calls to `[Stage]` behavior classes while still allowing Seed DataPipeline adapter stages.
- Bound semantic details to `narratives/accounting-cli-runtime.md`.

### 1.1.0 - 2026-04-27

Change type: minor, backward compatible.

- Added `Infrastructure.Seed.DataPipeline` 3.2.0 as the shared pipeline runtime foundation for accounting import orchestration.
- Bound adapter-first adoption, narrow `IPAC013` adapter exception scope, public CLI trace compatibility, and legacy pipeline/test removal gates.
- Bound semantic details to `narratives/accounting-cli-runtime.md` and `../shared-cli-runtime/infrastructure-seed-adoption-plan.md`.

### 1.0.0 - 2026-04-24

Change type: initial contract baseline.

- Added shared CLI runtime contract for `Debug`, `Test`, and `Production` profile selection.
- Bound ImportExcel-style `AppSettings:opendata -> ConnectionStrings:*` resolution, direct `Opendata` fallback, target gating, blank tracked profiles, and local override secret placement.
- Bound test DB readiness requirements and explicit production reachability gating before real import.
- Bound semantic details to `narratives/accounting-cli-runtime.md`.

## accounting.private_all_incomes.import

### 2.0.0 / 2026-10-02

- Rules source-grain business records, Shape-owned eight types including source TOTAL; explicit N/N then N/8N trace.
- Preserve error order and unrounded amount; user approved restoring percent midpoint ToEven to match legacy, with positive/negative midpoint red-first tests.

### 1.2.0 - 2026-04-29

Change type: minor, backward compatible.

- Replaced `PrivateAllIncomesSeed*Stage` adapter wrapper classes with direct Seed stage interface implementations on the existing report stages.
- Kept W3 `財2-6` source interpretation, target table, eight-row expansion, amount and percent parsing, write-plan shape, persistence behavior, and public CLI outcome unchanged.
- Added required architecture guard proving no `PrivateAllIncomesSeed*Stage` wrappers remain.
- Bound semantic details to `narratives/accounting-private-all-incomes.md`.

### 1.1.0 - 2026-04-28

Change type: minor, backward compatible.

- Added `Infrastructure.Seed.DataPipeline` adapter-mode orchestration for W3 `財2-6`.
- Bound the seven-stage Seed adapter order, shared `AccountingSeedPipelineSupport`, legacy bridge removal gate, successful public trace projection, and validation halt policy.
- Bound semantic details to `narratives/accounting-private-all-incomes.md`.

### 1.0.0 - 2026-04-24

Change type: initial contract baseline.

- Added W3 `財2-6` CLI import contract for `ACCOUNTING_PRIVATE_ALL_INCOMES`.
- Bound source sheet, normalization config, legacy form, grouped amount/percent headers, eight-row expansion, provider-selected persistence, file-name-based `YEAR_TYPE`, and legacy university lookup.
- Marked W3 `財2-6` private-all-incomes import contract implemented after green tests and normalized-workbook MSSQL acceptance.
- Bound semantic details to `narratives/accounting-private-all-incomes.md`.

## accounting.private_all_incomes.persistence

### 3.0.0 / 2026-10-03

- RPT_SEQ 由 destination IDENTITY 產生；移除業務 key 減一推導，保留 placeholder、SYS_SEQ 與 materialization 防護。
- 2.0 的 collision 歸因僅適用遺漏 identity 的 fixture，已撤回；九個獨立 oracle 及四個 identity rollback fixture 已驗證，正式 schema 不冒稱等價。

### 2.0.0 / 2026-10-02

- Same-transaction allocated key minus one checked SQL RPT_SEQ, schema-constrained full materialization, two-run source parity and real rollback.
- Canonical oracle follows nonzero allocation and full SQL numeric scale; JSON indices remain unchanged.

### 1.0.0 - 2026-04-24

Change type: initial contract baseline.

- Added report-specific persistence contract for `ACCOUNTING_PRIVATE_ALL_INCOMES`.
- Captured exact table column order including `RPT_SEQ`, `SEQ_RPT` key allocation, fixed values, JSON/MSSQL providers, and normalized-workbook-to-MSSQL numeric-sum acceptance gates.
- Marked W3 `財2-6` private-all-incomes persistence contract implemented after source-to-MSSQL acceptance and cleanup verification.
- Bound semantic details to `narratives/accounting-private-all-incomes-persistence.md`.

## accounting.private_current_expenditure.import

### 2.0.0 - 2026-10-02

Change type: major, proposed before red-first.

來源粒度 Rules、Shape 十類展開與 trace；使用者核准本張恢復 ToEven，TOTAL 原值保留。

### 1.2.0 - 2026-04-29

Change type: minor, backward compatible.

- Replaced `PrivateCurrentExpenditureSeed*Stage` adapter wrapper classes with direct Seed stage interface implementations on the existing report stages.
- Kept W3 `財2-7` source interpretation, target table, ten-row expansion, amount and percent parsing, write-plan shape, persistence behavior, and public CLI outcome unchanged.
- Added required architecture guard proving no `PrivateCurrentExpenditureSeed*Stage` wrappers remain.
- Bound semantic details to `narratives/accounting-private-current-expenditure.md`.

### 1.1.0 - 2026-04-28

Change type: minor, backward compatible.

- Added `Infrastructure.Seed.DataPipeline` adapter-mode orchestration for W3 `財2-7`.
- Bound the seven-stage Seed adapter order, shared `AccountingSeedPipelineSupport`, legacy bridge removal gate, successful public trace projection, and validation halt policy.
- Bound semantic details to `narratives/accounting-private-current-expenditure.md`.

### 1.0.0 - 2026-04-24

Change type: initial contract baseline.

- Added W3 `財2-7` CLI import contract for `ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE`.
- Bound source sheet, normalization config, legacy form, grouped amount/percent headers, ten-row expansion, provider-selected persistence, file-name-based `YEAR_TYPE`, and legacy university lookup.
- Marked W3 `財2-7` private-current-expenditure import contract implemented after green tests and normalized-workbook MSSQL acceptance.
- Bound semantic details to `narratives/accounting-private-current-expenditure.md`.

## accounting.private_current_expenditure.persistence

### 3.0.0 / 2026-10-03

- RPT_SEQ 由 destination IDENTITY 產生；移除業務 key 減一推導，保留 placeholder、SYS_SEQ 與 materialization 防護。
- 2.0 的 collision 歸因僅適用遺漏 identity 的 fixture，已撤回；九個獨立 oracle 及四個 identity rollback fixture 已驗證，正式 schema 不冒稱等價。

### 2.0.0 - 2026-10-02

Change type: major, proposed before red-first.

同交易 allocated key 減一為 RPT_SEQ；完整 materialization、schema 約束、非零 offset 與 NT 五位 oracle。

### 1.0.0 - 2026-04-24

Change type: initial contract baseline.

- Added report-specific persistence contract for `ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE`.
- Captured exact table column order including `RPT_SEQ`, `SEQ_RPT` key allocation, fixed values, JSON/MSSQL providers, and normalized-workbook-to-MSSQL numeric-sum acceptance gates.
- Marked W3 `財2-7` private-current-expenditure persistence contract implemented after source-to-MSSQL acceptance and cleanup verification.
- Bound semantic details to `narratives/accounting-private-current-expenditure-persistence.md`.

## accounting.private_capital_expenditure.import

- 2.0.0 / 2026-10-02: User-approved source/target stage roles and transaction-allocated RPT_SEQ; fifth-decimal/schema acceptance.

### 1.2.0 - 2026-04-29

Change type: minor, backward compatible.

- Replaced `PrivateCapitalExpenditureSeed*Stage` adapter wrapper classes with direct Seed stage interface implementations on the existing report stages.
- Kept W3 `財2-8` source interpretation, target table, seven-row expansion, amount parsing, write-plan shape, persistence behavior, and public CLI outcome unchanged.
- Added required architecture guard proving no `PrivateCapitalExpenditureSeed*Stage` wrappers remain.
- Bound semantic details to `narratives/accounting-private-capital-expenditure.md`.

### 1.1.0 - 2026-04-28

Change type: minor, backward compatible.

- Added `Infrastructure.Seed.DataPipeline` adapter-mode orchestration for W3 `財2-8`.
- Bound the seven-stage Seed adapter order, shared `AccountingSeedPipelineSupport`, legacy bridge removal gate, successful public trace projection, and validation halt policy.
- Bound semantic details to `narratives/accounting-private-capital-expenditure.md`.

### 1.0.0 - 2026-04-24

Change type: initial contract baseline.

- Added W3 `財2-8` CLI import contract for `ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE`.
- Bound source sheet, normalization config, legacy form, capital-expenditure amount headers, seven-row expansion, provider-selected persistence, file-name-based `YEAR_TYPE`, and legacy university lookup.
- Marked W3 `財2-8` private-capital-expenditure import contract implemented after green tests and normalized-workbook MSSQL acceptance.
- Bound semantic details to `narratives/accounting-private-capital-expenditure.md`.

## accounting.private_capital_expenditure.persistence

### 3.0.0 / 2026-10-03

- RPT_SEQ 由 destination IDENTITY 產生；移除業務 key 減一推導，保留 placeholder、SYS_SEQ 與 materialization 防護。
- 2.0 的 collision 歸因僅適用遺漏 identity 的 fixture，已撤回；九個獨立 oracle 及四個 identity rollback fixture 已驗證，正式 schema 不冒稱等價。

- 2.0.0 / 2026-10-02: User-approved source/target stage roles and transaction-allocated RPT_SEQ; fifth-decimal/schema acceptance.

### 1.0.0 - 2026-04-24

Change type: initial contract baseline.

- Added report-specific persistence contract for `ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE`.
- Captured exact table column order including `RPT_SEQ`, `SEQ_RPT` key allocation, fixed values, JSON/MSSQL providers, and normalized-workbook-to-MSSQL numeric-sum acceptance gates.
- Marked W3 `財2-8` private-capital-expenditure persistence contract implemented after source-to-MSSQL acceptance and cleanup verification.
- Bound semantic details to `narratives/accounting-private-capital-expenditure-persistence.md`.

## accounting.balance_of_payments.import

### 1.2.0 - 2026-04-29

Change type: minor, backward compatible.

- Replaced `BalanceOfPaymentsSeed*Stage` adapter wrapper classes with direct Seed stage interface implementations on the existing report stages.
- Kept W3 `財2-10` source interpretation, target table, one-row mapping, amount parsing, write-plan shape, persistence behavior, and public CLI outcome unchanged.
- Added required architecture guard proving no `BalanceOfPaymentsSeed*Stage` wrappers remain.
- Bound semantic details to `narratives/accounting-balance-of-payments.md`.

### 1.1.0 - 2026-04-28

Change type: minor, backward compatible.

- Moved `balance-of-payments import` orchestration to `Infrastructure.Seed.DataPipeline` through adapter mode.
- Kept existing header validation, one-row balance mapping, amount parsing, write-plan shape, persistence behavior, and public CLI outcome shape.
- Added red-first boundary coverage that rejects the local legacy pipeline executor dependency for this migrated importer.
- Added stage-trace tests for successful imports and missing required balance header fail-stop behavior.
- Bound semantic details to `narratives/accounting-balance-of-payments.md`.

### 1.0.0 - 2026-04-24

Change type: initial contract baseline.

- Added W3 `財2-10` CLI import contract for `ACCOUNTING_BALANCE_OF_PAYMENTS`.
- Bound source sheet, normalization config, legacy form/handler, one-row mapping, provider-selected persistence, file-name-based `DATA_SOURCE`, and legacy university lookup.
- Marked W3 `財2-10` balance-of-payments import contract implemented after green tests and normalized-workbook MSSQL acceptance.
- Bound semantic details to `narratives/accounting-balance-of-payments.md`.

## accounting.balance_of_payments.persistence

### 1.0.0 - 2026-04-24

Change type: initial contract baseline.

- Added report-specific persistence contract for `ACCOUNTING_BALANCE_OF_PAYMENTS`.
- Captured exact table column order including `RPT_SEQ`, `SEQ_RPT` key allocation, fixed values, JSON/MSSQL providers, and normalized-workbook-to-MSSQL numeric-sum acceptance gates.
- Marked W3 `財2-10` balance-of-payments persistence contract implemented after source-to-MSSQL acceptance and cleanup verification.
- Bound semantic details to `narratives/accounting-balance-of-payments-persistence.md`.

## accounting.financial_situation.import

### 2.0.0 / 2026-10-02

- Rules source grain and Shape expansion; intermediate trace cardinality explicitly changes.
- User ratified current ACTIVE=N, school-group upsert and profile-specific TRACE semantics; no persistence runtime change.
- Schema enforcement gaps and MT01 remain separate outstanding work.

### 1.3.0 - 2026-04-29

Change type: minor, backward compatible.

- Replaced `FinancialSituationSeed*Stage` adapter wrapper classes with direct Seed stage interface implementations on the existing report stages.
- Kept W2 `財1-6` public behavior, W4 `財2-9` private CPA audit behavior, target table, row expansion, count mismatch validation, write-plan shape, persistence behavior, and public CLI outcome unchanged.
- Added required architecture guard proving no `FinancialSituationSeed*Stage` wrappers remain.
- Renamed an analyzer test sample class from a financial-situation-specific wrapper name to a generic adapter-mode bridge name so test code no longer carries financial-situation adapter residue.
- Bound semantic details to `narratives/accounting-financial-situation.md`.

### 1.2.0 - 2026-04-27

Change type: minor, backward compatible.

- Moved `financial-situation import` orchestration to `Infrastructure.Seed.DataPipeline` through adapter mode.
- Kept existing stage behavior and CLI outcome shape while Seed owns stage order, failure halt, and internal execution status.
- Added tests for successful public stage trace order, private CPA audit count-mismatch halt, missing required header halt, and analyzer adapter exception scope.
- Bound semantic details to `narratives/accounting-financial-situation.md`.

### 1.1.0 - 2026-04-27

Change type: minor, backward compatible.

- Added W4 `財2-9/114年全部畫面` as a private CPA audit source profile under the existing `financial-situation import` command.
- Bound the profile to the same `ACCOUNTING_FINANCIAL_SITUATION` table while keeping row expansion rules separate from public W2 `財1-6`.
- Recorded paired-row tracking-result handling, flattened W4 headers, count mismatch failure, and the decision to leave `尚需追蹤名單1` outside persistence until its semantics are confirmed.
- Bound semantic details to `narratives/accounting-financial-situation.md`.

### 1.0.0 - 2026-04-24

Change type: initial contract baseline.

- Added shared W2 `財1-6-113` and W2 `財1-6-114` CLI import contract for `ACCOUNTING_FINANCIAL_SITUATION`.
- Bound normalized public financial-situation headers, legacy form, provider-selected persistence, legacy university lookup, variable-row expansion, and `TRACE` row semantics.
- Marked shared public financial-situation import contract implemented after green tests and MSSQL acceptance for both sheets.
- Bound semantic details to `narratives/accounting-financial-situation.md`.

## accounting.financial_situation.persistence

### 2.2.0 / 2026-10-03

- 主表identity與LOG copy/identity分開驗收，before snapshot＋Excel獨立推導mixed insert/update／舊值LOG，替换v2新值比較。
- case-owned identity fixtures補兩LOG模式成功、晚期update失敗回滾及容許identity gap的retry；日期與serial容量回歸保留。契約／QA先於red，本中央索引於closeout補登。

- 2.0.1 / 2026-10-02: Preserve stored TRX_DATE text exactly in existing-record query and LOG snapshot; fix second-import length overflow.

### 2.0.0 / 2026-10-02

- Rules source grain and Shape expansion; intermediate trace cardinality explicitly changes.
- User ratified current ACTIVE=N, school-group upsert and profile-specific TRACE semantics; no persistence runtime change.
- Schema enforcement gaps and MT01 remain separate outstanding work.

### 1.1.0 - 2026-04-24

Change type: minor, backward compatible.

- Amended the persistence contract for existing-row upsert behavior using `(YEAR, UNIVERSITY_KEY, AUDIT_RANGE, SITUATION)` as the match key.
- Added `ACCOUNTING_FINANCIAL_SITUATION_LOG` snapshot persistence, insert-only `SEQ_RPT` allocation, and explicit inserted-versus-updated result counts.
- Marked shared public financial-situation persistence implemented after 113 update acceptance, 114 insert acceptance, and cleanup verification.
- Bound semantic details to `narratives/accounting-financial-situation-persistence.md`.

### 1.0.0 - 2026-04-24

Change type: initial contract baseline.

- Added report-specific persistence contract for `ACCOUNTING_FINANCIAL_SITUATION`.
- Captured exact table column order including `RPT_SEQ`, `SEQ_RPT` key allocation, fixed values including `ACTIVE = T`, JSON/MSSQL providers, and normalized-workbook-to-MSSQL acceptance gates.
- Marked shared public financial-situation persistence contract implemented after dual-sheet MSSQL acceptance and cleanup verification.
- Bound semantic details to `narratives/accounting-financial-situation-persistence.md`.

## accounting.related_ratio.import

### 2.0.0 - 2026-10-02

- Rules 保留 N 個來源粒度 business records，Shape 才展開固定四比率。
- 明示公開中間 trace counts 變更；來源數值、錯誤／lookup 順序、寫入計畫與持久化保持。
- 契約先於 red／實作；source replay 不豁免，尚未完成驗收。

### 1.2.0 - 2026-04-29

Change type: minor, backward compatible.

- Replaced `RelatedRatioSeed*Stage` adapter wrapper classes with direct Seed stage interface implementations on the existing report stages.
- Kept W2 `財1-5` source interpretation, target table, four-row ratio expansion, percent parsing, write-plan shape, persistence behavior, and public CLI outcome unchanged.
- Added required architecture guard proving no `RelatedRatioSeed*Stage` wrappers remain.
- Bound semantic details to `narratives/accounting-related-ratio.md`.

### 1.1.0 - 2026-04-28

Change type: minor, backward compatible.

- Moved `related-ratio import` orchestration to `Infrastructure.Seed.DataPipeline` through adapter mode.
- Kept existing header validation, four-row ratio expansion, percent parsing, write-plan shape, persistence behavior, and public CLI outcome shape.
- Added red-first boundary coverage that rejects the local legacy pipeline executor dependency for this migrated importer.
- Added stage-trace tests for successful imports and missing required ratio header fail-stop behavior.
- Bound semantic details to `narratives/accounting-related-ratio.md`.

### 1.0.0 - 2026-04-23

Change type: initial contract baseline.

- Added W2 `財1-5` CLI import contract for `ACCOUNTING_RELATED_RATIO`.
- Bound source sheet, normalization config, legacy form, required ratio headers, row expansion, percent parsing modes, provider-selected persistence, and legacy university lookup.
- Marked W2 `財1-5` related-ratio import contract implemented after green tests and MSSQL acceptance.
- Bound semantic details to `narratives/accounting-related-ratio.md`.

## accounting.related_ratio.persistence

### 3.0.0 / 2026-10-03

- RPT_SEQ 由 destination IDENTITY 產生；移除業務 key 減一推導，保留 placeholder、SYS_SEQ 與 materialization 防護。
- 2.0 的 collision 歸因僅適用遺漏 identity 的 fixture，已撤回；九個獨立 oracle 及四個 identity rollback fixture 已驗證，正式 schema 不冒稱等價。

### 2.0.0 - 2026-10-02

- 修正已重現的第二輪匯入 RPT_SEQ PK 碰撞：SQL 使用同交易 SEQ_RPT key 減一、checked Int32；JSON batch index 保持。
- DataTable NOT NULL／字串長度對齊 ERD；增加兩輪不清表與 materialization／bulk failure 真實回滾 gate。
- Contract amendment 先於 red／fill；尚未完成驗收。

### 1.0.0 - 2026-04-23

Change type: initial contract baseline.

- Added report-specific persistence contract for `ACCOUNTING_RELATED_RATIO`.
- Captured exact table column order including `RPT_SEQ`, `SEQ_RPT` key allocation for expanded rows, fixed values, JSON/MSSQL providers, and source-to-MSSQL numeric-sum acceptance gates.
- Marked W2 `財1-5` related-ratio persistence contract implemented after source-to-MSSQL acceptance and cleanup verification.
- Bound semantic details to `narratives/accounting-related-ratio-persistence.md`.

## accounting.web_address.import

### 1.3.0 - 2026-04-30

Change type: patch, backward compatible for normalized inputs.

- Required `年度` / `學年度` in normalized web-address inputs because HEIP ERD defines `ACCOUNTING_WEB_ADDRESS.YEAR` as `INT NOT NULL`.
- Bound W2 `財1-4` and W3 `財2-4(0130已提供)` normalization outputs to include the prepended target year.
- Bound semantic details to `narratives/accounting-web-address.md`.

### 1.2.0 - 2026-04-29

Change type: minor, backward compatible.

- Replaced `WebAddressSeed*Stage` adapter wrapper classes with direct Seed stage interface implementations on the existing report stages.
- Kept shared W2 `財1-4` and W3 `財2-4(0130已提供)` source interpretation, target table, year handling, web-address normalization, write-plan shape, persistence behavior, and public CLI outcome unchanged.
- Added required architecture guard proving no `WebAddressSeed*Stage` wrappers remain.
- Bound semantic details to `narratives/accounting-web-address.md`.

### 1.1.0 - 2026-04-28

Change type: minor, backward compatible.

- Added `Infrastructure.Seed.DataPipeline` adapter-mode orchestration for shared W2 `財1-4` and W3 `財2-4(0130已提供)`.
- Bound the seven-stage Seed adapter order, shared `AccountingSeedPipelineSupport`, successful public trace projection, validation halt policy, and W2/W3 renewed JSON/MSSQL acceptance.
- Recorded that the local `TrackedPipelineExecutor` and `MigratedImporterBoundaryTests` were removed after every accounting importer left the local executor boundary.
- Bound semantic details to `narratives/accounting-web-address.md`.

### 1.0.0 - 2026-04-23

Change type: initial contract baseline.

- Added shared W2 `財1-4` and W3 `財2-4(0130已提供)` CLI import contract for `ACCOUNTING_WEB_ADDRESS`.
- Bound both source variants, normalization configs, legacy form, headers, year handling, provider-selected persistence, legacy university lookup, and web-address value rules.
- Marked shared web-address import contract implemented after green tests and MSSQL acceptance for both source variants.
- Bound semantic details to `narratives/accounting-web-address.md`.

## accounting.web_address.persistence

### 1.1.0 - 2026-04-30

Change type: patch, backward compatible for normalized inputs.

- Required `YEAR` in `WebAddressDataModel` and DataTable binding because HEIP ERD defines `ACCOUNTING_WEB_ADDRESS.YEAR` as `INT NOT NULL`.
- Bound semantic details to `narratives/accounting-web-address-persistence.md`.

### 1.0.0 - 2026-04-23

Change type: initial contract baseline.

- Added report-specific persistence contract for `ACCOUNTING_WEB_ADDRESS`.
- Captured exact table column order including `RPT_SEQ`, `SEQ_RPT` key allocation, fixed values, JSON/MSSQL providers, and source-to-MSSQL acceptance gates.
- Marked shared web-address persistence contract implemented after source-to-MSSQL acceptance.
- Bound semantic details to `narratives/accounting-web-address-persistence.md`.

## accounting.balance_sheet.import

### 1.3.0 - 2026-04-29

Change type: minor, backward compatible.

- Replaced `BalanceSheetSeed*Stage` adapter wrapper classes with direct Seed stage interface implementations on the existing report stages.
- Kept W1 `財2-3` source interpretation, target table, amount and percent parsing, write-plan shape, persistence behavior, and public CLI outcome unchanged.
- Added required architecture guard proving no `BalanceSheetSeed*Stage` wrappers remain.
- Bound semantic details to `narratives/accounting-balance-sheet.md`.

### 1.2.0 - 2026-04-28

Change type: minor, backward compatible.

- Added `Infrastructure.Seed.DataPipeline` adapter-mode orchestration for `balance-sheet import`.
- Kept existing balance-sheet stages as the behavior source for header validation, one-row mapping, amount and percent parsing, persistence, and public outcome projection.
- Bound the importer to the shared accounting Seed support helper for context, public trace recording, and Seed error mapping.
- Added required constructor-boundary, success stage trace, and missing-assets-header fail-stop scenarios.
- Bound semantic details to `narratives/accounting-balance-sheet.md`.

### 1.1.0 - 2026-04-23

Change type: minor, backward compatible.

- Marked W1 `財2-3` CLI import contract implemented after green tests and MSSQL acceptance.
- Accepted normalized spreadsheet numeric percent tokens represented with exponent notation while preserving the business percent value.
- Bound semantic details to `narratives/accounting-balance-sheet.md`.

### 1.0.0 - 2026-04-23

Change type: initial contract baseline.

- Added W1 `財2-3` CLI import contract for `ACCOUNTING_BALANCE_SHEET`.
- Bound source sheet, normalization config, legacy form, headers, provider-selected persistence, legacy university lookup, amount parsing, and percent parsing behavior.
- Bound semantic details to `narratives/accounting-balance-sheet.md`.

## accounting.balance_sheet.persistence

### 1.1.0 - 2026-04-30

Change type: patch, backward compatible.

- Added `RPT_SEQ` as the first data-model, DataTable, and acceptance value column for `ACCOUNTING_BALANCE_SHEET`, matching the HEIP ERD DDL.
- Bound semantic details to `narratives/accounting-balance-sheet-persistence.md`.

### 1.0.0 - 2026-04-23

Change type: initial contract baseline.

- Added report-specific persistence contract for `ACCOUNTING_BALANCE_SHEET`.
- Captured table column order, `SEQ_RPT` key allocation, fixed values, JSON/MSSQL providers, and source-to-MSSQL numeric-sum acceptance gates.
- Marked W1 `財2-3` persistence contract implemented after source-to-MSSQL acceptance.
- Bound semantic details to `narratives/accounting-balance-sheet-persistence.md`.

## accounting.tuitions_fees_income.import

### 1.2.0 - 2026-04-29

Change type: minor, backward compatible.

- Replaced `TuitionsFeesIncomeSeed*Stage` adapter wrapper classes with direct Seed stage interface implementations on the existing report stages.
- Kept W1 `財2-2` source interpretation, target table, amount and percent parsing, write-plan shape, persistence behavior, and public CLI outcome unchanged.
- Added required architecture guard proving no `TuitionsFeesIncomeSeed*Stage` wrappers remain.
- Bound semantic details to `narratives/accounting-tuitions-fees-income.md`.

### 1.1.0 - 2026-04-28

Change type: minor, backward compatible.

- Added `Infrastructure.Seed.DataPipeline` adapter-mode orchestration for `tuitions-fees-income import`.
- Kept existing tuition-fees-income stages as the behavior source for header validation, one-row mapping, amount and percent parsing, persistence, and public outcome projection.
- Bound the importer to the shared accounting Seed support helper for context, public trace recording, and Seed error mapping.
- Added required constructor-boundary, success stage trace, and missing-total-income-header fail-stop scenarios.
- Bound semantic details to `narratives/accounting-tuitions-fees-income.md`.

### 1.0.0 - 2026-04-23

Change type: initial contract baseline.

- Added W1 `財2-2` CLI import contract for `ACCOUNTING_TUITIONS_FEES_INCOME`.
- Bound source sheet, normalization config, legacy form, headers, provider-selected persistence, legacy university lookup, amount parsing, and percent parsing behavior.
- Bound semantic details to `narratives/accounting-tuitions-fees-income.md`.

## accounting.tuitions_fees_income.persistence

### 1.1.0 - 2026-04-30

Change type: patch, backward compatible.

- Added `RPT_SEQ` as the first data-model, DataTable, and acceptance value column for `ACCOUNTING_TUITIONS_FEES_INCOME`, matching the HEIP ERD DDL.
- Bound semantic details to `narratives/accounting-tuitions-fees-income-persistence.md`.

### 1.0.0 - 2026-04-23

Change type: initial contract baseline.

- Added report-specific persistence contract for `ACCOUNTING_TUITIONS_FEES_INCOME`.
- Captured table column order, `SEQ_RPT` key allocation, fixed values, JSON/MSSQL providers, and source-to-MSSQL numeric-sum acceptance gates.
- Bound semantic details to `narratives/accounting-tuitions-fees-income-persistence.md`.

## accounting.test_db.bootstrap

### 1.5.0 - 2026-08-31

Change type: minor, backward compatible.

- Added ERD-backed `SIRD_INSTITUTIONAL_EVALUATION` and governed log-table schema to the Docker MSSQL test database.
- Added deterministic TVEDB cycle-2 baseline seed, source-to-MSSQL verification, replacement rollback preview, cleanup, and two-run acceptance requirements.
- Kept all container mutations isolated from production and required explicit container/database identity receipts.

### 1.4.2 - 2026-04-30

Change type: patch, backward compatible.

- Added `ACCOUNTING_FINANCIAL_SITUATION_LOG` table schema and `CREATE TABLE` to `Docs/ERD/HEIP_114_PRODUCTION/tables/ACCOUNTING_FINANCIAL_SITUATION.md`.
- Changed the Docker schema generator to read the LOG table from that SSOT document instead of deriving it in code.
- Bound the semantic details to `narratives/accounting-test-db.md`.

### 1.4.1 - 2026-04-30

Change type: patch, backward compatible.

- Added `ACCOUNTING_FINANCIAL_RATIO` to the generated accounting schema because HEIP ERD marks it IN_USE for ImportExcel and provides the table `CREATE TABLE` block.
- Updated empty-table verification and reset SQL so the local container covers both private financial ratio tables: `ACCOUNTING_FINANCIAL_RATIO` and `ACCOUNTING_FINANCIAL_MONITORING_INDICATOR`.
- Bound the semantic details to `narratives/accounting-test-db.md`.

### 1.4.0 - 2026-04-30

Change type: patch, backward compatible.

- Replaced the hand-written QueryService support bootstrap DDL with schema generated from `Docs/ERD/HEIP_114_PRODUCTION`.
- Kept `SSYS_COMBOBOX_LIST` and `SYS_B_UNIVERSITY` bound to base table `CREATE TABLE` blocks, and documented `OPENDATA_B_SBRD_UNIVERSITY_MTL` as a local projection table derived from the HEIP view schema.
- Updated seed and verification bindings to use ERD column names such as `SORTING_CODE` and `UNIVERSITY_SERIAL_KEY`.
- Bound the semantic details to `narratives/accounting-test-db.md`.

### 1.3.0 - 2026-04-30

Change type: patch, backward compatible.

- Replaced the hand-written accounting table bootstrap DDL with a generated schema rendered from `Docs/ERD/HEIP_114_PRODUCTION/tables/*.md`.
- Added an import-result NOT NULL verification script for checking committed accounting rows after acceptance imports.
- Bound the semantic details to `narratives/accounting-test-db.md`.

### 1.2.0 - 2026-04-23

Change type: minor, backward compatible.

- Replaced the local SQL Server sequence source with the legacy `SYS_SEQ` table shape.
- Seeded `SYS_SEQ.ID = SEQ_RPT` with deterministic `NOW_VALUE = 0` for acceptance tests.
- Bound the semantic details to `narratives/accounting-test-db.md`.

### 1.1.0 - 2026-04-23

Change type: minor, backward compatible.

- Added `SEQ_RPT` local key allocation support for MSSQL persistence integration tests.
- Added persistence smoke verification bindings for cash-flow insert and rollback behavior.
- Bound the semantic details to `narratives/accounting-test-db.md`.

### 1.0.0 - 2026-04-23

Change type: initial contract baseline.

- Added a Docker Compose based SQL Server 2022 local test database contract for CLI accounting import integration.
- Captured QueryService support tables, generated UniversityInfo seed policy, accounting report table empty-state rule, init order, and verification checks.
- Bound the machine-readable YAML to `narratives/accounting-test-db.md`.

## accounting.cash_flows_statement.import

### 3.4.0 - 2026-04-29

Change type: minor, backward compatible.

- Replaced `CashFlowsSeed*Stage` adapter wrappers with direct Seed stage interfaces on the cash-flow report stages.
- Kept public CLI `StageTrace`, JSON/MSSQL behavior, target table, and source-to-database acceptance meaning unchanged.
- Added architecture coverage that fails if cash-flow adapter stage wrappers remain.
- Bound the semantic details to `narratives/accounting-cash-flows.md`.

### 3.3.0 - 2026-04-28

Change type: minor, backward compatible.

- Added `Infrastructure.Seed.DataPipeline` adapter-mode orchestration for `cash-flows import`.
- Kept existing cash-flow stages as the behavior source for header validation, one-row mapping, amount parsing, persistence, dry-run target semantics, and public outcome projection.
- Bound the importer to the shared accounting Seed support helper for context, public trace recording, and Seed error mapping.
- Added required constructor-boundary, success stage trace, and missing-business-header fail-stop scenarios.
- Bound the semantic details to `narratives/accounting-cash-flows.md`.

### 3.2.0 - 2026-04-23

Change type: patch, backward compatible.

- Added `DryRunTargetConflict` when `--dry-run` is combined with `--target mssql`.
- Required the write plan dry-run flag to follow the selected persistence target.
- Bound the semantic details to `narratives/accounting-cash-flows.md`.

### 3.1.0 - 2026-04-23

Change type: minor, backward compatible.

- Bound dry-run and MSSQL university lookup to legacy `Public.GetUniversityKey` semantics.
- Changed `YEAR_TYPE` and `DATA_SOURCE` fallback contracts to `N/A`.
- Required Dapper QueryService SQL to preserve the legacy predicate and avoid additional active/current/old filters.
- Bound the semantic details to `narratives/accounting-cash-flows.md`.

### 3.0.0 - 2026-04-23

Change type: major, breaking behavior.

- Replaced the dry-run-only outcome with provider-selected persistence summary.
- Added `--target json|mssql`; JSON remains the default target and requires `--output`.
- Bound JSON artifact output and MSSQL commit behavior to dedicated persistence contracts.
- Kept natural-language interpretation in `narratives/accounting-cash-flows.md`.

### 2.0.0 - 2026-04-23

Change type: major, breaking contract document format.

- Converted the YAML from human-readable sentences to a machine-oriented structure using ids, enum values, refs, command option objects, operators, and artifact schema references.
- Moved semantic explanations for context, preprocessing, rules, and quality gates into `narratives/accounting-cash-flows.md`.
- Added `bindings` so tooling can locate the Markdown explanation without treating natural language as contract data.

### 1.1.0 - 2026-04-23

Change type: minor, backward compatible.

- Added the explicit CLI command contract for `cash-flows import`.
- Added the optional university lookup mode, configured database source, and deterministic lookup failure classes.
- Clarified preprocessing outputs, configured header invariant, and column-count failure behavior.

### 1.0.0 - 2026-04-23

Change type: initial contract baseline.

- Established the initial dry-run write-plan contract for `ACCOUNTING_CASH_FLOWS_STATEMENT` import.
- Captured required and optional headers, core business rules, write-plan fixed values, and quality gates.

## accounting.report_persistence.port

### 1.1.0 - 2026-04-23

Change type: minor, backward compatible.

- Bound `SEQ_RPT` key allocation to the legacy SysSequenceService behavior.
- Required 12-character uppercase hexadecimal key formatting.
- Bound the semantic details to `narratives/accounting-report-persistence.md`.

### 1.0.0 - 2026-04-23

Change type: initial contract baseline.

- Added the persistence port contract for provider selection, JSON artifact output, MSSQL transaction, bulk insert, key allocation, and expected persistence failure classes.
- Bound the machine-readable YAML to `narratives/accounting-report-persistence.md`.

## accounting.cash_flows_statement.persistence

### 1.3.0 - 2026-04-30

Change type: patch, backward compatible.

- Added `RPT_SEQ` as the first data-model, DataTable, and acceptance value column for `ACCOUNTING_CASH_FLOWS_STATEMENT`, matching the HEIP ERD DDL.
- Bound the semantic details to `narratives/accounting-cash-flows-persistence.md`.

### 1.2.0 - 2026-04-23

Change type: minor, backward compatible.

- Added a Python MSSQL acceptance verifier that reads the source XLSX and compares database row values.
- Required numeric-sum comparison for `AVAILABLE_FUNDS`, `BUSINESS`, `INVESTMENT`, `FINANCING`, `REMITTANCE_SPREAD`, and `TOTAL`.
- Added row count, ordered value, numeric sum, and `SEQ_RPT` final value acceptance gates.
- Bound the semantic details to `narratives/accounting-cash-flows-persistence.md`.

### 1.1.0 - 2026-04-23

Change type: minor, backward compatible.

- Required `CASH_FLOWS_KEY` to come from the SysSequenceService interface using legacy `GetsysKey("SEQ_RPT", count)` behavior.
- Added a key-value quality gate for uppercase 12-character hexadecimal keys.
- Bound the semantic details to `narratives/accounting-cash-flows-persistence.md`.

### 1.0.1 - 2026-04-23

Change type: patch, backward compatible.

- Required `CashFlowsStatementDataModel` public constructor parameter names to match `ACCOUNTING_CASH_FLOWS_STATEMENT` column names exactly.
- Added ordered column binding and a data model member-name quality gate to the machine-readable contract.
- Bound the semantic details to `narratives/accounting-cash-flows-persistence.md`.

### 1.0.0 - 2026-04-23

Change type: initial contract baseline.

- Added the cash-flow report-specific persistence contract for `ACCOUNTING_CASH_FLOWS_STATEMENT`.
- Captured DB column shape, fixed value mapping, `SEQ_RPT` key allocation, JSON artifact provider, and MSSQL bulk insert provider.
- Bound the machine-readable YAML to `narratives/accounting-cash-flows-persistence.md`.

## accounting.excel_normalization.preprocessor

### 3.3.0 - 2026-11-02

- 整合教師 profile、來源列／欄位追蹤與 XLS 轉檔，保留校務與研究的既有投影、防覆寫及來源契約。

### 3.2.0 - 2026-11-02

- 整合校務與研究分支的 schema dispatch，保留 accounting、student、school、research 四類產物契約及校務 provenance。
- 兩個分支的 3.1.0 profile 紀錄各自保留；整合不改變來源數值或既有正規化演算法。

### 3.0.1 - 2026-10-03

Change type: additive metadata and schema documentation completeness.

- Bound the teacher profile to config, batch, manifest and validation schemas through the existing single normalization entry.
- Added the same-shape teacher manifest schema and real-product JSONSchema guards; shared mechanics and existing profile behavior remain unchanged.

### 3.0.0 - 2026-04-23

Change type: major, breaking contract document format.

- Converted the YAML from human-readable rule sentences to a machine-oriented structure using ids, enum values, refs, command option objects, selectors, operators, and schema references.
- Moved semantic explanations for context, command options, config selectors, invariants, and failure codes into `narratives/accounting-preprocessor.md`.
- Added `bindings` so tooling can locate the Markdown explanation without treating natural language as contract data.

### 2.0.0 - 2026-04-23

Change type: major, breaking contract revision.

- Replaced the v1 sheet-specific contract with a generic config-driven batch normalization contract.
- Made `sourceHeaders` mandatory for detection and `headers` mandatory for the flattened output row.
- Added batch result, manifest, validation report, schema references, matching rules, and expected failure classes.
- Rejected dual v1 and v2 config support so every mapping follows one contract path.
- Bumped normalized sheet manifest instances to `ipweb.accounting.normalized-sheet.v2` because `configId` became required traceability.
- Brought the normalization schema artifacts into the versioned contract set:
  `accounting-normalization-config.schema.json`,
  `accounting-normalization-batch-result.schema.json`,
  `accounting-normalized-sheet-manifest.schema.json`, and
  `accounting-normalization-validation-report.schema.json`.

### 1.0.0 - 2026-04-23

Change type: initial contract baseline.

- Established the initial `財2-1` normalized acceptance workbook contract.
- Captured source immutability, single-sheet normalized workbook shape, header detection, stop rules, and validation gates.

## Related Contract Governance Documents

- `../accounting/cash-flows/prd.md` - 1.1.0, implemented, 2026-04-23.
- `../accounting/cash-flows/test-plan.md` - 1.5.0, implemented, 2026-04-28.
- `../accounting/cash-flows/preprocessor-qa-plan.md` - 2.0.0, implemented, 2026-04-23.
- `../accounting/cash-flows/implementation-review.md` - 1.2.0, implemented, 2026-04-23.
- `../accounting/cash-flows/persistence-contract-review.md` - 1.2.0, implemented, 2026-04-23.
- `../accounting/cash-flows/persistence-acceptance-report.md` - 1.4.0, implemented, 2026-04-28.
- `../accounting/cash-flows/quality-assurance-report.md` - 1.0.0, implemented, 2026-04-23.
- `../accounting/tuitions-fees-income/migration-contract-review.md` - 1.1.0, implemented, 2026-04-23.
- `../accounting/tuitions-fees-income/test-plan.md` - 1.2.0, implemented, 2026-04-28.
- `../accounting/tuitions-fees-income/acceptance-report.md` - 1.1.0, implemented, 2026-04-28.
- `../accounting/balance-sheet/migration-contract-review.md` - 1.1.0, implemented, 2026-04-23.
- `../accounting/balance-sheet/test-plan.md` - 1.2.0, implemented, 2026-04-28.
- `../accounting/balance-sheet/acceptance-report.md` - 1.2.0, implemented, 2026-04-28.
- `../accounting/web-address/migration-contract-review.md` - 1.1.0, implemented, 2026-04-23.
- `../accounting/web-address/test-plan.md` - 1.1.0, implemented, 2026-04-23.
- `../accounting/web-address/acceptance-report.md` - 1.0.0, implemented, 2026-04-23.
- `../accounting/balance-of-payments/migration-contract-review.md` - 1.1.0, implemented, 2026-04-24.
- `../accounting/balance-of-payments/test-plan.md` - 1.1.0, implemented, 2026-04-24.
- `../accounting/balance-of-payments/acceptance-report.md` - 1.1.0, implemented, 2026-04-28.
- `../accounting/related-ratio/migration-contract-review.md` - 1.1.0, implemented, 2026-04-24.
- `../accounting/related-ratio/test-plan.md` - 1.0.0, implemented, 2026-04-23.
- `../accounting/related-ratio/acceptance-report.md` - 1.1.0, implemented, 2026-04-28.
- `../shared-cli-runtime/seed-adapter-related-ratio-contract-review-rounds.md` - 1.0.0, implemented, 2026-04-28.
- `../shared-cli-runtime/seed-adapter-related-ratio-qa-review-gate.md` - 1.0.0, implemented, 2026-04-28.
- `../shared-cli-runtime/seed-adapter-balance-of-payments-contract-review-rounds.md` - 1.0.0, implemented, 2026-04-28.
- `../shared-cli-runtime/seed-adapter-balance-of-payments-qa-review-gate.md` - 1.0.0, implemented, 2026-04-28.
- `../shared-cli-runtime/seed-adapter-balance-sheet-contract-review-rounds.md` - 1.0.0, implemented, 2026-04-28.
- `../shared-cli-runtime/seed-adapter-balance-sheet-qa-review-gate.md` - 1.0.0, implemented, 2026-04-28.
- `../shared-cli-runtime/seed-adapter-tuitions-fees-income-contract-review-rounds.md` - 1.0.0, implemented, 2026-04-28.
- `../shared-cli-runtime/seed-adapter-tuitions-fees-income-qa-review-gate.md` - 1.0.0, implemented, 2026-04-28.
- `../shared-cli-runtime/seed-adapter-cash-flows-contract-review-rounds.md` - 1.0.0, implemented, 2026-04-28.
- `../shared-cli-runtime/seed-adapter-cash-flows-qa-review-gate.md` - 1.0.0, implemented, 2026-04-28.
- `narratives/accounting-cash-flows.md` - 3.3.0, implemented, 2026-04-28.
- `narratives/accounting-report-persistence.md` - 1.1.0, implemented, 2026-04-23.
- `narratives/accounting-cash-flows-persistence.md` - 1.2.0, implemented, 2026-04-23.
- `narratives/accounting-tuitions-fees-income.md` - 1.1.0, implemented, 2026-04-28.
- `narratives/accounting-tuitions-fees-income-persistence.md` - 1.0.0, implemented, 2026-04-23.
- `narratives/accounting-balance-sheet.md` - 1.2.0, implemented, 2026-04-28.
- `narratives/accounting-balance-sheet-persistence.md` - 1.0.0, implemented, 2026-04-23.
- `narratives/accounting-web-address.md` - 1.0.0, implemented, 2026-04-23.
- `narratives/accounting-web-address-persistence.md` - 1.0.0, implemented, 2026-04-23.
- `narratives/accounting-balance-of-payments.md` - 1.1.0, implemented, 2026-04-28.
- `narratives/accounting-balance-of-payments-persistence.md` - 1.0.0, implemented, 2026-04-24.
- `narratives/accounting-related-ratio.md` - 1.1.0, implemented, 2026-04-28.
- `narratives/accounting-related-ratio-persistence.md` - 1.0.0, implemented, 2026-04-23.
- `narratives/accounting-preprocessor.md` - 1.0.0, implemented, 2026-04-23.
- `narratives/accounting-test-db.md` - 1.2.0, implemented, 2026-04-23.
- `../shared-workbook-normalization/reverse-analysis.md` - 1.0.0, implemented, 2026-04-23.
- `../shared-workbook-normalization/contract-revision-proposal.md` - 2.0.0, implemented, 2026-04-23.
- `../shared-workbook-normalization/review-rounds.md` - 1.0.0, implemented, 2026-04-23.
- `../shared-workbook-normalization/qa-plan.md` - 1.0.0, implemented, 2026-04-23.
- `../shared-workbook-normalization/acceptance-report.md` - 1.0.0, implemented, 2026-04-23.
- `../shared-workbook-normalization/worklog.md` - 1.0.0, implemented, 2026-04-23.
- `../shared-workbook-normalization/handoff.md` - 1.0.0, implemented, 2026-04-23.

## student.sird_assistances_for_student.import

- 0.1.0 / 2026-10-01：技專113/1 flat來源、303列；exact kinds、有號Int32逐欄fallback與male-major shape；七階段Seed／QueryService／single persistence boundary。mixed period明確拒絕；production RPT_SEQ由現有SEQ_RPT推導。

## student.stat_accommodation_status.import

- 0.1.0 / 2026-10-01：使用者改採STAT住宿，校8/校9 profile、年度semester1、preservedcampusgrain、source329→target329；legacy numeric／county／21欄schema，驗收需正式CITY對照。

## student.studb_student_statistics.import

2026-10-01 0.1.0：固定八legacycodes、147校→1176細列、TypeDescriptor空值預設及hex忠實語意、13欄／SEQ交易；contract/QA先行。

## 2026-10-01 休退學 artifact identity 修正

0.2.0：JSON輸出標識應各自是studb-suspension-status／studb-dropout-status，不得誤用住宿標識；無輸入／數值／stage／MSSQL變更，補兩項regression與重播。

## student.stage_role_conformance

2026-10-01 0.1.0：26學生七階段逐角色審查；首批20pure-query效果宣告校正，各slicepatch版本/narrative先行，不等同Shape職責已通過。

## student.stat_student_statistics role correction 1.2.2

2026-10-01：Normal／Graduate共用Seed，Apply sourcegrain，Shape2/6targetrows，private parsing與QueryService periodDTO；資料政策／DDL不變，trace中間粒度正確化。

StatStudent1.2.2：補同表連續RPT_SEQ correctness fix及STATUS/COUNT persistence model nullable alignment，JSON/sourcebusiness值政策保持。

## 2026-10-01 學16角色重審 0.3.0

Rules source-school typed metrics；Shape owns5system targets；stageprivate parser，QueryService readonly period DTO exact SQL；修正重複匯入RPT_SEQ碰PK與count超界驗證，schema17欄不變。Contract及QA須先review後red及fill。

## 2026-10-01 STAT休退學職責複核0.2.0

Rules sourcegrain→Shape detail與universitysummary→Prepare technicalplan；private numeric／readonlyperiodQueryDTO、repeatPK修正、subtotal與summaryoverflow guard及productionnullable對齊；原orderedJSON及legacy numeric/token保持。Contract/QA review後正式red，再fill。

## 2026-10-01 MOE assistant family role amendment 1.92.0

學17／18／19 contracts1.1.0：Rules source grain、Shape固定2／5／12、private parsing、Prepare technical projection；既有MAX offset保留且Int32 checked。學18明示decimal(10,0)/(10,2)round後上限診斷。兩source current full-field／two-round／actualrollback驗收；formal reference NOT_RUN。

## 1.93.0 / 2026-10-01 SIRD source role amendment

Participation1.1.0／Cooperation0.2.0／College1.1.0：Rules來源粒度與Shape四列或忠實1:1，stage-private parser，readonly QueryService exactSQL，checkedMAXoffset／nullablemodel對齊及cooperation Int32邊界structuredissue。Contract及QA先行，未填充或驗收前不簽PASS。

## student.sird_graudated_master_and_doctorate_thesis.import

- 1.1.0 / 2026-10-02：Rules來源十三具名metrics、Shape主明細平坦集合與ParentIndex，privateparser／report-owned readonly QueryDTO，保留原百分比與name-first lookup，明示decimal／checked offset容量失敗修正。

## 2026-10-02 四份既有 SIRD 職責修訂

- 進修交換／雙聯／就學 contract 0.1.2、延畢 0.2.2：保留來源粒度與既有2／2／4／10 Shape、零列及批准排序。
- public parser收回Apply private；resolver沿readonly QueryService／DTO保持原SQL、TOP1、同connection code/name fallback與key-only成功條件。前三target欄映射移Shape，Prepare僅projection。
- 四RPT_SEQ offset checked；Study COUNT model nullable及Delay COUNT DataTable NOTNULL對齊DDL。只有Study DEPARTMENT_NAME限定44筆相容字形target NFKC；其他name不改，raw／normalized不變。
- Contract／QA／獨立design在formal26 assertion red前完成；本aggregate changelog entry於closeout補登，不宣稱它先於implementation。正式reference NOT_RUN，source-derived fixtures與production reference驗收分列。

## 2026-10-02 註冊率三份職責修訂

系所0.3.0／學制與全校0.2.0：核准合法identity Shape，privateparser／readonly PeriodDTO QueryService，Int32count與decimal10,4及escapedtext容量，原numeric-only HTML decode／namedliteral、百分比rounding與查詢語意保留。MSSQL RPT_SEQ使用已配SEQ_RPT key checked減一，SystemFOREIGN_REGISTER_COUNT model nullable對齊DDL；以同來源两輪、全欄、actualBulkjointrollback驗收。正式reference NOT_RUN。

## 2026-10-02 student.sird_assistances_for_student.import 0.2.0

角色修訂先於red/fill：Validate結構、Apply原期間業務檢查；既有私有parser／readonly query／Shape／Prepare及numeric保持，Commit wide subtraction checked bound。正式references與HEDB仍待補。

## 2026-10-02 student.stat_accommodation_status.import 0.3.0

Validate結構/metadata枚舉、Rules原period業務、Shape目標decimal10,4round/capacity、Preparetechnical，adapterwidechecked序號。保campus/grade/order/numeric/query與simulatedCITY限制；先contract/QA才red/fill。

## student.stat_foreign_student_statistics.import — 0.5.0

2026-10-02：正式red及填充前鎖定必要性/role/signednumeric/schema/query/allocator修訂，既有多profileSeed組合不擴充；參見narrative0.5.0及foreign QA packet。

### student.studb_dropout_status.import 0.3.0 / 2026-10-02

原source/count/query/1:1 Shape語意保持；Rule year precheck與target capacity/checked sequence為最小role修正，無Seed/helper擴充。

### student.studb_student_statistics.import 0.2.0 / 2026-10-02

Source program名稱保留於Rules、fixed-code target對應歸Shape；原numeric/query/year/output语意保持，新增真capacity/checked sequence。

### student.studb_suspension_status.import 0.3.0 / 2026-10-02

保原signed strict parser／sharedreadonlyHEIP／1:1flatten八counts，最小Yearrole、真capacity與checkedsequence修正。

<!-- Master branch history retained independently of student branch version numbering. -->
- `../accounting-normalization/reverse-analysis.md` - 1.0.0, implemented, 2026-04-23.
- `../accounting-normalization/contract-revision-proposal.md` - 2.0.0, implemented, 2026-04-23.
- `../accounting-normalization/review-rounds.md` - 1.0.0, implemented, 2026-04-23.
- `../accounting-normalization/qa-plan.md` - 1.0.0, implemented, 2026-04-23.
- `../accounting-normalization/acceptance-report.md` - 1.0.0, implemented, 2026-04-23.
- `../accounting-normalization/worklog.md` - 1.0.0, implemented, 2026-04-23.
- `../accounting-normalization/handoff.md` - 1.0.0, implemented, 2026-04-23.

## 參考來源

- [校務評鑑匯入契約](institutional-evaluation.contract.yaml)：版本 0.1.0 至 0.7.0 的契約來源。
- [校務評鑑匯入敘事](narratives/institutional-evaluation.md)：驗收條件連結。
- [校務評鑑測試設計](../evaluation-institutional-evaluation/test-design.md)：驗證範圍與操作程序。
- [本次技專第二週期 evidence](../../../../core/evidence/institutional-evaluation/IE-20260831-1150626-TVEDB-CYCLE2-01/README.md)：來源、差異、G1 Docker MSSQL、第一次 G2 安全停止、View 部署及其後 G2 新連線驗收的完整紀錄。

## 2026-10-05 research.spin_out 1.0.0

Root-reviewed contract locks all 17 source profiles, active legacy full-cohort lookup, fixed 113 zero fill, seven Seed stages, main 14 / employee 9 ERD columns with trx_user, atomic parent-child persistence, warnings and explicit simulated-reference/identity overlay. Formal metadata and cohort remain NOT_VERIFIED. See research/report-migration/spin-out/root-contract-review.md.
