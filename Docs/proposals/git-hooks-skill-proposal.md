# Proposal: Create Claude Skill for Automated Git Hook Generation

## Background

We recently implemented a three-level documentation hierarchy (CHARTER.md → PRINCIPLES.md → Implementation-principle.md) with ADR-001 documenting the design process. As part of enforcement, we created a manual pre-commit hook to automatically verify compliance with PRINCIPLES.md.

**Current state**: 
- Manual pre-commit hook in `.git/hooks/pre-commit`
- Checks: SQL injection, hardcoded secrets, test failures
- Works well but is project-specific and not easily reusable

## Proposal

Create a **reusable Claude skill** that can automatically generate and install git hooks based on any project's principles documentation.

## What Would a Skill Do?

A skill called `setup-git-hooks` would:

1. **Analyze** project principles (PRINCIPLES.md, CHECKLIST.md, etc.)
2. **Identify** which principles can be automatically enforced
3. **Generate** appropriate git hooks (pre-commit, pre-push, commit-msg)
4. **Install** hooks in `.git/hooks/` with proper permissions
5. **Test** hooks to ensure they work
6. **Document** usage, bypass instructions, and what's being checked

### Example Usage

```bash
# In any project with PRINCIPLES.md
/setup-hooks

# Skill analyzes principles and generates custom hooks
# Output: 
# ✓ Created .git/hooks/pre-commit
# ✓ Checking: SQL injection, secrets, tests
# ✓ Tested successfully
```

## Benefits

### For Our Organization

- **Consistency**: All projects can have automated enforcement
- **Reusability**: Write once, use across all projects
- **Adaptability**: Hooks automatically adapt to each project's principles
- **Maintainability**: Update skill once, all projects benefit
- **Knowledge capture**: Encodes our enforcement best practices

### For Individual Projects

- **Quick setup**: Generate hooks in seconds vs hours
- **Customization**: Each project gets hooks matching ITS principles
- **Evolution**: Easy to regenerate when principles change
- **Reduced errors**: Automated enforcement catches violations early

### For the Community

- **Open source potential**: Could share with other organizations
- **Best practices**: Demonstrates how to enforce documentation
- **Replication**: Other teams can adapt for their needs

## Implementation Approaches

### Option 1: Simple Slash Command (Quick Start)

**File**: `.claude/commands/setup-hooks.md`

**Pros**:
- Quick to implement (1-2 hours)
- Easy to test and iterate
- No complex structure

**Cons**:
- Less reusable across projects
- Manual installation per project

### Option 2: Full Skill Package (Comprehensive)

**Structure**:
```
.claude/
└── skills/
    └── git-hooks/
        ├── skill.json          # Metadata
        ├── prompt.md           # Instructions
        ├── templates/          # Hook templates
        │   ├── pre-commit.sh
        │   ├── pre-push.sh
        │   └── commit-msg.sh
        └── tests/              # Test cases
```

**Pros**:
- Professional structure
- Easy to share/distribute
- Template-based flexibility
- Testable

**Cons**:
- More upfront work (1-2 days)
- Needs proper testing
- Requires documentation

### Option 3: Organization-Level Shared Skill

**Location**: Separate repo, installed across all projects

**Pros**:
- Single source of truth
- Centralized updates
- Cross-project consistency
- Version control

**Cons**:
- Most complex setup
- Requires infrastructure
- Deployment process needed

## Checks That Could Be Automated

Based on our PRINCIPLES.md:

| Principle | Automated Check | Feasibility |
|-----------|----------------|-------------|
| **Security is Non-Negotiable** | SQL injection patterns | ✅ High |
| | Hardcoded secrets detection | ✅ High |
| | Authorization checks present | ⚠️ Medium |
| **Tests Must Pass** | Run test suite | ✅ High |
| | Test coverage threshold | ⚠️ Medium |
| **Follow Existing Patterns** | Naming conventions | ✅ High |
| | Architecture boundaries | ⚠️ Medium (needs tests) |
| | Service pattern usage | ⚠️ Medium |
| **Ask When Uncertain** | ❌ Cannot automate | ❌ Low |
| **Read Before Modifying** | ❌ Cannot automate | ❌ Low |
| **Data Integrity is Sacred** | Transaction pattern check | ⚠️ Medium |
| | Audit field population | ✅ High |

**Legend**: ✅ Easy to automate | ⚠️ Possible but complex | ❌ Not automatable

## Proposed Roadmap

### Phase 1: Validation (2-4 weeks) ⬅️ **We are here**

- ✅ Use current manual hook
- 📊 Collect data on effectiveness
- 📝 Document what works/doesn't work
- 🗣️ Get team feedback

**Decision point**: Is automated enforcement valuable?

### Phase 2: Skill Development (1-2 weeks)

If Phase 1 shows value:
- Create basic skill (Option 1 or 2)
- Test on 2-3 projects
- Iterate based on feedback
- Document usage

**Decision point**: Does skill save time vs manual approach?

### Phase 3: Organization Rollout (1 month)

If Phase 2 successful:
- Standardize skill structure
- Create installation guide
- Train team on usage
- Roll out to all projects

### Phase 4: Open Source (Optional, 3+ months)

If Phase 3 successful:
- Clean up for public release
- Write comprehensive docs
- Share with community
- Maintain based on feedback

## Questions for Discussion

### Technical

1. **Which implementation option** should we pursue? (1/2/3)
2. **What checks are most valuable** to automate? (See table above)
3. **How do we handle false positives** when they occur?
4. **Should hooks be mandatory** or optional per developer?
5. **How do we test** the skill itself?

### Process

6. **Who would maintain** the skill long-term?
7. **How do we handle updates** across multiple projects?
8. **What's the installation process** for new developers?
9. **How do we document** skill usage?
10. **What's our support model** when hooks break?

### Organizational

11. **Should this be organization-wide** or project-specific?
12. **Do we have resources** to build/maintain this?
13. **What's our timeline** for implementation?
14. **Should we open source** eventually?
15. **How does this fit** with our CI/CD strategy?

## Risks & Mitigations

| Risk | Impact | Mitigation |
|------|--------|------------|
| **False positives block work** | High | Start with minimal checks, easy bypass |
| **Skill generates broken hooks** | High | Comprehensive testing, validation |
| **Team doesn't adopt** | Medium | Get buy-in early, show value |
| **Maintenance burden** | Medium | Clear ownership, good docs |
| **Divergence across projects** | Low | Centralized skill, version control |

## Success Metrics

How we'll know if this is working:

1. **Time saved**: Hook generation time vs manual (target: 90% reduction)
2. **Adoption rate**: % of projects using skill (target: 80%+)
3. **Error reduction**: Violations caught pre-commit vs in review (target: 50% reduction)
4. **Developer satisfaction**: Survey score (target: 4/5+)
5. **Maintenance cost**: Hours spent on hook updates (target: <2h/month)

## Action Items

**Before next meeting**:
- [ ] Review current pre-commit hook effectiveness (last 2 weeks)
- [ ] Identify top 3 violations we want to catch automatically
- [ ] Research existing git hook generation tools
- [ ] Estimate time required for each implementation option

**Discussion topics**:
- [ ] Vote on implementation approach (Option 1/2/3)
- [ ] Decide on initial check set (start minimal)
- [ ] Assign owner/maintainer
- [ ] Set timeline for Phase 2 (if approved)

## References

- [ADR-001: Documentation Structure](Docs/ADR/001-documentation-structure-for-ai-agents.md) - Context on our principles
- [PRINCIPLES.md](PRINCIPLES.md) - What we're trying to enforce
- [CHECKLIST.md](CHECKLIST.md) - Manual checklist we could automate
- [Current pre-commit hook](.git/hooks/pre-commit) - Working example
- [Claude Skills Documentation](https://code.claude.com/docs/en/skills) - How to build skills

## Next Steps

1. **Discuss this proposal** in upcoming team meeting
2. **Gather feedback** via comments below
3. **Vote on approach** if team agrees to proceed
4. **Create follow-up issues** for implementation tasks

---

**Please comment below with**:
- Your thoughts on this proposal
- Which implementation option you prefer
- What checks you think are most valuable
- Any concerns or risks I missed
- Whether you'd be interested in contributing

**Labels**: `enhancement`, `discussion`, `tooling`, `documentation`, `needs-decision`
