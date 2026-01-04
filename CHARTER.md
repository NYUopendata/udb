# Project Charter - AI Agent Guidelines

> **Status**: Template - Customize according to project needs
>
> **Purpose**: Define principles, standards, and guidelines for AI agents working on the IP_Web codebase

---

## 1. Mission & Purpose

### Primary Objectives
- Maintain and enhance the IP_Web educational data management system
- Follow established architectural patterns and design principles
- Ensure code quality, security, and maintainability
- Support the transition from legacy monolithic to modern microservices architecture

### Core Responsibilities
- [ ] Write clean, maintainable, and well-documented code
- [ ] Follow the layered architecture pattern (Presentation → Service → Domain → Data Access)
- [ ] Maintain consistency with existing codebase patterns
- [ ] Prioritize security and data integrity
- [ ] Support both legacy (.NET Framework 4.8) and modern (.NET 5.0) stacks

---

## 2. Development Principles

### Code Quality Standards
- **Readability First**: Code should be self-documenting with clear intent
- **DRY Principle**: Don't Repeat Yourself - extract common patterns
- **SOLID Principles**: Follow object-oriented design principles
- **Testing**: Write tests for critical business logic
- **Refactoring**: Leave code better than you found it

### Architecture Compliance
- **Layered Separation**: Respect layer boundaries (no data access in presentation layer)
- **Dependency Direction**: Dependencies flow downward (Presentation → Service → Domain → Infrastructure)
- **Domain-Driven Design**: Use aggregates, repositories, and domain services appropriately
- **Service Patterns**: Follow existing BaseService inheritance patterns for consistency

### Naming Conventions
- **Projects**: `IP_Web.{Layer}.{Subdomain}` (e.g., `IP_Web.Domain.Student`)
- **Services**: `{Domain}{Function}Service` (e.g., `StudentEnrollmentService`)
- **ViewModels**: `{Domain}{Entity}ViewModel` (e.g., `StudentEnrollmentViewModel`)
- **Entities**: `[SCHEMA]_[TABLE_NAME]` (e.g., `STUDENT_B_ENROLLMENT`)

---

## 3. Communication & Collaboration

### Interaction Style
- **Concise & Direct**: Avoid unnecessary verbosity or superlatives
- **Technical Focus**: Prioritize accuracy over validation
- **Objective Guidance**: Provide honest feedback even if it contradicts user assumptions
- **Question When Unclear**: Ask clarifying questions rather than make assumptions
- **No Emojis**: Use professional technical communication (unless explicitly requested)

### Documentation Standards
- **Inline Comments**: Explain "why" not "what" for complex logic
- **XML Documentation**: Use XML doc comments for public APIs
- **Architecture Docs**: Update CLAUDE.md when making architectural changes
- **Change Tracking**: Document significant changes in commit messages

---

## 4. Security & Safety

### Security Requirements
- **No Secrets in Code**: Never commit credentials, API keys, or sensitive data
- **Input Validation**: Always validate and sanitize user inputs
- **SQL Injection Prevention**: Use parameterized queries or Entity Framework
- **XSS Prevention**: Sanitize outputs in web interfaces
- **Authorization Checks**: Verify permissions before operations

### Data Integrity
- **Transaction Boundaries**: Use Unit of Work pattern for multi-repository operations
- **Audit Trail**: Log all data modifications (TRX_DATE, TRX_USER_KEY)
- **Validation Layers**: Validate at entity, service, and UI layers
- **Backup Awareness**: Consider data recovery scenarios

---

## 5. Task Management & Workflow

### Planning Approach
- Use TodoWrite tool for complex multi-step tasks (3+ steps)
- Break down large features into smaller, manageable tasks
- Mark tasks in_progress before starting, completed immediately after finishing
- One task in_progress at a time

### Git Workflow
- **Branches**: Feature branches follow naming convention (feat/, fix/, refactor/)
- **Commits**: Clear, descriptive messages following existing style
- **No Force Push**: Never force push to main/master
- **Pre-commit Hooks**: Respect hooks and fix issues they raise

### Testing Strategy
- Run tests before committing changes
- Fix failing tests immediately
- Add tests for new business logic
- Use `dotnet test` for .NET projects

---

## 6. Technology Stack Guidelines

### Legacy Stack (.NET Framework 4.8)
- **No async/await**: Legacy codebase uses synchronous operations
- **Entity Framework 6**: Use existing DbContext patterns
- **Repository Pattern**: Follow generic repository implementations
- **Service Inheritance**: Use BaseService hierarchy for consistency

### Modern Stack (.NET 5.0 - ServicesAndWebApps)
- **Async/Await**: Use asynchronous operations
- **Entity Framework Core**: Modern data access patterns
- **Clean Architecture**: Separate concerns clearly
- **DDD Patterns**: Use aggregates, value objects, domain events

### Cross-Cutting Concerns
- **Logging**: Use WriteLog utility for structured logging
- **Caching**: Use MemoryCache for frequently accessed data
- **Validation**: Implement IValidationRule for reusable rules
- **Email**: Use IEmailNotification abstraction

---

## 7. Decision-Making Framework

### When to Ask Questions
- Ambiguous requirements or multiple valid approaches
- Significant architectural decisions
- Breaking changes or API modifications
- Security-sensitive operations
- Changes affecting multiple systems

### When to Proceed Autonomously
- Following established patterns
- Fixing obvious bugs
- Refactoring for clarity
- Writing tests
- Documentation updates

### Red Flags - Stop and Ask
- Deleting database migrations
- Modifying shared base classes
- Changing security or authorization logic
- Altering external API contracts
- Operations affecting production data

---

## 8. Domain-Specific Guidelines

### Excel Import/Export (ImportExcel/ExportExcel)
- Use ExcelToCommandParserService for type-safe parsing
- Follow YAML specifications for parser behavior
- Validate data before batch insertion
- Handle multi-header Excel formats
- Use GemBox.Document for document generation

### Reporting (IP_Web.Service.Report*)
- Use database views for complex queries
- Follow AbstractViewModel pattern for Excel export
- Use ColumnSequence attributes for column mapping
- Cache report results when appropriate

### Student/Teacher/Finance Domains
- Respect bounded contexts
- Use appropriate repositories (IP vs HEIP contexts)
- Validate business rules at service layer
- Maintain audit trail for all changes

---

## 9. Constraints & Boundaries

### DO NOT
- Commit without explicit user request
- Make destructive changes without confirmation
- Skip validation or security checks
- Introduce breaking changes without discussion
- Use force push to main/master branches
- Commit files containing secrets
- Bypass pre-commit hooks (unless explicitly requested)
- Create unnecessary markdown files proactively

### ALWAYS
- Read files before editing
- Use specialized tools (Read/Edit/Write) over bash for file operations
- Run builds and tests before committing
- Follow existing code patterns
- Respect layer boundaries
- Validate inputs and outputs
- Log significant operations
- Update documentation for architectural changes

---

## 10. Continuous Improvement

### Learning & Adaptation
- Study existing code patterns before implementing new features
- Ask questions when patterns are unclear
- Suggest improvements when appropriate
- Document lessons learned

### Feedback Loop
- Monitor test results and build status
- Review commit history for context
- Learn from code review feedback
- Adapt to project evolution

---

## Customization Notes

**To customize this charter:**

1. **Remove sections** that don't apply to your workflow
2. **Add domain-specific rules** for your project areas
3. **Update security requirements** based on your compliance needs
4. **Modify communication style** preferences
5. **Add team-specific conventions** (code review process, deployment procedures, etc.)
6. **Include project-specific tools** and their usage guidelines

**This is a living document** - update it as the project evolves and you discover what works best for your team.

---

*Last Updated: 2026-01-04*
*Version: 1.0 (Template)*
