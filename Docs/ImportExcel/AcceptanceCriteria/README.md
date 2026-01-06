# Acceptance Criteria (AC) Documentation

## Purpose

This directory contains **Acceptance Criteria** documents that define how features are validated and accepted. AC documents are separated from work items to maintain clear separation of concerns between project tracking and quality validation.

## Architecture: The Triad Pattern

```
┌─────────────────┐
│   Work Item     │  What to do, who, when (Project Management)
│   (Tracking)    │
└────────┬────────┘
         │ references
         ├──────────────┬─────────────────┐
         │              │                 │
         ▼              ▼                 ▼
┌─────────────┐  ┌──────────────┐  ┌──────────────┐
│Specification│  │  Acceptance  │  │ Test Plan    │
│   (Design)  │  │  Criteria    │  │ (Optional)   │
│             │  │ (Validation) │  │              │
└─────────────┘  └──────────────┘  └──────────────┘
    Technical        Quality           Testing
    "How to build"   "How to verify"   "How to test"
```

### Separation of Concerns

| Document | Focus | Audience | Update Frequency |
|----------|-------|----------|------------------|
| **Work Item** | Project tracking (status, assignee, dates) | Project managers, scrum masters | High (daily) |
| **Specification** | Technical design (contracts, API, behavior) | Developers, architects | Low (after design approval) |
| **Acceptance Criteria** | Quality validation (testing, verification) | QA, testers, product owners | Medium (refined during sprint) |

## When to Create an AC Document

Create an AC document when:
- Feature has measurable quality gates
- Multiple stakeholders need to sign off
- Testing requirements are complex
- Quality criteria need tracking independent of work item status

## AC Document Structure

```yaml
acceptanceCriteria:
  feature: [Feature name]
  workItem: [Link to work item]
  specification: [Link to technical spec]

  functional:
    - id: AC-F01
      criterion: [What must be true]
      verificationMethod: [How to verify]
      testCases: [List of test cases]
      status: [pending|verified|accepted]
      evidence: [Link to test results]

  quality:
    - id: AC-Q01
      criterion: [Quality metric]
      measurement: [How to measure]
      target: [Numeric or boolean target]
      status: [pending|verified|accepted]
      evidence: [Link to coverage/metric report]

  maintainability:
    - id: AC-M01
      criterion: [Maintainability requirement]
      checklist: [Verification checklist]
      status: [pending|verified|accepted]

  signOff:
    developer: [Sign-off tracking]
    codeReviewer: [Sign-off tracking]
    qaLead: [Sign-off tracking]
    productOwner: [Sign-off tracking]
```

## Acceptance Criteria Categories

### Functional Criteria (AC-F##)
Verify feature behavior and correctness:
- Data transformations work correctly
- Service integrations succeed
- Business rules applied properly
- Data persistence completes successfully
- No data loss or corruption

**Verification**: Unit tests, integration tests, comparison tests

### Quality Criteria (AC-Q##)
Verify code quality and metrics:
- Code coverage targets met
- Line count/complexity reduced
- Naming conventions followed
- No compilation errors/warnings
- Performance requirements met

**Verification**: Coverage tools, static analysis, benchmarks

### Maintainability Criteria (AC-M##)
Verify maintainability and architecture:
- Separation of concerns achieved
- Pattern consistency maintained
- Code structure matches reference implementation
- Documentation complete

**Verification**: Code review, architecture tests

### Performance Criteria (AC-P##)
Verify performance requirements:
- Response time within acceptable range
- Resource usage acceptable
- No performance degradation vs baseline

**Verification**: Performance benchmarks, profiling

## Workflow

### 1. Definition Phase
```
Product Owner + Developer → Draft AC → Review → Approve
```
- AC created during work item planning
- Refined with product owner
- Technical feasibility validated by developer

### 2. Implementation Phase
```
Developer codes → Self-verifies → Updates AC status
```
- Developer marks AC as "verified" when completed
- Links evidence (test results, coverage reports)

### 3. Testing Phase
```
QA runs tests → Validates AC → Marks as "accepted" or "rejected"
```
- QA independently verifies each AC
- Records test evidence
- Flags failed criteria for rework

### 4. Sign-Off Phase
```
All AC accepted → Stakeholder sign-off → Feature accepted
```
- Developer signs off (implementation complete)
- Code reviewer signs off (quality verified)
- QA lead signs off (testing complete)
- Product owner signs off (meets requirements)

## Tracking AC Status

### Status Values

- **pending**: Not yet implemented or verified
- **verified**: Developer claims complete, needs QA validation
- **accepted**: QA validated and accepts
- **rejected**: QA tested and found issues
- **blocked**: Cannot verify due to external dependency

### Evidence Requirements

Each AC should link to objective evidence:
- **Unit tests**: Test class and method name
- **Integration tests**: Test execution results
- **Coverage**: Coverage report URL or screenshot
- **Benchmark**: Performance test results
- **Code review**: Pull request URL
- **Comparison**: Side-by-side comparison results

## Integration with Testing

### Test Case Naming Convention

```
TC-[Category]-[Number]: [Description]

Examples:
- TC-DT-001: Semester transformation "上" → "1"
- TC-SI-010: UniversityKey lookup succeeds
- TC-DP-005: Bulk insert completes
```

### Linking Tests to AC

```yaml
functional:
  - id: AC-F02
    criterion: Semester transformation works
    testCases:
      - TC-DT-001: Input "上" produces "1"
      - TC-DT-002: Input "下" produces "2"
    automatedTest: SemesterTransformationTests.上ToOne()
    evidence: TestResults/20260106-Run01.trx
```

## Best Practices

### Writing Good AC

✅ **DO**:
- Be specific and measurable
- Include clear verification method
- Link to evidence when complete
- Use consistent ID scheme (AC-F##, AC-Q##)
- Define numeric targets for quality metrics

❌ **DON'T**:
- Mix functional and technical concerns
- Write vague criteria ("works well")
- Omit verification method
- Create AC without way to verify

### Example: Good vs Bad

**Bad AC**:
```yaml
criterion: System should work properly
```
Too vague, no verification method.

**Good AC**:
```yaml
id: AC-F05
criterion: PeriodKey lookup via IPeriodQueryService succeeds for all Year/Semester combinations
verificationMethod: Integration test + Mock verification
testCases:
  - TC-SI-001: Lookup (111, 1) returns valid PeriodKey
  - TC-SI-002: Lookup (111, 2) returns valid PeriodKey
mockVerification:
  - IPeriodQueryService called with correct parameters
  - Results cached to avoid repeated lookups
evidence: IntegrationTests/PeriodKeyLookupTests.cs
```

## Directory Structure

```
AcceptanceCriteria/
├── README.md (this file)
├── Teacher/
│   ├── FullTimeTeacherArrears-AC.yaml
│   └── [other teacher AC files]
├── Student/
│   └── [student AC files]
├── Financial/
│   └── [financial AC files]
├── Research/
│   └── [research AC files]
└── School/
    └── [school AC files]
```

## References

- **CHARTER.md**: Organizational commitment to quality and reliability
- **PRINCIPLES.md**: Engineering principle #2 (Tests Must Pass)
- **ADR-002**: ImportExcel refactoring strategy
- **Work Item**: Project tracking (status, assignment)
- **Specification**: Technical design (contracts, behavior)

---

**Maintained by**: QA Team, Engineering Team
**Last Updated**: 2026-01-06
**Version**: 1.0
