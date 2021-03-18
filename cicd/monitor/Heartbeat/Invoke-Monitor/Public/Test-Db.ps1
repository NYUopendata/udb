function Test-Db {
    [CmdletBinding()]
    param (
        [string]$DataSource,
        [string]$Account,
        [string]$Pwd,
        [string]$DataBase
    )
    
    begin {
        $SqlConn=New-Object System.Data.SqlClient.SqlConnection
        $SqlCmd = New-Object System.Data.SqlClient.SqlCommand
        $ConnectionString="Server=$DataSource;uid=$Account;pwd=$pwd;Database=$DataBase;integrated Security=False;Connection Timeout=1"
        $SqlConn.ConnectionString=$ConnectionString
        
    }
    
    process {
        $result=[PSCustomObject]@{}
        $available=$true
        [string]$connectionDate
        [string]$message
        try 
        {
            $SqlConn.open()
            $SqlCmd.Connection = $SqlConn
            $SqlCmd.CommandTimeout=1
            $SqlCmd.CommandText = 'select convert(char(19),getdate(),121) as Date'
            $reader=$SqlCmd.ExecuteReader()
            $table=New-Object System.Data.DataTable
            $table.Load($reader)
            $connectionDate=$table[0].Rows[0]["Date"]
            $message="successfully login"
        }
        catch {
            $available=$false
            $connectionDate=$(Get-date -format "yyyy-MM-dd HH:mm:ss")
            $message=$_.Exception.Message
        }
        finally{
            $SqlConn.close()
            $result | Add-Member -MemberType NoteProperty  -Name 'Target' -Value $DataBase
            $result | Add-Member -MemberType NoteProperty  -Name 'Available' -Value $available
            $result | Add-Member -MemberType NoteProperty  -Name 'Date' -Value $connectionDate
            $result | Add-Member -MemberType NoteProperty  -Name 'Message' -Value $message
        }
    }
    
    end {
        return $result
    }
}