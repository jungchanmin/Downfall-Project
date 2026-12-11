---
id: REPORT_Morning_Incident_Prototype
title: Morning Incident Prototype Implementation Report
type: planning
authority: CURRENT_CANDIDATE
status: REVIEW
version: 0.1.0
last_updated: 2026-12-08
summary: 아침 돌발과 품속의 통조림 시험 구현의 검증 결과와 정식 구현까지의 차이.
---

# 아침 돌발 및 통조림 사건 시험 구현 보고

이 보고서는 현재 작업 트리의 시험 구현을 설명한다. 게임 규칙이나 정식 Event Contract를 승인하지 않는다. 확정된 Director 결정은 최신 지시와 관련 Owner를 따르며, [Event Contract 경계 검토](REVIEW_Event_Contract_Boundaries.md)는 여전히 REVIEW다.

## Work Completed

- 「품속의 통조림」은 발생 조건 없이 수동으로 성공·실패를 시험할 수 있다. 정신 판정의 수치는 임시이며 이상 통조림은 실제 창고 재고를 소비하지 않는다. 시험 결과는 배급을 금지하지 않는다. 성공·실패 원문에는 실제 배급 결과와 어긋날 수 있는 서술이 있어 수정 검토 안내를 표시한다.
- 별도 아침 후보 시연은 가상 생존자 A의 전날 식사 수령 여부와 시험용 사건 완료 이력을 조회한다. Day 1 시작 전 수령을 주입하고, 이후 전날 이력은 시연 식사 기록에서 갱신한다. 발생을 강제하고 임시 시점 하나를 사용한다.
- 시연 배급은 완료 후 식사 추가 지급을 막고 다음 날 초기화한다. Morning 종료 요청도 배급 완료로 처리한다. 별도의 가상 배급 후 사건 시험은 사건을 읽는 동안 Morning을 유지하며, 종료 요청에서 시작한 경우 사건 완료 뒤 Noon으로 이동한다. 명시적 배급 완료에서 시작한 경우에는 사건 완료 후 Morning에 남는다.
- 독립 시험 구성요소와 자동 테스트는 시점 선택, 후보 필터링, 빈 풀, 생존자별 제한과 배급 완료 경계를 각각 다룬다. 이는 정식 사건 시스템의 통합을 의미하지 않는다.
- 화면에 선택적으로 켜는 통합 시연을 추가했다. Dawn에서 켜면 발생을 강제하고 하나의 예약으로 배급 전·후를 무작위 선택한다. 배급 전에는 전날 수령 및 시연 완료 이력 조건을 확인한 가상 통조림, 배급 후에는 가상 사건을 쓴다. 통조림 판정 중에는 화면 입력을 막는다. 기존 무조건 수동 시험과 기존 별도 풀 시험은 독립적이다.

## Files Changed

- `UnityProject/Assets/Scripts/Survival/DayOneSurvival.cs`, `DayOneSurvivalView.cs`: 시연 식사 이력·완료와 화면 시험 경로.
- 같은 디렉터리의 `CanInPocketPrototype.cs`, `CanMorningPoolDemo.cs`, `Morning*Prototype.cs`, `EventOutcomeHistoryPrototype.cs`: 통조림과 아침 돌발의 시험 구성요소.
- `UnityProject/Assets/Tests/EditMode/Survival/`: 해당 시험 및 기존 식사 테스트. `Assets/Resources/`에는 원본을 수정하지 않고 복사한 시험용 사건 서술이 있다.
- `Wiki/01_Mechanics/MECH_Survival_Meal_System.md` 및 `docs/CONTEXT_CURRENT.md`: 배급 관련 결정과 작업 경과. 작업 트리에는 이 보고 범위 밖의 기존 변경도 있으므로 일괄 초기화하거나 포함 대상으로 간주하지 않는다.

## Tests

- 보관된 Unity EditMode 결과 `can-event-test/results-after-meal-ui.xml`: 2026-12-07 실행, 총 95개 통과, 실패·건너뜀 0개. 격리된 프로젝트 복사본에서 실행한 결과다.
- 2026-12-08에는 같은 생존자의 단일 예약으로 두 시점과 배급 완료를 연결하는 통합 테스트 3개를 추가했다. 격리 프로젝트의 Unity 재실행은 라이선스 초기화가 60초 시간 초과된 뒤 충돌하여 결과 XML을 생성하지 않았다. 로그는 `can-event-test/two-milestones.log`다. 별도 .NET 10 실행에서 동일한 C# 소스와 NUnit 어서션을 직접 호출해 신규 3개 및 기존 2개 사례가 통과했다. 이는 Unity EditMode 실행이나 화면 검증을 대체하지 않는다.
- 후속으로 무발생과 전날 미배급으로 인한 후보 없음이 배급 후 풀 재시도로 이어지지 않는 통합 사례 2개를 추가했다. 같은 .NET 직접 실행에서 신규 5개와 기존 2개, 총 7개 사례가 통과했다.
- 같은 날 일반 실행 환경에서 격리 프로젝트 Unity EditMode를 재실행해 신규 5개를 포함한 100개가 통과하고 실패·건너뜀은 0개였다 (`can-event-test/results-unity-retry.xml`). 실행한 복사본의 `Assets/Scripts`와 `Assets/Tests` C# 파일은 현재 작업 트리와 해시가 일치한다. 이는 개별 구성요소 통합 테스트이며 실제 화면 흐름의 통합 검증은 아니다. 앞선 실패는 격리 실행에서 관찰된 결과로 남긴다.
- 이후 풀 시연에서 다른 생존자에게 식사를 지급했거나 식사 없이 배급을 완료한 뒤 통조림 사건을 실행하지 못하도록 제한했다. 격리 프로젝트 Unity EditMode 102/102 통과 (`results-before-boundary.xml`). 화면 수동 조작은 이번 변경 후 재검증하지 않았다.
- `MorningExitPrototype`의 배급 전 사건 대기, 해당 조정 경로의 식사·배급 완료·Morning 종료 차단 및 사건 종료 후 재개 시험을 추가했다. 격리 Unity EditMode 103/103 통과 (`results-before-pending.xml`). 현재 화면과 `DayOneSurvival` 직접 호출은 이 조정 경로를 사용하지 않아 이 차단을 우회한다.
- 배급 전 시점을 처리하기 전에 조정 경로의 식사·완료·종료를 호출하면 상태 변경 전에 오류를 내도록 보완했다. 순서 누락 후에도 식량·배급 완료·시간이 유지되고 이후 정상 처리가 가능한 회귀 사례를 포함해 Unity EditMode 104/104 통과 (`results-milestone-guard.xml`). 이 보호도 조정 경로로 호출할 때에 한정된다.
- 통합 시연 화면 변경 후 Unity 컴파일 및 EditMode 104/104 통과 (`results-unified-ui.xml`). 격리 프로젝트 Windows 개발 빌드 `can-event-test/windows-unified-test/Downfall.exe`에서 두 시점이 각각 선택된 실행을 확인했다. 배급 전 통조림 성공 판정 후 식사 지급 및 완료 시 배급 후 사건이 중복 표시되지 않았고, 별도 실행의 배급 후 가상 사건은 명시 완료 직후 Morning에서 표시되어 종료 뒤에도 Morning을 유지했다. 추가 실행에서 배급 없이 Morning 종료를 요청했을 때 배급 후 사건 중 Morning이 유지되고 사건 종료 후 Noon으로 전환되는 것을 확인했다. 통조림 실패 분기는 이 통합 화면에서 아직 확인하지 않았다.
- 통합 시연의 완료 여부 불린을 시험용 결과 이력으로 교체해 사건 종료 시 성공·실패를 기록하고 동일 이력을 후보 제외에 사용한다. Unity 컴파일 및 기존 EditMode 104/104 통과 (`results-unified-history.xml`). 이 변경 후 화면과 결과 기록 연결을 직접 검증하는 신규 통합 테스트는 실행하지 않았다. 이력은 씬 메모리에만 있다.
- 시험 창에 통합 통조림의 미완료 또는 완료·성공/실패 이력을 표시하도록 추가했다. Unity 컴파일 및 기존 EditMode 104/104 통과 (`results-history-display.xml`). 새 Windows 빌드 `can-event-test/windows-history-test/Downfall.exe`에서 사건 전 미완료와 통합 사건 성공 후 완료·성공 표시를 확인했다. 통합 실패 표시 및 다음 날 후보 제외는 이 빌드의 화면에서 아직 확인하지 않았다.
- 통합 통조림 시험 창에 무작위와 임시 성공(6)·실패(5) 버튼을 추가했다. Windows 빌드 `can-event-test/windows-unified-branches/Downfall.exe`에서 실패 판정, 완료·실패 이력과 사건 종료 후 식사 지급(창고 5→4)을 확인했다. 이 빌드에서 성공 버튼과 다음 날 후보 제외는 직접 확인하지 않았다. 시험 수치는 정식 밸런스가 아니다.
- 통합 배급 전 사건 창에서 기존 한국어 원문 창을 열고 닫으면 사건 창으로 돌아가도록 연결했다. 판정 전에는 도입부, 판정 후에는 해당 분기를 전달하며 기존 실패 서술 검토 안내를 재사용한다. Unity 컴파일 및 EditMode 104/104 통과 (`results-unified-source.xml`). Windows 개발 빌드 `can-event-test/windows-unified-source/Downfall.exe`에서 판정 전 도입부, 실패 판정 후 원문과 배급 서술 검토 안내, 원문을 닫은 뒤 사건 창 복귀 및 사건 대기 상태를 확인했다. 통합 성공 원문은 이 빌드 화면에서 확인하지 않았다.
- 위 빌드와 시험 범위·실행 순서를 담은 검토용 ZIP `Builds/CanInPocket-2026-12-08/UnifiedReview/Downfall-UnifiedReview-Dev.zip`을 만들었다. ZIP 내부 301개 파일은 패키징 원본 301개와 SHA-256이 모두 일치했다. 별도 위치에 압축을 풀어 실행한 뒤 Day 1 / Dawn 초기 화면이 표시되는 것을 확인했다. 압축 해제본에서 사건 전체 흐름을 다시 실행한 것은 아니다.
- Director가 같은 시점의 생존자 사건을 목록 순서대로 처리하고 각 차례에 후보를 평가하도록 결정했다. 독립 `MorningRoundPrototype` 시험에서 A의 결과로 상태가 바뀐 뒤 B 후보가 적격 또는 부적격이 되는 두 경로를 검증해 Unity EditMode 106/106이 통과했다 (`results-sequential-candidates.xml`). 이 시험은 호출자가 A 다음 B를 직접 호출하며 실제 목록 순서나 화면 표시를 자동 조정하는 구현의 증거는 아니다.
- `MorningRoundPrototype.OrderedPass` 시험 조정은 전달된 생존자 순서의 복사본을 사용해 한 사건을 선택한 뒤 완료를 기다리고, 다음 생존자의 후보를 그때 평가한다. 적격·부적격과 중복 생존자 거부를 포함해 Unity EditMode 109/109 통과 (`results-ordered-pass.xml`). 호출자가 사건 효과를 완료한 뒤 완료를 알려야 하며, 실제 생존자 목록·화면·시간·오류 복구에는 연결되지 않는다. 정식 사건 계약이나 이력 저장은 구현하지 않았다.
- 순차 시험에서 무발생 또는 다른 시점에 예정된 생존자의 풀을 미리 조회하던 동작을 수정했다. 배급 전·후 예약과 무발생을 함께 검증해 Unity EditMode 110/110 통과 (`results-lazy-timing-pool.xml`). 실제 화면 및 정식 사건 풀은 아직 이 경로와 연결되지 않는다.
- 같은 시험 Morning의 서로 다른 `OrderedPass`가 사건 대기 또는 후보 평가 중에 동시에 진행하지 못하도록 공통 대기를 추가했다. 별도 처리기의 우회와 중첩 평가를 검증해 Unity EditMode 112/112 통과 (`results-shared-pending.xml`). 직접 `Resolve` 호출이나 다른 Morning 인스턴스는 이 시험 보호 범위 밖이다.
- 후속 수정으로 같은 시험 Morning에서 `OrderedPass`가 후보를 평가하거나 사건을 기다리는 동안 직접 `Resolve` 호출도 거부한다. 기존 단독 호출과 새 차단 검증을 포함해 Unity EditMode 112/112 통과 (`results-ordered-direct-guard.xml`). 다른 Morning 인스턴스와 실제 화면은 이 보호 범위 밖이다.
- Director가 외부 조정 계층에서 정산 → 아침 판정 → 기존 시간 전환을 호출하는 방향을 선택했다. `MorningTransitionPrototype`에 선택적인 **시험용** 정산 콜백을 추가해 이 순서와 정산 실패 시 시험 전환 중단을 확인했다. Unity EditMode 114/114 통과 (`results-dawn-coordination.xml`). 실제 필수 정산, 정식 실패 정책, 실제 Host 경유 강제는 구현하지 않았으며 `PhaseEnded(Dawn)`은 여전히 판정 이후다.
- 시연 화면의 Dawn 종료 버튼을 시험 조정기에 연결하고, 조정기가 기존 `DayCycleHost`에 실제 전환을 요청하게 했다. 별도 정산 콜백은 주입하지 않아 기존 DayStarted 처리를 중복 실행하지 않는다. 주입된 전환의 호출 순서를 포함해 Unity 컴파일·EditMode 115/115 통과 (`results-dawn-host-link.xml`). Windows 빌드 `can-event-test/windows-dawn-host/Downfall.exe`에서 기본 Dawn→Morning과 기존 수동 실패 시험을 확인했다. 별도 실행의 통합 시험에서는 배급 후 시점이 선택되어 종료 요청→Morning 대기→사건 종료 후 Noon을 확인했다. 배급 전 통합 분기와 Day 2는 이 변경 후 화면에서 확인하지 않았다. 정식 정산·실패 복구 및 다른 전환 호출의 우회 방지는 구현하지 않았으며 Host가 준비 후 전환을 거부한 경우의 재시도도 정식 정책이 아니다.
- 통합 통조림 판정 결과창에 임시 정신력·멘탈의 전후 값을 표시하도록 추가했다. Unity 컴파일 및 기존 EditMode 115/115 통과 (`results-unified-state-display.xml`). Windows 개발 빌드 `can-event-test/windows-unified-state/Downfall.exe`는 생성됐으나 창 활성화가 실패해 표시 자체는 확인하지 못했다. 값은 실제 레이첼의 정식 수치가 아니다.
- 성공 분기의 자기 몫 수령 확정 서술도 실제 배급과 어긋날 수 있어 원문 창의 배급 서술 검토 안내를 성공·실패 양쪽으로 확장했다. Unity 컴파일 및 기존 EditMode 115/115 통과 (`results-both-branch-warning.xml`); 변경 후 화면 표시와 양쪽 안내를 검증하는 신규 테스트는 실행하지 않았다. 원본 서술은 그대로다.
- 두 가상 생존자의 순차 처리에서 통조림의 성공·실패 결과에 따라 후속 **가상** 후보의 적격 여부가 바뀌고, 식사 후 다음 날 전날 수령 조건이 충족돼도 완료된 통조림이 제외되는 통합 시험을 추가했다. 중단 전 시작한 Unity EditMode 실행은 2026-12-08에 117/117 통과했다 (`results-two-survivor-slice.xml`); 두 신규 사례 모두 통과했으며 시험 복사본의 해당 파일은 작업 트리와 SHA-256이 일치한다. 이는 가상 생존자·강제 발생·임시 연계 조건을 사용한 조합 시험이지 실제 레이첼, 정식 연계 사건, 화면 또는 저장 구현의 증거가 아니다.
- 2026-12-09 추가 대조에서 현재 작업 트리의 `Assets/Scripts` 및 `Assets/Tests` 내 C# 파일 39개가 시험 복사본과 모두 SHA-256 일치했고 반대 방향의 추가 파일도 없었다. 복사본의 해당 C# 파일 수정 시각은 위 117개 테스트 결과보다 늦지 않다. 이 대조는 C# 파일 범위에 한정되며 모든 Unity 설정·에셋의 동일성 또는 정식 기능 완성을 증명하지 않는다.
- 2026-12-09 최신 검토 빌드를 위해 현재 `Assets`, `Packages`, `ProjectSettings`를 별도 복사해 Unity 배치 빌드를 시도했다. 라이선스 초기화가 60초 만에 시간 초과된 뒤 Unity가 충돌해 새 빌드를 얻지 못했다. 로그는 `Builds/CanInPocket-2026-12-09/LatestReview/unity-build.log`이며, 충돌 후 남아 있던 호출 대기만 종료했다. 기존 검토 ZIP은 교체하지 않았고 최신 코드의 화면 검증도 수행하지 못했다. 라이선스 자체의 유효성이나 충돌의 근본 원인은 이 결과만으로 판단하지 않는다.
- 같은 복사본을 일반 실행 환경에서 다시 빌드하자 Unity 라이선스 확인과 Windows 개발 빌드가 성공했다 (`Builds/CanInPocket-2026-12-09/LatestReview/unity-build-normal.log`). 새 [검토 ZIP](../../Builds/CanInPocket-2026-12-09/LatestReview/Downfall-LatestReview-Dev.zip)은 원본 301개 파일과 항목 수·파일 크기가 일치한다. ZIP SHA-256은 `191626B872AA1E11C267FC9D1CDA7E178A12DD36EBBE425FF90894361C068A5F`다. ZIP 내용의 해시별 일치, 압축 해제 후 실행과 화면 흐름은 검증하지 않았다. 시험용 강제 발생·가상 생존자·임시 수치 및 저장 부재는 그대로다.
- 이후 ZIP을 새 위치에 풀어 301개 파일 각각의 SHA-256이 빌드 원본과 일치함을 확인했다. 압축 해제본 실행 화면에서 Day 1 / Dawn과 창고 식량 5를 확인하고 독립 수동 실패 시험을 실행했다. 결과는 배급에 영향이 없다는 표시와 임시 정신력 4·멘탈 4였으며 창고 식량은 5로 유지됐다. 이 확인은 수동 시험에 한정되고 통합 배급 전·후 흐름, 다음 날이나 실제 저장을 검증하지 않는다. ZIP 내부 안내의 '실행 화면 미검증'은 패키징 당시 상태다.
- 압축 해제본의 후속 화면 시험에서 통합 시연을 켠 별도 두 실행을 확인했다. 배급 후 시점이 선택된 실행은 배급 없이 Morning 종료 요청 → 가상 사건 중 Morning 유지 → 사건 완료 후 Noon 전환을 확인했다. 배급 전 시점이 선택된 실행은 통조림 임시 실패 시 정신력·멘탈 5→4, 종료 직후 창고 식량 5 유지, 생존자 A 식사 지급 후 식량 4, 배급 완료 시 추가 배급 후 사건이 표시되지 않음을 확인했다. 이는 가상 생존자 한 명과 강제 발생을 사용한 두 실행이며 정식 사건·실제 저장·다음 날 재발 제한의 화면 검증은 아니다.
- 같은 압축 해제본의 독립 수동 시험에서 성공과 실패를 각각 선택해 한국어 원문 창을 열었다. 두 분기 모두 원문의 배급 서술이 실제 배급 결과와 다를 수 있어 수정 검토가 필요하다는 안내가 표시됐다. 원문 창은 공통 도입부에서 시작하므로 안내를 보려면 아래로 스크롤해야 했다. 이번 확인은 수동 시험 창에 한정되며 통합 시험의 양 분기 원문과 창작 원본 수정은 검증하지 않았다.
- PR 분리 후 같은 격리 빌드 프로젝트에서 Unity EditMode를 다시 실행해 117/117 통과했다 (`Builds/CanInPocket-2026-12-09/LatestReview/editmode-after-pr.xml`, 로그 `editmode-after-pr.log`). Survival 폴더의 C# 소스와 테스트 파일 해시는 코드 PR 작업 공간과 일치했다. 나머지 에셋·설정 전체는 PR 기준 브랜치와 대조하지 않았으므로 이 결과를 PR 작업 공간 전체의 시험으로 간주하지 않는다. 결과 파일과 로그는 로컬 산출물이다.
- 후속으로 코드 PR `63831abd8f7170e9a1106f28f4669fc10d3c5ad0`의 작업 공간에서 `Assets`, `Packages`, `ProjectSettings`를 새 검증 폴더에 복사해 Unity EditMode를 실행했고 117/117 통과했다. 결과는 로컬 `Builds/CanInPocket-2026-12-09/PR58-Verification/editmode.xml`, 로그는 `editmode.log`다. 이는 해당 PR의 프로젝트 복사본 시험이며 main 통합이나 저장 기능의 검증은 아니다.
- 위 결과 XML에서 `PreCampaignHistoryFiltersTheDayOneTestCandidate`의 전날 수령·미수령 두 사례와 `OrderedSurvivorsObserveCanResultAndCompletedCanIsExcludedNextDay`의 통조림 성공·실패 두 사례가 각각 통과한 것을 이름별로 확인했다. 이는 가상 데이터로 Day 1 이력과 Day 2 후보 제외를 검사한 자동 시험이다. 다음 날 화면 조작이나 저장 복원의 확인으로 해석하지 않는다.
- 후속 시험 변경에서 통합 시연의 후보 선택기를 고정 첫 번째 대신 시험용 균등 난수로 연결했다. 필터된 후보 A·C 각각을 선택하는 고정 난수 사례와 빈 적격 풀에서는 난수를 호출하지 않는 사례를 추가해 Unity EditMode 120/120 통과, `Asset import failed` 로그 항목 0건이었다 (`C:/Temp/df-candidate-20261209/editmode.xml`, `editmode.log`; 로컬 산출물). 실제 시연 풀은 여전히 시점별 후보가 하나이며 화면은 이 변경 후 재검증하지 않았다. 2026-12-10 Director는 적격 후보의 정식 선택도 같은 확률로 결정했다.
- 이 변경을 포함한 짧은 경로의 Windows 개발 빌드는 성공했고 알려진 `Asset import failed` 로그 항목은 0건이었다. [후속 검토 ZIP](../../Builds/CanInPocket-2026-12-09/CandidateReview/Downfall-CandidateReview-Dev.zip)을 압축 해제해 301개 파일의 SHA-256이 원본과 일치함을 확인했으며 ZIP SHA-256은 `9C1C7299AAD1E10389C4B697EAA5103E1DC847579D99EA755F54265373714815`다. 그래픽 없는 배치 실행에서 Day 1 / Dawn과 초기 공용 식량 5를 로그로 확인한 뒤 해당 시험 프로세스를 종료했다(종료 코드 -1). 실제 화면, 정상 종료, 다중 후보의 화면 선택은 확인하지 않았다. 빌드·로그·ZIP은 Git에 포함되지 않는 로컬 산출물이다.
- `origin/main` 커밋 `44f3b4358e21565c931d260a3b77f8db8bac24f6`과 후속 후보 시험 브랜치 커밋 `0f528e65c7ab0f40a8d5d35d741a26dbb3be2eb3`의 비병합 결과 트리 `38894cdb47cc9cff9c4041a95736e7ec1f559a1b`를 짧은 경로에 추출해 Unity EditMode를 실행했다. 123/123 통과, 실패·건너뜀 0, `Asset import failed` 항목 0건이었다. 이는 해당 파일 조합의 시험이며 실제 브랜치 병합, 시연 간 공유 상태 통합, 화면 또는 저장 검증이 아니다. XML·로그는 로컬 `C:/Temp/df-candidate-merge-20261209`에 있다.
- 후속으로 에디터 PlayMode에서 Day One 시연 씬을 추가로 불러와 `DayOneSurvivalView`·`DayCycleHost`의 실제 초기화와 Host를 직접 호출한 Day 1 Dawn→Morning 전환을 검증하는 테스트를 추가했다. 첫 실행은 테스트 0개로 판명되어 통과로 취급하지 않았고, 테스트 어셈블리 설정을 수정한 재실행은 1/1 통과했다. 이어 EditMode도 120/120 통과했으며 각 확인 로그에 `Asset import failed` 항목은 없었다. 결과는 로컬 `C:/Temp/df-candidate-20261209/playmode-retry.xml`, `editmode-after-playmode.xml`과 각 로그다. 이 테스트는 View의 아침 사건 조정 경로·GUI 입력·실제 게임 저장을 검증하지 않는다.
- 2026-12-10 결정에 맞춰 기존 순수 시험의 발생 판정에 외부에서 공급한 백분율을 적용하고, 30·40·50%의 성공/실패 경계, 다섯 생존자의 전체 미발생 및 각 세 시점에 다섯 명이 겹칠 때 목록 순서를 검사했다. Unity EditMode 131/131 통과, 신규 사례 11개 모두 통과, `Asset import failed` 항목 0건이었다. XML·로그는 로컬 `C:/Temp/df-candidate-20261209/editmode-three-timings.xml` 및 `.log`다. 실제 Day Type 공급·아침행동 경계와 기존 화면 시연은 아직 연결되지 않았다.
- 후속 시험은 생존자들을 세 시점에 분산하고 배급 후 후보가 비어 있는 생존자를 재추첨 없이 건너뛴 뒤 나머지 사건을 처리한다. Unity EditMode 132/132 통과, 실패·건너뜀 0개, `Asset import failed` 항목 0건. 로컬 결과는 `C:/Temp/df-candidate-20261209/editmode-empty-pool.xml` 및 `.log`다. 정식 화면·저장 검증은 아니다.
- `PlanRoster` 시험 경로는 전체 생존자의 발생 판정 완료 후 발생자의 시점을 선택하고, 중복 명단을 난수 판정 전에 거부한다. 격리 Unity EditMode 134/134 통과, 실패·건너뜀 0개, `Asset import failed` 항목 0건. 결과는 로컬 `C:/Temp/df-candidate-20261209/editmode-roster-planning.xml` 및 `.log`다. 실제 화면·Day Type 공급·저장 연결은 검증하지 않았다.
- Director 승인에 따라 효과 없는 아침행동 결정·결산과 세 시점의 별도 화면 시험을 추가했다. 가상 생존자 두 명의 사건 발생은 강제하며 실제 Day Type·정식 행동·저장은 연결하지 않는다. 격리 Unity EditMode 135/135, 기존 씬 생애주기 PlayMode 1/1 통과 및 Windows 개발 빌드 성공. PlayMode는 GUI나 이 조정 흐름을 조작하지 않았고 새 빌드의 수동 화면 검증은 미실시다. 로컬 로그는 `C:/Temp/df-candidate-20261209/`의 `editmode-action-demo`, `playmode-action-demo`, `build-action-demo`다.
- 후속 수동 조작: 위 Windows 빌드에서 세 시점 시험을 활성화하고 Dawn→Morning, 종료 요청의 배급 완료 처리, 행동 결정 전 종료 거부, 행동 결정 후 가상 사건(A), 사건 완료 후 결산, Noon 전환을 한 차례 확인했다. 이 실행은 배급 전·배급 후 사건이나 실제 통조림 분기를 보여주지 않았으며, 생존자 둘이 같은 시점에 발생하는 화면도 검증하지 않았다.
- 추가 수동 조작에서 배급 전 통조림 시험 실패 후 식사 지급(창고 식량 5→4)을 확인했다. 이때 새 사건 창이 판정 성공·실패를 표시하지 않는 결함을 발견해 결과와 시험 수치를 표시하도록 수정했고 Windows 빌드에 성공했다. 수정본에서 배급 후 시험 사건 표시와 완료 후 행동 결정 단계 복귀를 확인했다. 수정된 통조림 결과 표시는 발동 시점 무작위로 아직 화면에서 재확인하지 못했으며 같은 시점의 복수 사건 화면 검증도 남았다.
- 검증 재현을 위해 세 시점 시연에 `Random` 기본값과 두 가상 생존자의 공통 시점 고정 옵션을 추가했다. 이는 시험 화면 전용이며 정식 발생 확률이 아니다. 격리 Unity EditMode 135/135 및 Windows 빌드가 통과했다. 재현 빌드 실행은 확인했으나 Windows 입력 창이 게임 창의 클릭을 가로막아 새 고정 옵션과 결과 표시의 실제 GUI 동작은 아직 확인하지 못했다.
- 이후 같은 재현 빌드를 수동 조작했다. `Before meals` 고정에서 통조림 실패 선택 후 `TEST CHECK: Failure`와 임시 수치 변화를 확인했다. 별도 실행에서 두 생존자를 `After meals`로 고정해 배급 완료 후 A 사건 → 완료 → B 사건 → 완료 → 행동 결정 단계 순서를 확인했다. 이 검증은 강제 발생 및 고정 시점의 시험이며 정식 확률·인물·저장이나 성공 분기 결과를 검증하지 않는다.
- 추가 실행에서 세 시점 시연의 Before meals 강제 설정 후 통조림 성공(시험 주사위 6)을 선택해 `TEST CHECK: Success`와 시험 수치 Sanity 5→4, Mental 5→3이 표시되는 것을 확인했다. 실제 확률·정식 수치·저장 검증은 아니다.
- PlayMode 테스트 추가 후 같은 격리 프로젝트에서 Windows 개발 빌드를 다시 생성했다. 빌드 성공, `Asset import failed` 및 `error CS` 검색 결과 0건, 실행 파일 존재를 확인했고 결과 `Downfall_Data/Managed`에는 `PlayModeTests` 이름의 어셈블리가 없었다. 이는 해당 개발 빌드에서 확인한 범위이며 다른 빌드 구성이나 플레이어 화면 동작의 검증은 아니다. 결과와 로그는 로컬 `C:/Temp/df-candidate-20261209/PlayerAfterPlayMode`, `build-after-playmode.log`에 있다.
- 후속 로그 점검에서 위 `PR58-Verification/editmode.log`에 Unity 패키지 에셋 가져오기 실패 4건을 발견했다. 기존 Windows 개발 빌드 로그에도 4건이 있었다. EditMode 117개 통과와 빌드 성공은 사실이지만 당시 프로젝트 가져오기가 오류 없이 완료됐다는 뜻은 아니다. 같은 PR 프로젝트를 더 짧은 `C:/Temp/df-pr58-audit-20261209/p`에 복사해 다시 실행한 결과 117/117 통과했고 로그의 `Asset import failed` 항목은 0건이었다. 경로 길이와의 관련성이 강하게 의심되지만 이 비교만으로 근본 원인을 확정하지 않는다. 새 결과와 로그는 그 로컬 임시 폴더에 있다.
- 가져오기 실패 항목이 없었던 짧은 경로의 PR 프로젝트에서 Windows 개발 빌드를 새로 만들었다. 빌드 로그에 성공 표식 한 건, `Asset import failed` 항목 0건을 확인했다. 로컬 [새 검토 ZIP](../../Builds/CanInPocket-2026-12-09/ShortPathReview/Downfall-ShortPathReview-Dev.zip)을 별도 위치에 압축 해제해 301개 파일 각각의 SHA-256이 패키징 원본과 일치함을 확인했다. ZIP SHA-256은 `2DC47545219966E81C5A4F2F04D0009F6D4DB795ABB6E1B5EA3CE97438561B84`다. 새 압축 해제본의 실행 화면은 아직 확인하지 않았고, 이전 패키지의 화면 검증을 새 빌드의 실행 증거로 옮겨 쓰지 않는다. 로그 검색은 모든 오류의 부재를 뜻하지 않는다.
- 짧은 경로의 빌드·EditMode 로그에서 컴파일 오류·예외 및 `Error:` 메시지를 추가 검색했다. 양쪽 로그에 Unity 라이선스 클라이언트의 접근 토큰 부재·갱신 실패 메시지가 있었고, 같은 로그에는 권한 정보 조회와 라이선스 갱신 성공 메시지도 나타났다. 빌드와 테스트는 앞서 기록한 대로 성공했지만 이 메시지의 원인이나 이후 환경에서의 영향을 확인하지 않았으며, 라이선스 오류가 없었다고 주장하지 않는다.
- 새 압축 해제본을 그래픽 없는 배치 모드로 실행해 로그에서 Day 1 / Dawn, 공용 식량 5와 개인 식량 A/B 0/0의 초기화를 확인했다. `-quit`을 전달했지만 프로세스가 계속 실행되어 확인 후 해당 시험 프로세스를 종료했다(종료 코드 -1). 이는 초기화 로그 확인이며 정상 종료, 그래픽 화면, 사용자 입력이나 사건 흐름의 검증이 아니다.
- Windows 시험 빌드에서 Morning 종료 요청과 명시적 배급 완료 각각에 대한 가상 배급 후 사건 흐름을 확인했다. 명시적 완료 흐름에서 사건 종료 후 Morning 유지 및 추가 식사 거부도 확인했다. 배포용 완성도나 정식 사건 통합의 검증은 아니다.
- 2026-12-08 작업 트리 `git diff --check`는 공백 오류 없이 종료했다. Git의 LF→CRLF 변환 경고는 남아 있다.

## Specification Deviations

확정된 목표 동작과 현재 시연의 차이는 다음과 같다. 시험용 예외를 정식 규칙으로 해석하지 않는다.

| 확정 방향 | 현재 상태 |
| --- | --- |
| Dawn 완료 후 Morning 진입 직전 생존자별 발생 여부를 판정한다. | 시연은 발생을 강제한다. 예약은 기존 `PhaseEnded(Dawn)` 알림 전에 실행되므로 향후 Dawn 종료 정산까지 끝난 순서는 보장되지 않는다. |
| 발생 시 배급 전·배급 후·아침행동 후 중 한 시점을 균등 선택한다. | 이전 선택형 통합 시연은 배급 전·후 두 시점만 사용한다. 별도 세 시점 시험 화면은 배급 전·배급 후·아침행동 후를 선택하며 두 가상 생존자의 발생을 강제한다. 실제 Day Type 공급과 정식 행동·사건 풀은 연결되지 않았다. |
| 선택 시점의 조건 충족 후보를 무작위로 선택하고 빈 풀이면 그날 사건을 발생시키지 않는다. | 필터·빈 풀 처리는 시험했다. 세 시점 화면은 배급 전 통조림과 다른 시점의 가상 사건을 사용하며 정식 시점별 사건 풀을 제공하지 않는다. |
| 생존자별 아침 돌발 최대 1회, 통조림은 배급 전 풀에서 한 플레이당 1회다. | 선택형 통합 시연은 가상 생존자 A의 단일 예약을 배급 전·후에 공유하고, 전날 배급 및 완료 이력을 만족하면 배급 전 통조림을 표시한다. 완료 이력은 씬 메모리에만 있어 저장·복원을 포함한 플레이 전체의 제한은 보장하지 않는다. 기존 수동 시험과 별도 풀 시험은 통합 시연과 독립되어 있으므로 전체 시험 화면에 공통 제한이 적용되는 것은 아니다. |
| 레이첼의 전날 배급 이력으로 후보 조건을 확인하며 Day 1에는 시작 전 이력을 설정한다. | 실제 레이첼 데이터 대신 가상 생존자 A를 사용한다. 배급 이력과 완료 이력의 정식 저장 및 복원은 없다. |

2026-12-11 후속: 세 시점 시험에서 강제 발생 외에 생존자별 30%·40%·50%를 직접 선택할 수 있게 했다. 실제 Day Type과 무관한 시험 옵션이며 기본값은 강제 발생이다. 최종 코드 기준 격리 Unity EditMode 135/135, `Asset import failed` 0건 및 Windows 개발 빌드 성공. 최종 코드와 일치하는 격리 프로젝트에서 기존 씬 PlayMode 1/1도 통과했다. 이 테스트는 시연 씬 초기화와 Host 직접 호출을 검사하며 확률 선택 화면을 조작하지 않는다. 실제 화면 배치·선택 동작은 미검증이다. 로컬 증거: `C:/Temp/df-occurrence-20261211/`.

후속 검증: 시험 UI의 강제 발생 및 30%·40%·50% 선택을 별도 시험 함수로 분리하고 확률 경계, 강제 발생의 난수 미사용, 잘못된 선택 사례를 추가했다. 격리 EditMode 142/142 통과, 알려진 에셋 가져오기 실패 0건 및 Windows 개발 빌드 성공. 창 배치와 마우스 조작은 아직 미검증이며 이전 PlayMode 결과는 이번 코드 변경 전 버전의 것이다. 결과는 본 PC `C:/Temp/df-occurrence-20261211/`의 `editmode-selector`와 `build-selector` 로그에 있다.

후속 시연: 세 시점 시험에 효과 없는 새벽 소식 확인과 아지트 둘러보기 단계를 추가했다. 발생·시점은 기존처럼 Morning 진입 전 예약하고, 식사 시작 전에는 배급 전 후보를 조회하지 않는다. 임시 화면에서 두 단계 중 Morning 종료 요청은 식사 시작을 요구한다. 이 종료 처리와 기존 종료 요청 시 배급 완료 간주 결정의 관계는 Director 검토가 필요하며 정식 규칙으로 확정하지 않는다. 새벽 소식·지도·생존자 대화·효과는 연결되지 않는다. 격리 Unity EditMode 143/143 및 Windows 개발 빌드 성공, 알려진 에셋 가져오기 실패 0건. 기존 씬 초기화 PlayMode 1/1도 통과했으며 이 검사는 새 화면의 버튼을 조작하지 않는다. 실제 UI 클릭·배치는 미검증이다. 로그: `C:/Temp/df-occurrence-20261211/editmode-prelude.log`, `build-prelude.log`.

추가 통합 시험: 새벽 소식 확인과 식사 시작 뒤 배급 전 가상 사건 A를 완료하고, 식사·가상 아침행동 후 사건 B의 후보 조건이 A의 결과를 읽은 다음 행동 결산에 도달하는 순서를 검증했다. 격리 EditMode 144/144 통과, 신규 사례 통과, `Asset import failed` 0건. 가상 결과와 효과 없는 행동을 사용한 순수 로직 시험으로 실제 대화·지도·화면 클릭이나 정식 효과는 검증하지 않는다. 결과: 본 PC `C:/Temp/df-occurrence-20261211/editmode-prelude-integration.xml`.

## Issues Discovered

- 통조림 실패 원문의 식사 생략 서술과 성공 원문의 자기 몫 수령 확정 서술은 이후 실제 플레이어 배급과 어긋날 수 있다. 원본 요약·양 분기 및 도입부의 검토 지점을 [배급 서술 검토](REVIEW_CanInPocket_Ration_Narration.md)에 정리했다. 창작 원본은 수정하지 않았다.
- Day Type별 발생 확률과 정신력 환산식은 Director가 결정했지만 현재 화면 시연에는 연결되지 않았다. 통조림의 정식 효과 수치, 전체 Event Contract 및 저장·복구 세부 정책은 미확정이다. 시험 수치나 강제 발생을 정식 값으로 승격하지 않는다.
- 시험 코드의 부분 효과 실패 시 범용 원자적 롤백과 실제 화면·세이브의 복구는 검증하지 않았다. 독립 시험에서 확인한 재시도 동작을 범용 보장으로 확대하지 않는다.
- 별도 Check 입력 경계 점검: `CheckRequest`는 `int` 범위 입력을 제한하지 않는데, Source `int.MaxValue`, Modifier `+3`, Requirement `11`, Fate d100 `50`의 실제 판정은 정수 덧셈 넘침으로 기본 실패를 반환했다. 같은 입력의 `FinalSuccessProbability`는 98%를 반환했다. 현재 통조림 시험의 Source 5는 이 극값이 아니므로 해당 시험의 장애는 아니다. 순수 C# 직접 실행에서 재현했으며 Unity 테스트나 정식 Source 허용 범위를 검증한 것은 아니다. Check Owner와 입력 범위·산술 표현을 검토할 후속 결함으로 남기고 이번 사건 범위에서 판정 코드를 변경하지 않았다.
- 화면 통합의 추가 경계: 새 통합 시연은 `MorningExitPrototype`의 식사·완료·종료 경로와 배급 전 모달을 사용한다. 확인 범위는 위 Tests를 따른다. 기존 수동·별도 풀 시험은 독립 상태이므로 전체 화면의 공통 1회 제한이나 정식 사건 계약을 증명하지 않는다. 오류·저장 정책도 미정이다.

## Documentation Impact

식사 Owner에 반영된 배급 완료 결정을 유지한다. 정식 사건 구현 전 Event Contract 및 창작 서술의 정합화가 필요하며, 이 보고서와 기존 REVIEW 문서는 Owner를 대체하지 않는다.

## Follow-up

1. 선택형 통합 시연의 단일 예약과 배급 경계를 출발점으로 삼아 정식 Event Contract에 맞는 세로 흐름을 검토한다. 기존 무조건 수동 시험은 독립 도구로 유지하며, 실제 생존자·공유 이력·저장 연결을 시연의 검증 범위와 구분한다.
2. 결정된 발생 확률·환산은 시험용 강제 발생·임시 Source와 구분해 연결을 검토한다. 미정인 사건 효과는 Director 검토를 받고, 정식 레이첼 연결, 사건 이력 저장 및 오류 복구는 관련 계약과 승인 범위에 따라 진행한다.
3. 창작 담당이 실패 원문의 배급 서술을 검토하도록 충돌과 구현 영향을 전달한다. 원본 수정은 별도 지시가 있을 때만 수행한다.
