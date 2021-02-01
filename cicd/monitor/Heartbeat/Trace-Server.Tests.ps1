BeforeAll{
    . $PSScriptRoot/Trace-Server.ps1
}

Describe "Health Check"{
    Context "WebService" {
        It "given url ,when website is ok ,WebSite.Available should be return $true" -TestCases @(
            @{hostname="140.125.243.87";config=@{Url="https://udb.moe.edu.tw/"};serverType="WebServer"}
        ){
            $result= Trace-Server -HostName $hostname -ServerType $serverType -Arguments $config
            $result.ContentResult.Available | Should -Be  $true
        }
    }

    Context "Db Server" {
        It "given db server address , it should return $true" -TestCases @(
            @{hostname="140.125.243.88";port=1433;config=@{uid="sa";pwd="qwer%TGB";database="IP_109_PRODUCTION"};serverType="DbServer"}
        ){
            $result= Trace-Server -HostName $hostname -ServerType $serverType -Port $port -Arguments $config
            $result.Server.PortOpened | Should -Be  $true
        }
    }
}