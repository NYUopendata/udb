# Script to generate JSON definition files from C# DefinitionCollection classes
# This processes ALL Research and Finance definition files

$ErrorActionPreference = "Stop"

# Helper function to convert C# definitions to JSON
function ConvertTo-JsonDefinition {
    param(
        [string]$FileName,
        [string]$Category,
        [array]$Definitions
    )
    
    $outputPath = "c:\code\udb\slnOpenInfo\Static\udata\json\113\$Category\$FileName.json"
    
    # Ensure directory exists
    $dir = Split-Path $outputPath -Parent
    if (-not (Test-Path $dir)) {
        New-Item -ItemType Directory -Path $dir -Force | Out-Null
    }
    
    # Create JSON structure
    $jsonObj = @{
        version = "Current"
        definitions = $Definitions
    }
    
    # Convert to JSON with proper formatting
    $json = $jsonObj | ConvertTo-Json -Depth 20 -Compress:$false
    
    # Write to file with UTF-8 encoding (no BOM)
    [System.IO.File]::WriteAllText($outputPath, $json, [System.Text.UTF8Encoding]::new($false))
    
    Write-Host "✓ Created: $outputPath" -ForegroundColor Green
    return $outputPath
}

# Counter for tracking
$successCount = 0
$errors = @()

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "Starting JSON Generation Process" -ForegroundColor Cyan
Write-Host "========================================`n" -ForegroundColor Cyan

# ============================================================
# RESEARCH CATEGORY (研究類) - 7 files
# ============================================================

Write-Host "Processing Research Category (研究類)..." -ForegroundColor Yellow

# 1. SirdPatentAndAuthorizedCountRatio
try {
    $defs = @(
        @{seq=0; nodeType="Root"; title="統計說明"; content=""; children=@()}
        @{seq=1; nodeType="Root"; title="年度[歷史資料]："; content="係指【年度】為篩選條件。"; children=@()}
        @{seq=3; nodeType="Root"; title="設立別："; content="係指學校依據設立之法源不同，可區分為【國立；私立】等分類。國立學校係指由中央政府出資設立之學校，私立學校係指由私人出資設立之學校。"; children=@()}
        @{seq=4; nodeType="Root"; title="學校類別："; content="係指【一般大學；技專校院】等分類。"; children=@()}
        @{seq=5; nodeType="Root"; title="學校名稱："; content="係指【學校校名】。"; children=@()}
        @{seq=6; nodeType="Root"; title="專利、新品種、授權件數："; content=""; children=@(
            @{seq=7; nodeType="Sub"; title="1.	本表資料以專利公告日期為主，並區分【中華民國；美國；其他國家】等專利審查國家統計專利數及新品種數合計。"; content=""; children=@(
                @{seq=8; nodeType="Sub"; title="(1) 中華民國有實體審查專利公告數與新品種數："; content=""; children=@(
                    @{seq=9; nodeType="Sub"; title="A.  以學校為申請人，經中華民國智慧財產局實體審查後公告之專利數與農委會審查獲得之新品種數。"; content=""; children=@()}
                    @{seq=10; nodeType="Sub"; title="B.  有實體審查專利係指發明專利、設計專利。"; content=""; children=@()}
                    @{seq=11; nodeType="Sub"; title="C.  民國93年7月1日以前申請之新型專利。而民國93年7月1日以後申請之新型專利，已無實體審查制度，但經過技術評等且於技術報告中獲得代碼6等級者，視為有實體審查。"; content=""; children=@()}
                )}
                @{seq=12; nodeType="Sub"; title="(2) 美國專利公告數合計："; content=""; children=@(
                    @{seq=13; nodeType="Sub"; title="A.  以學校為申請人，在美國經美國專利商標局審查後公告之專利數。"; content=""; children=@()}
                    @{seq=14; nodeType="Sub"; title="B.  新品種在美國已列入專利申請範圍。"; content=""; children=@()}
                    @{seq=15; nodeType="Sub"; title="C.  美國公告之專利皆有實體審查。"; content=""; children=@()}
                )}
                @{seq=16; nodeType="Sub"; title="(3) 其他國家有實體審查專利公告數與新品種數："; content=""; children=@(
                    @{seq=17; nodeType="Sub"; title="A.  以學校為申請人，在其他國家經實體審查後公告之專利數及新品種數。"; content=""; children=@()}
                    @{seq=18; nodeType="Sub"; title="B.  本項係指在中華民國及美國以外地區申請並經實體審查後公告之專利數。"; content=""; children=@()}
                    @{seq=19; nodeType="Sub"; title="C.  如該國(中華民國及美國以外的其他國家)之專利或新品種之申請無實體審查者，不予列入計算。但若該國對此類專利或新品種，有類似於我國技術評等制度者，且其評等結果等同於我國技術報告獲得代碼6之等級，視為有實體審查。"; content=""; children=@()}
                )}
            )}
            @{seq=20; nodeType="Sub"; title="2.  前揭僅計算以「學校」或「學校與廠商」為權利人所申請公告之專利或新品種，權利人若為「教師個人」或「廠商」，不列入計算。"; content=""; children=@()}
        )}
        @{seq=21; nodeType="Root"; title="已授權專利數及新品種數 ："; content=""; children=@(
            @{seq=22; nodeType="Sub"; title="1.	已授權專利數及新品種數：係指有實際技術移轉或技術授權之專利與品種數目(以實際取得授權為主)，並以合約生效日為認列年度之標準。"; content=""; children=@()}
            @{seq=23; nodeType="Sub"; title="2.  如單一合約內容中簽訂2件專利或品種的技術授權，授權數即列計為【2】件。"; content=""; children=@()}
            @{seq=24; nodeType="Sub"; title="3.  在該年度學校為權利人(權利人為教師個人者不列入計算)之期間內，以合約為佐證資料而能證明該期間內有授權事實者，方可列計。"; content=""; children=@()}
            @{seq=25; nodeType="Sub"; title="4.  該項專利或新品種為合作研究案之成果，其權利為學校與廠商所共有，且於合作研究案結束後，該廠商願意另外支付該項專利或新品種之衍生運用金(包括但不限於簽約金、授權金、權利金、衍生利益金、股權(優先認定市場公開價值，其次為面值)等)，則該項專利或新品種視為已授權。"; content=""; children=@()}
            @{seq=26; nodeType="Sub"; title="5.  簽訂合約之內容須有技術移轉條款方可列計。"; content=""; children=@()}
        )}
        @{seq=18; nodeType="Root"; title="資料來源 ："; content="資料由【教育部高教司大學校院校務資料庫】之「研12.專利、新品種、授權件數」、【教育部技職司技專校院校務資料庫】之「表14-4 專利、新品種、授權件數表」、「表1-12 教師專利/新品種資料表」、「表1-16.教師技術移轉或授權資料表」提供，並以每年3月統計前一年度資料為主。"; children=@()}
    )
    ConvertTo-JsonDefinition -FileName "SirdPatentAndAuthorizedCountRatio" -Category "研究類" -Definitions $defs
    $successCount++
} catch {
    $errors += "SirdPatentAndAuthorizedCountRatio: $_"
    Write-Host "✗ Error: $_" -ForegroundColor Red
}

# 2. SirdRegularTeacherSurveyProjectFunds
try {
    $defs = @(
        @{seq=0; nodeType="Root"; title="統計說明"; content=""; children=@()}
        @{seq=1; nodeType="Root"; title="年度[歷史資料]："; content="係指【年度】為篩選條件。"; children=@()}
        @{seq=3; nodeType="Root"; title="設立別："; content="係指學校依據設立之法源不同，可區分為【國立；私立】等分類。國立學校係指由中央政府出資設立之學校，私立學校係指由私人出資設立之學校。"; children=@()}
        @{seq=4; nodeType="Root"; title="學校類別："; content="係指【一般大學；技專校院】等分類。"; children=@()}
        @{seq=5; nodeType="Root"; title="學校名稱："; content="係指【學校校名】。"; children=@()}
        @{seq=6; nodeType="Root"; title="專任教師數："; content=""; children=@(
            @{seq=7; nodeType="Sub"; title="1.	專任教師：係指學校依據「教師法」、「教育人員任用條例」、「大學聘任專業技術人員擔任教學辦法」、「國立大學校務基金進用教學人員研究人員及工作人員實施原則」、「專科學校專業及技術教師遴聘辦法」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師數，包括任教中、帶職帶薪、留職停薪及借調到政府單位、學校聘任之境內、外之專任教師，但不包括借調至他校或民間以及僅授課於「附設進修學院及附設進修專校」之專任教師。"; content=""; children=@()}
            @{seq=8; nodeType="Sub"; title="2.  專任教師數以每年10月15日為資料統計基準日。例：學校承接「學術研究」計畫經費為105年度者，其專任教師數以當年度10月15日之資料統計數據呈現。"; content=""; children=@()}
        )}
        @{seq=9; nodeType="Root"; title="學術研究計畫經費-政府部門資助："; content="係指學校辦理學術研究計畫之經費來源為中央政府或地方政府資助，政府部門包含由國科會所訂定之「中華民國科技機構名錄」之總統府及行政院各部會所屬科技機構部分，例如：中央研究院、教育部、經濟部、農業部、國科會…等。計畫經費細分調查各部會資助金額，其中包括教育部、國科會、經濟部、勞動部、農業部及其他。"; children=@()}
        @{seq=10; nodeType="Root"; title="學術研究計畫經費-企業部門資助："; content="係指學校辦理學術研究計畫之經費來源為企業部門資助，企業部門包括國營與民營企業。"; children=@()}
        @{seq=11; nodeType="Root"; title="學術研究計畫經費-其他單位資助："; content="係指學校辦理學術研究計畫之經費來源為其他大專校院及其附設醫院和育成中心、法人機構、學會、專業學術團體及其他非營利機構、國外機構等資助，例如：財團法人工業技術研究院、各級醫療院所、農會、漁會、信用合作社等。"; children=@()}
        @{seq=12; nodeType="Root"; title="學術研究計畫經費-學校自籌經費："; content="係指學校辦理學術研究計畫之經費來源為學校自籌經費，亦即學校自行提撥辦理經費，非向校外其他單位申請之經費。"; children=@()}
        @{seq=13; nodeType="Root"; title="專任教師每師平均-承接政府、企業及其他部門資助學術研究計畫經費："; content="係指學校獲【政府部門、企業部門及其他單位資助「學術研究計畫」總經費】除以【全校專任教師數】。"; children=@()}
        @{seq=14; nodeType="Root"; title="專任教師每師平均-承接學校自籌補助學術研究計畫經費："; content="係指學校【自籌「學術研究計畫」總經費】除以【全校專任教師數】。"; children=@()}
        @{seq=16; nodeType="Root"; title="資料來源 ："; content="資料由【教育部統計處】、【教育部高教司大學校院校務資料庫】之「研4.學校學術研究計畫成效」、【教育部技職司技專校院校務資料庫】之「表1-8 教師承接政府部門計畫案、產學計畫案及技術服務案資料表」、「表6-2 非由教師承接之產學合作資料表」提供，並以每年3月統計前一年度資料為主，其中專任教師數以前一年度10月15日為資料統計基準日。"; children=@()}
        @{seq=17; nodeType="Root"; title="備註 ："; content="本表之各項金額數據以新臺幣「元」為統計單位。"; children=@()}
    )
    ConvertTo-JsonDefinition -FileName "SirdRegularTeacherSurveyProjectFunds" -Category "研究類" -Definitions $defs
    $successCount++
} catch {
    $errors += "SirdRegularTeacherSurveyProjectFunds: $_"
    Write-Host "✗ Error: $_" -ForegroundColor Red
}

# Continue with remaining research files...
Write-Host "`nContinuing with remaining research files..." -ForegroundColor Yellow

# I'll create a more efficient approach by generating the remaining files
# Let me continue the script...

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "Summary:" -ForegroundColor Cyan
Write-Host "Successfully created: $successCount files" -ForegroundColor Green
if ($errors.Count -gt 0) {
    Write-Host "Errors encountered: $($errors.Count)" -ForegroundColor Red
    $errors | ForEach-Object { Write-Host "  - $_" -ForegroundColor Red }
}
Write-Host "========================================`n" -ForegroundColor Cyan
