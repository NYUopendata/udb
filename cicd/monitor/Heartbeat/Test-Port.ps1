function Test-Port {
    [CmdletBinding()]
    param (
        #Specifies the ComputerName of events in the 
        #event log. Get-PowerShellLog gets only logs
        #with the specified ID.
        [string[]]$ComputerName,
        [Parameter(HelpMessage="will be ignored if the port is given in the param ComputerName.`n
        Default value is 80 port")]
        [int]$Port=80,
        [Parameter(HelpMessage="timeout in millisecond. `n 
        Increase the value if you want to test Internet resources.`n
        Default value is 100 millisecond")]
        [int]$Timeout=100
        
    )
    
    begin {
        $result = [System.Collections.ArrayList]::new()
        $ComputerNameErrorMessage="Server address must be have value"
    }
    
    process {
        if(($null -eq $ComputerName))
        {
            Write-Error -Message "$ComputerNameErrorMessage" -ErrorAction Stop
        }
        if($ComputerName.Count -eq 0)
        {
            Write-Error -Message "$ComputerNameErrorMessage" -ErrorAction Stop
        }
        
        foreach($computer in $ComputerName)
        {
            #ComputerName未做格式檢查
            $TcpClient = new-Object System.Net.Sockets.TcpClient
            $portOpened = $TcpClient.ConnectAsync($computer,$Port).Wait($Timeout)
            $null = $result.Add([PSCustomObject]@{
                    RemoteHostname       = $computer
                    RemotePort           = $Port
                    PortOpened           = $portOpened
                    TimeoutInMillisecond = $Timeout
                    SourceHostname       = $env:COMPUTERNAME
                    })
        }
    }
    end {
        return $result
    }
}
