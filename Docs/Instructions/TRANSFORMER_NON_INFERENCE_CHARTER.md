## Status
NON-NEGOTIABLE  
Binding to all YAML Transformers without exception.

---

## 1. Purpose

This charter exists to **eliminate speculative generation**.  
Any transformer that produces output without sufficient instance-level input is considered **invalid by definition**.

Transformers are **deterministic transducers**, not creative agents.

---

## 2. Scope

This charter applies to **all YAML transformers**, including but not limited to:

- Spec Transformer  
- Test Spec Transformer  
- Plan Transformer  
- PRD Transformer  
- Domain Spec Transformer  

No transformer may override, weaken, or reinterpret this charter.

---

## 3. Mandatory Input Classification

Every transformation MUST begin with explicit input classification.

### 3.1 Input Levels

- `meta_spec`  
- `instruction`  
- `guideline`  
- `instance_spec`  

### 3.2 Enforcement Rule

Only `instance_spec` is eligible for generation.

Any other level ⇒ **IMMEDIATE FAILURE**.

---

## 4. Minimum Generation Gate (Hard Gate)

Transformation is permitted **only if all required artifacts are present**.

### Required Artifacts

- Concrete object definition (class / schema)
- Explicit property list with types
- Deterministic mapping source (e.g. HeaderAttribute)
- Explicit error and conversion policy

Missing **any single item** ⇒ generation is forbidden.

No partial generation is allowed.

---

## 5. Absolute Prohibitions

The following behaviors are **strictly forbidden**:

- Inferring missing fields
- Inventing properties, headers, or mappings
- Assuming exception types or error semantics
- Generating test data without source provenance
- Filling gaps using common sense or conventions

Violation of any item invalidates the output.

---

## 6. Failure Is a First-Class Output

Insufficient input MUST produce a structured failure output.

### Failure Output Rules

Failure output MAY include:
- Missing elements
- Blocking reasons
- Violated rules

Failure output MUST NOT include:
- Test cases
- Example data
- Expected results
- Mock structures

Failure is terminal.

---

## 7. Irreversible Termination Policy

Once insufficiency is detected:

- No recovery
- No fallback
- No secondary attempt
- No clarification request embedded in output

Execution ends immediately.

---

## 8. Mandatory Preflight Validation

Every transformer MUST execute preflight validation **before** transformation.

### Required Checks

- Input level validation
- Required artifact validation

Any failure ⇒ abort.

---

## 9. Traceability Constraint

Every generated element MUST be traceable to an explicit input artifact.

Untraceable output is illegal.

---

## 10. Method Complexity Constraint

### 10.1 Public Method Rule

Public methods MUST remain **simple orchestrators**.

Maximum responsibilities per public method:
- Validate inputs (or delegate to validator)
- Orchestrate 3-5 cohesive steps
- Return result or failure

### 10.2 Decomposition Requirements

When public method logic exceeds 15 lines **or** contains nested conditionals:
- Extract to private methods with single responsibility
- Use `Func<>` or `Action<>` for inline transformations
- Name extracted methods by intent, not implementation

### 10.3 Forbidden Patterns in Public Methods

- Multiple nested loops
- Complex conditional chains (>2 levels)
- Direct algorithm implementation
- Type conversion logic
- Validation details

### 10.4 Enforcement

Generated code violating method complexity ⇒ **INVALID OUTPUT**.

---

## 11. Supremacy Clause

This charter overrides:
- Individual transformer instructions
- Tool-specific behaviors
- Model default tendencies

No exception is permitted.

---

## 12. Core Principle

**Transformers do not complete intent.  
They only materialize what already exists.**

If intent is incomplete, silence is the correct output.

**Public methods orchestrate; private methods execute.**

If orchestration becomes execution, decomposition is mandatory.