BeforeAll{
    . $PSScriptRoot\..\Invoke-Monitor\Public\Test-Port.ps1
}

Describe "Sockets.TcpClient" {
    Context "Parameter Values,Validations and Errors" {
        It "given null Server Address, it should be return Error" {
            {Test-Port} | Should -Throw "Server address must be have value"
        }

        It "given empty value, it should be return Error" {
            {Test-Port -ComputerName @()} | Should -Throw "Server address must be have value"
        }
    }

    Context "Server Address Default Test" {
        It "given server address ,it should be return test result" -TestCases @(
            @{address='140.125.243.87';port=80}
        ){
            $Result= Test-Port -ComputerName $address -Port $port
            $Result |Should -Not -BeNullOrEmpty 
        }

        It "given server address ,RemoteHostname should be equal address parameter" -TestCases @(
            @{address='140.125.243.87';port=80}
        ){
            $Result= Test-Port -ComputerName $address -Port $port
            $Result.RemoteHostname |Should -Be $address
        }

        It "given server address and not assign port,Port should be equal 80" -TestCases @(
            @{address='140.125.243.87'}
        ){
            $Result= Test-Port -ComputerName $address 
            $Result.RemotePort |Should -Be 80
        }

        It "given server address and not assign Timeout,Timeout should be equal 100" -TestCases @(
            @{address='140.125.243.87'}
        ){
            $Result= Test-Port -ComputerName $address 
            $Result.TimeoutInMillisecond |Should -Be 100
        }
        
    }

    Context "Assign Port" -Tag "Port Test"{
        It "given server address and port,RemotePort should be equal Assign value" -TestCases @(
            @{address='140.125.243.87';port=443}
        ){
            $Result= Test-Port -ComputerName $address -Port $port
            $Result.RemotePort |Should -Be $port
        }

        It "given Available server address and port,RemotePort should be equal $true" -TestCases @(
            @{address='140.125.243.81';port=443}
        ){
            $Result= Test-Port -ComputerName $address -Port $port
            $Result.RemotePort |Should -Be $true
        }
    }

    Context "Assign Timeout" {
        It "given server address and timeout,TimeoutInMillisecond should be equal Assign value" -TestCases @(
            @{address='140.125.243.87';timeout=900}
        ){
            $Result= Test-Port -ComputerName $address -Timeout $timeout
            $Result.TimeoutInMillisecond |Should -Be $timeout
        }
    }
    Context "Server Address List" {
        It "given server address list, it should be return test result list" -TestCases @(
            @{address=@("140.125.243.105","140.125.243.87","140.125.243.82","140.125.243.81","140.125.243.88");port=443}
        ){
            $Result= Test-Port -ComputerName $address -Port $port
            $Result.Count |Should -Be $address.Count
        }
    }
}