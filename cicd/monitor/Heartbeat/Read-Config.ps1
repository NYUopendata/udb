function Read-Config {
    [CmdletBinding()]
    param (
        [string]$Path
    )
    
    begin {
        #test-path
    }
    
    process {
        $setting=Get-Content $Path | ConvertFrom-Json
    }
    
    end {
        return $setting
    }
}