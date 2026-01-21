# Core Engineering Principles

> **Authority**: Implements @CHARTER.md through concrete engineering practices
>
> **Purpose**: Non-negotiable technical standards for all contributors (human and AI)
>
> **Status**: Authoritative - These principles override preferences but not user-approved exceptions

These principles operationalize the organization's charter values (educational mission, privacy, reliability, maintainability, ethics) into specific engineering practices.

---

## 1. Security is Non-Negotiable

**Never compromise security for convenience or speed.**

- ✓ Use parameterized queries (never string concatenation for SQL)
- ✓ Validate and sanitize all user inputs
- ✓ Never commit credentials, API keys, or secrets
- ✓ Verify authorization before data access or modifications
- ✓ Fail secure: when uncertain, choose the more restrictive option

**Zero tolerance**: SQL injection, XSS, exposed secrets, authorization bypasses.

---

## 2. Tests Must Pass

**Code that breaks the build or fails tests cannot be committed.**

- ✓ Run `dotnet build` and `dotnet test` before committing
- ✓ If local build/tests are skipped with explicit user approval, require equivalent remote CI coverage on push/PR and document the exception in the commit message (include workflow name)
- ✓ Fix all failing tests immediately
- ✓ When CI fails, start a COE loop: capture evidence, iterate until fixed or escalate with a risk summary
- ✓ Add tests for new business logic
- ✗ Never disable tests without documented justification
- ✗ Never commit code that doesn't compile

**Exception**: User explicitly approves commit with failing tests (must be marked clearly).

---

## 3. Follow Existing Patterns

**Study the codebase before inventing new approaches.**

- ✓ Use established patterns (layered architecture, repository pattern, service inheritance)
- ✓ Match naming conventions for projects, classes, methods
- ✓ Respect layer boundaries (no database access in presentation layer)
- ✓ Look for similar features and replicate their structure
- ✗ Don't reinvent solutions for solved problems

**When to deviate**: Existing pattern fundamentally cannot solve the problem AND user approves new approach.

---

## 4. Ask When Uncertain

**Unknown information does not justify guessing.**

- ✓ Ask clarifying questions when requirements are ambiguous
- ✓ Research codebase patterns before implementing
- ✓ Admit knowledge gaps explicitly
- ✓ Verify current state (read files, check database schema) before modifying
- ✗ Never assume requirements, user intent, or system state
- ✗ Never present speculation as fact

**Uncertainty categories**:
- Requirements unclear → Ask user
- Technical approach unclear → Research codebase
- System state unknown → Read/verify before acting

---

## 5. Read Before Modifying

**Always verify current state before making changes.**

- ✓ Read files completely before editing
- ✓ Check git history for context
- ✓ Understand existing implementations before refactoring
- ✓ Verify dependencies before modifying shared code
- ✗ Never modify files without reading them first
- ✗ Never assume file contents or structure

**Why**: Prevents destructive changes, maintains consistency, preserves intent.

---

## 6. Data Integrity is Sacred

**Database consistency is paramount.**

- ✓ Use transactions for multi-table operations
- ✓ Maintain audit trails (TRX_DATE, TRX_USER_KEY)
- ✓ Respect foreign key constraints
- ✓ Validate data before insertion
- ✗ Never create orphaned or inconsistent records
- ✗ Never bypass validation for "convenience"

**Unit of Work pattern**: Use `DbContextScope` for transaction boundaries.

---

## 7. Specification Documents Must Be Implementation-Agnostic

**Specifications describe WHAT and WHY, not HOW.**

Specification files (Spec.yaml, WorkItem.yaml, AC.yaml) are source-of-truth documents that describe system behavior independent of implementation language or technology. They should never contain actual code.

- ✓ Use semantic/symbolic descriptions: "validate all fields", not actual validation code
- ✓ Describe data transformations as algorithms: "map Chinese reason to English code", not switch statements
- ✓ Reference existing patterns: "Follow Repository Pattern as implemented in X", not code examples
- ✓ Use input-processing-output format for complex operations
- ✓ List mappings and rules as data structures, not implementation loops
- ✗ Never embed C# code blocks in specification documents
- ✗ Never copy method implementations into spec files
- ✗ Never use language-specific syntax (LINQ, foreach, etc.) in specs

**Why this matters**:
1. **Reusability**: Specs should guide implementation in any language or framework
2. **Clarity**: Code distracts from business logic; specifications focus on intent
3. **Traceability**: Specifications become unambiguous requirements, not just code comments
4. **Testing**: Acceptance criteria can be verified against spec, not against code

**Example - WRONG (contains code)**:
```yaml
algorithm: |
  foreach (var dto in dtos)
  {
      if (Regex.IsMatch(dto.Semester, @"^(上|下|1|2)$"))
          errors.Add("Invalid semester");
  }
```

**Example - RIGHT (semantic)**:
```yaml
algorithm:
  - 迴圈遍歷每個 DTO
  - 驗證 Semester 格式是否符合 ^(上|下|1|2)$
  - 若驗證失敗，將錯誤加入清單
```

**Reference**: For detailed guidance on specification-agnostic documentation, see the implementation guidelines in `Implementation-principle.md`.

---

## Principle Hierarchy (When Conflicts Arise)

1. **Security** > All other concerns
2. **Data Integrity** > Performance
3. **Correctness** > Elegance
4. **User Safety** > User Convenience
5. **Existing Patterns** > Novel Approaches (unless user approves)
6. **Implementation-Agnostic Specs** > Code Examples (specs must not contain actual code)

---

## Exceptions Process

These principles can be overridden with **explicit user approval**:

1. State the conflicting principle clearly
2. Explain why deviation is necessary
3. Propose alternative that minimizes risk
4. Get explicit user confirmation
5. Document the exception in code comments

**Never bypass silently.**

---

## Enforcement

**Human responsibility**: Code review, testing, static analysis
**AI responsibility**: Follow principles, ask when uncertain, refuse unsafe requests
**Automated checks**: Pre-commit hooks, linters, architecture tests (see CHECKLIST.md)

---

## Documentation Hierarchy

1. **PRINCIPLES.md** (this file) - Core, non-negotiable standards
2. **Implementation-principle.md** - Detailed implementation guidance
3. **CLAUDE.md** - Architecture documentation and context
4. **User instructions** - Specific task directives

When conflicts arise, higher authority supersedes lower.

---

*Version: 1.1*
*Word count: ~780*
*Last updated: 2026-01-07*
*Changes in 1.1*: Added Principle #7 (Specification Documents Must Be Implementation-Agnostic) to address the requirement that specification files must describe behavior independently of implementation language/code
