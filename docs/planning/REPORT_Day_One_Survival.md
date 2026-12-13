# Day One Survival Prototype

2026-12-06 · Unity `6000.3.28f1` · 기준선 `acee7808bc677c57089f6cfe39063d095857828a`

## Work Completed

- 별도 씬에서 임시 생존자 두 명을 선택해 Morning 수동 식사 및 외출 보급, Noon 외출·개인 식량 획득, Evening 명시적 복귀와 공용 창고 반환을 시연한다.
- 기존 DayCycle의 `DayStarted`를 사용한다. Day 1 초기에는 허기 감소가 없고, 이후 Dawn에는 부재자를 포함해 허기가 1 감소한다. 식사와 외출 보급은 별도 동작이다.
- 로컬 실행 파일은 `Builds/DayOne-acee780/DayOnePlayer/Downfall-DayOne.exe`에 있다. 같은 진입 씬으로 새 빌드를 만들 때 아래 명령을 사용한다.

## Windows 개발 빌드 재생성

Unity 6000.3.28f1의 Windows Build Support가 설치된 환경에서 아래 PowerShell을 저장소 루트에서 실행한다. 명령은 시연 씬 하나를 Windows x64 Development Build로 지정한다. 출력 폴더는 비어 있거나 새 폴더여야 하며, 빌드 로그는 출력 폴더 밖에 둔다.

```powershell
$unityEditor = 'C:/Program Files/Unity/Hub/Editor/6000.3.28f1/Editor/Unity.exe'
$unityProject = (Resolve-Path UnityProject).Path
$buildRoot = New-Item -ItemType Directory -Path Builds -Force
$playerPath = Join-Path (Join-Path $buildRoot.FullName 'DayOne-Local') 'Downfall-DayOne.exe'
$buildLog = Join-Path $buildRoot.FullName 'DayOne-Local.log'
$editorArgs = '-batchmode -nographics -quit -projectPath "{0}" -buildTarget Win64 -executeMethod DownfallDevelopmentBuild.BuildDayOneWindows -downfallBuildOutput "{1}" -logFile "{2}"' -f $unityProject, $playerPath, $buildLog
$editorProcess = Start-Process -FilePath $unityEditor -ArgumentList $editorArgs -WindowStyle Hidden -Wait -PassThru
if ($editorProcess.ExitCode -ne 0) { throw "Day One build failed. See $buildLog" }
```

실행할 때는 `Downfall-DayOne.exe`와 같은 폴더의 데이터 및 런타임 파일을 함께 둔다.

## 내부 테스트 패키지

2026-12-06 Windows x64 내부 테스트 ZIP은 `Builds/DayOne-2026-12-06/InternalQA/Downfall-DayOne-2026-12-06-Windows-x64-Dev.zip`에 있다. 압축 파일 옆에 SHA-256 확인 파일이 있으며 압축 안에는 플레이 순서와 빌드 소스의 SHA-256 목록이 있다.

새 폴더에 압축을 푼 뒤 301개 파일의 SHA-256을 패키징 전 파일과 대조했다. 압축을 푼 위치에서 실행 파일을 시작해 Day 1 Dawn과 초기 공용 식량 5개를 로그로 확인했다. 검증 환경은 현재 Windows 개발 PC 한 대다.

## Files Changed

- Unity의 `Assets/Scenes/DayOneSurvivalPrototype.unity`, `Assets/Scripts/Survival`, `Assets/Tests/EditMode/Survival`과 각 에셋의 메타데이터를 추가했다.
- `Assets/Editor/DownfallDevelopmentBuild.cs`에 Day One Windows 빌드 진입점을 추가했다.
- 구현 로드맵과 현재 상태의 생존 인계를 갱신했다.

## Tests

- 기준선의 격리 복사본에서 EditMode **37/37** 통과. Windows 개발 빌드에서 Day 1 Dawn, Morning, Noon, Evening, Night, Day 2 Dawn 순서와 화면 전환 로그를 확인했다.
- 생존 구현을 포함한 격리 복사본에서 EditMode **44/44** 통과. Check 29개, DayCycle 8개, 생존·씬 연결 7개다. 수량과 허기 보존, 음수 허기의 추가 식사, 허기 상하한, 부재자의 Dawn 감소, 중복 복귀 및 Day 25 종료를 검증했다.
- Windows 개발 빌드의 공용/개인 B 식량을 `5/0 → 4/0 → 2/2 → 2/2(보급 거절) → 2/3 → 5/0`으로 확인했다. 복귀 재요청 후에도 `5/0`을 유지했고 Day 2 Dawn에 허기 갱신 알림을 확인했다. 내부 허기 수치는 EditMode에서 검증했다.
- 로컬 증거는 `Builds/DayOne-acee780`의 `baseline-results.xml`, `baseline-development-build.log`, `baseline-player.log`, `dayone-results.xml`, `dayone-build.log`, `dayone-player.log`에 있다.
- 명령행 빌드는 기본 빌드 씬이 `SampleScene`인 격리 복사본에서 실행했다. 생성된 실행 파일이 Day 1 Dawn에 진입했고 `EditorBuildSettings.asset`의 SHA-256은 동일했다. 같은 출력 경로로 다시 실행하면 종료 코드 1로 실패했고 기존 실행 파일의 SHA-256은 동일했다.

## Specification Deviations

None.

시연 초기값은 공용 식량 5개와 A/B의 초기 허기 2/0이다. 허기 10에서의 지급은 Owner의 미정 사항이라 시연에서는 수량을 차감하기 전에 요청을 거절한다. 허기 내부 수치는 화면에 표시하지 않는다.

## Issues Discovered

- 첫 Windows 개발 빌드에서 잘못된 View 메타데이터 GUID로 화면이 열리지 않았다. GUID와 씬 참조를 정정하고, 씬에서 View와 DayCycleHost의 연결을 확인하는 회귀 테스트를 추가했다. 재빌드와 실행 검수를 통과했다.
- 기준선과 생존 실행 파일 모두 종료 시 ComputeBuffer 및 D3D12 리소스 해제 메시지를 남겼다. 같은 Day One Windows 실행 파일을 이 개발 PC에서 Direct3D 12와 11로 각각 열어 Day 1 Dawn 진입 후 창을 닫았다. 두 경우 모두 종료 로그에 ComputeBuffer 메시지가 남았고, `Unreleased non-evictable resource` 메시지는 Direct3D 12 로그에만 남았다. 그래픽 API 전환으로 ComputeBuffer 경고는 해소되지 않았으며, 버퍼 소유자와 원인은 미확인이다.

## Documentation Impact

[구현 로드맵](IMPLEMENTATION_ROADMAP.md)에 대표 플레이와 25일 캠페인 알파의 통과 기준을 추가했다. [현재 상태](../CONTEXT_CURRENT.md)에 검증 결과와 다음 검토 항목을 반영했다.

## Follow-up

Director가 「품속의 통조림」을 선제 검토 사건으로 지정했고 발생 조건 없는 테스트와 정신력 판정 분기를 지시했다. 테스트 범위와 정식 이벤트 풀 후보 조건은 [구현 로드맵](IMPLEMENTATION_ROADMAP.md)의 사건 검토를 따른다. 후속 2026-12-07 Director 결정에 따라 성공·실패 모두 당일 식사 배급을 제한하지 않는다.
