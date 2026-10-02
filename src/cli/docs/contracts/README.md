# CLI Contracts Docs Index

Document metadata:
- Version: 1.2.0
- Status: active
- Last updated: 2026-05-21
- Owner: CLI migration
- Scope: `src/cli/docs/contracts`
- Changelog:
  - 1.2.0 / 2026-05-21: Added the shared acceptance DB bootstrap renderer as the implemented tooling for the shared bootstrap contract.
  - 1.1.0 / 2026-05-20: Clarified that the contract folder is shared across report families and added the shared acceptance DB bootstrap contract example.
  - 1.0.0 / 2026-04-30: Established the contract folder entry point and clarified YAML, narrative, schema, and changelog responsibilities.

## Purpose

This folder is the contract source of truth for CLI import migration work across report families. Accounting remains the first reference rollout, not the boundary of this folder.

Contracts are split into machine-readable YAML, human-readable narrative bindings, JSON schemas, and a changelog. Keep implementation details in source code and acceptance evidence in report folders; keep behavioral commitments here.

## Folder Map

| Path | Role |
| --- | --- |
| `*.contract.yaml` | Machine-readable contract facts and versioned behavioral commitments. |
| `narratives/*.md` | Human-readable explanation that binds contract terms to report behavior and acceptance meaning. |
| `schemas/*.json` | JSON schemas for generated artifacts, manifests, and validation reports. |
| `CHANGELOG.md` | Contract version history and document-set inventory. |

## Contract Pairing Rule

Every active contract YAML should have a matching narrative file unless the contract is intentionally machine-only and the reason is recorded in `CHANGELOG.md`.

Examples:

| Contract | Narrative |
| --- | --- |
| `accounting-cash-flows.contract.yaml` | `narratives/accounting-cash-flows.md` |
| `accounting-cash-flows-persistence.contract.yaml` | `narratives/accounting-cash-flows-persistence.md` |
| `accounting-cli-runtime.contract.yaml` | `narratives/accounting-cli-runtime.md` |
| `shared-acceptance-db-bootstrap.contract.yaml` | `narratives/shared-acceptance-db-bootstrap.md` |

## Change Rules

- Update the YAML contract before changing runtime behavior.
- Update the matching narrative when contract meaning changes.
- Update schemas when generated artifact shape changes.
- Update `CHANGELOG.md` for every contract version change.
- Keep contract text implementation-agnostic. Describe behavior, obligations, acceptance criteria, and boundaries without embedding source-code logic.

## Review Expectations

Contract changes should keep the established review shape:

| Review role | Required focus |
| --- | --- |
| PO | Business behavior, destination table, source profile, and acceptance meaning. |
| System Architecture | Dependency direction, runtime boundary, Seed usage, and legacy removal gates. |
| QA | Observable tests, review gates, acceptance evidence, and defect risk. |

For migration batches, the contract review and QA review gate artifacts usually live in the relevant report folder or in `../shared-cli-runtime/` for cross-report runtime work.

## Implemented Shared Tooling

The shared MSSQL acceptance DB bootstrap contract is implemented by `src/cli/tools/acceptance/bootstrap_acceptance_db.py`. Contract documents remain the authority; generated SQL, local settings, and `bootstrap-summary.json` are disposable acceptance artifacts and should be written under `.local/` or another non-tracked workspace.
