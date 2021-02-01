BeforeAll{
    . $PSScriptRoot\Invoke-Monitor.ps1
    $path=$PSScriptRoot+ "\setting.json"
}
Describe "monitor server status" {
    Context "validate config" {
        It "given config path ,Server list should not be null" {
            
            {Invoke-Monitor -ConfigPath ""} | Should -Throw "config file doesn't exist"
        }
    }
}