# FormConfigurator Contracts Binding

Document metadata:
- Version: 1.0.0
- Status: implemented
- Last updated: 2026-04-23

## Changelog
- 1.0.0 / 2026-04-23: Created semantic binding document for the structured FormConfigurator contract YAML.

## Version 2.0.0
`FormConfigurator-Contracts.yaml` stores the interface contract as ids, members, operation shapes, and invariant ids. Human-readable meaning is kept in this file.

## Version 1.0.0
The original contract described the form configurator interfaces and context object in YAML with inline semantic text.

## Interface Bindings
- `IFormConfigurator` is the public UI configuration contract.
- `FormConfiguratorBase` is the template-method base class for shared configuration flow.
- `FormConfigurationContext` carries optional dependencies required by complex configurators.

## Property Bindings
- `report_type` identifies the configuration strategy and should align with the corresponding processor report type.
- `form_title` is the localized title shown by the form.
- `agent_connection` is the database connection used by complex configurators when they need lookup data.
- `selection_changed_handler` is the event handler attached to dynamic controls.
- `dynamic_arg_list` stores selected UI values for downstream processing.

## Operation Bindings
- `configure_controls_simple` configures controls without external context.
- `configure_controls_complex` configures controls with a `FormConfigurationContext`.
- `add_static_controls` is the override path for configurators that only need static controls.
- `add_context_dependent_controls` is the override path for configurators that need context dependencies.

## Invariant Bindings
- `side_effect_boundary_container_only` limits side effects to the provided UI container.
- `no_throw` means configurators should not throw to callers.
- `idempotent_invocation` means repeated invocation should not create inconsistent UI state.
- `properties_nullable_for_simple_configurators` allows simple configurators to ignore context dependencies.
- `complex_configurators_validate_required_context` requires complex configurators to validate needed context values before use.
