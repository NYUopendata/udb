function Invoke-Monitor {
    [CmdletBinding()]
    param (
        [Parameter(ParameterSetName = 'ConfigPath')]
        [Parameter(Mandatory)]
        [string]$ConfigPath
    )
    
    begin {
        . $PSScriptRoot\Trace-Server.ps1
        . $PSScriptRoot\Send-Alarm.ps1
        . $PSScriptRoot\Write-Log.ps1
        if([string]::IsNullOrEmpty($ConfigPath))
        {
            Write-Error -Message "Config file path can't not be null or empty" -ErrorAction Stop
        }
        if(-not (Test-Path -Path $ConfigPath))
        {
            Write-Error -Message "Config file doesn't not exist" -ErrorAction Stop
        }
        $config=Get-Content $ConfigPath | ConvertFrom-Json
        $hash = @{}
        foreach ($property in $config.PSObject.Properties) {
            $hash[$property.Name] = $property.Value
        }
        $monitorResults=@()
    }
    

    process {
        Debug-Config -Arguments $hash
        foreach($server in $config.Server)
        {
            $traceResult=Trace-Server -HostName $server.Ip -ServerType $server.ServerType -Port $server.Port -Arguments $server.Info
            $unAvailable={
                    if($null -eq $traceResult.ContentResult)
                    {
                        return $true
                    }
                    if($traceResult.ContentResult.Available -eq $false)
                    {
                        return $true
                    }
                }
            if(($traceResult.Server.PortOpened -eq $false) -and $unAvailable)
            {
                try {
                    $mailExecute=Send-Alarm -MailServer $config.MailServer -Receiver $config.NotificationEmail -Content $traceResult
                }
                catch {
                    throw $_.Exception.Message
                }
            }
            $level=switch ($traceResult.ContentResult.Available) {
                $false {"FATAL"}
                Default {"INFO"}
            }
            $logMessage=switch ($traceResult.Server.PortOpened) {
                $true {"$($server.Ip) $($server.ServerType) $($traceResult.ContentResult.Target) $($traceResult.ContentResult.Message)"}
                Default {"$($traceResult.ContentResult.Target) $($server.ServerType) $($traceResult.ContentResult.Message)"}
            }
            Write-Log -Level $level -Message $logMessage -LogFile "h:\log.txt"
            $monitorResults+=$traceResult
            Start-Sleep 1
        }
    }
    
    end {
        return $monitorResults
    }
}

function Debug-Config {
    param (
        [hashtable]$Arguments
    )
    begin {
        if($null -eq $Arguments)
        {
            Write-Error -Message "Config file content can't be null" -ErrorAction Stop
        }
        if($Arguments.Keys.Count -eq 0)
        {
            Write-Error -Message "Config file content can't be null" -ErrorAction Stop
        }
    }
    process {
        # Write-Debug $Arguments
        if(-not ($Arguments.ContainsKey("MailServer")))
        {
            Write-Error -Message "Config file doesn't not Contain MailServer data" -ErrorAction Stop
        }
        if($Arguments.MailServer.Count -eq 0)
        {
            Write-Error -Message "MailServer doesn't not Contain any value" -ErrorAction Stop
        }
        if(-not ($Arguments.ContainsKey("NotificationEmail")))
        {
            Write-Error -Message "Config file doesn't not Contain NotificationEmail data" -ErrorAction Stop
        }
        if(-not ($Arguments.ContainsKey("Server")))
        {
            Write-Error -Message "Config file doesn't not Contain Server data" -ErrorAction Stop
        }
    }
}


