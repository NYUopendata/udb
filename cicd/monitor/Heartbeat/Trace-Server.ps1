function Trace-Server{
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [ValidateNotNullOrEmpty()]
        [string]$Url,
        [Parameter(Mandatory=$true)]
        [ValidateNotNullOrEmpty()]
        [string]$HostName
    )

    begin {
        . $PSScriptRoot\Test-Port.ps1
    }

    process {
        $server=Test-Port -ComputerName $HostName;
        if ($server.PortOpened) 
        {
            #檢查url是否為空字串，或正則表達式pattern
            $response = Invoke-WebRequest -Uri $url -UseBasicParsing -TimeoutSec 1 | Select-Object StatusCode,StatusDescription
            $UrlTestResult=[PSCustomObject]@{
                Url = $url
                StatusCode=$response.StatusCode
                Available={
                    if($response.StatusCode -ne 200) {
                        return $false
                    } else {
                        return $true
                    }}
            }
            #Db Default port 1433
            $Result=[PSCustomObject]@{
                Server = $server
                WebSite=$UrlTestResult
                # Db=Value 
            }
        }
    }
    end {
        return $Result
    }
}