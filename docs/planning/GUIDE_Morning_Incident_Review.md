# 「품속의 통조림」아침 시험 빌드 검토 안내

2026-12-09 검토용 Windows 개발 빌드. 정식 게임이나 정식 사건 시스템이 아니다.

## 실행

1. 이 개발 PC에 있는 [짧은 경로에서 재생성한 검토 ZIP](../../Builds/CanInPocket-2026-12-09/ShortPathReview/Downfall-ShortPathReview-Dev.zip)을 사용할 수 있다면 모든 파일을 한 폴더에 압축 해제한다. 이 새 패키지는 파일 무결성을 확인했으나 화면 실행은 아직 확인하지 않았다. `Builds/`는 Git에 포함되지 않으므로 GitHub나 다른 PC에서는 이 링크가 열리지 않는다. 그 경우 패키지를 별도 전달받거나 아래 방법으로 직접 빌드한다.
2. 압축을 푼 폴더 또는 직접 만든 빌드의 `Downfall.exe`를 실행한다. 처음 화면은 `Day 1 / Dawn`이며 공용 식량은 5다.

### 다른 PC에서 직접 빌드

코드 PR #58의 커밋 `63831abd8f7170e9a1106f28f4669fc10d3c5ad0`이 포함된 체크아웃, Unity `6000.3.28f1`, Windows Build Support 및 유효한 Unity 라이선스가 필요하다. 프로젝트 경로가 긴 시험에서 Unity 패키지 에셋 가져오기 실패를 관찰해, 아래 명령은 프로젝트를 새 짧은 임시 경로에 복사하고 빌드 로그를 확인한다. 저장소 루트의 PowerShell에서 실행한다.

```powershell
$editor = 'C:/Program Files/Unity/Hub/Editor/6000.3.28f1/Editor/Unity.exe'
$sourceProject = (Resolve-Path 'UnityProject').Path
$runRoot = 'C:/Temp/df-build-' + [guid]::NewGuid().ToString('N').Substring(0, 8)
$buildProject = Join-Path $runRoot 'Project'
New-Item -ItemType Directory -Path $buildProject -Force | Out-Null
foreach ($part in @('Assets', 'Packages', 'ProjectSettings')) {
    Copy-Item -LiteralPath (Join-Path $sourceProject $part) -Destination $buildProject -Recurse
}
$player = Join-Path $runRoot 'Player/Downfall.exe'
$log = Join-Path $runRoot 'build.log'
$unityArgs = '-batchmode -nographics -quit -projectPath "{0}" -buildTarget Win64 -executeMethod DownfallDevelopmentBuild.BuildDayOneWindows -downfallBuildOutput "{1}" -logFile "{2}"' -f $buildProject, $player, $log
$process = Start-Process -FilePath $editor -ArgumentList $unityArgs -WindowStyle Hidden -Wait -PassThru
if ($process.ExitCode -ne 0 -or !(Test-Path -LiteralPath $player)) { throw "Build failed or executable missing; inspect $log" }
$importErrors = @(Select-String -LiteralPath $log -Pattern 'Asset import failed' -SimpleMatch)
if ($importErrors.Count -ne 0) { throw "Unity reported $($importErrors.Count) asset import failure(s); inspect $log" }
Write-Output "Development build: $player"
Write-Output "Build log: $log"
```

`C:/Temp`에 쓸 수 없다면 다른 짧은 쓰기 가능 경로를 사용한다. 결과의 `Player` 폴더에 있는 실행 파일과 데이터·런타임 파일을 함께 유지한다. 출력 폴더는 빌드 전에 비어 있어야 한다. 로그 문자열 검사는 알려진 가져오기 실패를 확인하지만 모든 오류가 없다는 보증은 아니다. 이전 Day One의 빌드 진입점 설명은 [시연 보고서](REPORT_Day_One_Survival.md#windows-개발-빌드-재생성)를 참고한다.

2026-12-09에 코드 PR 작업 공간에서 위 명령을 그대로 실행해 개발 빌드가 생성되고 해당 가져오기 실패 항목이 0건임을 확인했다. 이 재현 실행의 플레이어 화면은 확인하지 않았다. Unity 설치·라이선스 및 쓰기 권한은 각 환경에서 별도로 필요하다.

다른 변경이 섞인 체크아웃의 빌드는 위에 기록한 검토 ZIP과 동일하다고 가정하지 않는다. 빌드 오류가 나거나 Unity 초기화가 끝나지 않으면 지정한 로그를 확인하고 실행 검토를 완료한 것으로 표시하지 않는다.

## 조건 없는 통조림 수동 시험

첫 화면의 `Test success (6)` 또는 `Test failure (5)`를 누르면 해당 결과를 시험한다. `Reset event test`로 수동 시험을 초기화할 수 있다. 이 버튼들은 아래 통합 아침 시험과 독립적이다. `Read Korean source text`는 시험에 복사된 원문을 표시한다.

## 아침 돌발 통합 시험

1. `Day 1 / Dawn`에서 `Open morning pool test`를 누른다.
2. `Enable unified two-timing test for next Morning (occurrence forced)`를 켜고 `Close`를 누른다.
3. `Complete phase`로 Morning에 진입한다. 시험은 발생을 강제하며 배급 전 또는 배급 후 시점 하나를 무작위 선택한다. 특정 시점을 직접 고르는 기능은 없다.
4. **배급 전이 선택된 경우:** 통조림 시험 창이 열린다. `Test success (6)` 또는 `Test failure (5)`로 결과를 본 뒤 `Finish test event`를 누른다. 이후 생존자 A를 선택하고 `Serve 1 meal`을 눌러 식사를 지급해 볼 수 있다. `Finish meal distribution`으로 배급을 마친다.
5. **배급 후가 선택된 경우:** Morning에 진입해도 즉시 사건 창이 열리지 않는다. `Finish meal distribution`을 누르거나, 배급하지 않고 `Complete phase`를 눌러 Morning 종료를 요청하면 가상 배급 후 사건 창이 열린다. `Finish test event`로 닫는다. 종료 요청에서 시작한 경우 사건을 마친 뒤 Noon으로 넘어간다. 명시적으로 배급만 완료한 경우에는 Morning에 남는다.

다른 시점을 보려면 실행을 종료하고 다시 시작해 같은 절차를 반복한다. 무작위 선택이므로 반복해도 원하는 시점이 바로 나오지 않을 수 있다.

## 결과 해석

- 사건의 통조림은 창고 재고가 아니며, 사건 결과는 식사 지급을 금지하지 않는다. 실제 식사를 지급할 때만 창고 식량이 줄어든다.
- 생존자 A는 레이첼의 시험 대역이다. 정신 판정과 멘탈 수치, 강제 발생은 임시 시험 설정이며 실제 레이첼의 정식 값이나 발생 확률이 아니다.
- 사건 결과 이력은 실행 중에만 유지된다. 실제 생존자 연결과 저장·불러오기는 구현되지 않았다.
- 통합 시험과 조건 없는 수동 시험은 서로 독립적이다. 수동 시험의 초기화가 통합 시험 이력을 초기화한다고 해석하지 않는다.
- 원문에는 실제 배급 결과와 어긋날 수 있는 서술이 있다. 창작 원본 수정은 별도 검토 대상이다.

각 패키지의 화면 검증 범위와 제한은 [시험 구현 보고](REPORT_Morning_Incident_Prototype.md)를 따른다. 이전 패키지에서 확인한 화면 결과를 새 패키지의 실행 검증으로 간주하지 않는다.
