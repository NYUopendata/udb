# DefinitionCollection JSON Externalization Conversion Guide

## Project Overview
Converting DefinitionCollection classes to support external JSON loading with fallback to default definitions.

## Conversion Pattern

### Before (Old Pattern)
```csharp
public static DefinitionCollection<TDefinition> LoadDefinitions()
{
    return LoadDefaultDefinitions();
}
```

### After (New Pattern)  
```csharp
public static DefinitionCollection<TDefinition> LoadDefinitions()
{
    return LoadFromJson() ?? LoadDefaultDefinitions();
}
```

## Progress Summary

### Completed Categories

#### Teacher Class (IP_Web.Domain.Teacher\ServiceLayer\StatDefinition)
- **Status**: ✅ 37/37 files converted  
- **Encoding Issues**: All 37 files required UTF-8 conversion
- **JSON Directory**: slnOpenInfo\Static\udata\json\113\教師類\
- **Conversion Method**: Individual file conversion using multi_replace_string_in_file
- **Completed Files**:
  - MoeAdvancedStudiesAbroad_TeacherDefinitionCollection.cs
  - MoeBusinessTeacherDefinitionCollection.cs
  - MoeEducationPersonnelDefinitionCollection.cs
  - MoeEngineeringFieldsDistributionByCollegeDefinitionCollection.cs
  - [... 33 more files]

#### Student Class (IP_Web.Domain.Student\ServiceLayer\StatDefinition)  
- **Status**: ✅ Completed (details not tracked in this session)
- **JSON Directory**: slnOpenInfo\Static\udata\json\113\學生類\

### Current Category

#### School Class (IP_Web.Domain.School\ServiceLayer\StatDefinition)
- **Status**: 🔄 0/19 files converted
- **Encoding Issues**: ✅ None found (all files already UTF-8)  
- **JSON Directory**: slnOpenInfo\Static\udata\json\113\校務類\
- **Files to Convert**:
  1. MoeTuitionsFeesWavierDefinitionCollection.cs
  2. SirdAssistancesForStudentDefinitionCollection.cs
  3. SirdAssistancesForStudentResourceDefinitionCollection.cs
  4. SirdCoursesAndRatioDefinitionCollection.cs
  5. SirdDirectorAndSupervisorListDefinitionCollection.cs
  6. SirdGraduateEarnDefinitionCollection.cs
  7. SirdIRWebsiteListDefinitionCollection.cs
  8. SirdMemberOfTheBoardRelativesByBloodDefinitionCollection.cs
  9. SirdRegularAdjunctTeacherRatioDefinitionCollection.cs
  10. SirdRequiredElectiveSubjectEarnDefinitionCollection.cs
  11. SirdSchoolEstablishForeighnLanguageTeachingDefinitionCollection.cs
  12. SirdSchoolFeesChargesStandardsDefinitionCollection.cs
  13. SirdTuitionTollCollegeDefinitionCollection.cs
  14. SirdTuitionTollCollege_NewDefinitionCollection.cs
  15. StatAccommodationStatusDefinitionCollection.cs
  16. StatLibaryBookInforMationFundingDefinitionCollection.cs
  17. StatLibaryDefinitionCollection.cs
  18. StatSchoolBuildingsAndAreaDefinitionCollection.cs
  19. StatStudentDormitoryDefinitionCollection.cs

## Technical Implementation

### LoadFromJson Method Pattern
```csharp
private static DefinitionCollection<TDefinition> LoadFromJson()
{
    try
    {
        var jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, 
            "Static", "udata", "json", "113", "類別名稱", "檔案名稱.json");
        
        if (File.Exists(jsonPath))
        {
            var jsonContent = File.ReadAllText(jsonPath);
            return JsonConvert.DeserializeObject<DefinitionCollection<TDefinition>>(jsonContent);
        }
        return null;
    }
    catch
    {
        return null;
    }
}
```

### Required Using Statements
```csharp
using System.IO;
using Newtonsoft.Json;
```

### Directory Structure
```
slnOpenInfo/
└── Static/
    └── udata/
        └── json/
            └── 113/
                ├── 學生類/        (Student Class - Completed)
                ├── 教師類/        (Teacher Class - 37/37 Complete)
                └── 校務類/        (School Class - 0/19 Pending)
```

## Common Issues and Solutions

### Q1: UTF-8 Encoding Problems
**Problem**: Files saved with incorrect encoding causing compilation errors  
**Solution**: Convert to UTF-8 using `[System.IO.File]::WriteAllText($filePath, $content, [System.Text.Encoding]::UTF8)`

### Q2: Missing Using Statements  
**Problem**: `JsonConvert` and `File` classes not recognized
**Solution**: Add required using statements at top of file

### Q3: JSON Path Generation
**Problem**: Incorrect category names in JSON path  
**Solution**: Use appropriate category name:
- Student files: 學生類
- Teacher files: 教師類  
- School files: 校務類

### Q4: Method Placement
**Problem**: LoadFromJson method placement within class  
**Solution**: Place private LoadFromJson method immediately before existing LoadDefaultDefinitions method

### Q5: Compilation Verification
**Problem**: Converted files may have syntax errors  
**Solution**: Build project after each batch of conversions to verify

### Q6: JSON File Creation
**Problem**: Need to create corresponding JSON files for external loading  
**Solution**: Generate JSON files from LoadDefaultDefinitions() output in correct directory structure

### Q7: File Naming Convention
**Problem**: JSON file names must match class file names  
**Solution**: Use original .cs filename with .json extension

### Q8: Batch Processing Efficiency
**Problem**: Converting many files individually is time consuming  
**Solution**: Use multi_replace_string_in_file for batch operations on 4-6 files at a time

### Q9: Fallback Mechanism Testing
**Problem**: Need to ensure fallback works when JSON loading fails  
**Solution**: Test both scenarios - with and without JSON files present

### Q10: Category Organization  
**Problem**: Keeping track of progress across multiple categories
**Solution**: Use TODO list management and maintain conversion guide with current status

### Q11: Path Handling
**Problem**: Path separators and special characters in JSON paths
**Solution**: Use Path.Combine() for cross-platform compatibility and proper escaping

### Q12: PowerShell Batch Script Issues ⚠️ NEW  
**Problem**: Complex PowerShell here-string syntax with variable interpolation fails with parsing errors:
```powershell
# This pattern FAILS in PowerShell:
$csharpCode = @"
// C# code with $variables
LoadFromJson() ?? LoadDefaultDefinitions();
"@
```
**Symptoms**: 
- '(' 後面必須是運算式 (Expression required after '(')
- 參數清單中遺失引數 (Missing argument in parameter list)  
- Catch 區塊遺漏陳述式區塊 (Missing statement block in Catch)
- 原始程式文字中有無法辨識的語彙基元 (Unrecognized tokens)

**Root Cause**: PowerShell here-string variable interpolation conflicts with C# syntax

**Solutions**:
1. **Recommended**: Use multi_replace_string_in_file tool instead of PowerShell batch scripts
2. **Alternative**: Use single-quoted here-strings (@'...'@) with manual variable substitution
3. **Workaround**: Escape PowerShell special characters in C# code blocks
4. **Best Practice**: Process files individually or in small batches rather than complex batch scripts

**Migration Strategy**:
- Move failed batch scripts to Scripts/BatchConversion/ directory for reference
- Document PowerShell limitations for future development
- Use Visual Studio Code tools for reliable file processing
- Maintain TODO list for systematic progress tracking

## Conversion Workflow

### Phase 1: Preparation
1. Create JSON directory structure if not exists
2. Verify file encoding (convert to UTF-8 if needed)
3. Create TODO list for progress tracking

### Phase 2: Code Conversion  
1. Read existing file content
2. Add required using statements if missing
3. Add LoadFromJson method before LoadDefaultDefinitions
4. Modify LoadDefinitions to use LoadFromJson() ?? LoadDefaultDefinitions()
5. Update file with UTF-8 encoding

### Phase 3: JSON Generation
1. Build project to verify conversion success
2. Generate JSON files from LoadDefaultDefinitions() output
3. Place JSON files in correct category directory

### Phase 4: Verification
1. Test loading with JSON files present
2. Test fallback when JSON files missing
3. Verify compilation of entire project

## File Organization

### Script Files
- Location: Scripts/BatchConversion/
- Failed batch scripts preserved for reference
- Alternative tools documented for reliable processing

### Documentation
- This guide maintained in root Docs/ directory
- Updated after each category completion
- Progress tracking through TODO management

## Next Steps
After school class completion, evaluate remaining categories:
- Finance Class (IP_Web.Domain.Finance)
- System Class (IP_Web.Domain.System)  
- Evaluation Class (IP_Web.Domain.Evaluation)
- Other domain categories as identified