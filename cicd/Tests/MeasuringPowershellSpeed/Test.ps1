foreach ($i in 1..1000) {
    Get-ChildItem
}

new-item .\test.txt
Measure-Command{Get-FileHash .\test.txt}
Measure-Command{Get-FileHash .\test.txt}
Measure-Command{Get-FileHash .\test.txt}
Measure-Command{
1..10000 | ForEach-Object {
	if ($Last) { $Last * $_ } 
	$Last = $_
}
}

Measure-Command{
foreach ($Num in 1..10000) { 
	if ($Last) { $Last * $Num } 
	$Last = $Num
}
}

Array vs ArrayList
Measure-Command{
$Array = @()
foreach ($Num in 1..10000) {
	if ($Last) { $Array += $Last * $Num } 
	$Last = $Num
}}

Measure-Command{
$ArrayList = New-Object System.Collections.ArrayList
foreach ($Num in 1..10000) { 
	if ($Last) { $ArrayList.Add($Last * $Num) }
	$Last = $Num
}}

$Runspace = [runspacefactory]::CreateRunspace()
$PowerShell = [pwsh]::Create()
$PowerShell.Runspace = $Runspace
$Runspace.Open()
$PowerShell.AddScript({Start-Sleep 5})
$PowerShell.BeginInvoke()