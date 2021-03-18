BeforeAll{
 .$PSScriptRoot\..\Invoke-Monitor\Public\Test-Db.ps1
}

Describe "Test Db Health" {
    Context "get-date" {
        It "given db connection info ,it should not be null" -TestCases @(
            @{server="140.125.243.88";account="sa";pwd="qwer%TGB";database="IP_109_PRODUCTION"}
        ){
            $result =Test-Db -DataSource $server -Account $account -pwd $pwd -DataBase $database
            $result | Should -Not -BeNullOrEmpty
        }

        It "given db connection info ,it should be return current date" -TestCases @(
            @{server="140.125.243.88";account="sa";pwd="qwer%TGB";database="IP_109_PRODUCTION"}
        ){
            $result =Test-Db -DataSource $server -Account $account -pwd $pwd -DataBase $database
            $result.Date | Should -BeLike "$(Get-date -format "yyyy-MM-dd")*"
        }
    }

    Context "error connection" {
        It "given wrong db connection info ,it should be return false" -TestCases @(
            @{server="140.125.243.88";account="sa";pwd="1235456";database="IP_109_PRODUCTION"}
        ){
            $result =Test-Db -DataSource $server -Account $account -pwd $pwd -DataBase $database
            $result.Available | Should -Be $false
        }

        It "given wrong db connection info ,error message should be return exception message" -TestCases @(
            @{server="140.125.243.88";account="sa";pwd="1235456";database="IP_109_PRODUCTION"}
        ){
            $result =Test-Db -DataSource $server -Account $account -pwd $pwd -DataBase $database
            $result.Message | Should -Not -BeNullOrEmpty
        }
    }
}