BeforeAll{
    . $PSScriptRoot\..\Invoke-Monitor\Public\Send-Alarm.ps1
}

Describe "Alarm Mail" {
    Context "send mail" {
        It "given correct mail setting ,it should be return $true" -TestCases @(
            @{receiver=@("jiayang@yuntech.edu.tw")}){
                
            $sender=@{
                SmptServer="webmail.yuntech.edu.tw";
                Mail="heipuser@yuntech.edu.tw";
                Account="heipuser";
                Password="9yL#2qdi"
            }
            $content=@{
                Server=@{
                    RemoteHostname="140.125.243.87";
                    RemotePort="false"
                };
                ContentResult=@{
                    Target="https:\\udb.moe.edu.tw";
                    Available=$false;
                    Date="2010/12/31 24:00:00";
                    Message="is back UP (Http StatusCode:200 - OK)"
                }
            }
            $result=Send-Alarm -MailServer $sender -Receiver $receiver -Content $content
            $result.Sended | Should -Be $true
        }
    }
}