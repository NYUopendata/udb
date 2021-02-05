BeforeAll{
    . $PSScriptRoot\..\Invoke-Monitor\Public\Invoke-Monitor.ps1
}
Describe "monitor server status" {
    Context "validate config path" {
        It "given config path ,it should not be null" {
            { Invoke-Monitor -ConfigPath $null} | Should -Throw "Config file path can't not be null or empty"
        }

        It "given config path ,it should not be empty string" {
            { Invoke-Monitor -ConfigPath ""} | Should -Throw "Config file path can't not be null or empty"
        }

        It "given config path, it should be exist" {
            { Invoke-Monitor -ConfigPath "123"} | Should -Throw "Config file doesn't not exist"
        }
    }

    Context "Validate config structure" {
        It "given setting json file ,when content is null,it should be throw exception" -TestCases @(
            @{fakeConfig=$PSScriptRoot +"\TestData\setting.null.test.json"}
        ){
            {Invoke-Monitor -ConfigPath $fakeConfig} | Should -Throw "Config file content can't be null"
        }

        It "given setting json file, it should be have MailServer data" -TestCases @(
            @{testConfig=$PSScriptRoot +"\TestData\setting.MailServer.test.json"}
        ){
            {Invoke-Monitor -ConfigPath $testConfig} | Should -Throw "Config file doesn't not Contain MailServer data"
        }

        It "given setting json file, it should be have NotificationEmail data" -TestCases @(
            @{testConfig=$PSScriptRoot +"\TestData\setting.NotificationEmail.test.json"}
        ){
            {Invoke-Monitor -ConfigPath $testConfig} | Should -Throw "Config file doesn't not Contain NotificationEmail data"
        }

        It "given setting json file, it should be have Server data" -TestCases @(
            @{testConfig=$PSScriptRoot +"\TestData\setting.Server.test.json"}
        ){
            {Invoke-Monitor -ConfigPath $testConfig} | Should -Throw "Config file doesn't not Contain Server data"
        }
    }

    Context "begin monitor" -Tag "Acceptance"{
        It "get monitor result, it should be return result list" -TestCases @(
            @{testConfig=$PSScriptRoot +"\..\setting.json"}
        ){
            $config = get-content ($PSScriptRoot +"\..\setting.json") | ConvertFrom-Json
            $results=Invoke-Monitor -ConfigPath $testConfig
            $results.Count | should -Be $config.Server.Count
        }

        It "get monitor result, it should be return result list" -TestCases @(
            @{testConfig=$PSScriptRoot +"\..\setting.json"}
        ){
            $results=Invoke-Monitor -ConfigPath $testConfig
            $results.Count | should -Be 5
        }
    }
}