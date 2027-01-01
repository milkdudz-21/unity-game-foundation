param([string]$Unity="C:\Program Files\Unity\Hub\Editor\6000.6.8f1\Editor\Unity.exe",[switch]$Build)
$ErrorActionPreference='Stop'
Set-Location "$PSScriptRoot/.."
New-Item Results -ItemType Directory -Force | Out-Null
python Tools/check.py
if ($LASTEXITCODE) {throw "Preflight failed"}
function Invoke-FoundationEditor($name,$options) {
    $process=Start-Process $Unity -WindowStyle Hidden -Wait -PassThru -ArgumentList "-batchmode -projectPath `"$PWD`" -logFile `"$PWD/Results/$name.log`" $options"
    if ($process.ExitCode) {throw "Check Results/$name.log (exit $($process.ExitCode))"}
}
Invoke-FoundationEditor Prepare '-quit -executeMethod Foundation.Editor.Configure.Run'
foreach ($suite in 'EditMode','PlayMode') {
    $out="$PWD/Results/$suite.xml"
    Invoke-FoundationEditor $suite "-runTests -testPlatform $suite -testResults `"$out`""
    $run=([xml](Get-Content $out -Raw)).'test-run'
    if ([int]$run.passed -lt 1 -or $run.result -ne 'Passed') {throw "$suite did not pass"}
}
if ($Build) {Invoke-FoundationEditor Build '-quit -executeMethod Foundation.Editor.Configure.Build'}
