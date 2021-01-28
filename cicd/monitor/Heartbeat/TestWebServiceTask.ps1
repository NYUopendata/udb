$scriptPath = split-path -parent $MyInvocation.MyCommand.Definition
write-host (get-item $scriptPath ).parent.FullName
$jsonfile = join-path -path $scriptPath -childpath 'setting.json'
$WebsiteAvailabilityMonitoring=join-path -path  $scriptPath -childpath 'WebsiteAvailabilityMonitoring.ps1'
$setting = Get-Content $jsonfile | ConvertFrom-Json
$argument=$setting.website |select ip,website,HeartbeatProcessId
$ip=$argument.ip
$website=$argument.website
$processId=$argument.HeartbeatProcessId
write-host $ip,$website,$processId

if((get-process | where-object -property id -eq $processId) -eq $null)
{
    write-host "process is stop"
    write-host "begin to start"
    $id=(start-process powershell -argument "$WebsiteAvailabilityMonitoring -HostName $ip -Url $website" -windowstyle hidden -passthru).id
    write-host "start process finished"
    $setting.website[0].HeartbeatProcessId=$id
    $setting | ConvertTo-Json | set-content $jsonfile -force
    write-host "write processId to setting.json"
}

# get-process -id 9576
# stop-process -id 26320