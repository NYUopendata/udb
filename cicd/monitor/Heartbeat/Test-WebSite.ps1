function Test-WebSite {
    [CmdletBinding()]
    param (
        [string]$Url
    )
    
    begin {
        #檢查url是否為空字串，或正則表達式pattern
    }
    
    process {
        $response = Invoke-WebRequest -Uri $Url -UseBasicParsing -TimeoutSec 1 | Select-Object StatusCode,StatusDescription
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
    }
    
    end {
        return $UrlTestResult
    }
}