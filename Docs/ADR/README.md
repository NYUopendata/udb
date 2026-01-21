# Architecture Decision Records (ADR)

## What are ADRs?

Architecture Decision Records (ADRs) document significant architectural and design decisions made for the IP_Web project. They provide:

- **Historical context**: Why decisions were made
- **Decision transparency**: Reasoning is preserved, not lost
- **Learning artifact**: Capture insights and trade-offs
- **Prevent repeat debates**: "We already considered that, see ADR XXX"

## ADR Format

Each ADR follows a standard structure:

```markdown
# ADR [number]: [title]

## Status
[Proposed | Accepted | Deprecated | Superseded by ADR-XXX]

## Context
[What is the issue we're facing? Background and motivation]

## Decision
[What did we decide to do?]

## Consequences
[What are the positive, negative, and neutral outcomes?]

## Alternatives Considered
[What other options did we evaluate?]

## Lessons Learned
[Key insights from this decision]

## References
[Links to related documents, external resources]
```

## When to Create an ADR

Create an ADR when making decisions that:

- **Affect system architecture** (layering, component boundaries, integration patterns)
- **Impact multiple teams or projects** (org-wide standards, shared infrastructure)
- **Have long-term consequences** (technology choices, data models, security policies)
- **Involve significant trade-offs** (performance vs maintainability, cost vs features)
- **Resolve contentious issues** (after extensive debate or multiple iterations)

## When NOT to Create an ADR

Don't create ADRs for:

- **Routine implementation choices** (variable names, file organization)
- **Temporary experiments** (POCs, spikes - document outcomes if they become permanent)
- **Obvious decisions** (no trade-offs, single clear option)
- **Decisions easily reversed** (can change without major impact)

## ADR Lifecycle

1. **Proposed**: Decision is drafted, under review
2. **Accepted**: Decision is approved and implemented
3. **Deprecated**: Decision is no longer valid but kept for historical reference
4. **Superseded**: Replaced by a newer ADR (link to replacement)

## Current ADRs

### Active

- [ADR-001: Documentation Structure for AI Agent Guidance](001-documentation-structure-for-ai-agents.md) - **Accepted** (2026-01-04)
  - Defines the structure and hierarchy of documentation files (CHARTER, PRINCIPLES, Implementation-principle, CHECKLIST)
  - Documents the ultra-analysis process and trade-offs considered
  - Status: Implemented with three-level hierarchy

- [ADR-002: ImportExcel Command Pattern Refactoring](002-importexcel-command-pattern-refactoring.md) - **Proposed** (2026-01-06)
  - Systematic refactoring of 100+ ImportExcel forms to Command/Handler pattern
  - Standardizes structure: Dto → Command → Handler → Entity
  - Improves testability, maintainability, and separation of concerns
  - Status: Awaiting team review and approval

- [ADR-004: Repository Pattern for Bulk Operations](004-repository-pattern-for-bulk-operations.md) - **Proposed** (2026-01-08)
  - Introduces repository and unit-of-work abstractions for bulk inserts
  - Decouples handlers from Agent_Conn for testability
  - Enables future support for EF Core, PostgreSQL, and Dapper
  - Status: Proposed

- [ADR-005: Governance Docs Change Process Enforcement](005-governance-docs-change-process-enforcement.md) - **Proposed** (2026-01-17)
  - Enforces ADR + PR review for governance docs changes
  - Requires overlap/conflict checks with recorded results
  - Status: Proposed

### Deprecated

*None yet*

### Superseded

*None yet*

## Creating a New ADR

### 1. Choose a Number

ADRs are numbered sequentially: 001, 002, 003, etc.

Check existing ADRs to find the next available number.

### 2. Create the File

```bash
# File naming convention: NNN-title-in-kebab-case.md
touch Docs/ADR/002-your-decision-title.md
```

### 3. Use the Template

Copy the structure from ADR-001 or use this minimal template:

```markdown
# ADR [NNN]: [Title]

## Status
Proposed

## Context
[What problem are we solving?]

## Decision
[What did we decide?]

## Consequences
### Positive
- [Benefits]

### Negative
- [Drawbacks]

## Alternatives Considered
### Alternative 1: [Name]
[Description, pros, cons]

## References
- [Related documents]
```

### 4. Update This Index

Add your ADR to the appropriate section (Active/Deprecated/Superseded) in this README.

### 5. Get Review

Share the ADR with relevant stakeholders for feedback before marking as "Accepted".

## Best Practices

### Writing ADRs

- **Be concise**: ADRs should be readable in 5-10 minutes
- **Be specific**: Include concrete details, not just abstract principles
- **Show trade-offs**: Explain why you chose this option over alternatives
- **Document context**: Future readers won't have your background knowledge
- **Include dates**: When was this decided? Context changes over time

### Maintaining ADRs

- **Don't edit accepted ADRs**: Once accepted, ADRs are historical records. If decisions change, create a new ADR that supersedes the old one.
- **Link related ADRs**: Reference earlier/later ADRs when relevant
- **Update status**: Mark ADRs as deprecated or superseded when appropriate
- **Review annually**: Check if old ADRs are still accurate and relevant

### ADR Anti-Patterns to Avoid

❌ **Novel-length ADRs**: If it's over 5 pages, it's too long
❌ **Missing alternatives**: Every decision has trade-offs, show them
❌ **Vague context**: "We needed a better system" - better how?
❌ **Decision by authority**: "We chose X because the CTO said so" - explain why
❌ **Hiding failures**: Document failed approaches, they're valuable learning

## Resources

### External References

- [ADR GitHub Organization](https://adr.github.io/) - Community standards and tools
- [Joel Parker Henderson's ADR repo](https://github.com/joelparkerhenderson/architecture-decision-record) - Templates and examples
- [Michael Nygard's blog post](https://cognitect.com/blog/2011/11/15/documenting-architecture-decisions) - Original ADR concept
- [ADR Tools](https://github.com/npryce/adr-tools) - Command-line tools for managing ADRs

### Related Project Documentation

- `CLAUDE.md` - IP_Web architecture overview
- `PRINCIPLES.md` - Engineering principles
- `Implementation-principle.md` - Detailed implementation guidance
- `CHECKLIST.md` - Pre-commit verification checklist

---

*Last Updated: 2026-01-10*
*Maintained by: Engineering team*
