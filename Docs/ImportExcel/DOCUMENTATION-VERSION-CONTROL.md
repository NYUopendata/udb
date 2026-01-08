# Documentation Version Control Guidelines

> **Purpose**: Ensure all documentation changes are properly versioned and tracked
>
> **Authority**: Mandatory for all specification and work item documents
>
> **Status**: Active

---

## Mandatory Version Update Rules

### When to Update Version

**ALWAYS update version when making ANY of these changes:**

1. ✓ Entity property changes (add/remove/rename/retype)
2. ✓ Command/DTO structure changes
3. ✓ Handler algorithm changes
4. ✓ Validation rule changes
5. ✓ Data transformation logic changes
6. ✓ Database schema mapping changes
7. ✓ Value object usage changes
8. ✓ Status changes (draft → implemented, etc.)
9. ✓ Implementation strategy changes
10. ✓ Test specification changes

### Version Numbering (Semantic Versioning)

**Format**: `MAJOR.MINOR.PATCH`

- **MAJOR** (x.0.0): Breaking changes, complete redesign
  - Example: Changing from primitive types to value objects
  - Example: Changing command pattern entirely

- **MINOR** (0.x.0): New features, significant additions
  - Example: Adding new validation rules
  - Example: Adding new properties to entity
  - Example: Changing status from draft to implemented

- **PATCH** (0.0.x): Bug fixes, documentation clarifications
  - Example: Fixing typos
  - Example: Clarifying ambiguous descriptions
  - Example: Adding missing examples

---

## Mandatory Checklist Before Committing Documentation

**STOP! Before committing any `.yaml`, `.md`, or documentation file:**

- [ ] **Version Updated?** - Check metadata section has new version number
- [ ] **Changelog Updated?** - New entry in changelog with:
  - [ ] Version number
  - [ ] Date (YYYY-MM-DD)
  - [ ] Clear list of changes
- [ ] **Status Accurate?** - Status reflects current state (draft/in-progress/implemented/verified)
- [ ] **Cross-References Updated?** - If this doc references others, are they consistent?

---

## Mandatory Checklist Before Committing Code Changes

**STOP! Before committing any code changes (especially refactoring):**

- [ ] **Project File Updated?** - For .NET Framework 4.8 projects:
  - [ ] Remove old file references from .csproj
  - [ ] Add new file references with correct paths
  - [ ] Verify all new `.cs` files are included in `<Compile Include="..." />`
- [ ] **Namespace Consistency?** - All namespaces match folder structure
- [ ] **Compilation Verified?** - Project builds without errors (if possible)
- [ ] **Git Status Checked?** - All moved/renamed files properly tracked

---

## Example: Proper Version Update

### ✓ GOOD - Complete Version Update

```yaml
metadata:
  createdDate: 2026-01-07
  version: 1.2.0  # ← VERSION UPDATED
  status: implemented  # ← STATUS UPDATED
  reviewers: []
  changelog:
    - version: 1.2.0  # ← NEW ENTRY
      date: 2026-01-08  # ← TODAY'S DATE
      changes:  # ← CLEAR DESCRIPTION OF CHANGES
        - Fully implemented entity with value object properties
        - Entity now uses AcademicYear value object instead of int YEAR
        - Handler updated to assign value objects directly to entity
        - Status changed from draft to implemented

    - version: 1.1.0  # ← PREVIOUS ENTRIES PRESERVED
      date: 2026-01-07
      changes:
        - Added value object usage
```

### ✗ BAD - Missing Version Update

```yaml
metadata:
  createdDate: 2026-01-07
  version: 1.1.0  # ← FORGOT TO UPDATE VERSION!
  status: implemented  # ← Status changed but version didn't
  reviewers: []
  changelog:
    - version: 1.1.0  # ← NO NEW CHANGELOG ENTRY
      date: 2026-01-07
      changes:
        - Added value object usage
    # ← MISSING: No entry for today's changes!
```

---

## Pre-Commit Hook (Recommended)

Create a git pre-commit hook to check for version updates:

```bash
#!/bin/bash
# .git/hooks/pre-commit

# Check if any .yaml files in Docs/ are being committed
yaml_files=$(git diff --cached --name-only | grep '^Docs/.*\.yaml$')

if [ -n "$yaml_files" ]; then
    echo "⚠️  Documentation files detected in commit:"
    echo "$yaml_files"
    echo ""
    echo "MANDATORY CHECKLIST:"
    echo "  [ ] Version number updated in metadata?"
    echo "  [ ] Changelog entry added with today's date?"
    echo "  [ ] Status reflects current state?"
    echo ""
    read -p "Have you completed the checklist above? (y/n) " -n 1 -r
    echo
    if [[ ! $REPLY =~ ^[Yy]$ ]]; then
        echo "❌ Commit aborted. Please update documentation version and changelog."
        exit 1
    fi
fi
```

---

## Automation Reminder

**For AI Assistants (Claude Code):**

When modifying documentation files (`.yaml`, `.md` in `Docs/`):

1. **ALWAYS read the current version first**
2. **Increment version appropriately** (major/minor/patch)
3. **Add changelog entry** with date and changes
4. **Update status if applicable**
5. **Update .csproj if code structure changed**
6. **Verify all items before considering task complete**

**Example workflow:**
```
1. Read current spec file
2. Note current version: 1.1.0
3. Make changes to entity/handler/validation
4. Determine change type: MINOR (new properties added)
5. Set new version: 1.2.0
6. Add changelog entry with today's date
7. Update status if changed
8. If files moved/created: Update .csproj with new <Compile Include="..." />
9. Verify compilation (if possible)
10. Commit with message: "docs: Update MoeNonRegularTeacherStatistics spec to v1.2.0"
```

**For code refactoring with new folder structure:**
```
1. Create new folder structure
2. Move/create files
3. Update namespaces in all affected files
4. Update .csproj file:
   - Remove old <Compile Include="OldPath\File.cs" />
   - Add new <Compile Include="NewPath\File.cs" /> for each new file
5. Update any references in other files
6. Update documentation version and changelog
7. Verify everything compiles
```

---

## Rationale

**Why this matters:**

1. **Traceability** - Know exactly when and why changes were made
2. **Communication** - Team members see what changed without reading entire diff
3. **Rollback** - Can identify specific version to revert to
4. **Auditability** - Compliance and review processes require version history
5. **Dependencies** - Other docs/code may reference specific versions

**Cost of not versioning:**

- ❌ Lost context on why changes were made
- ❌ Confusion about current vs historical state
- ❌ Difficulty tracking implementation progress
- ❌ Risk of implementing outdated specifications
- ❌ Failed audits and compliance issues

---

## Version Control Metadata Template

**All specification files MUST include this metadata section:**

```yaml
metadata:
  createdDate: YYYY-MM-DD      # Date specification was first created
  version: X.Y.Z                # Current version (semantic versioning)
  status: draft|in-progress|implemented|verified|deprecated
  reviewers: []                 # List of people who reviewed this version
  changelog:                    # MUST have at least one entry
    - version: X.Y.Z            # Version number
      date: YYYY-MM-DD          # Date of this version
      changes:                  # Bullet list of changes
        - Description of change 1
        - Description of change 2
```

---

## Related Documents

- **PRINCIPLES.md** - Core engineering principles (includes documentation standards)
- **Implementation-principle.md** - Implementation guidelines
- **ADR-002** - Command/Handler pattern refactoring (references versioned specs)

---

*Version: 1.0*
*Created: 2026-01-08*
*Authority: Mandatory for all documentation*
*Review: Quarterly*
