# 修正教師類檔案的 UTF-8 編碼問題
# 將 ?憿? 替換為 教職類

$teacherFiles = @(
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
$skippedCount = 0

Write-Host "Fix UTF-8 encoding issues in teacher files..." -ForegroundColor Cyan
Write-Host ""

foreach ($fileName in $teacherFiles) {
    $filePath = Join-Path $basePath $fileName
    
    $content = [System.IO.File]::ReadAllText($filePath, [System.Text.Encoding]::UTF8)
    
    if ($content.Contains('?憿?')) {
        $newContent = $content.Replace('?憿?', '教職類')
        
        $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
        [System.IO.File]::WriteAllText($filePath, $newContent, $utf8NoBom)
        
        Write-Host "Fixed: $fileName" -ForegroundColor Green
        $successCount++
    } else {
        Write-Host "Skip: $fileName" -ForegroundColor Yellow
        $skippedCount++
    }
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Fixed: $successCount files" -ForegroundColor Green
Write-Host "Skipped: $skippedCount files" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Cyan
