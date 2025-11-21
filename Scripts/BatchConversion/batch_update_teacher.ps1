# PowerShell 腳本：批次更新教師類 DefinitionCollection

$files = @(
    "MoePrivateUniversityInsideRegularTeacherPayAndRateDefinitionCollection.cs",
    "MoeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection.cs",
    "SirdActualTeachingMoreThanBasicTeachHoursDefinitionCollection.cs",
    "SirdEmplotmentCounselorDefinitionCollection.cs",
    "SirdFullTeacherArrearsDefinitionCollection.cs",
    "SirdPrivateUniversityBackPayDefinitionCollection.cs",
    "SirdReduceTeachingHoursDefinitionCollection.cs",
    "SirdRegularTeacherClassHourDefinitionCollection.cs",
    "SirdUniversityActualTeachingMoreThanBasicTeachHoursDefinitionCollection.cs",
    "SirdUniversityAdjunctTeacherAppointedReasonsDefinitionCollection.cs",
    "SirdUniversityAdjunctTeacherNotRenewingReasonsDefinitionCollection.cs",
    "SirdUniversityBasicTeachHoursDefinitionCollection.cs",
    "SirdUniversityFullTeacherLvUpAndRateDefinitionCollection.cs",
    "SirdUniversityNonRegularOutsideTeacherAndRateDefinitionCollection.cs",
    "SirdUniversityNotReEmploymentReasonDefinitionCollection.cs",
    "SirdUniversityOutsideTeacherAndRateDefinitionCollection.cs",
    "SirdUniversityOutsideTeacherAndRate_NewDefinitionCollection.cs",
    "SirdUniversityPartTimeTeacherEmploymentSituationDefinitionCollection.cs",
    "SirdUniversityPartTimeTeacherNotRehireReasonsDefinitionCollection.cs",
    "SirdUniversityPaymentOfAcademicDefinitionCollection.cs",
    "SirdUniversityReduceTeachingHoursDefinitionCollection.cs",
    "SirdUniversityRegularTeacherClassHourDefinitionCollection.cs",
    "SirdUniversityResearchBonusesAndTeacherSalariesDefinitionCollection.cs",
    "SirdUniversityRetirePrivateSchoolDefinitionCollection.cs",
    "SirdUniversityUnqualifiedAcadDirectorDefinitionCollection.cs",
    "StatForeignTeacherDefinitionCollection.cs",
    "StatForeignTeacherUniversityDefinitionCollection.cs",
    "StatPartTimeDefinitionCollection.cs",
    "StatRegularTeacherDefinitionCollection.cs",
    "StatUniversityPartTimeTeacherDefinitionCollection.cs",
    "StatUniversityPartTimeTeacherHourlyFeeDefinitionCollection.cs",
    "StatUniversityRegularTeacherDefinitionCollection.cs",
    "StatUniversityRegularTeacherPreparedByAgeDefinitionCollection.cs",
    "StatUniversityRegularTeacherPreparedByDegreeDefinitionCollection.cs",
    "StatUniversityRegularTeacherPreparedByTotalDefinitionCollection.cs",
    "StatUniversityRegularTeacherYearRatioDefinitionCollection.cs",
    "StatUniversityTeacherStudentRatioDefinitionCollection.cs"
)

$basePath = "IP_Web.Domain.Teacher\ServiceLayer\StatDefinition"
$successCount = 0
$skipCount = 0
$failCount = 0

Write-Host "Starting batch update for Teacher DefinitionCollection classes..." -ForegroundColor Cyan
Write-Host ""

foreach ($file in $files) {
    $filePath = Join-Path $basePath $file
    
    if (-not (Test-Path $filePath)) {
        Write-Host "  [Skip] $file (file not found)" -ForegroundColor Yellow
        $skipCount++
        continue
    }
    
    $content = Get-Content $filePath -Raw -Encoding UTF8
    
    # Check if already converted
    if ($content -match "LoadFromJson") {
        Write-Host "  [Skip] $file (already converted)" -ForegroundColor Yellow
        $skipCount++
        continue
    }
    
    $className = $file -replace "\.cs$", ""
    $jsonFileName = $className -replace "DefinitionCollection$", ".json"
    
    # 1. Add using statements if not present
    if ($content -notmatch "using System\.Configuration;") {
        $usingBlock = "using System;`r`nusing System.Configuration;`r`nusing System.IO;"
        $content = $content -replace "using System;", $usingBlock
    }
    
    # 2. Find and replace constructor
    $escapedClassName = [regex]::Escape($className)
    $pattern = "public $escapedClassName\(\)\s*\{\s*(List<IStatDefinition>)"
    
    if ($content -match $pattern) {
        # Find the complete constructor body
        $startIndex = $content.IndexOf($Matches[0])
        $braceCount = 0
        $inConstructor = $false
        $endIndex = -1
        
        for ($i = $startIndex; $i -lt $content.Length; $i++) {
            $char = $content[$i]
            if ($char -eq '{') {
                $braceCount++
                $inConstructor = $true
            }
            elseif ($char -eq '}') {
                $braceCount--
                if ($inConstructor -and $braceCount -eq 0) {
                    $endIndex = $i
                    break
                }
            }
        }
        
        if ($endIndex -gt $startIndex) {
            $originalConstructor = $content.Substring($startIndex, $endIndex - $startIndex + 1)
            $originalBody = $content.Substring($startIndex + $Matches[0].Length, $endIndex - $startIndex - $Matches[0].Length)
            
            # Create new constructor
            $newConstructor = @"
public $className()
        {
            try
            {
                string jsonFilePath = GetJsonFilePath();
                if (File.Exists(jsonFilePath))
                {
                    LoadFromJson(jsonFilePath, "Current");
                }
                else
                {
                    LoadDefaultDefinitions();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Loading JSON definition failed: {ex.Message}, using default definitions.");
                LoadDefaultDefinitions();
            }
        }

        private string GetJsonFilePath()
        {
            string academicYear = ConfigurationManager.AppSettings["AcademicYear"] ?? "113";
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string[] possiblePaths = new[]
            {
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "教職類", "$jsonFileName"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "教職類", "$jsonFileName"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "教職類", "$jsonFileName")
            };

            foreach (var path in possiblePaths)
            {
                string fullPath = Path.GetFullPath(path);
                if (File.Exists(fullPath)) return fullPath;
            }
            return possiblePaths[0];
        }

        private void LoadDefaultDefinitions()
        {$originalBody
        }
"@
            
            # Replace constructor
            $content = $content.Remove($startIndex, $endIndex - $startIndex + 1).Insert($startIndex, $newConstructor)
            
            # Save modified file
            [System.IO.File]::WriteAllText($filePath, $content, [System.Text.Encoding]::UTF8)
            
            Write-Host "  [Success] $file" -ForegroundColor Green
            $successCount++
        }
        else {
            Write-Host "  [Failed] $file (cannot parse constructor)" -ForegroundColor Red
            $failCount++
        }
    }
    else {
        Write-Host "  [Failed] $file (constructor not found)" -ForegroundColor Red
        $failCount++
    }
}

Write-Host ""
Write-Host "Batch update completed!" -ForegroundColor Cyan
Write-Host "  Success: $successCount" -ForegroundColor Green
Write-Host "  Skipped: $skipCount" -ForegroundColor Yellow
Write-Host "  Failed: $failCount" -ForegroundColor Red
