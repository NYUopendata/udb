# PowerShell 腳本：從 DefinitionCollection C# 檔案自動生成 JSON 檔案

$files = @(
    @{cs="StatUniversityRegistrationRateDefinitionCollection.cs"; json="StatUniversityRegistrationRate.json"},
    @{cs="StatSystemRegistrationRateDefinitionCollection.cs"; json="StatSystemRegistrationRate.json"},
    @{cs="SirdUniversityPartTimeStipendSituationDefinitionCollection.cs"; json="SirdUniversityPartTimeStipendSituation.json"},
    @{cs="SirdUniversityStudentOutsideSchoolTrainingDefinitionCollection.cs"; json="SirdUniversityStudentOutsideSchoolTraining.json"},
    @{cs="StatDropOutStudent_NewDefinitionCollection.cs"; json="StatDropOutStudent_New.json"},
    @{cs="StatSuspendStudent_NewDefinitionCollection.cs"; json="StatSuspendStudent_New.json"},
    @{cs="StatUniversityDropOutStudentDefinitionCollection.cs"; json="StatUniversityDropOutStudent.json"},
    @{cs="StatUniversityDropOutStudent_NewDefinitionCollection.cs"; json="StatUniversityDropOutStudent_New.json"},
    @{cs="StatUniversitySuspendStudentDefinitionCollection.cs"; json="StatUniversitySuspendStudent.json"},
    @{cs="StatUniversitySuspendStudent_NewDefinitionCollection.cs"; json="StatUniversitySuspendStudent_New.json"},
    @{cs="StudbChineseDegreeSuspensionStatusDefinitionCollection.cs"; json="StudbChineseDegreeSuspensionStatus.json"},
    @{cs="StudbUniversityStudentSchoolAttendanceRateDefinitionCollection.cs"; json="StudbUniversityStudentSchoolAttendanceRate.json"}
)

$sourcePath = "IP_Web.Domain.Student\ServiceLayer\StatDefinition"
$targetPath = "slnOpenInfo\Static\udata\json\113\學生類"
$successCount = 0
$skipCount = 0
$failCount = 0

Write-Host "Starting JSON generation from C# definition files..." -ForegroundColor Cyan
Write-Host ""

foreach ($file in $files) {
    $csFile = Join-Path $sourcePath $file.cs
    $jsonFile = Join-Path $targetPath $file.json
    
    if (-not (Test-Path $csFile)) {
        Write-Host "  [Skip] $($file.cs) (source file not found)" -ForegroundColor Yellow
        $skipCount++
        continue
    }
    
    if (Test-Path $jsonFile) {
        Write-Host "  [Skip] $($file.json) (JSON already exists)" -ForegroundColor Yellow
        $skipCount++
        continue
    }
    
    try {
        # Read C# file content
        $content = Get-Content $csFile -Raw -Encoding UTF8
        
        # Extract LoadDefaultDefinitions method content
        if ($content -match '(?s)private void LoadDefaultDefinitions\(\)\s*\{\s*List<IStatDefinition> \w+ = new List<IStatDefinition>\s*\{(.*?)\};') {
            $definitionsBlock = $Matches[1]
            
            # Parse definitions using regex patterns
            $jsonItems = @()
            
            # Pattern for BuildRootNode without AddSubDefinition
            $pattern1 = 'new OpenDataDefinition\(\)\.BuildRootNode\((\d+)\s*,\s*DefinitionNodeType\.(Root|Sub)\s*,\s*"([^"]+)"\s*,\s*"([^"]*)"\)'
            
            # Find all BuildRootNode calls
            $matches1 = [regex]::Matches($definitionsBlock, $pattern1)
            
            foreach ($match in $matches1) {
                $seq = [int]$match.Groups[1].Value
                $nodeType = if ($match.Groups[2].Value -eq "Root") { 0 } else { 1 }
                $title = $match.Groups[3].Value
                $content = $match.Groups[4].Value
                
                # Check if this has AddSubDefinition calls after it
                $startPos = $match.Index + $match.Length
                $hasChildren = $definitionsBlock.Substring($startPos) -match '^\s*\.AddSubDefinition'
                
                if ($hasChildren) {
                    # Find all children
                    $children = @()
                    $childPattern = '\.AddSubDefinition\((\d+)\s*,\s*DefinitionNodeType\.(Root|Sub)\s*,\s*"([^"]+)"\)'
                    $remainingText = $definitionsBlock.Substring($startPos)
                    
                    # Get text until next BuildRootNode or end
                    if ($remainingText -match '(.*?)(?=new OpenDataDefinition|$)') {
                        $childBlock = $Matches[1]
                        $childMatches = [regex]::Matches($childBlock, $childPattern)
                        
                        foreach ($childMatch in $childMatches) {
                            $children += @{
                                seq = [int]$childMatch.Groups[1].Value
                                nodeType = if ($childMatch.Groups[2].Value -eq "Root") { 0 } else { 1 }
                                title = $childMatch.Groups[3].Value
                                content = ""
                            }
                        }
                    }
                    
                    $item = @{
                        seq = $seq
                        nodeType = $nodeType
                        title = $title
                        content = $content
                    }
                    
                    if ($children.Count -gt 0) {
                        $item.children = $children
                    }
                    
                    $jsonItems += $item
                } else {
                    $jsonItems += @{
                        seq = $seq
                        nodeType = $nodeType
                        title = $title
                        content = $content
                    }
                }
            }
            
            # Convert to JSON and save
            $jsonContent = $jsonItems | ConvertTo-Json -Depth 10 -Compress:$false
            [System.IO.File]::WriteAllText($jsonFile, $jsonContent, [System.Text.Encoding]::UTF8)
            
            Write-Host "  [Success] $($file.json) ($($jsonItems.Count) items)" -ForegroundColor Green
            $successCount++
        }
        else {
            Write-Host "  [Failed] $($file.json) (could not parse definitions)" -ForegroundColor Red
            $failCount++
        }
    }
    catch {
        Write-Host "  [Failed] $($file.json) (error: $($_.Exception.Message))" -ForegroundColor Red
        $failCount++
    }
}

Write-Host ""
Write-Host "JSON generation completed!" -ForegroundColor Cyan
Write-Host "  Success: $successCount" -ForegroundColor Green
Write-Host "  Skipped: $skipCount" -ForegroundColor Yellow
Write-Host "  Failed: $failCount" -ForegroundColor Red
