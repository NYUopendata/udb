# COE Agent - General Process (implementation-agnostic)

Purpose: provide a reusable process for incident response and CI stabilization.

## Inputs
- Incident description and scope
- CI run IDs and logs
- Recent workflow or code changes

## Required Outputs
- COE record with evidence, root cause, and actions
- Decision table, state machine, and workflow models (when a loop is involved)

## Process
1. Detect and scope the incident.
2. Capture evidence (logs, timestamps, run IDs).
3. Classify impact and root cause category.
4. Decide immediate action:
   - Contain or rerun (infra/flake)
   - Fix code/config/dependency (deterministic failure)
5. Apply fixes with minimal risk and follow existing patterns.
6. Validate via remote CI; loop until success or escalation threshold.
7. Document findings and prevention actions in COE.
8. Close the incident and communicate next steps.

## Guardrails
- Security and data integrity take priority over speed.
- Local test skips require explicit approval and remote CI coverage.
- Avoid infinite retries; define a retry cap and escalation path.
- Keep documentation implementation-agnostic (no code or commands).

## Escalation Criteria
- Repeat failures beyond retry cap.
- Unknown root cause after initial triage.
- CI infrastructure outages affecting multiple workflows.

## Completion Criteria
- CI passes for the target workflow.
- COE updated with evidence, fix, and prevention steps.
- Stakeholders informed of resolution and remaining risks.
