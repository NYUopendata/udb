BeforeAll{
    . $PSScriptRoot\..\Invoke-Monitor\Public\Test-WebSite.ps1
}

Describe "Test WebSite http status code" {
    Context "correct url" {
        It "given url , it should be return true" -TestCases @(
            @{url="https://udb.moe.edu.tw/"}
        ){
            $result=Test-WebSite -Url $url
            $result.Available | Should -Be $true
        }

        It "given url , message should be return 200 http statusCode" -TestCases @(
            @{url="https://udb.moe.edu.tw/"}
        ){
            $result=Test-WebSite -Url $url
            $result.Message | Should -BeLike "is UP (Http StatusCode:200 - OK)"
        }
    }
}