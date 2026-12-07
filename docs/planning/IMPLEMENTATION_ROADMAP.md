---
id: TECH_Unity_Implementation_Roadmap
title: Downfall Unity Implementation Roadmap
type: planning
authority: CURRENT_CANDIDATE
status: REVIEW
version: 0.2.0
last_updated: 2026-12-07
---

# Unity Implementation Roadmap — 정본화 검토 초안

## 목적과 지위

시간 흐름을 출발점으로 실제 플레이할 수 있는 하루 루프를 작게 완성한다. 이 문서는 개발 순서와 게이트의 제안이며 Gameplay 규칙의 정본이나 개별 작업의 구현 승인이 아니다. 로드맵 승인이 미정 규칙이나 후속 구현을 자동 승인하지 않는다. 정본은 `docs/PROJECT_INDEX.md`가 가리키는 Owner, 현황은 `docs/CONTEXT_CURRENT.md`를 따른다. 문서 ID는 검토 후보이다.

## 기준 상태 — 2026-12-03

- Unity 프로젝트와 DayCycle: PR #44는 2026-12-03 main에 병합됐다(CLOSED/MERGED, head `729e4f6`). 승인된 DayCycle 기술 명세와 구현, 8개 EditMode 테스트가 main에 있다. 이후 1d12 Check 시스템(PR #50)과 Combat Monster Action 기록(PR #52)도 병합됐다. 최신 main에서의 EditMode 재실행 결과는 별도 확인이 필요하다.
- main의 승인된 계약: `MECH_Inventory_Storage_System`, `MECH_Survival_Meal_System`, `MECH_NPC_Stats_System`, `MECH_Time_System`, `MECH_Resource_System`. 계약 문서의 병합과 게임 구현을 구분한다.
- Food 소비 실험은 로컬 `codex/food-spend-prototype`에 보존한다. 임시 식량 3과 반복 소비는 게임 규칙이 아니며 정식 구현으로 채택하지 않는다. 테스트와 UI 접근법은 참고할 수 있다.
- 기존 Combat과 Unity 설정 변경을 보존한다. 미승인 AI 패키지는 baseline에서 제외하고 LEGACY DayCycle은 유지한다.

## 단계와 게이트 — 제안

| 단계 | 목표와 Unity에서 확인할 결과 | 진입 조건 | 완료·인계 조건 |
|---|---|---|---|
| R0 기준선 | DayCycle 씬을 열고 Phase를 진행한다 | 최신 main(PR #44 병합 완료), 필수 검사 확인 및 기존 변경 보존 | 현재 head의 EditMode 결과와 화면 확인을 기록하고 검토 후 병합; main SHA와 복구 경로 기록 |
| R1 Phase 연결 | 시간 상태와 완료 요청의 연결을 검토한다 | R0, Time Owner 및 기술 설계 검토 | 각 시스템의 조건을 Time에 복제하지 않음; 범용 Gate 구현은 별도 승인 전 제안 |
| R2 위치별 보관 | Morning 보급 → Noon 외출 중 지급 차단·개인 식량 획득 → Evening 복귀 판정 후 반환을 화면으로 확인한다 | R0, Inventory / Storage 및 Resource Owner, Director의 Phase·위치 결정의 Owner 정합화, 작업별 기술 설계 | 위치별 단일 수량, 외출 중 지급 거부, 획득 귀속 및 복귀 확인 후 반환을 검증; 실제 탐험·사망·기벽의 미정 조건은 임시 판정과 구분 |
| R3 생존자 상태 | 임시 생존자와 허기 상태를 확인한다 | R0, NPC Stats 및 Survival / Meal Owner, 최소 Roster 범위 결정 | 내부 허기 범위 검증; 표시 구간·실제 캐릭터 데이터가 미정이면 확정하지 않음 |
| R4 식사 배분 | 공용 보관소의 식량을 생존자에게 배분한다 | R2·R3, Survival / Meal Owner, 작업에 필요한 미정 예외 결정 및 구현 승인 | 수동·자동 배분과 실패 시 상태 보존 검증; 미정 연속 효과·Starvation 수치 미구현 |
| R5 활동 기반 | 승인된 활동과 배정의 최소 흐름을 확인한다 | R1·R3, Activity 책임과 규칙 승인 | Phase 가용성·배정 효과를 승인 계약에 대조하고 테스트 |
| R6 일일 정산 | 승인된 Evening / Night 결과와 다음 날을 연결한다 | 관련 정산·Event 계약 및 선행 구현 | 처리 순서·Day 전환 검증; 미정 위험·효과를 만들지 않음 |
| R7 하루 검수 | Dawn부터 Night까지 승인된 상호작용을 연결한다 | 선택한 R1~R6의 구현과 통합 완료 | 자동 회귀·적절한 PlayMode 검증, Day 25 경계 및 Director 화면 검수 |

R1과 R2의 병렬 가능성 및 R5·R6의 순서는 후속 검토한다. 화면 결과는 목표이며 현재 존재하는 기능을 뜻하지 않는다.

## 공통 실행 규칙

각 작업은 목표, Owner, 범위, 미정 사항, 수락 조건과 승인 근거를 확인한다. Governance §36의 CURRENT / APPROVED 조건과 해당 Task의 TECH_SPEC **또는 Director 지시**를 따른다. 임시 테스트 데이터와 실제 Gameplay 결정을 구분한다. Codex는 통합과 공유 Runtime·공용 씬을 책임지며 Claude는 명시적으로 맡긴 독립 범위에서 참여한다. 구현, 테스트, 리뷰 및 main 통합을 별도로 기록한다.

## 정본화 전 검토

1. R0 우선과 R1~R7의 잠정 순서 및 범위를 승인할지.
2. 첫 식량 시연은 Director가 제시한 Morning 보급, Noon 외출·획득·배분 차단, Evening 복귀 후 반환 흐름을 따른다. 구체 이동 사례의 미정 규칙은 별도 확인한다.
3. Phase Coordination은 기술적 연결로 검토하고 실제 Gate와 새로운 Gameplay 완료 조건은 별도 명세로 둘지.
4. 위치 `docs/planning/IMPLEMENTATION_ROADMAP.md`와 제안 ID를 등록할지. Index는 위치·상태, Context는 현재 작업·차단 요인을 안내한다.
5. R0 통합 시 기존 Combat 미커밋 변경과 Index·Context 내용을 모두 보존할 방법.

## 다음 작업 후보

`DF-DEV-R0 Unity Baseline Integration`: 최신 main과 PR #44의 diff·검사·Unity 테스트를 검토하고 기존 로컬 작업을 보존하면서 승인된 DayCycle baseline을 통합한다. Director는 검증 후 조건부 병합을 승인했다. 테스트 실패나 범위 밖 변경은 해결 또는 보고한다.
