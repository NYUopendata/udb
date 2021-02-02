function Test-WebSite {
    [CmdletBinding()]
    param (
        [string]$Url
    )
    
    begin {
        #檢查url是否為空字串，或正則表達式pattern
        [string]$message
        [bool]$available
    }
    
    process {
        #is currently DOWN(http <statusCode> - OK/UnAvailable)
        #is back UP (http <statusCode> - OK/UnAvailable)
        $response = Invoke-WebRequest -Uri $Url -UseBasicParsing -TimeoutSec 1 | Select-Object StatusCode,StatusDescription
             $message=switch ($response.StatusCode)
             {
                 200 {"is UP (Http StatusCode:$($response.StatusCode) - OK)"}
                 Default {"is currently DOWN(Http StatusCode $($response.StatusCode) - UnAvailable)"}
                }

            if($response.StatusCode -ne 200) {
                $available= $false
            } else {
                $available= $true
            }

            $UrlTestResult=[PSCustomObject]@{
                Target = $url
                Message=$message
                Available=$available
                Date=$(Get-date -format "yyyy-MM-dd HH:mm:ss")
            }
    }
    
    end {
        return $UrlTestResult
    }
}