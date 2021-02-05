BeforeAll{
    . $PSScriptRoot\..\Invoke-Monitor\Public\Write-Log.ps1
}

Describe "write log to file" {
    Context "normal case" {
        It "given log file path , it should be write to file" -TestCases @(
            @{message="Hi,The monitor Event timestamp:"}
        ){
            Write-Log -Message $message -LogFile "h:\log.txt" 
        }
    }
}