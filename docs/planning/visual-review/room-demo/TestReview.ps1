# PowerShell 7. Run only the automated player. Each run has independent log files.
param([Parameter(Mandatory)][string]$Builds, [ValidateRange(10,600)][int]$TimeoutSeconds=90)
$ErrorActionPreference='Stop'
$root=(Resolve-Path -LiteralPath $Builds).Path
$dir=Join-Path $root AutomatedTest
$exe=Join-Path $dir Downfall.exe
$assembly=[Text.Encoding]::ASCII.GetString([IO.File]::ReadAllBytes("$dir/Downfall_Data/Managed/Downfall.Survival.dll"))
if (!$assembly.Contains('RunCampaign') -or !$assembly.Contains('RunPointer')) { throw 'Expected current automated player' }
$logs=New-Item -ItemType Directory -Path (Join-Path $root ("Review-" + (Get-Date -Format yyyyMMdd-HHmmss-fff)))
Write-Output $logs.FullName
$cases=@(
    @{Name='failure'; Flags=''; Expect='SMOKE PASS timing=1 successCase=False food=3'; History='지급.+B  지급'}
    @{Name='success'; Flags='-successCase'; Expect='SMOKE PASS timing=1 successCase=True food=3'; History='지급.+B  지급'}
    @{Name='no-meal'; Flags='-postMeals'; Expect='SMOKE PASS timing=2 successCase=False food=5'; History='미지급.+B  미지급'}
    @{Name='post-action'; Flags='-postAction'; Expect='SMOKE PASS timing=3 successCase=False food=3'; History='지급.+B  지급'}
    @{Name='only-a'; Flags='-postAction -onlyA'; Expect='SMOKE PASS timing=3 successCase=False food=4'; History='지급.+B  미지급'}
    @{Name='campaign'; Flags='-campaign'; Expect='CAMPAIGN PASS days=25 endings=1 incidents=50'}
)
foreach ($height in 540,720,450) {
    $cases+=@{Name="pointer-$height"; Height=$height; Flags='-pointer'; Expect="POINTER PASS 960x$height bottom="}
}
foreach ($case in $cases) {
    if (Get-Process Downfall -ErrorAction SilentlyContinue | Where-Object Path -eq $exe) { throw "Close the previous automated player before running $($case.Name)" }
    $log=Join-Path $logs.FullName ($case.Name+'.log')
    $height=$case.Height ?? 540
    $options="-screen-fullscreen 0 -screen-width 960 -screen-height $height -logFile `"$log`" " + $case.Flags
    $before=@{}
    foreach ($file in Get-ChildItem -LiteralPath $dir -Filter *.png -File) {
        $before[$file.Name]=$file.LastWriteTimeUtc.Ticks
    }
    $player=Start-Process -FilePath $exe -ArgumentList $options -PassThru
    if (!$player.WaitForExit($TimeoutSeconds*1000)) { throw "Still running PID $($player.Id). Inspect $log before retrying." }
    $output=Get-Content -LiteralPath $log -Raw
    if ($player.ExitCode -ne 0 -or !$output.Contains($case.Expect) -or
        !$output.Contains('OCCURRENCE PASS 400 cases') -or
        $output -match 'Exception:|SMOKE FAIL|POINTER FAIL|Assertion failed' -or
        ($case.History -and $output -notmatch ('DAY 2 전날 배급    A  '+$case.History))) {
        throw "Review failed. Inspect $log"
    }
    $images=New-Item -ItemType Directory -Path (Join-Path $logs.FullName $case.Name)
    foreach ($file in Get-ChildItem -LiteralPath $dir -Filter *.png -File) {
        if ($before[$file.Name] -eq $file.LastWriteTimeUtc.Ticks) { continue }
        Copy-Item -LiteralPath $file.FullName -Destination $images.FullName
    }
    $required=if ($case.Height) { 'omen','village','lounge','portrait','reply','portrait-scarf','reply-scarf','portrait-fire','reply-fire','kitchen',"bottom-960x$height",'away' }
        elseif ($case.Name -eq 'campaign') { 'campaign-end' }
        else {
            'dawn','briefing','room','action','settlement','summary','noon','evening','night'
            if ($case.Name -in 'success','failure') { 'intro','result' }
        }
    foreach ($name in $required) {
        $path=Join-Path $images.FullName "$name.png"
        if (!(Test-Path -LiteralPath $path)) { throw "Missing fresh capture $path" }
        $image=[System.Drawing.Image]::FromFile($path)
        try {
            if ($image.Width -ne 960 -or $image.Height -ne $height) { throw "Wrong size $path" }
        } finally { $image.Dispose() }
    }
    Write-Output "PASS $($case.Name)"
}
