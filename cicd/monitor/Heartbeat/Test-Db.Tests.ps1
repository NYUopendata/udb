BeforeAll{
 .$PSScriptRoot\Test-Db.ps1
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
            $result[0] | Should -BeLike "$(Get-date -format "yyyy-MM-dd")*"
        }
    }
}