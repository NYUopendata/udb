function Trace-Server{
    [CmdletBinding()]
    param(
        [Parameter(Mandatory=$true)]
        [ValidateNotNullOrEmpty()]
        [string]$HostName,
        [ValidateNotNullOrEmpty()]
        [ValidateSet("WebServer","DbServer","Normal")]
        [string]$ServerType,
        [int]$Port=80,
        [Parameter(Mandatory=$true)]
        [ValidateNotNullOrEmpty()]
        [PSCustomObject]$Arguments
    )

    begin {
        . $PSScriptRoot\Test-Port.ps1
        . $PSScriptRoot\Test-WebSite.ps1
        . $PSScriptRoot\Test-Db.ps1
        $result=$null
        $contentResult=$null
        if($Arguments.Count -eq 0)
        {
            Write-Error -Message "Arguments can not be null or length is zero" -ErrorAction Stop
        }
    }

    process {
        $server=Test-Port -ComputerName $HostName -Port $Port;
        if ($server.PortOpened)
        {
            $contentResult=switch ($ServerType) {
                "WebServer" {
                    $Url=$Arguments.Url
                    Test-WebSite -Url $Url 
                }
                "DbServer"{
                    $uid=$Arguments.Uid
                    $pwd=$Arguments.Pwd
                    $database=$Arguments.Database
                    Test-Db -DataSource $HostName -Account $uid -Pwd $pwd -DataBase $database
                }
                Default {}
            }
        }
        else {
            $contentResult=[PSCustomObject]@{
                Target=$HostName
                Available=$false
                Message= "Port:$($server.RemotePort) Test Failure"
                Date=$(Get-date -format "yyyy-MM-dd HH:mm:ss")
            }
        }
        $result=[PSCustomObject]@{
            Server = $server
            ContentResult=$contentResult
        }
    }
    end {
        return $result
    }
}