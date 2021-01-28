param(
    [Parameter(Mandatory)]
    [ValidateNotNullOrEmpty()]
    [string]$Url,
    [Parameter(Mandatory=$true)]
    [ValidateNotNullOrEmpty()]
    [string]$HostName
)
 
#Parse host from URL
#$hostname = $url.split('/')[2]
if (-not (Test-NetConnection -ComputerName $HostName -CommonTCPPort HTTP).TcpTestSucceeded) { 
    $false
} else {
    $response = Invoke-WebRequest -Uri $url -UseBasicParsing -TimeoutSec 5 | select StatusCode,statausdescription
    if ($response.StatusCode -ne 200) {
        return $false
    } else {
        return $true
    }
}


