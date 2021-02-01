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
        $ConnectionString="Server=$DataSource;uid=$Account;pwd=$pwd;Database=$DataBase;integrated Security=False;"
        $SqlConn.ConnectionString=$ConnectionString
        
    }
    
    process {
        $SqlConn.open()
        $SqlCmd.connection = $SqlConn
        $SqlCmd.commandtext = 'select convert(char(19),getdate(),121) as Date'
        $reader=$SqlCmd.ExecuteReader()
        $table=New-Object System.Data.DataTable
        $table.Load($reader)
    }
    
    end {
        $SqlConn.close()
        return $table
    }
}