function Trace-Server{
    [CmdletBinding()]
    param(
        [Parameter(Mandatory=$true)]
        [ValidateNotNullOrEmpty()]
        [string]$HostName,
        [ValidateNotNullOrEmpty()]
        [string]$ServerType,
        [int]$Port=80,
        [Parameter(Mandatory=$true)]
        [ValidateNotNullOrEmpty()]
        [hashtable]$Arguments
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