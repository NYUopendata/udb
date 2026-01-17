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
10. On success, record evidence and summarize reusable fix patterns.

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
- Succeeded
- Escalated

Transitions:
- Idle -> ConfigUpdated: workflow or related scripts updated
- ConfigUpdated -> Dispatched: dispatch requested
- Dispatched -> Running: run started
- Running -> Succeeded: run passes
- Running -> Failed: run fails
- Failed -> EvidenceCaptured: raw log downloaded
- EvidenceCaptured -> RetestPending: infra/flake and retries remain
- EvidenceCaptured -> Fixing: root cause requires changes
- Fixing -> ConfigUpdated: fixes committed and pushed
- RetestPending -> Dispatched: rerun requested
- Failed -> Escalated: retries exhausted or unknown failure

```mermaid
stateDiagram-v2
  [*] --> Idle
  Idle --> ConfigUpdated: changes prepared
  ConfigUpdated --> Dispatched: dispatch requested
  Dispatched --> Running: run started
  Running --> Succeeded: run passes
  Running --> Failed: run fails
  Failed --> EvidenceCaptured: raw log downloaded
  EvidenceCaptured --> RetestPending: infra/flake, retry budget
  EvidenceCaptured --> Fixing: root cause requires change
  Fixing --> ConfigUpdated: fixes pushed
  RetestPending --> Dispatched: rerun requested
  Failed --> Escalated: retry limit or unknown
  Escalated --> [*]
  Succeeded --> [*]
```

## Workflow (linear view)
1. Prepare changes (workflow + local CI parity).
2. Push changes and note expected commit SHA.
3. Dispatch the workflow for the branch.
4. Track the run, capture run ID, and download raw log.
5. If success, finalize and document.
6. If failure, classify and decide rerun or fix.
7. Apply fixes and repeat until success or escalation.

```mermaid
flowchart TD
  A[Prepare changes] --> B[Commit and push]
  B --> C[Dispatch workflow]
  C --> D[Track run and download raw log]
  D --> E{Run success?}
  E -->|Yes| F[Document evidence and close]
  E -->|No| G[Classify root cause]
  G --> H{Infra or flake?}
  H -->|Yes| I[Rerun within retry budget]
  H -->|No| J[Fix code/config/dependency]
  I --> C
  J --> B
```

## Reflection (two iterations)
- Iteration 1: dispatch ran on an older commit SHA; missing SHA verification slowed triage.
- Iteration 2: failure was due to out parameter capture; fix applied and validated.
- Action: enforce raw log capture and SHA verification before deciding fixes.
