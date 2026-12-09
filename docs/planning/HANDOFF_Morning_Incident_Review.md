# 아침 돌발·통조림 시험 인수인계

상태: 시험 구현과 DRAFT / REVIEW 문서. 정식 Event System Contract 또는 게임 밸런스 승인 아님. 기준 시점: 2026-12-09.

## 새 세션의 읽기 순서

1. 저장소의 `AGENTS.md`, `docs/governance/PROJECT_CHARTER.md`, `docs/PROJECT_INDEX.md`, `docs/CONTEXT_CURRENT.md`를 읽고 현재 브랜치와 최신 Director 지시를 확인한다. 이 인수인계는 Owner가 아니다.
2. [아침 사건 기술 명세 초안](DRAFT_Morning_Incident_Tech_Spec.md), [시험 구현 보고](REPORT_Morning_Incident_Prototype.md), [검토 안내](GUIDE_Morning_Incident_Review.md)를 읽는다. 창작 서술 충돌은 [배급 서술 검토](REVIEW_CanInPocket_Ration_Narration.md)를 확인한다.
3. 코드·테스트는 `UnityProject/Assets/Scripts/Survival` 및 `UnityProject/Assets/Tests/EditMode/Survival`을 살핀다. 조건 없는 수동 시험과 통합 시험은 별도 상태다.

## 결정과 구현 경계

- Dawn의 필요한 정산 뒤 Morning 진입 전에 생존자별 발생 여부를 판정하고 발생이면 배급 전·후 중 하나를 균등 선택한다. 해당 시점에 후보를 평가하며 후보가 없으면 다른 시점을 다시 뽑지 않는다.
- 같은 시점의 생존자는 목록 순서로 처리하며 각 차례에 후보 조건을 평가한다. 배급 완료 후에는 추가 식사를 지급하지 않는다. 배급 미완료로 Morning 종료를 요청하면 배급 완료로 간주하고 배급 후 사건을 마칠 때까지 Morning을 유지한다.
- 통조림의 정식 후보 조건은 레이첼의 전날 배급 수령이며 Day 1의 시작 전 수령 이력을 설정한다. 사건은 배급과 창고 재고에 관여하지 않는다. 독립 수동 시험은 발생 조건을 생략한다. 레거시 수치·플래그는 확정값이 아니다.
- 위 결정은 Event Contract 전체의 승인이나 실제 레이첼·저장 구현을 뜻하지 않는다. 발생 확률, 정식 효과·정신 판정 환산, 정식 정산과 오류·저장 정책은 미정이다. 임시 값은 시험에만 사용한다.

## 검증과 다른 세션에서의 접근

- 격리 복사본 Unity EditMode 117/117 및 Windows 시험 화면의 확인 범위는 시험 보고에 기록돼 있다. 실제 생존자, 정식 이력 저장, 실제 연계 사건을 검증한 결과는 아니다.
- `Builds/`의 검토 ZIP, 빌드 로그, 과거 임시 테스트 결과는 Git에 포함되지 않는 로컬 산출물이다. 다른 PC나 GitHub에서 링크를 열 수 있다고 가정하지 않는다. ZIP과 로그 원본을 공유하려면 별도 전달 또는 공유 저장소가 필요하다. 보고서의 수치는 기록된 증거이며 로그 원본을 대체하지 않는다.
- 코드 PR은 기존 Day One 생존 시연 PR #53에 의존한다. 문서 PR은 코드 PR 위에 쌓인다. 기준 브랜치가 main에 들어가기 전 각각의 비교 기준을 확인한다. PR #53과 이미 main에 병합된 FoodTransfer 시연의 중복·관계는 검토가 필요하다.
- 두 식량 시연의 상태 중복과 Owner 경계는 [식량 시연 통합 경계 검토](REVIEW_Food_Prototype_Integration.md)에 정리했다. 이는 정식 통합 구현이나 시연 삭제 승인이 아니다.
- 이 브랜치 외 다른 세션의 최신 변경을 덮어쓰지 않는다. 특히 `docs/CONTEXT_CURRENT.md`와 로드맵은 병렬 변경 가능성이 있어 통째로 복사하지 않았다. 합치기 전 현재 main 및 각 Owner와 대조한다.

## 우선 검토 및 후속 작업

1. Event Domain은 Index에서 미검토 상태다. 새 세션은 기존 결정을 다시 제안하지 말고 DRAFT의 첫 Event Contract 경계 및 Director의 후속 결정을 확인한다.
2. `MorningTransitionPrototype`은 시험 조정 경로다. 실제 필수 정산·다른 전환 경로의 우회 방지·실패 복구를 보장하지 않는다.
3. 실제 생존자 식별 및 순서, 배급 이력, 저장·복구 소유권을 확인한 뒤 정식 세로 기능을 설계한다. 임시 시험을 정식 시스템으로 간주하지 않는다.
4. 창작 원문의 성공·실패 배급 서술과 구현의 불일치를 창작 담당이 검토한다. 창작 원본과 ID를 임의 수정하지 않는다. 별도 ID 조사에서 `EVT_B005`의 두 ID가 불일치했다.
5. 별도 Check 경계에서 매우 큰 정수 입력 시 덧셈 넘침과 확률 표시가 어긋나는 재현이 있었다. 현재 통조림 임시값의 장애는 아니며 Check Owner 검토 대상으로 남긴다.
