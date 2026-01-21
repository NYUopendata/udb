# COE Agent - General Process (implementation-agnostic)

Purpose: provide a reusable process for incident response and CI stabilization.

## Inputs
- Incident description and scope
- CI run IDs and logs
- Recent workflow or code changes
- Raw logs downloaded to local evidence storage

## Required Outputs
- COE record with evidence, root cause, and actions
- Root cause and solution summary for reuse
- Decision table, state machine, and workflow models (when a loop is involved)
- Warning triage decision and follow-up (when CI passes with warnings)

## Process
1. Detect and scope the incident.
2. Capture evidence (run IDs, timestamps) and download raw logs locally.
3. Verify the run uses the expected commit/ref.
4. Classify impact and root cause category.
5. Decide immediate action:
   - Contain or rerun (infra/flake)
   - Fix code/config/dependency (deterministic failure)
6. Apply fixes with minimal risk and follow existing patterns.
7. Validate via remote CI; loop until success or escalation threshold.
8. If success with warnings, triage warnings and decide fix vs accept; record the decision.
9. Document findings, root cause, and solution for reuse in COE.
10. Close the incident and communicate next steps.

## Guardrails
- Security and data integrity take priority over speed.
- Local test skips require explicit approval and remote CI coverage.
- Avoid infinite retries; define a retry cap and escalation path.
- Always store raw logs locally for evidence.
- Keep documentation implementation-agnostic (no code or commands).
- Review warnings on success; accept only with documented rationale and follow-up.

## Escalation Criteria
- Repeat failures beyond retry cap.
- Unknown root cause after initial triage.
- CI infrastructure outages affecting multiple workflows.

## Completion Criteria
- CI passes for the target workflow.
- COE updated with evidence, fix, prevention steps, and reusable solution summary.
- Any remaining warnings are documented with a decision and follow-up.
- Stakeholders informed of resolution and remaining risks.

## Process Diagram (Mermaid)

```mermaid
flowchart TD
  A[Detect incident] --> B[Capture evidence and raw logs]
  B --> C[Verify commit/ref]
  C --> D[Classify root cause]
  D --> E{Infra or flake?}
  E -->|Yes| F[Rerun within retry budget]
  E -->|No| G[Apply fix]
  F --> H[Validate via CI]
  G --> H
  H --> I{Success?}
  I -->|Yes| J[Review warnings]
  J --> K{Warnings need fix?}
  K -->|Yes| G
  K -->|No| L[Document and close]
  I -->|No| D
```

## State Machine (Mermaid)

```mermaid
stateDiagram-v2
  [*] --> Investigating
  Investigating --> EvidenceCaptured: raw log saved
  EvidenceCaptured --> Fixing: deterministic failure
  EvidenceCaptured --> RetestPending: infra or flake
  Fixing --> Validating: changes applied
  RetestPending --> Validating: rerun requested
  Validating --> WarningReview: success with warnings
  WarningReview --> Closed: warning accepted
  WarningReview --> Investigating: warning needs fix
  Validating --> Closed: success
  Validating --> Investigating: failure persists
  Closed --> [*]
```

## Related Docs
- [README.md](README.md)
- [2026-01-17-agent-collab-learning-method.md](2026-01-17-agent-collab-learning-method.md)
- [2026-01-17-windows-tests-loop-models.md](2026-01-17-windows-tests-loop-models.md)
- [2026-01-17-windows-tests-importexcel-integrationtests.md](2026-01-17-windows-tests-importexcel-integrationtests.md)
