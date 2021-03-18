BeforeAll{
    . $PSScriptRoot\..\Invoke-Monitor\Public\Trace-Server.ps1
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

    Context "Unavailable Server" -Tag "UnavailableServerTest"{
        It "given Unavailable Server address , it should return $false" -TestCases @(
            @{hostname="140.125.243.105";serverType="Normal";config=@{uid="";pwd=""}}
        ){
            $result= Trace-Server -HostName $hostname -ServerType $serverType -Arguments $config
            $result.Server.PortOpened | Should -Be $false
        }

        It "given Unavailable Server address , contentResult should not be null" -TestCases @(
            @{hostname="140.125.243.105";serverType="Normal";config=@{uid="";pwd=""}}
        ){
            $result= Trace-Server -HostName $hostname -ServerType $serverType -Arguments $config
            $result.contentResult | Should -Not -BeNullOrEmpty
        }

        It "given Unavailable Server address , contentResult.Target should be equal hostname" -TestCases @(
            @{hostname="140.125.243.105";serverType="Normal";config=@{uid="";pwd=""}}
        ){
            $result= Trace-Server -HostName $hostname -ServerType $serverType -Arguments $config
            $result.contentResult.Target | Should -be $hostname
        }

        It "given Unavailable Server address , contentResult.Available should be equal $false" -TestCases @(
            @{hostname="140.125.243.105";serverType="Normal";config=@{uid="";pwd=""}}
        ){
            $result= Trace-Server -HostName $hostname -ServerType $serverType -Arguments $config
            $result.contentResult.Available | Should -be $false
        }

        It "given Unavailable Server address , contentResult.Message should be like Port:80 Test Failure" -TestCases @(
            @{hostname="140.125.243.105";serverType="Normal";config=@{uid="";pwd=""}}
        ){
            $result= Trace-Server -HostName $hostname -ServerType $serverType -Arguments $config
            $result.contentResult.Message | Should -be "Port:80 Test Failure"
        }
    }
}