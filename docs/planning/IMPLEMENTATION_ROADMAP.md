---
id: TECH_Unity_Implementation_Roadmap
title: Downfall Unity Implementation Roadmap
type: planning
authority: CURRENT_CANDIDATE
status: REVIEW
version: 0.4.0
last_updated: 2026-12-06
---

# Unity Implementation Roadmap — 정본화 검토 초안

## 목적과 지위

시간 흐름을 출발점으로 실제 플레이할 수 있는 하루 루프를 작게 완성한다. 이 문서는 개발 순서와 게이트의 제안이며 Gameplay 규칙의 정본이나 개별 작업의 구현 승인이 아니다. 로드맵 승인이 미정 규칙이나 후속 구현을 자동 승인하지 않는다. 정본은 `docs/PROJECT_INDEX.md`가 가리키는 Owner, 현황은 `docs/CONTEXT_CURRENT.md`를 따른다. 문서 ID는 검토 후보이다.

## 기준 상태 — 2026-12-06

- 로컬 `main`의 기준점은 `acee780`이다. Unity 6000.3.28f1 프로젝트와 DayCycle 씬, 1d12 Check 코드 및 EditMode 테스트가 PR #51 병합 커밋 `4cad1ea`에 들어 있다. 추적된 빌드 씬은 `SampleScene`이며, 시연용 빌드는 격리 복사본에서 `DayCyclePrototype`을 선택해 생성했다.
- 2026-12-06에 `acee780`의 격리 복사본에서 Unity 6000.3.28f1 EditMode 37/37을 확인했다. Check 29개와 DayCycle 8개가 통과했다. 별도 Windows 실행 파일 `Downfall-DayCycle.exe`를 열고 Day 1 Dawn부터 Day 2 Dawn까지 버튼을 눌러 Phase 순서와 화면의 전환 로그를 검증했다. 로컬 증거는 `unity-baseline-acee780/editmode.xml`과 `unity-baseline-acee780/unity-windows-build.log`에 있다. Player 종료 로그에는 ComputeBuffer 및 D3D12 리소스 해제 메시지가 남았으며 원인은 미확인이다.
- main의 승인된 계약: `MECH_Inventory_Storage_System`, `MECH_Survival_Meal_System`, `MECH_NPC_Stats_System`, `MECH_Time_System`, `MECH_Resource_System`. 계약 문서의 병합과 게임 구현을 구분한다.
- 식량 이동 시연은 별도 `origin/codex/food-flow-slice`의 기록 `0446480`에서 확인했다. 이 기록에는 Director 시연 확인과 해당 브랜치 EditMode 11/11 결과가 있다. 최신 main에 적용하기 전에 씬·테스트·데이터 경계를 현재 Owner 및 1d12 기준선과 대조한다. 이전 식량 소비 실험의 임시 식량 3과 반복 소비는 채택 대상에서 제외한다.
- 기존 Combat과 Unity 설정 변경을 보존한다. 미승인 AI 패키지는 baseline에서 제외하고 LEGACY DayCycle은 유지한다.

## 단계와 게이트 — 제안

| 단계 | 목표와 Unity에서 확인할 결과 | 진입 조건 | 완료·인계 조건 |
|---|---|---|---|
| R0 기준선 | DayCycle 씬을 선택한 Windows 빌드에서 Day 1 Dawn부터 Phase를 진행한다 | PR #51 병합 확인 완료. 기록한 main SHA에서 검증 | 2026-12-06 검증 완료. 독립 실행에서 Phase 진행과 Day 경계를 확인했고 Player 종료 로그의 후속 조사 항목을 기록했다. |
| R1 Phase 연결 | DayCycle 전환 신호를 하루 시연에 연결한다 | R0, Time Owner | 각 기능에서 자체 조건을 확인하고 기존 DayCycle의 다음 날 신호를 사용한다. 범용 Gate는 후속 검토 대상으로 둔다. |
| R2 위치별 보관 | Morning 보급 → Noon 외출 중 지급 차단·개인 식량 획득 → Evening 복귀 판정 후 반환을 화면으로 확인한다 | R0, Inventory / Storage 및 Resource Owner, Director의 Phase·위치 결정의 Owner 정합화, 작업별 기술 설계 | 위치별 단일 수량, 외출 중 지급 거부, 획득 귀속 및 복귀 확인 후 반환을 검증; 실제 탐험·사망·기벽의 미정 조건은 임시 판정과 구분 |
| R3 생존자 상태 | 임시 생존자와 허기 상태를 확인한다 | R0, NPC Stats 및 Survival / Meal Owner, 최소 Roster 범위 결정 | 내부 허기 범위 검증; 표시 구간·실제 캐릭터 데이터가 미정이면 확정하지 않음 |
| R4 수동 식사 배분 | 공용 식량을 거점 생존자에게 수동으로 배분하고 다음 날 허기 변화를 확인한다 | R2·R3, Survival / Meal Owner | 지급 실패 시 수량과 허기 보존, 허기 상하한 및 추가 배분, 부재자를 포함한 Day 2 Dawn 감소를 검증한다. 자동 배분과 연속 효과는 후속 작업으로 둔다. |
| R5 활동 기반 | 승인된 활동과 배정의 최소 흐름을 확인한다 | R1·R3, Activity 책임과 규칙 승인 | Phase 가용성·배정 효과를 승인 계약에 대조하고 테스트 |
| R6 일일 정산 | 승인된 Evening / Night 결과와 다음 날을 연결한다 | 관련 정산·Event 계약 및 선행 구현 | 처리 순서·Day 전환 검증; 미정 위험·효과를 만들지 않음 |
| R7 하루 검수 | Day 1 Dawn부터 Day 2 Dawn까지 임시 생존자 두 명과 한 번의 외출이 이어진다 | R1~R4의 시연 범위 통합 | Windows 실행 파일에서 수동 식사, 외출 중 보급 거부, 획득·복귀와 다음 날 허기 감소를 확인하고 Day 25 경계 및 1d12 Check 회귀를 실행한다. |

R0 검증 후 R2와 R3을 독립적으로 진행하고 R4에서 연결한다. R5의 실제 활동·탐험 및 R6의 정식 정산은 첫 하루 시연 이후에 검토한다.

## 하루 검수 이후부터 공개 출시까지 — 제안

| 단계 | 산출물 | 통과 기준 |
|---|---|---|
| 대표 플레이 검증 | 생존 선택 하나와 그 결과가 이어지는 플레이 장면 | Director가 관계 상태 또는 사건 결과의 최소 규칙을 승인하고, 플레이어가 선택의 영향을 이후 장면에서 확인한다. |
| 출시 범위 결정 | 첫 공개판 기능·콘텐츠 목록, 포함할 모듈, 대상 플랫폼·배포 채널, 담당자 | Director가 범위와 출시 형태를 승인한다. 지원 환경·언어·성능 목표는 정해진 기준을 기록한다. |
| 25일 캠페인 알파 | 시작부터 승인된 실패 조건 또는 25일 결착까지 플레이 가능한 내부 빌드 | 승인한 활동·탐험·전투 범위에서 캠페인을 완주하고, 누적된 결정이 결착에 반영되는지 확인한다. 저장이 승인 범위에 포함되면 재실행 후 상태 복원과 읽기 실패 처리를 검증한다. |
| 베타 | 배포 방식으로 설치 가능한 테스트 빌드와 결함 목록 | 대표 지원 환경에서 설치·실행·종료와 합의한 성능 기준을 확인한다. 포함된 콘텐츠·언어·설정을 실기기에서 검수한다. 진행 차단, 재현 가능한 치명적 크래시, 저장 데이터 손실은 출시 후보 전 해결한다. |
| 출시 후보 | 버전과 커밋이 기록된 출시 패키지, QA 결과, 채널 제출물, 복구 절차 | 승인된 채널의 요건을 공식 자료와 대조하고 제출할 패키지를 그대로 설치해 검증한다. 업데이트나 재배포 시 복구 경로를 확인하고 Director가 공개 여부를 결정한다. |
| 공개 출시 | 승인된 채널에서 플레이어가 획득·설치할 수 있는 공개 빌드 | 공개 배포본의 버전·설치·실행을 확인하고 장애 접수 경로와 패치에 사용할 빌드 기준점을 기록한다. |

출시 날짜, 배포 채널, 대상 플랫폼, 첫 공개판 콘텐츠 범위와 성능 목표는 Director 검토 항목이다. Windows 개발 빌드는 현재 개발 환경에서 재현성을 확인하기 위해 제안한다. 일정은 하루 빌드의 구현·검증 비용을 확인한 뒤 산정한다.

## 공통 실행 규칙

각 작업은 목표, Owner, 범위, 미정 사항, 수락 조건과 승인 근거를 확인한다. Governance §36의 CURRENT / APPROVED 조건과 해당 Task의 TECH_SPEC **또는 Director 지시**를 따른다. 임시 테스트 데이터와 실제 Gameplay 결정을 구분한다. Codex는 통합과 공유 Runtime·공용 씬을 책임지며 Claude는 명시적으로 맡긴 독립 범위에서 참여한다. 구현, 테스트, 리뷰 및 main 통합을 별도로 기록한다.

## 정본화 전 검토

1. R0 기준선 검증과 R1~R7의 잠정 순서 및 범위를 승인할지.
2. 첫 식량 시연은 Director가 제시한 Morning 보급, Noon 외출·획득·배분 차단, Evening 복귀 후 반환 흐름을 따른다. 구체 이동 사례의 미정 규칙은 별도 확인한다.
3. Phase Coordination은 기술적 연결로 검토하고 실제 Gate와 새로운 Gameplay 완료 조건은 별도 명세로 둘지.
4. 위치 `docs/planning/IMPLEMENTATION_ROADMAP.md`와 제안 ID를 등록할지. Index는 위치·상태, Context는 현재 작업·차단 요인을 안내한다.
5. R2에서 Director가 시연한 별도 브랜치의 구현 중 현행 Owner와 부합해 재사용할 범위.

## 식량 이동 선행 검증

R2 시연은 `acee780` 기반의 별도 작업트리 `codex/food-flow-current-main`에서 검증한다. `5b1c283`의 시연 씬·스크립트·테스트를 가져왔으며, 현재 main의 Time·Check 코드와 프로젝트 설정을 기준으로 삼았다. Evening 진입만으로 식량이 이전되지 않고 명시적 복귀 확인 뒤에만 공용 창고로 들어가는지를 실제 DayCycle을 사용하는 EditMode 테스트로 확인한다.

2026-12-06 재검증에서 EditMode 40/40이 통과했다. Windows 시연에서는 공용·개인 식량이 초기 5/0, Morning 지급 후 3/2, 외출 중 추가 지급 거절 후 3/2, 탐험 획득과 Evening 진입 후 3/3, 복귀 확인 후 6/0으로 바뀌었다. 복귀 재요청에서도 6/0을 유지했다. 로컬 증거는 `food-flow-verified/editmode.xml`과 `food-flow-verified/windows/Downfall-FoodFlow.exe`다.

첫 하루 빌드는 `DayOneSurvival`에서 공용·개인 식량과 외출 상태를 관리하고, 선행 시연의 지급 실패·수량 보존·복귀 재시도 사례를 통합 테스트에 반영했다. Morning 전용 보급과 수동 복귀 버튼은 시연 조건이다. 정식 지급 제약과 탐험 복귀 판정은 Director 검토가 필요하다.

## 첫 하루 시연의 통합 판정 기준

| 확인할 동작 | 확인할 결과 |
|---|---|
| Morning에 A에게 식사 1개 지급 후 B에게 외출용 식량 2개 지급 | 공용 5 → 4 → 2. 외출용 식량은 B의 개인 소지품에만 들어간다. |
| Noon에 B 외출 후 추가 지급 시도, 이어 식량 1개 획득 | 추가 지급을 거절해 공용 2를 유지한다. 획득한 식량으로 B의 개인 식량만 2 → 3이 된다. |
| Evening 진입, 복귀 확인 및 복귀 재요청 | 확인 전에는 B가 부재 상태이고 수량은 공용 2·개인 3이다. 확인 후 공용 5·개인 0이며, 재요청에도 수량은 그대로다. |
| Night 완료 후 Day 2 Dawn 진입 | 화면에 Day 2가 표시된다. EditMode에서 초기 허기 A 2·B 0이 A 식사 적용 후 4·0, 다음 날 Dawn에 3·-1로 바뀌는지 검사한다. 부재자의 Dawn 감소와 하한은 별도 사례로 확인한다. |

위 수량과 생존자 A/B는 검증용 데이터다. 실제 탐험에서 **무슨 행동 또는 결과가 복귀를 확정하는지**, 그리고 **귀환 확정과 식량 귀속이 어느 순서로 처리되는지**가 정식 연동에 필요한 결정이다. 기술 검토안은 탐험 쪽에서 복귀 확정을 전달하고, Inventory / Storage가 확정된 생존자의 식량 이전을 한 번 처리하는 방식이다.

Windows 개발 빌드에서 위 시나리오를 확인했고 EditMode 44/44가 통과했다. 상세 증거는 [하루 생존 빌드 보고서](REPORT_Day_One_Survival.md)에 있다.

## 다음 검토

**RECOMMENDED · 배급 선택의 후속 장면.** 현재 아침 수동 식사에서 같은 생존자에게 지급한 경로와 Morning을 지급 없이 끝낸 경로를 비교한다. Director가 후속 장면, 등장인물, 발생 시점과 관찰 가능한 결과 하나를 정하면 같은 초기 데이터로 두 경로를 재현한다. 식사 성공과 미지급 기록을 입력으로 사용하고, 후속 반응은 승인된 관계 또는 사건 계약을 통해 적용한다.

**ALTERNATIVE · 기존 사건 원안 정합화.** [품속의 통조림](../../Wiki/05_Events/by_day/Day_any/EVT_A005_CanInPocket.md)은 배급과 코즈믹 호러를 연결하는 참고 원안이다. 원안의 레이첼·주방·Day 하한·전일 배급·판정·기억 플래그 및 허기 효과가 필요하다. 차이는 Director와 사건 Owner 검토를 거친다. [프로젝트 인덱스의 Event Domain](../PROJECT_INDEX.md#21-event-domain)은 원안의 Authority를 미검토 상태로 두고 사건 계약을 선행 과제로 지정한다.

대표 장면의 통과 기준은 동일한 초기 조건에서 플레이어 선택에 따라 후속 장면에서 관찰할 수 있는 차이가 생기고, 실제로 성공한 배급만 그 차이에 기여하며, 같은 결과가 중복 적용되지 않는 것이다. 허기와 식량 변경은 기존 Owner 경계를 따른다. 등장인물의 반응, 관계 변화량, 발생 Phase, 사건 발생 조건은 `DIRECTOR_REVIEW_REQUIRED`다.
