BeforeAll{
    . $PSScriptRoot/Trace-Server.ps1

}

Describe "Health Check"{
    Context "WebService" {
        It "given url ,when website is ok ,WebSite.Available should be return $true" {
            $fakeUrl="https://udb.moe.edu.tw/"
            $fakeHostName="140.125.243.87"
            $result= Trace-Server -Url $fakeUrl -HostName $fakeHostName
            $result.WebSite.Available | Should -Be  $true
        }
    }
}