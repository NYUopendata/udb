
param(
    [Parameter(Mandatory)]
    [ValidateNotNullOrEmpty()]
    [string]$Url,
    [Parameter(Mandatory=$true)]
    [ValidateNotNullOrEmpty()]
    [string]$HostName
)


function SetLastCheckTime {
    Param([string]$directoryPath,[string]$time)
    
        $jsonfile = join-path -path $directoryPath -childpath 'setting.json'
        $setting = Get-Content $jsonfile | ConvertFrom-Json
        $setting.website[0].LastCheckTime=$time
        $setting | ConvertTo-Json -depth 2 | set-content $jsonfile -force
}

function SetShutdownTimeTime {
    Param([string]$directoryPath,[string]$time)
    
        $jsonfile = join-path -path $directoryPath -childpath 'setting.json'
        $setting = Get-Content $jsonfile | ConvertFrom-Json
        $setting.website[0].ShutdownTime=$time
        $setting | ConvertTo-Json -depth 2 | set-content $jsonfile -force
}



 $scriptPath = split-path -parent $MyInvocation.MyCommand.Definition
 $TestWebServicePsfile=join-path -path  $scriptPath -childpath 'Test-WebService.ps1'


 while ($True) {
     
    [string]$eventTime=get-date -f 'yyyyMMdd HH:mm:ss'
    Start-Sleep -Seconds 10
    write-host  "begin to Test WebService"
    if ((powershell.exe -file $TestWebServicePsfile -Url $Url -HostName $HostName) -ne $true) 
    {
        write-host "WebService was down, begin to send notification email"
        SetShutdownTimeTime -directoryPath $scriptPath -time $eventTime
        
        $account="heipuser"
        $password="9yL#2qdi";
        $sp=$password |ConvertTo-SecureString -asplaintext -force
        $Credential= New-Object System.Management.Automation.PSCredential -ArgumentList $account,$sp
        Send-MailMessage -From 'heipuser@yuntech.edu.tw' `
        -To "jiayang@yuntech.edu.tw","loyc@yuntech.edu.tw" `
        -Cc 'heipuser@yuntech.edu.tw' `
        -Subject "$Url Response Status Error,Now Website is failue , Please Checkout WebService" `
        -Body  "###Hi,The monitor **$Url** is back UP (HTTP 200 - OK) Event timestamp: $eventTime" `
        -SmtpServer "webmail.yuntech.edu.tw" `
        -BodyAsHtml `
        -Credential $Credential 
        write-host "notification email finished"
    }
    else
    {
        SetLastCheckTime -directoryPath $scriptPath -time $eventTime
        write-host 'WebService was fine ,Test WebService finished'
    }
 }

