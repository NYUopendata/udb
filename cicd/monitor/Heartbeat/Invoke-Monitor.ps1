function Invoke-Monitor {
    [CmdletBinding()]
    param (
        [ValidateScript(
            {
                If (Test-Path $_ -PathType Container) {
                    $True
                }
                else {
                    Write-Error -Message "config file doesn't exist" -ErrorAction Stop
                }
            })]
        [string]$ConfigPath
    )
    
    begin {
        # if(-not (Test-Path -Path $ConfigPath))
        # {
        #     Write-Error -Message "Config file doesn't not exist" -ErrorAction Stop
        # }
        $config=Get-Content $ConfigPath | ConvertFrom-Json
        Debug-Config -Arguments $config
    }
    
    process {
        
    }
    
    end {
        
    }
}


function Debug-Config {
    param (
        [hash]$Arguments
    )
    if(-not ($config.ContainKey("Server")))
        {
            Write-Error -Message "Config file doesn't not Contain Server list" -ErrorAction Stop
        }
        else {
            if($config.Server.Count -eq 0)
            {
                Write-Error -Message "Server list doesn't not Contain any value" -ErrorAction Stop
            }
    }

    
}