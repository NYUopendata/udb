# ReportProcessor Contracts Binding

Document metadata:
- Version: 1.0.0
- Status: implemented
- Last updated: 2026-04-23

## Changelog
- 1.0.0 / 2026-04-23: Created semantic binding document for the structured ReportProcessor contract YAML.

## Version 2.0.0
`ReportProcessor-Contracts.yaml` stores the processor contract as ids, members, operation shapes, postconditions, and invariant ids. Human-readable meaning is kept in this file.

## Version 1.0.0
The original contract described the report processor interfaces and result object in YAML with inline semantic text.

## Interface Bindings
- `IReportProcessor` is the public processing strategy contract.
- `ReportProcessorBase` is the template-method base class that centralizes validation, exception handling, and result creation.
- `Result` is the returned operation outcome object.

## Property Bindings
- `report_type` identifies one report processing strategy and must be unique across implementations.
- `form_name` is the display name used by UI code.
- `dynamic_arg_list` contains key-value pairs collected from UI controls.

## Operation Bindings
- `process` executes the report processing use case and returns a `Result`.
- `domain_specific_validation` is the override path for processor-specific argument validation.
- `custom_error_handling` is the override path for processor-specific error handling.

## Result Bindings
- `result_discriminated_union` means `Result` represents success or failure through its state fields.
- `Ok` creates a successful result.
- `Fail` creates a failed result with an error message and optional exception.

## Invariant Bindings
- `no_throw` means `Process` converts expected and unexpected exceptions to `Result`.
- `returns_valid_result` means `Process` never returns null or a malformed result.
- `idempotent_for_same_input` means repeated calls with the same input should produce equivalent outcomes.
- `success_implies_no_error_message` means successful results do not carry an error message.
- `failure_implies_error_message` means failed results carry a non-null error message.
- `immutable_after_construction` means a result instance should not change after creation.
