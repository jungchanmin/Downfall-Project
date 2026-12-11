# 아침 돌발·통조림 시험 인수인계

상태: 시험 구현과 DRAFT / REVIEW 문서. 정식 Event System Contract 또는 게임 밸런스 승인 아님. 기준 시점: 2026-12-09.

2026-12-09 Director는 첫 아침 사건의 기술 방향 A를 선택했다. 사건 정의·예약·후보 선택·실행·결과 이력을 구분한다. 전체 Event Contract, 실제 인물 ID, 저장 방식과 정식 수치의 승인으로 확대하지 않는다. 이후 개발 목표를 재개했다.

## 새 세션의 읽기 순서

1. 저장소의 `AGENTS.md`, `docs/governance/PROJECT_CHARTER.md`, `docs/PROJECT_INDEX.md`, `docs/CONTEXT_CURRENT.md`를 읽고 현재 브랜치와 최신 Director 지시를 확인한다. 이 인수인계는 Owner가 아니다.
2. [아침 사건 기술 명세 초안](DRAFT_Morning_Incident_Tech_Spec.md), [시험 구현 보고](REPORT_Morning_Incident_Prototype.md), [검토 안내](GUIDE_Morning_Incident_Review.md)를 읽는다. 창작 서술 충돌은 [배급 서술 검토](REVIEW_CanInPocket_Ration_Narration.md)를 확인한다.
3. 코드·테스트는 `UnityProject/Assets/Scripts/Survival` 및 `UnityProject/Assets/Tests/EditMode/Survival`을 살핀다. 조건 없는 수동 시험과 통합 시험은 별도 상태다.

## 결정과 구현 경계

- 2026-12-10 Director 결정: Dawn 정산 후 생존자별 발생 여부를 판정한다. 고요·전조·멸망의 날 발생 확률은 각각 30%·40%·50%다. 발생이면 배급 전·배급 후·아침행동 후 세 시점 중 하나를 균등 선택한다. 각 시점에서 적격 후보를 균등 무작위 선택하며 후보가 없으면 다른 시점을 다시 뽑지 않는다. 이전 두 시점 결정은 대체됐다.
- 같은 시점의 생존자는 목록 순서로 처리하며 각 차례에 후보 조건을 평가한다. 배급 완료 후에는 추가 식사를 지급하지 않는다. 배급 미완료로 Morning 종료를 요청하면 배급 완료로 간주하고 배급 후 사건을 마칠 때까지 Morning을 유지한다.
- 통조림의 정식 후보 조건은 레이첼의 전날 배급 수령이며 Day 1의 시작 전 수령 이력을 설정한다. 사건은 배급과 창고 재고에 관여하지 않는다. 독립 수동 시험은 발생 조건을 생략한다. 레거시 수치·플래그는 확정값이 아니다.
- 아침 순서는 배급 전 사건 → 식사 → 배급 후 사건 → 아침행동 결정 → 아침행동 후 사건 → 아침행동 결산 → 점심행동 결정이다. 여러 생존자가 같은 시점에 배정되면 목록 순서대로 각각 처리하며 한 시점에 한 건 제한은 없다.
- 아침행동 결정 전 Morning 종료 요청 시 아침행동 결정을 먼저 요구한다. 기존 두 시점 시연의 Noon 전환은 이 후속 결정을 구현한 것이 아니다.
- Director는 실제 아침행동 종류·효과 구현을 후속 과제로 미루고 효과 없는 시험 단계 추가를 승인했다. 별도 세 시점 시연은 가상 생존자 두 명의 발생을 강제하고, 식사·시험 행동 결정·사건·시험 결산 순서를 제공한다. 정식 행동이나 실제 Day Type 확률은 연결하지 않았다. 격리 Unity EditMode 135/135 및 기존 씬 PlayMode 1/1 통과, Windows 개발 빌드 성공. 수동 GUI는 행동 결정 전 종료 거부 → 행동 결정 → 행동 후 시험 사건 → 결산 → Noon 전환 한 경로를 확인했다. 배급 전·후 사건과 통조림 분기는 이 실행에서 확인하지 않았다.
- 후속 수동 시험에서 배급 전 통조림 실패 후 정상 식사와 배급 후 사건 종료 후 행동 결정으로 복귀를 확인했다. 당시 발견한 통조림 결과 표시 누락은 수정 후 아래 고정 시점 시험에서 실패 결과를 재확인했다.
- 세 시점 시험 화면의 시점 고정 옵션은 기본값이 무작위인 시험 도구다. 해당 버전 EditMode 135/135 및 Windows 빌드가 통과했다. 후속 화면 조작에서 배급 전 통조림 실패 결과 표시와 배급 후 가상 생존자 A→B 사건 순차 처리를 확인했다. 강제 발생·고정 시점 시험이다. 후속 실행에서 배급 전 통조림 성공 결과 표시도 확인했다. 정식 확률·저장은 이 검증에 포함되지 않는다.
- `MorningRoundPrototype.PlanRoster`는 가상 명단 전체의 발생 여부를 먼저 판정한 다음 발생자의 시점을 뽑는다. 새 화면은 이 경로에 두 가상 생존자의 강제 발생을 전달하며, 실제 Day Type별 확률 공급은 연결하지 않는다. `OrderedPass`는 호출자가 시점·생존자 목록을 전달하는 시험 도구이므로 실제 Host의 순서 보장도 별도로 필요하다.
- 정신력 0~100은 D03의 `Source = 2 + floor(정신력 / 20)`으로 환산한다. 사건별 요구치·효과는 미정이다. 두 식량 시연은 당분간 독립 상태·씬을 유지한다. 자동저장과 강제 종료 시 리롤 방지는 방향이며 강제 종료가 모든 상황에서 저장 코드를 실행할 수 있다는 보장은 아니다.
- 위 결정은 Event Contract 전체의 승인이나 실제 레이첼·저장 구현을 뜻하지 않는다. 정식 효과 값과 정식 정산·오류·저장 세부 정책은 미정이다. 이전 두 시점 시연도 별도로 남아 있으며 새 세 시점 시연 역시 강제 발생을 사용한다.

2026-12-11: 세 시점 시험 화면에 강제 발생(기본값)과 생존자별 30%·40%·50% 시험 선택을 추가했다. 정식 Day Type을 읽지 않고 임시 UI 값으로 판정하며, 적격 후보가 없는 예약은 건너뛴다. 격리 EditMode 135/135와 Windows 개발 빌드가 통과했다. 이 변경 후 실제 화면 조작은 수행하지 않았다.

Director의 이후 아침 화면 설명: 새벽 소식(내레이션·삽화와 마을 지도 정보) → 아지트 자유 상호작용 → 식사 선택 및 배급 전/후 사건 → 아침행동 수행 → 모든 행동 종료 후 사건 → 아침행동 결산. 이는 기존 생존자별 발생·시점 사전 판정을 다시 굴리라는 뜻으로 확정하지 않는다. 간이 상호작용의 세부 규칙과 정식 사건과의 관계는 미정이다. 부드러운 2D 단면도와 대화 시 큰 초상화가 유력한 화면 방향으로 검토됐고 이후 SD·캐릭터 화풍을 비교 중이다. 생성된 캐릭터·배경 시안은 임시이며 정식 캐릭터나 확정 화풍이 아니다.

세 시점 시험에는 효과 없는 새벽 소식 확인 → 아지트 둘러보기 → 식사 시작 단계가 추가됐다. 해당 두 단계에서 시험의 Morning 종료 요청은 식사 시작을 요구한다. 기존 종료 요청을 배급 완료로 간주하는 결정과의 관계는 `DIRECTOR_REVIEW_REQUIRED`이며 정식 동작으로 간주하지 않는다. 실제 월드 정보·지도·대화와 UI 검증은 미완료다.

## 검증과 다른 세션에서의 접근

- 격리 복사본 Unity EditMode 117/117 및 Windows 시험 화면의 확인 범위는 시험 보고에 기록돼 있다. 실제 생존자, 정식 이력 저장, 실제 연계 사건을 검증한 결과는 아니다.
- `Builds/`의 검토 ZIP, 빌드 로그, 과거 임시 테스트 결과는 Git에 포함되지 않는 로컬 산출물이다. 다른 PC나 GitHub에서 링크를 열 수 있다고 가정하지 않는다. ZIP과 로그 원본을 공유하려면 별도 전달 또는 공유 저장소가 필요하다. 보고서의 수치는 기록된 증거이며 로그 원본을 대체하지 않는다.
- 코드 PR은 기존 Day One 생존 시연 PR #53에 의존한다. 문서 PR은 코드 PR 위에 쌓인다. 기준 브랜치가 main에 들어가기 전 각각의 비교 기준을 확인한다. PR #53과 이미 main에 병합된 FoodTransfer 시연의 중복·관계는 검토가 필요하다.
- 두 식량 시연의 상태 중복과 Owner 경계는 [식량 시연 통합 경계 검토](REVIEW_Food_Prototype_Integration.md)에 정리했다. 이는 정식 통합 구현이나 시연 삭제 승인이 아니다.
- 이 브랜치 외 다른 세션의 최신 변경을 덮어쓰지 않는다. 특히 `docs/CONTEXT_CURRENT.md`와 로드맵은 병렬 변경 가능성이 있어 통째로 복사하지 않았다. 합치기 전 현재 main 및 각 Owner와 대조한다.

### Unity EditMode 재현 방법

Windows에서 코드 PR의 정확한 커밋 `63831abd8f7170e9a1106f28f4669fc10d3c5ad0`이 포함된 체크아웃을 준비하고, Unity `6000.3.28f1`과 유효한 라이선스를 사용한다. 저장소 루트의 PowerShell에서 아래를 실행하면 임시 폴더에 `Assets`, `Packages`, `ProjectSettings`만 복사해 전체 EditMode 테스트를 실행한다. 실제 결과 수는 이후 코드·패키지 변경에 따라 달라질 수 있다.

```powershell
$editor = 'C:/Program Files/Unity/Hub/Editor/6000.3.28f1/Editor/Unity.exe'
$sourceProject = (Resolve-Path 'UnityProject').Path
$runRoot = 'C:/Temp/df-' + [guid]::NewGuid().ToString('N').Substring(0, 8)
$testProject = Join-Path $runRoot 'Project'
New-Item -ItemType Directory -Path $testProject -Force | Out-Null
foreach ($part in @('Assets', 'Packages', 'ProjectSettings')) {
    Copy-Item -LiteralPath (Join-Path $sourceProject $part) -Destination $testProject -Recurse
}
$results = Join-Path $runRoot 'editmode.xml'
$log = Join-Path $runRoot 'editmode.log'
$unityArgs = '-batchmode -nographics -projectPath "{0}" -runTests -testPlatform EditMode -testResults "{1}" -logFile "{2}"' -f $testProject, $results, $log
$process = Start-Process -FilePath $editor -ArgumentList $unityArgs -WindowStyle Hidden -Wait -PassThru
if ($process.ExitCode -ne 0 -or !(Test-Path -LiteralPath $results)) { throw "Unity test failed or produced no results; inspect $log" }
[xml]$testResults = Get-Content -LiteralPath $results -Raw
$run = $testResults.'test-run'
if ($null -eq $run -or [int]$run.total -le 0 -or $run.result -ne 'Passed' -or [int]$run.failed -ne 0) { throw "Tests did not pass; inspect $results and $log" }
$importErrors = @(Select-String -LiteralPath $log -Pattern 'Asset import failed' -SimpleMatch)
if ($importErrors.Count -ne 0) { throw "Unity reported $($importErrors.Count) asset import failure(s); inspect $log" }
Write-Output "Result: $($run.result); total: $($run.total); passed: $($run.passed); skipped: $($run.skipped)"
Write-Output "Evidence: $runRoot"
```

Unity 초기 가져오기나 라이선스 접근에 실패하면 로그를 남기고 미실행·실패로 보고한다. 테스트 수가 0이거나 결과 XML이 없으면 통과로 간주하지 않는다. 짧은 경로 예시 `C:/Temp`에 쓰기 권한이 없으면 사용 가능한 다른 짧은 경로로 바꾼다. 결과는 임시 폴더에 남으므로 필요하면 별도 보관한다. 로그에서 `Asset import failed`를 찾는 검사는 알려진 오류의 재발을 확인하며 모든 종류의 오류가 없음을 보장하지 않는다. 이 명령은 PlayMode, Windows 플레이어 화면 또는 저장 복원을 검증하지 않는다.

2026-12-09 이전 버전의 코드 블록을 실행해 117개 통과를 확인했으나, 후속 확인에서 그 실행의 로그에 Unity 패키지 에셋 가져오기 실패 4건이 있었다. 이후 위 수정된 코드 블록을 코드 PR 작업 공간에서 그대로 실행해 117/117 통과 및 해당 로그 항목 0건을 확인했다. 같은 문자열 검색으로 기존 실패 로그의 4건도 감지되는 것을 별도로 확인했다. 결과 XML과 로그는 당시 PC의 임시 폴더에 있으며 Git에는 포함되지 않는다.

후속 코드 PR #60의 PlayMode 테스트를 재현하려면 해당 PR 코드가 포함된 체크아웃에서 같은 절차를 사용하되 명령의 `-testPlatform EditMode`를 `-testPlatform PlayMode`로 바꾸고 결과·로그 파일명을 구분한다. 이 테스트는 **에디터 PlayMode 전용**이며 시연 씬 초기화와 Host 직접 호출을 검사한다. 테스트 개수가 0이면 성공 종료 코드가 나와도 검증 실패다. 이 변경 안내를 적용한 코드 블록 전체는 별도로 실행하지 않았으며, 실행된 PlayMode 명령과 결과는 [시험 보고](REPORT_Morning_Incident_Prototype.md)에 기록했다.

## 우선 검토 및 후속 작업

1. Event Domain은 Index에서 미검토 상태다. 새 세션은 위에서 승인한 첫 아침 사건 기술 방향을 다시 미결정으로 돌리지 말고, DRAFT의 상세 경계와 여전히 필요한 Event Contract 및 Director의 후속 결정을 확인한다.
2. `MorningTransitionPrototype`은 시험 조정 경로다. 실제 필수 정산·다른 전환 경로의 우회 방지·실패 복구를 보장하지 않는다.
3. 실제 생존자 식별 및 순서, 배급 이력, 저장·복구 소유권을 확인한 뒤 정식 세로 기능을 설계한다. 임시 시험을 정식 시스템으로 간주하지 않는다.
4. 창작 원문의 성공·실패 배급 서술과 구현의 불일치를 창작 담당이 검토한다. 창작 원본과 ID를 임의 수정하지 않는다. 별도 ID 조사에서 `EVT_B005`의 두 ID가 불일치했다.
5. 별도 Check 경계에서 매우 큰 정수 입력 시 덧셈 넘침과 확률 표시가 어긋나는 재현이 있었다. 현재 통조림 임시값의 장애는 아니며 Check Owner 검토 대상으로 남긴다.
