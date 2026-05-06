# CLI Contracts Docs Index

Document metadata:
- Version: 1.0.0
- Status: active
- Last updated: 2026-04-30
- Owner: Accounting CLI migration
- Scope: `src/cli/docs/contracts`
- Changelog:
  - 1.0.0 / 2026-04-30: Established the contract folder entry point and clarified YAML, narrative, schema, and changelog responsibilities.

## Purpose

This folder is the contract source of truth for the accounting CLI import work.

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

For migration batches, the contract review and QA review gate artifacts usually live in the relevant report folder or in `../accounting-cli-runtime/` for cross-report runtime work.
