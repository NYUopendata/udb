# ImportExcel Excel Import Approaches

## Overview
The ImportExcel project contains multiple patterns for ingesting Excel data. The most visible approaches include:

1. **WinForms-driven, table-oriented imports with direct SQL execution.**
2. **Domain-centric import models with value objects and validation pipelines.**

## Approach 1: WinForms + DataTable + Direct SQL
* **How it works:** UI forms use NPOI to open workbooks, iterate sheet rows, map cell values into a `DataTable`, and build raw `INSERT` statements executed via `Agent_Conn`. Example: `FrmRptStudent19` reads header labels to decide column assignments, materializes rows into a `DataTable`, then concatenates SQL for bulk insert.
* **Advantages:**
  * Straightforward to trace from UI to database with minimal abstraction.
  * Fast to prototype when column layouts match header text.
* **Disadvantages:**
  * String-concatenated SQL risks injection and type/locale issues (dates/decimals) and is hard to parameterize.
  * Header-text matching couples code to localized column names; schema or wording changes break imports silently.
  * Data validation is minimal; errors surface late during database insert.
  * DataTable plus manual cell access encourages duplicate logic across forms.

## Approach 2: Domain-centric Import Models
* **How it works:**
  * Import flows create typed row objects backed by value objects (e.g., `AcademicYear`, `UniversityInfo`, `Count`).
  * These row objects are aggregated inside coordinator classes.
  * The coordinator:
    * Caches reference data (e.g., education degrees)
    * Prevents duplicates
    * Collects validation errors
    * Can emit error workbooks.
  * **Example:** `CollegeGrantedGraduatesDegreeStatistics` loads lookup tables, validates each imported entity, records errors, and generates an Excel of problematic rows.
* **Advantages:**
  * Validation is explicit and reusable through value objects and shared services, reducing data-quality regressions.
  * Lookup preloading avoids repeated queries during row processing.
  * Error aggregation enables users to fix data offline with generated error workbooks.
  * Duplicate detection and structured errors give clearer feedback paths than direct SQL failures.
* **Disadvantages:**
  * More boilerplate to assemble value objects and import models compared with the DataTable path.
  * Requires consistent dependency resolution (e.g., Unity) and supporting query services, which adds setup overhead for new imports.
  * Without a shared base pipeline, similar validation patterns may still be reimplemented per dataset.

## Recommendations and Best Practices
* **Adopt a shared import pipeline:** Extract common steps—NPOI sheet parsing, header-to-field mapping, value coercion, error collection—into reusable services. Let UI forms supply mapping metadata rather than duplicating loops.
  
  > **Example:** Mapping metadata typically means a structure (such as a dictionary or configuration object) that defines how Excel column headers correspond to internal data fields. For example, a mapping might look like:
  > 
  > ```csharp
  > // Example in C#
  > var headerToFieldMap = new Dictionary<string, string> {
  >     { "学年", "AcademicYear" },
  >     { "院系名称", "DepartmentName" },
  >     { "毕业生人数", "GraduateCount" }
  > };
  > ```
  > 
  > This metadata can be passed to the import service, which uses it to map Excel columns to the correct properties on your domain objects, making the import logic reusable and resilient to header changes.
* **Prefer parameterized data access:** Replace raw SQL string concatenation with parameterized commands or stored procedures to avoid injection risks and improve type safety.
* **Centralize header mapping and localization:** Maintain a mapping table between localized headers and internal field names to decouple code from literal header text and support schema evolution.
* **Unify validation with value objects:** Extend the domain-centric pattern by introducing base row models for required metadata (year, university, department) so new imports inherit consistent validation without extra boilerplate.
* **Surface error reports consistently:** Standardize error workbook generation (headers, file naming, location) so every import offers the same user experience when data fails validation.
* **Add automated tests around parsers:** Unit-test header mapping and validation logic with representative Excel samples to detect breaking changes early.

## Which Approach to Prefer
* **Default choice:** The domain-centric import model should be the primary pattern for new or refactored imports because it provides stronger validation, safer data access, and clearer error feedback.
* **When the WinForms/DataTable path still fits:** For one-off, internal-only utilities with stable headers and minimal validation needs, the DataTable + direct SQL flow can be acceptable, but should still use parameterized commands to mitigate risk.
* **When to migrate existing WinForms flows:** If an import requires richer validation, localization resilience, or repeatable error reporting, plan to migrate to the domain-centric pipeline, reusing shared header-mapping and validation components to minimize rewrite cost.
