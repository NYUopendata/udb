# ImportExcel Test Data

## Purpose

This directory contains **test data files** in JSON format that serve as:
- **Specification by Example**: Concrete examples of valid/invalid data
- **Test Fixtures**: Reusable test data across unit/integration/functional tests
- **Living Documentation**: Always-current examples for developers and QA
- **Traceability**: Clear link between AC → Test Data → Test Code

## Directory Structure

```
TestData/
├── schema.json              # JSON schema for validation
├── README.md                # This file
└── {Domain}/
    └── {ReportName}/
        ├── Valid/           # Happy path test cases
        ├── Transformations/ # Data transformation test cases
        ├── Invalid/         # Validation error test cases
        └── Integration/     # Full workflow test cases
```

### Example

```
Teacher/
└── FullTimeTeacherArrears/
    ├── Valid/
    │   ├── basic-import.json
    │   ├── multiple-periods.json
    │   └── multiple-universities.json
    ├── Transformations/
    │   ├── semester-transformation.json
    │   ├── hasbackpay-transformation.json
    │   └── nullable-fields.json
    ├── Invalid/
    │   ├── missing-required-fields.json
    │   └── invalid-values.json
    └── Integration/
        └── full-workflow.json
```

## JSON File Structure

Each test data file follows this structure:

```json
{
  "testCase": {
    "id": "TC-DT-001",
    "category": "transformation",
    "description": "Semester transformation: 上 → 1",
    "acceptanceCriteria": "AC-F02",
    "priority": "high"
  },
  "input": {
    "excelRows": [
      {
        "學年度": "111",
        "學期": "上",
        "學校代碼": "0001",
        ...
      }
    ],
    "metadata": {
      "dataSource": "HEDB",
      "fileName": "test-import.xlsx",
      "trxDate": "2026-01-06"
    }
  },
  "mocks": {
    "periodQueryService": {
      "method": "GetPeriodKey",
      "calls": [
        {
          "input": { "year": "111", "semester": "1" },
          "output": "PERIOD_KEY_111_1"
        }
      ]
    }
  },
  "expectedOutput": {
    "dtoTransformation": {
      "Year": "111",
      "Semester": "1",
      ...
    },
    "databaseRows": [
      {
        "FullTeacherArrearsKey": "SEQ_0001",
        ...
      }
    ]
  },
  "assertions": [
    {
      "type": "transformation",
      "field": "Semester",
      "input": "上",
      "expected": "1"
    }
  ]
}
```

## Schema Validation

All test data files must validate against `schema.json`.

**Validate a file**:
```bash
# Using npm/npx (requires ajv-cli)
npx ajv validate -s schema.json -d Teacher/FullTimeTeacherArrears/Valid/basic-import.json

# Using online validator
# Visit: https://www.jsonschemavalidator.net/
# Paste schema.json and test data file
```

## Test Data Categories

### 1. Valid (Happy Path)
- **Purpose**: Verify successful import workflows
- **Data**: Well-formed, complete data
- **Expected**: Successful import, no errors
- **Example**: `Valid/basic-import.json`

### 2. Transformations
- **Purpose**: Verify data transformations work correctly
- **Data**: Values requiring transformation (上→1, 是→Y, etc.)
- **Expected**: Correct transformed values
- **Example**: `Transformations/semester-transformation.json`

### 3. Invalid (Validation Errors)
- **Purpose**: Verify validation rules catch bad data
- **Data**: Missing fields, invalid values, constraint violations
- **Expected**: ValidationException or specific error
- **Example**: `Invalid/missing-required-fields.json`

### 4. Integration (Full Workflow)
- **Purpose**: Verify end-to-end handler workflow
- **Data**: Complete scenario with mocked services
- **Expected**: Database state matches expectations
- **Example**: `Integration/full-workflow.json`

### 5. Edge Cases
- **Purpose**: Verify boundary conditions and special cases
- **Data**: Empty strings, special characters, large datasets
- **Expected**: Graceful handling without errors
- **Example**: `EdgeCases/special-characters.json`

## Using Test Data in Tests

### C# Test Data Loader (Example)

```csharp
public class TestDataLoader
{
    public static TestData<T> LoadFromJson<T>(string relativePath, string filePath)
    {
        var basePath = "Docs/ImportExcel/TestData/";
        var fullPath = Path.Combine(basePath, relativePath, filePath);
        var json = File.ReadAllText(fullPath);
        return JsonConvert.DeserializeObject<TestData<T>>(json);
    }
}

// Usage in tests
[TestMethod]
public void Handle_BasicImport_InsertsAllRows()
{
    // Load test data
    var testData = TestDataLoader.LoadFromJson<FullTimeTeacherArrearsDto>(
        "Teacher/FullTimeTeacherArrears/Valid/basic-import.json");

    // Setup mocks from test data
    var periodService = Substitute.For<IPeriodQueryService>();
    foreach (var call in testData.Mocks.PeriodQueryService.Calls)
    {
        periodService
            .GetPeriodKey(call.Input.Year, call.Input.Semester)
            .Returns(call.Output);
    }

    // Execute with test data
    var handler = new ImportFullTimeTeacherArrearsHandler(...);
    var command = new ImportFullTimeTeacherArrearsCommand(
        testData.Input.ExcelRows,
        testData.Input.Metadata.DataSource,
        testData.Input.Metadata.TrxDate);

    handler.Handle(command);

    // Assert using test data expectations
    Assert.AreEqual(
        testData.ExpectedOutput.DatabaseRows.Count,
        actualRows.Count);
}
```

### xUnit Theory with JSON Data

```csharp
public static IEnumerable<object[]> GetSemesterTransformationData()
{
    var testData = TestDataLoader.LoadFromJson(
        "Teacher/FullTimeTeacherArrears/Transformations/semester-transformation.json");

    return testData.TestCases.Select(tc => new object[]
    {
        tc.Input.學期,
        tc.ExpectedOutput.Semester
    });
}

[Theory]
[MemberData(nameof(GetSemesterTransformationData))]
public void SemesterTransformation_ValidInput_ReturnsExpectedOutput(
    string input, string expected)
{
    var result = SemesterTransformer.Transform(input);
    Assert.Equal(expected, result);
}
```

## Naming Conventions

### File Names
- Use kebab-case: `basic-import.json`, `semester-transformation.json`
- Be descriptive: File name should indicate what's being tested
- Group related tests: `transformation-semester.json`, `transformation-hasbackpay.json`

### Test Case IDs
- Pattern: `TC-{Category}-{Number}`
- Categories:
  - **DT**: Data Transformation
  - **SI**: Service Integration
  - **DP**: Data Persistence
  - **VL**: Validation
  - **EC**: Edge Case
- Examples: `TC-DT-001`, `TC-SI-010`, `TC-DP-005`

### Acceptance Criteria Links
- Pattern: `AC-{Category}-{Number}`
- Categories:
  - **F**: Functional
  - **Q**: Quality
  - **M**: Maintainability
  - **P**: Performance
- Examples: `AC-F02`, `AC-Q01`, `AC-M03`

## Best Practices

### DO:
- ✓ Validate test data against schema before committing
- ✓ Include realistic data (actual school names, valid codes)
- ✓ Document why test data is structured that way (comments in description)
- ✓ Link to acceptance criteria via `acceptanceCriteria` field
- ✓ Keep test data files small and focused (one scenario per file)
- ✓ Use consistent formatting (2-space indentation, UTF-8 encoding)

### DON'T:
- ✗ Include sensitive or real personal data (use test data generators)
- ✗ Create huge files with many test cases (split into multiple files)
- ✗ Duplicate test data (reuse via composition if needed)
- ✗ Leave Chinese characters unescaped (use proper JSON encoding)
- ✗ Skip validation (always validate against schema)

## Maintenance

### Adding New Test Data
1. Create JSON file in appropriate category folder
2. Validate against schema.json
3. Link from acceptance criteria document
4. Reference in test code
5. Commit with descriptive message

### Updating Existing Test Data
1. Modify JSON file
2. Re-validate against schema
3. Update acceptance criteria if needed
4. Verify all tests still pass
5. Document breaking changes in commit message

### Deprecating Test Data
1. Move file to `Deprecated/` subfolder
2. Update links in AC and test code
3. Document reason for deprecation
4. Keep for historical reference (don't delete)

## Integration with Documentation

### Links in Documents

**Acceptance Criteria**:
```yaml
- id: AC-F02
  testDataFile: Docs/ImportExcel/TestData/Teacher/FullTimeTeacherArrears/Transformations/semester-transformation.json
```

**Specification**:
```yaml
testDataLocation: Docs/ImportExcel/TestData/Teacher/FullTimeTeacherArrears/
testDataSets:
  - valid: Valid/basic-import.json
  - transformations: Transformations/
```

**Work Item**:
```yaml
testData: Docs/ImportExcel/TestData/Teacher/FullTimeTeacherArrears/
```

## Troubleshooting

**Schema Validation Fails**:
- Check JSON syntax (use linter)
- Verify all required fields present
- Ensure field values match enum constraints
- Check regex patterns for IDs

**Test Data Not Loading**:
- Verify file path is correct (case-sensitive)
- Check file encoding (must be UTF-8)
- Ensure Chinese characters properly encoded
- Validate JSON is well-formed

**Tests Fail with Test Data**:
- Verify expectedOutput matches actual behavior
- Check mock responses are correct
- Ensure test data represents current requirements
- Review assertions match test data

## Examples by Use Case

### Transformation Testing
Use `Transformations/` files when testing:
- Value mappings (上→1, 是→Y)
- Nullable field handling (empty → "-")
- Data type conversions

### Validation Testing
Use `Invalid/` files when testing:
- Required field validation
- Value constraint validation (semester must be 1/2/上/下)
- Business rule validation

### Integration Testing
Use `Integration/` files when testing:
- Full handler workflow
- Service interactions
- Database state verification
- Mock verification

## Version Control

- Commit test data files with implementation code
- Test data changes require code review
- Breaking changes to test data format require migration plan
- Tag test data versions with releases

---

**Maintained by**: QA Team, Engineering Team
**Last Updated**: 2026-01-06
**Schema Version**: 1.0.0
