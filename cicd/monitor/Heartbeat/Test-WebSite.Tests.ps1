BeforeAll{
    . $PSScriptRoot\Test-WebSite.ps1
}

Describe "Test WebSite http status code" {
    Context "correct url" {
        It "given url , it should be return true" -TestCases @(
            @{url="https://udb.moe.edu.tw/"}
        ){
            $result=Test-WebSite -Url $url
            $result.Available | Should -Be $true
        }
    }
}