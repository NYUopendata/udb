# Pre-Commit Checklist

> **Purpose**: Verification checklist before committing code
>
> **Usage**: Review all items before running `git commit`. All items should be ✓ (yes).

---

## Security & Safety

- [ ] **No hardcoded credentials** - No passwords, API keys, connection strings in code
- [ ] **No SQL injection vectors** - All database queries use parameterized queries or EF LINQ
- [ ] **Input validation present** - User inputs are validated and sanitized
- [ ] **Authorization checks added** - Permissions verified before data access/modification
- [ ] **No secrets in commit** - Check files for .env, credentials.json, connection strings
- [ ] **No local AI settings in commit** - `.claude/settings.local.json` is not staged (local-only)

## Code Quality

- [ ] **Code compiles** - Run `dotnet build` successfully
- [ ] **All tests pass** - Run `dotnet test` with zero failures
- [ ] **Remote CI coverage confirmed** - If local build/tests are skipped with approval, ensure an equivalent remote CI workflow runs on push/PR
- [ ] **No disabled tests** - Tests are enabled (or documented if disabled)
- [ ] **Files read before editing** - Used Read tool before Edit/Write
- [ ] **Layer boundaries respected** - No data access in presentation layer, no UI in domain

## Architecture & Patterns

- [ ] **Existing patterns followed** - Studied similar features, replicated structure
- [ ] **Naming conventions match** - Projects, classes, methods follow established patterns
- [ ] **Service pattern used** - Services inherit from BaseService<T> hierarchy
- [ ] **Repository pattern used** - Data access through IRepository<T> or IBaseRepository<T>
- [ ] **Transactions scoped** - Multi-table operations wrapped in DbContextScope or transaction

## Data Integrity

- [ ] **Audit trail maintained** - TRX_DATE, TRX_USER_KEY populated for modifications
- [ ] **Foreign keys respected** - No orphaned records created
- [ ] **Validation present** - Data validated before insertion/update
- [ ] **No breaking schema changes** - Database schema changes are migration-based

## Documentation & Communication

- [ ] **Public APIs documented** - XML doc comments for public methods
- [ ] **Complex logic explained** - Comments explain "why" for non-obvious code
- [ ] **Architecture docs updated** - CLAUDE.md updated if architectural changes made
- [ ] **Governance docs reviewed** - If CHARTER/PRINCIPLES/Implementation-principle changed, ADR created, overlap check recorded, PR review planned
- [ ] **Commit message clear** - Descriptive message following format guidelines

## Verification Questions (Ask Before Committing)

- [ ] **Did I ask when uncertain?** - Clarified ambiguous requirements with user
- [ ] **Did I research before implementing?** - Studied codebase patterns, similar features
- [ ] **Did I verify current state?** - Read files, checked database schema before changes
- [ ] **Are there any known bugs?** - No known issues in the code being committed
- [ ] **Would I merge this in production?** - Code quality meets production standards
- [ ] **No protected-branch push** - No direct `git push` to `main` or `release/*` (use PR flow)

## Quick Verification Commands

```bash
# Build check
dotnet build IP_Web.sln

# Test check
dotnet test IP_Web.sln

# Security scan (if available)
# dotnet tool run security-scan

# Git status
git status

# View changes before commit
git diff --cached
```

## Exception Process

If any checklist item is ✗ (no):

1. **Fix the issue** before committing (preferred)
2. **Get user approval** if exception required:
   - State which checklist item(s) violated
   - Explain why exception necessary
   - Confirm equivalent remote CI coverage on push/PR (document workflow name)
   - Document exception in commit message
3. **Mark in commit message**: Add `[CHECKLIST-EXCEPTION: reason]` to message

## Automated Checks (Future)

These items can be automated via pre-commit hooks:

- SQL injection pattern detection
- Hardcoded credential scanning
- Build verification
- Test execution
- Naming convention linting
- Layer boundary architecture tests

**Goal**: Make checklist violations impossible through automation.

---

## Quick Reference

**Before every commit, verify**:
- ✅ Security: No secrets, no SQL injection, authorization present
- ✅ Quality: Builds, tests pass, patterns followed
- ✅ Data: Audit trail, foreign keys, validation
- ✅ Docs: Comments, XML docs, architecture updates

**Remember**: It's easier to prevent bugs than fix them in production.

---

*Version: 1.0*
*Last Updated: 2026-01-04*
*Related: PRINCIPLES.md, Implementation-principle.md*
