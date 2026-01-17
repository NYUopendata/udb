# COE - Windows tests feedback loop models

Date: 2026-01-17
Scope: windows-tests workflow (push/workflow_dispatch)
Purpose: document the feedback loop used to stabilize CI after workflow changes

## Gap Check (missing steps)
- Ensure workflow changes are committed and pushed before any dispatch.
- Confirm triggers allow workflow_dispatch and target branch is correct.
- Capture run ID and snapshot key failure messages for traceability.
- Download the raw log from GitHub and store locally (evidence file).
- Verify the checkout SHA matches the expected commit before triage.
- Classify failures (infra/flake, dependency restore, build, test, config).
- Decide rerun vs fix; set retry limits to avoid infinite loops.
- Record each iteration in COE (cause, action, evidence).
- Record root cause and solution summary for reuse.
- If success with warnings, triage warnings and decide fix vs accept; record decision and follow-up.
- Sync local CI scripts/specs with workflow changes.
- Verify exception policy: local tests skipped only with remote CI coverage.
- Close the loop on success (update status and next steps).

## Corrected Loop (step list)
1. Update workflow config and any related local CI scripts/specs.
2. Commit and push changes to the remote branch; note expected commit SHA.
3. Trigger workflow_dispatch for the target branch.
4. Monitor run status, capture the run ID, and download raw log to local evidence.
5. Verify checkout SHA in the log matches the expected commit.
6. If failed, classify root cause from the raw log and record candidate fix.
7. If infra/flake and retry budget remains, rerun without code changes.
8. If code/config/dependency, apply fixes, update COE (root cause + solution), commit, push.
9. Repeat from step 3 until success or escalation threshold is reached.
10. If success with warnings, triage and decide fix vs accept; if fix needed, loop back.
11. On success, record evidence and summarize reusable fix patterns.

## Decision Table

| Condition | Action | Next State | COE Update |
| --- | --- | --- | --- |
| Workflow changed and not pushed | Commit and push | ConfigUpdated | Add change summary |
| Trigger is missing or branch mismatch | Fix workflow triggers | ConfigUpdated | Record trigger fix |
| Run status = in_progress | Wait and poll | Running | Note run ID |
| Run status = failure, raw log not captured | Download raw log to local | EvidenceCaptured | Record log path |
| Checkout SHA != expected commit | Re-dispatch after push or fix ref | Dispatched | Record mismatch |
| Run status = success | Close loop | Succeeded | Record evidence |
| Run status = failure, infra/flake | Rerun if retries remain | RetestPending | Record retry |
| Run status = failure, dependency restore | Add restore step and push | Fixing | Record dependency fix |
| Run status = failure, build or test | Fix code/config and push | Fixing | Record root cause + solution |
| Run status = success with warnings | Review warnings; fix now or accept | WarningReview | Record warning decision |
| Retry limit exceeded | Escalate to user | Escalated | Record escalation |

## State Machine

States:
- Idle
- ConfigUpdated
- Dispatched
- Running
- Failed
- EvidenceCaptured
- Fixing
- RetestPending
- WarningReview
- Succeeded
- Escalated

Transitions:
- Idle -> ConfigUpdated: workflow or related scripts updated
- ConfigUpdated -> Dispatched: dispatch requested
- Dispatched -> Running: run started
- Running -> Succeeded: run passes
- Running -> Failed: run fails
- Running -> WarningReview: run passes with warnings
- Failed -> EvidenceCaptured: raw log downloaded
- EvidenceCaptured -> RetestPending: infra/flake and retries remain
- EvidenceCaptured -> Fixing: root cause requires changes
- Fixing -> ConfigUpdated: fixes committed and pushed
- RetestPending -> Dispatched: rerun requested
- WarningReview -> Fixing: warning requires change
- WarningReview -> Succeeded: warning accepted or tracked
- Failed -> Escalated: retries exhausted or unknown failure

```mermaid
stateDiagram-v2
  [*] --> Idle
  Idle --> ConfigUpdated: changes prepared
  ConfigUpdated --> Dispatched: dispatch requested
  Dispatched --> Running: run started
  Running --> Succeeded: run passes
  Running --> Failed: run fails
  Running --> WarningReview: run passes with warnings
  Failed --> EvidenceCaptured: raw log downloaded
  EvidenceCaptured --> RetestPending: infra/flake, retry budget
  EvidenceCaptured --> Fixing: root cause requires change
  Fixing --> ConfigUpdated: fixes pushed
  RetestPending --> Dispatched: rerun requested
  WarningReview --> Fixing: fix warning
  WarningReview --> Succeeded: accept warning
  Failed --> Escalated: retry limit or unknown
  Escalated --> [*]
  Succeeded --> [*]
```

## Workflow (linear view)
1. Prepare changes (workflow + local CI parity).
2. Push changes and note expected commit SHA.
3. Dispatch the workflow for the branch.
4. Track the run, capture run ID, and download raw log.
5. If success, review warnings and decide fix vs accept.
6. If failure, classify and decide rerun or fix.
7. Apply fixes and repeat until success or escalation.
8. If warnings are accepted, document decision and close.

```mermaid
flowchart TD
  A[Prepare changes] --> B[Commit and push]
  B --> C[Dispatch workflow]
  C --> D[Track run and download raw log]
  D --> E{Run success?}
  E -->|Yes| F[Review warnings]
  F --> G{Warnings need fix?}
  G -->|Yes| L[Fix code/config/dependency]
  G -->|No| H[Document evidence and close]
  E -->|No| I[Classify root cause]
  I --> J{Infra or flake?}
  J -->|Yes| K[Rerun within retry budget]
  J -->|No| L[Fix code/config/dependency]
  K --> C
  L --> B
```

## Case Mapping (this incident)
- ConfigUpdated: updated windows-tests workflow and local CI parity scripts.
- Dispatched/Running: workflow_dispatch run ids 21087093796 and 21087279516.
- Failed -> EvidenceCaptured: raw log downloaded to Docs/COE/raw.log.
- Fixing: added missing project reference, fixed out parameter capture, aligned restore steps.
- WarningReview: System.Runtime.CompilerServices.Unsafe warning accepted as known warning.
- Succeeded: workflow_dispatch run id 21087279516 passed.

## Reflection (three iterations)
- Iteration 1: dispatch ran on an older commit SHA; missing SHA verification slowed triage.
- Iteration 2: failure was due to out parameter capture; fix applied and validated.
- Iteration 3: build passed with a remaining assembly warning; decision required to fix now vs accept as known warning.
- Action: enforce raw log capture and SHA verification before deciding fixes; always review warnings on success.

## Related Docs
- [README.md](README.md)
- [coe-agent-general-process.md](coe-agent-general-process.md)
- [2026-01-17-agent-collab-learning-method.md](2026-01-17-agent-collab-learning-method.md)
- [2026-01-17-windows-tests-importexcel-integrationtests.md](2026-01-17-windows-tests-importexcel-integrationtests.md)
