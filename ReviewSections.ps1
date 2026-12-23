# Read the most recent complete two-question block. Leave incomplete attempts intact.
[CmdletBinding()]
param(
    [string]$File,
    [string]$Adb="$env:ProgramFiles\Unity\Hub\Editor\6000.7.1f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe"
)
$ErrorActionPreference='Stop'
if(!$File){
    $remote='/sdcard/Android/data/com.slicelab.quest.phone/files/Trials'
    $archive=Join-Path $PSScriptRoot 'Logs\Trials'
    [void][IO.Directory]::CreateDirectory($archive)
    $list=@(& $Adb -d shell ls -t $remote | Where-Object {$_ -match '^section_desk_\d{8}_\d{6}_\d{3}_[0-9a-f]{6}_\d{9}\.csv$'})
    if($LASTEXITCODE -ne 0 -or !$list.Count){throw 'No task files on device.'}
}else{$list=@($File)}
foreach($entry in $list){
    $path=$entry
    if(!$File){
        $path=Join-Path $archive ((Get-Date -Format 'yyyyMMdd_HHmmss_fff')+'_'+$entry)
        & $Adb -d pull "$remote/$entry" $path | Out-Host
        if($LASTEXITCODE -ne 0){throw 'Trial download failed.'}
    }
    $rows=@(Import-Csv -LiteralPath $path | Where-Object {$null -ne $_.config_s -and $_.app_fps -match '^[0-9.]+$'})
    $submitted=@($rows | Where-Object {$_.event -eq 'submit'})
    if($submitted.Count -ge 2 -and $submitted[-2].question -eq '1' -and $submitted[-1].question -eq '2'){
        Write-Host "Last completed pair in $path"
        $submitted[-2..-1] | Select-Object question,run,source,travel_cm,split,cut_error_mm,mark_error_mm,mark_ok,answer_ok,duration_s,lost_s,switches,config_s
        return
    }
    Write-Host "Incomplete $path ($($submitted.Count) submitted)"
}
Write-Host 'No completed pair yet.'
