BeforeAll{
     . $PSScriptRoot\Read-Config.ps1
     $path=$PSScriptRoot+ "\setting.json"
}

Describe "Read setting.josn" {
    Context "get content" {
        It "given json file path,it should not be return null" {
            $jsonObject =Read-Config -Path $path
            $jsonObject | Should -Not -BeNullOrEmpty
        }

        It "get url ,it should be return Value" {
            $jsonObject =Read-Config -Path $path
            $jsonObject.Server | Should -Not -BeNullOrEmpty
        }
    }

    Context "Mail Server content" {
        It "given json file, it should return value" {
            $jsonObject =Read-Config -Path $path
            $jsonObject.MailServer | Should -Not -BeNullOrEmpty
        }
    }
}