function Send-Alarm {
    [CmdletBinding()]
    param (
        [PSCustomObject]$MailServer,
        [string[]]$Receiver,
        [PSCustomObject]$Content
    )
    
    begin {
        $account=$MailServer.Account
        $password=$MailServer.Password
        [string]$mail=$MailServer.Mail
        $SmptServer=$MailServer.SmptServer
        $result=[PSCustomObject]@{}
    }
    
    process {
        try {
            $account="heipuser"
            $password="9yL#2qdi";
            $sp=$password |ConvertTo-SecureString -asplaintext -force
            $Credential= New-Object System.Management.Automation.PSCredential -ArgumentList $account,$sp
            Send-MailMessage -From $mail `
            -To $Receiver `
            -Subject "$($Content.Server.RemoteHostname) Response Status Error, Please Checkout immediately" `
            -Body  "Hi,The monitor $($Content.ContentResult.Target) $($Content.ContentResult.Message) `n Event timestamp: $($Content.ContentResult.Date)" `
            -SmtpServer $SmptServer `
            -BodyAsHtml `
            -Credential $Credential
            $sendDate=$(Get-date -format "yyyy-MM-dd HH:mm:ss")
            $result | Add-Member -MemberType NoteProperty  -Name 'Sended' -Value $true
            $result | Add-Member -MemberType NoteProperty  -Name 'Message' -Value 'Success'
            $result | Add-Member -MemberType NoteProperty  -Name 'Date' -Value $sendDate
        }
        catch {
            $result | Add-Member -MemberType NoteProperty  -Name 'Sended' -Value $false
            $result | Add-Member -MemberType NoteProperty  -Name 'Message' -Value $_.Exception.Message
            $result | Add-Member -MemberType NoteProperty  -Name 'Date' -Value $sendDate
        }
         
    }
    
    end {
        return $result
    }
}