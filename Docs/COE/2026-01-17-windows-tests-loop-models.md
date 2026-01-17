# COE - Windows tests feedback loop models

Date: 2026-01-17
Scope: windows-tests workflow (push/workflow_dispatch)
Purpose: document the feedback loop used to stabilize CI after workflow changes

## Gap Check (missing steps)
- Ensure workflow changes are committed and pushed before any dispatch.
- Confirm triggers allow workflow_dispatch and target branch is correct.
- Capture run ID and snapshot key failure messages for traceability.
- Classify failures (infra/flake, dependency restore, build, test, config).
- Decide rerun vs fix; set retry limits to avoid infinite loops.
- Record each iteration in COE (cause, action, evidence).
- Sync local CI scripts/specs with workflow changes.
- Verify exception policy: local tests skipped only with remote CI coverage.
- Close the loop on success (update status and next steps).

## Corrected Loop (step list)
1. Update workflow config and any related local CI scripts/specs.
2. Commit and push changes to the remote branch.
3. Trigger workflow_dispatch for the target branch.
4. Monitor run status and capture the run ID.
5. If failed, collect error evidence and classify root cause.
6. If infra/flake and retry budget remains, rerun without code changes.
7. If code/config/dependency, apply fixes, update COE, commit, push.
8. Repeat from step 3 until success or escalation threshold is reached.
9. On success, record evidence and proceed with PR actions.

## Decision Table

| Condition | Action | Next State | COE Update |
| --- | --- | --- | --- |
| Workflow changed and not pushed | Commit and push | ConfigUpdated | Add change summary |
| Trigger is missing or branch mismatch | Fix workflow triggers | ConfigUpdated | Record trigger fix |
| Run status = in_progress | Wait and poll | Running | Note run ID |
| Run status = success | Close loop | Succeeded | Record evidence |
| Run status = failure, infra/flake | Rerun if retries remain | RetestPending | Record retry |
| Run status = failure, dependency restore | Add restore step and push | Fixing | Record dependency fix |
| Run status = failure, build or test | Fix code/config and push | Fixing | Record root cause |
| Retry limit exceeded | Escalate to user | Escalated | Record escalation |

## State Machine

States:
- Idle
- ConfigUpdated
- Dispatched
- Running
- Failed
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
- Failed -> RetestPending: infra/flake and retries remain
- Failed -> Fixing: root cause requires changes
- Fixing -> ConfigUpdated: fixes committed and pushed
- RetestPending -> Dispatched: rerun requested
- Failed -> Escalated: retries exhausted or unknown failure

## Workflow (linear view)
1. Prepare changes (workflow + local CI parity).
2. Push changes to the remote branch.
3. Dispatch the workflow for the branch.
4. Track the run and capture evidence.
5. If success, finalize and document.
6. If failure, classify and decide rerun or fix.
7. Apply fixes and repeat until success or escalation.
