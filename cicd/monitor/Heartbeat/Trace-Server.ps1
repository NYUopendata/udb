function Trace-Server{
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [ValidateNotNullOrEmpty()]
        [string]$Url,
        [Parameter(Mandatory=$true)]
        [ValidateNotNullOrEmpty()]
        [string]$HostName,
        [ValidateNotNullOrEmpty()]
        [string]$ServerType,
        [int]$Port=80
    )

    begin {
        . $PSScriptRoot\Test-Port.ps1
        . $PSScriptRoot\Test-WebSite.ps1
        . $PSScriptRoot\Test-Db.ps1
        $result=$null
        $contentResult=$null
    }

    process {
        $server=Test-Port -ComputerName $HostName -Port $Port;
        if ($server.PortOpened)
        {
            $contentResult=switch ($ServerType) {
                "WebServer" {Test-WebSite -Url $Url }
                "DbServer"{}
                Default {}
            }
            #Db Default port 1433
            $result=[PSCustomObject]@{
                Server = $server
                ContentResult=$contentResult
            }
        }
    }
    end {
        return $result
    }
}