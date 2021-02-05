function Write-Log {
    [CmdletBinding()]
    param (
        [Parameter(Mandatory=$False)]
        [ValidateSet("INFO","WARN","ERROR","FATAL","DEBUG")]
        [String]
        $Level = "INFO",
        [Parameter(Mandatory=$True)]
        [string]
        $Message,
        [Parameter(Mandatory=$False)]
        [string]
        $LogFile
    )
    
    begin {
        $Stamp = (Get-Date).toString("yyyy/MM/dd HH:mm:ss")
        $Line = "Level:[$Level],Time:$Stamp,Message:$Message"
        $writeToFile=(Test-Path -Path $LogFile)
    }
    
    process {
        If($writeToFile) {
            Add-Content -Path $LogFile -Value $Line -Force
        }
        Else {
            Write-Output $Line
        }
    }
    
    end {
        
    }
}