---
id: TECH_SPEC_ClawLunge_Recent_Action_Context
title: ClawLunge Recent Player Action Context Technical Specification
type: technical_specification
authority: CURRENT
status: APPROVED
version: 1.0.0

parent:
  - MECH_Combat_Action_Runtime_System

references:
  - MECH_Combat_Positioning_System
  - MECH_Monster_AI
  - DATA_Monster_Action_Catalog

summary: >
  SK_ClawLunge의 Close / Mid Target 범위와 최근 Player Action의
  Close → Mid 이동을 Target Preference로 제공하는 Combat Runtime 계약을 정의한다.

last_updated: 2026-11-13
---

# ClawLunge Recent Player Action Context Technical Specification

## 1. Approval and Scope

Director는 2026-11-13에 `A4 / B1 / C1 / D1 / E1 / F1` 결정 세트를 승인했다.
이 명세는 해당 결정을 구현 가능한 Owner 경계로 고정한다.

이 명세는 다음을 승인하지 않는다.

- Monster–Survivor 쌍별 Engagement 상태
- 전투 / 후퇴 Action 분류 enum
- Target Preference의 정확한 Weight 또는 강제 우선순위
- ClawLunge Damage, Cooldown, Tier, Threat 또는 Check Requirement 수치
- Save / Load Schema, Network DTO 또는 구체 C# API
- Monster Action Catalog 전체의 `CURRENT / APPROVED` 승격

## 2. Approved ClawLunge Meaning

`SK_ClawLunge`는 정상 Monster Activation에서 일반 Monster AI 선택을 거치는
Single Enemy Attack이다. Reactive Action이 아니며 Monster와 Target의 Position을
직접 변경하지 않는다.

ClawLunge의 Target Band는 `Close + Mid`다. 직전 Player Action에서 실제로
`Close → Mid`로 이동한 Survivor는 새로운 Target Eligibility를 얻는 것이 아니라
ClawLunge Target Preference의 입력이 된다. 최근 후퇴 대상이 없거나 해당 Context가
없어도 현재 유효한 Close 또는 Mid Target이 있으면 ClawLunge를 사용할 수 있다.

Monster–Survivor 쌍별 Engagement 상태, 이전 공격 대상 또는 AI Current Target을
이 판정의 근거로 사용하지 않는다. 각 Monster는 자신의 정상 Activation 시작 시
현재 교전 상황과 공격 가능한 Target을 다시 평가한다. 여러 Monster의 Activation은
순차적으로 해결되며 앞선 Action 결과는 다음 Monster의 재평가에 반영된다.

## 3. Latest Player Action Boundary

Combat 전체에서 가장 최근에 정상 실행된 Player Action 하나를 기준으로 한다.
정상 Player Activation 또는 Action Economy를 소비하고 종료 결과에 도달한 Action은
성공, 실패, Fizzle 또는 실행 진입 후 취소 여부와 무관하게 새로운 기준 Action이 된다.

Requirement 또는 Target 검증 실패로 실행 전에 거부된 선언, UI 선택 취소,
Action Economy를 소비하지 않은 잘못된 입력, Passive, Monster Action과
Line Compression은 Latest Player Action을 교체하지 않는다.

Monster Action은 이 Context를 교체하지 않는다. 다음 정상 Player Action이 종료될 때까지
여러 Monster가 같은 Latest Context를 독립적으로 읽을 수 있다.

## 4. Movement Attribution

최근 후퇴 Target Preference 대상은 다음 조건을 모두 만족한 Survivor다.

```text
원 Player Action 시작 Band = Close
+
원 Player Action Resolution 종료 Band = Mid
+
Position 변경이 실제 적용됨
```

원 Player Action의 직접 Movement와 원 Action Effect에 직접 귀속된 강제 Movement를
포함한다. 실패하거나 차단된 이동 요청, 연출 / Log에만 존재하는 이동, 시작과 종료 Band가
같은 이동은 포함하지 않는다. 하나의 Action이 여러 Survivor를 이동시키면 각 Survivor를
독립적으로 판정한다.

`Close → Mid → Close`는 종료 Band가 Close이므로 최근 후퇴로 보지 않는다.
`Close → Mid → Far`는 종료 Band가 Far이며 현재 ClawLunge Target Range 밖이다.
`Mid → Close → Mid`는 Action 시작 시 Close가 아니므로 최근 후퇴로 보지 않는다.

Counter, Reactive Resolution, Line Compression, Round 자동 처리, Monster Action 및
별도 후속 Action의 이동은 원 Player Action 이동에 포함하지 않는다.

## 5. Runtime Lifecycle and Ordering

Action Runtime은 Combat마다 `Pending Player Action Context`와
`Latest Player Action Context`를 논리적으로 관리한다.

```text
Player Action 시작
→ 시작 Position Capture
→ 원 Player Action Resolution과 직접 귀속 이동 수집
→ 연결 Reactive / Counter Resolution 해결 또는 취소
→ 전체 Resolution Chain 종료
→ Latest Player Action Context를 원자적으로 교체·공개
→ 다음 정상 Activation
```

Pending Context는 Monster AI에 공개하지 않는다. Context의 이동 내용은 원 Player Action의
시작 / 종료 결과로 계산하지만, Latest Context는 연결된 Reactive 처리까지 끝난 뒤 공개한다.
원 Action과 Reactive 사이에서 다음 정상 Monster Activation이나 일반 AI 선택을 시작하지 않는다.

Reactive가 Target을 제거하거나 Position을 변경해도 원 Player Action의 과거 이동 기록을
수정하지 않는다. 현재 생존, 참가, Status, Position과 Target 가능 여부는 다음 Monster
Activation의 교전 상황 재평가에서 처리한다. Resolution Chain 중 Combat이 종료되면
Pending Context를 폐기한다.

Latest Context는 ClawLunge 사용 또는 Target 평가로 소비하지 않는다. 다음 정상 Player Action이
종료되면 이동이 없는 빈 Context를 포함해 새 Context로 교체한다. Combat 종료 시 폐기하며
다음 Encounter로 넘기지 않는다.

## 6. Minimum Logical Runtime Data

구체 DTO 또는 직렬화 형식을 강제하지 않으며 다음 사실을 논리적으로 제공한다.

- Action 실행 식별자 또는 순번
- Player Action ID와 수행 Survivor ID
- 원 Action Resolution 경계와 종료 결과
- 영향을 받은 Survivor ID
- 원 Action 시작 Band와 Resolution 종료 Band
- 실제 적용된 Position 결과
- Direct Movement / Original Action Effect Movement / Original Action Forced Movement 구분
- 파생된 Recent Close-to-Mid Survivor 집합

Context는 현재 Position, Status, Target Eligibility, AI Current Target, 최종 Target,
계산된 Weight, Cooldown, Action Definition 또는 Combat Log Text를 복제하지 않는다.
Combat Log는 Runtime State의 Source of Truth가 아니다.

Context가 없거나 Recent Close-to-Mid 집합이 비어 있으면 Target Preference를 적용하지 않을 뿐,
ClawLunge의 Close / Mid Target Eligibility를 제거하지 않는다.

## 7. Ownership

`MECH_Combat_Positioning_System`은 현재 Band와 실제 적용된 Position 변경의 성공 / 실패,
전후 Band 및 Movement Source를 제공한다. ClawLunge Target Preference를 결정하지 않는다.

`MECH_Combat_Action_Runtime_System`은 Player Action 경계, Pending / Latest Context,
Movement의 Action 귀속, Context 발행·교체·폐기와 Recent Close-to-Mid 파생 결과를 소유한다.

`MECH_Monster_AI`는 Activation 시작 시 교전 상황 재평가, Action 후보 구성,
ClawLunge 선택, Recent Context를 이용한 Target Preference와 실행 직전 Target 재검증을 소유한다.
정확한 Weight, 지능별 차이와 동률 처리는 후속 AI Profile / Balance 범위다.

`DATA_Monster_Action_Catalog`는 ClawLunge의 정적 Definition과 Runtime Context 참조만 보유한다.
Runtime History, 최근 Target ID 또는 계산된 Preference를 Definition에 저장하지 않는다.

## 8. Verification Requirements

후속 구현은 최소한 다음을 검증해야 한다.

1. 일반 Close Target만 있어도 ClawLunge를 사용할 수 있다.
2. 이동하지 않은 Mid Target도 ClawLunge를 사용할 수 있다.
3. 최근 `Close → Mid` 대상이 Target Preference 입력에 포함된다.
4. 다음 Player Action에 해당 이동이 없으면 이전 Preference가 교체된다.
5. 여러 Monster가 같은 Latest Context를 순차적으로 읽을 수 있다.
6. 앞선 Monster가 Target을 제거하면 다음 Monster가 재평가한다.
7. Reactive / Counter / Compression 이동은 Recent 집합에 포함되지 않는다.
8. Reactive 이후 현재 Far인 Target은 ClawLunge Target에서 제외된다.
9. Context가 없어도 일반 Close / Mid Target으로 ClawLunge를 사용할 수 있다.
10. Combat 종료 시 Pending / Latest Context를 폐기한다.
