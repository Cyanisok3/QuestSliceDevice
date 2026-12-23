[CmdletBinding()]
param(
    [string]$Adb = 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe',
    [switch]$LaunchOnly
)

$ErrorActionPreference = 'Stop'
$package = 'com.slicelab.quest.phone'
$apk = Join-Path $PSScriptRoot '..\..\Builds\SliceLabQuest-SceneScan.apk'
$devices = & $Adb devices -l
if ($LASTEXITCODE -ne 0) { throw 'Could not query ADB.' }
$targets = @($devices | Where-Object { $_ -match '^\S+\s+device\s+.*\bmodel:Quest_3\b' })
if ($targets.Count -ne 1) { throw 'Connect exactly one Quest 3 and accept its USB debugging prompt.' }
$serial = ($targets[0] -split '\s+')[0]
if (!$LaunchOnly) {
    $apk = (Resolve-Path -LiteralPath $apk).Path
    $expected = '3840D0D05EB06EEE9D8D90CE4FB68C895B1CA7151A136AD4D3332F706D190255'
    if ((Get-FileHash -LiteralPath $apk -Algorithm SHA256).Hash -ne $expected) {
        throw 'APK changed since verification. Use the verified SceneScan build.'
    }
    & $Adb -s $serial install -r $apk
    if ($LASTEXITCODE -ne 0) { throw 'Update failed. Existing app was not uninstalled.' }
}
& $Adb -s $serial shell am start -W -S -n "$package/com.unity3d.player.UnityPlayerGameActivity" --es scene_scan '0=phone'
if ($LASTEXITCODE -ne 0) { throw 'Could not start Scene Scan.' }
Start-Sleep -Seconds 5
$player = (& $Adb -s $serial shell pidof $package)
if (!$player) { throw 'No running SliceLab process. Check the headset.' }
& $Adb -s $serial logcat -d "--pid=$($player.Trim())" -s Unity | Select-String '\[SceneScan\]|Exception|FATAL'
