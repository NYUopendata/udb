BeforeAll{
    . $PSScriptRoot/Trace-Server.ps1
}

Describe "Health Check"{
    Context "WebService" {
        It "given url ,when website is ok ,WebSite.Available should be return $true" -TestCases @(
            @{hostname="140.125.243.87";url="https://udb.moe.edu.tw/";serverType="WebServer"}
        ){
            $result= Trace-Server -Url $url -HostName $hostname -ServerType $serverType
            $result.ContentResult.Available | Should -Be  $true
        }
    }
}