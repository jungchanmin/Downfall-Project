---
id: MECH_Combat_Action_Runtime_System
title: Downfall Combat Action Runtime System
type: mechanic
authority: CURRENT
status: APPROVED
version: 1.1.1

parent:
  - MECH_Combat_Action_System

references:
  - MECH_Combat_System
  - MECH_Combat_Positioning_System
  - MECH_Monster_AI
  - TECH_SPEC_ClawLunge_Recent_Action_Context
  - MECH_Encounter_Resolution_System
  - MECH_Combat_Status_Effect_System
  - DATA_Monster_Action_Catalog

summary: >
  Combat Action의 전투 중 Runtime State, Round 기반 Cooldown,
  Prepared Action, Reactive State, Latest Player Action Context,
  Telegraph 연계, Fizzle, 사용 이력 및 Runtime Cleanup을 정의한다.

tags:
  - mechanic
  - combat
  - action
  - runtime

keywords:
  - Action Runtime
  - Cooldown
  - Prepared Action
  - Telegraph
  - Fizzle
  - Last Used Round
  - Activation

last_updated: 2026-11-13
---

# Downfall Combat Action Runtime System

## 1. Purpose

본 문서는 Combat Action Definition과 전투 중 Runtime State를 분리하고,
Cooldown, Prepared Action, Reactive State, Telegraph 연계, Fizzle, Action History와 Runtime Cleanup의 공통 계약을 정의한다.

개별 Action의 Damage, Check Requirement, Positioning 규칙, AI Profile 수치와 Telegraph 문장은 확정하지 않는다.

---

# 2. Ownership

본 시스템이 소유하는 영역:

```text
Action Runtime State
Cooldown Lifecycle
Last Used Round
Usage Count
Prepared Action Runtime / Prepared Target
Prepared Requirement Revalidation
Fizzle
Runtime Action Lock
Cooldown Fallback
Reactive State creation / lifecycle / trigger count / consumption
Reactive expiration / resolution eligibility revalidation / cleanup
Combat End Cleanup
Combat Log Event Boundary
```

본 시스템이 소유하지 않는 영역:

```text
Action Definition / Action Effect
Damage Formula / Check Formula
Monster AI Weight / AI Profile
개별 Reactive Trigger 조건 / Counter Effect
Position Rules / Status Definition
Encounter Resolution
R18-specific Rules
Save Schema
```

---

# 3. Definition vs Runtime

Action Definition은 Action ID, Role, Tier, Threat, Requirements, Cooldown Value,
Telegraph Metadata, Prepared Trigger Metadata와 Effects 같은 정적 정보를 제공할 수 있다.

Runtime은 Cooldown Remaining, Last Used Round, Usage Count, Prepared State / Prepared Target,
필요한 Reactive State / Trigger Reservation과 Temporary Lock 같은 전투 중 상태다.
Reactive와 Prepared는 별도 상태이며 Reactive 개념은 §23.1과 §26을 따른다.

Definition에 현재 Cooldown이나 Prepared 상태를 저장하지 않는다.
개별 정의와 값은 Action Definition / Data Owner가 소유한다.

---

# 4. Cooldown — Round Contract

Director 승인: `Cooldown Unit = Round`.

Cooldown N은 Action 사용 이후 **N개의 완전한 Round 동안** 해당 Action을 다시 사용할 수 없음을 의미한다.

```text
Cooldown = 1
Round 3: Action 사용
Round 4: 사용 불가
Round 5: 사용 가능

Cooldown = 2
Round 3: Action 사용
Round 4: 사용 불가
Round 5: 사용 불가
Round 6: 사용 가능
```

---

# 5. Cooldown Tick / Ready Condition

사용 직후 Cooldown을 등록하고, 이후 완전한 Round가 경과할 때마다 1씩 감소한다.
사용한 Round의 남은 부분은 차단해야 하는 완전한 Round로 계산하지 않는다.

```text
Cooldown Remaining == 0 → Cooldown 관점에서 사용 가능
Cooldown Remaining > 0  → 사용 불가
```

Tick 이벤트 이름과 구현 순서는 TECH_SPEC가 정한다.
어떤 구현도 위 CD1 / CD2 예시와 N개의 완전 Round 차단 의미를 바꿀 수 없다.

---

# 6. Cooldown vs AI Weight

```text
Cooldown = 사용 가능 여부
AI Weight = 사용 가능한 Action 중 선택 선호도
```

Cooldown이 종료됐다고 AI가 해당 Action을 반드시 선택하지 않는다.
Runtime은 Cooldown 상태와 Eligibility 결과를 제공하며 Monster AI는 선택을 담당한다.

---

# 7. Last Used Round / Usage History

각 Runtime Action은 필요할 경우 `last_used_round` 개념을 가질 수 있다.
Cooldown Fallback, 행동 이력 추적, 디버깅과 플레이어 패턴 분석을 지원한다.

Usage Count와 Temporary Lock도 Runtime State다. 정확한 필드명은 TECH_SPEC가 정한다.

---

# 8. Runtime and Combat Log

```text
Action Runtime → authoritative runtime state
Combat Log → 기록 / UI / 디버깅 / 재현 보조
```

Last Used Round, Cooldown과 Prepared State는 Runtime이 소유한다.
Combat Log는 동일 사건을 기록할 수 있으나 Gameplay State의 Source of Truth가 아니다.

---

# 9. No Available Action Fallback

정상 Eligibility 이후 사용 가능한 Action Candidate가 하나도 없으면 Fallback을 수행할 수 있다.

```text
Available Action Candidates = 0
```

모든 공격 Action이 Cooldown이라는 이유만으로 즉시 Override하지 않는다.
이 규칙의 목적은 Monster Activation의 교착을 방지하면서 Cooldown 패턴을 유지하는 것이다.

---

# 10. Cooldown-only Candidate

Fallback 후보는 Cooldown만 아니었다면 현재 실행 가능한 Action으로 제한한다.

예를 들어 Target, Position, Required Status, Required Equipment, Encounter State와
다른 Runtime Lock 조건이 모두 유효하고 `Cooldown active`만 유일한 실패 이유여야 한다.

Strong / Signature Action도 이 조건을 충족할 때만 후보가 될 수 있다.
예를 들어 Death Roll이 Cooldown 중이고 Target에 ST_Bound가 없다면 Override 대상이 아니다.
Fallback은 Action Requirement나 Prepared 조건을 무시하지 않는다.

---

# 11. Cooldown Override Selection

Cooldown-only Candidate가 하나 이상이면 가장 오래전에 사용된 Action을 우선 복구한다.

```text
oldest last_used_round
↓
해당 Action의 Cooldown = 0
↓
후보군 복귀
↓
일반 AI Selection 재수행 가능
```

Never-used Action은 기본적으로 가능한 가장 오래된 이력으로 취급해 우선 복구 후보가 될 수 있다.
동률의 정확한 Tie-break는 TECH_SPEC에서 정한다.

일반 후보도 Cooldown-only 후보도 없는 경우의 최종 처리는 `UNDEFINED REQUIREMENT`다.
정의되지 않은 대체 행동이나 조건 무시를 임의로 만들지 않는다.

---

# 12. Prepared Action Creation

Prepared Action은 단순한 Action 선택 시점이 아니라,
**선행 Action Resolution 성공과 Prepared Trigger 조건 충족 이후** 생성한다.

```text
Grab 성공
↓
ST_Bound 적용
↓
Death Roll Trigger 만족
↓
Telegraph 발생
↓
Prepared Action 생성
```

Grab 실패 시 Prepared Action을 생성하지 않는다. 이 흐름은 개념 예시이며 개별 Action Definition을 승인하지 않는다.

---

# 13. Telegraph / Prepared Relationship

Director 승인 기본 규칙:

```text
One Telegraph ↔ One Prepared Action
```

하나의 Telegraph는 기본적으로 하나의 특정 Prepared Action을 뜻한다.
같은 Telegraph에서 파훼법이 다른 강기술을 무작위 선택하는 구조를 기본 패턴으로 사용하지 않는다.

Telegraph는 Gameplay Information이다. 위험 행동 준비를 인지하고, 경험을 통해 패턴을 배우며,
파훼 여부와 Risk / Reward를 판단할 수 있게 한다.

---

# 14. Telegraph Presentation

Director 승인: 최소형 Telegraph를 기본으로 한다. Core의 요구는 `Telegraph must be perceivable`이다.
정확한 파훼법을 텍스트나 정답 UI로 직접 설명할 필요는 없다.

Narration, Short Combat Log, Animation, Sound, Visual Cue 등을 사용할 수 있다.
구체 Presentation과 문장은 해당 Owner가 소유한다.

---

# 15. Prepared Capacity / Priority

Simple Monster AI 기준 기본값은 `Max Prepared Action = 1`이다.
한 Monster가 동시에 여러 Prepared Strong Action을 쌓지 않는다.
Advanced AI 예외는 명시적 Extension으로만 허용하며 상세는 후속 검토한다.

```text
Monster Activation
↓
Prepared Action exists?
├─ YES → Prepared evaluation
└─ NO → Normal Action Selection
```

Prepared Action을 일반 Weighted Random 후보군에 다시 넣지 않는다.
다음 유효 Activation은 Prepared Action Execute 또는 Fizzle로 소비된다.
Prepared를 유지하면서 다른 일반 Action을 선택하지 않는다.

---

# 16. Prepared Target Lock

Prepared Action은 기본적으로 Target Lock을 가진다.
다음 Activation에서 다른 참가자를 임의로 Target으로 바꾸지 않는다.

Target이 Escape, Death, Removal, Untargetable, Invalid State 등으로 유효하지 않으면 Fizzle한다.
새 Target을 즉시 찾지 않는다.

---

# 17. Prepared Requirement Revalidation

Prepared Action 실행 직전에 모든 필수 Requirement를 다시 검사한다.
예를 들어 Death Roll이 Target의 ST_Bound를 요구한다면 다음 Activation에 해당 조건이 여전히 유효한지 확인한다.

Target, Status, Position, Equipment, 실행 가능 상태와 다른 조건의 판단은 각 Requirement Owner가 제공한다.
필수 Requirement가 유효하면 Action을 실행하고 실제 Damage, Check, Status, Position은 Combat / Action Resolver가 처리한다.

---

# 18. Eligibility vs Penalty

모든 불리한 상태가 Prepared Action을 취소하지 않는다.

```text
Eligibility = false → Fizzle
Action remains eligible but penalized → Execute with penalty
```

개념 예시로 Action 자체가 불가능한 경우와 불이익을 받아도 실행 가능한 경우를 구분한다.
Stun / Stagger의 실제 효과나 밸런스를 여기서 확정하지 않는다.
AI와 Runtime은 특정 Status 이름을 하드코딩하지 않고 Owner의 Eligibility 결과를 소비한다.

---

# 19. Fizzle

Required Target이 무효이거나, 필수 Status / Position / Equipment가 사라지거나,
Monster가 실행할 수 없거나 다른 필수 조건이 깨져 Eligibility가 실패하면 Fizzle한다.

```text
Prepared Action Fizzle
+
Monster Activation Consumed
```

Monster는 같은 Activation에 다른 Action을 선택하지 않는다.
Telegraph 파훼로 Monster 행동을 잃게 하여 플레이어에게 Free Advantage Window를 제공한다.

---

# 20. Fizzle Cooldown

Director 승인 기본값: `Default Fizzle Cooldown = Full Cooldown`.
Prepared Strong Action이 Fizzle해도 정상적인 전체 Cooldown을 등록한다.
이는 파훼 보상을 강화하고 즉시 재준비를 막으며 패턴 학습을 지원한다.

Action-specific override는 허용할 수 있다. 구체 Override Data는 Action Definition / Data Layer가 소유한다.

```text
Prepared Fizzle 확정
↓
기본 Full Cooldown 등록 (승인된 Action-specific override가 있으면 적용)
↓
Activation consumed
```

---

# 21. Normal Execution Cooldown

정상적으로 Action Resolution이 완료된 후 해당 Action의 Cooldown을 등록한다.
Action Definition에서 제공한 정상 Cooldown을 적용한다.

정확한 이벤트 순서는 TECH_SPEC에서 정의하되 사용한 Action이 동일 Activation에서 다시 사용 가능해지지 않게 한다.
Cooldown 값 자체가 없는 Action의 개별 데이터는 이 문서에서 새로 정하지 않는다.

---

# 22. Prepared Transition Lock

Prepared Action Pending 동안 플레이어가 자발적으로 Hostile → NonHostile 전환,
De-escalation 또는 Negotiation을 시작할 수 없다.

Prepared Action은 먼저 Execute 또는 Fizzle되어야 하며 그 후에 De-escalation Attempt가 가능하다.
Runtime은 Prepared 존재 여부를 Encounter에 제공하고 Encounter Owner가 전환 경계를 조정한다.

---

# 23. Forced Encounter End Exception

Player-initiated Transition Lock은 Monster Death, Encounter Forced End,
Scripted Interruption, Environment Collapse 또는 External Resolution에 따른 강제 종료까지 막지 않는다.

```text
Player-initiated transition = locked while Prepared Pending
Forced encounter termination = may override
```

정확한 외부 종료 규칙은 Encounter Owner가 소유한다.

---

## 23.1 Reactive State — Director Approved Minimum Contract

Reactive State는 상대 Action 중 특정 Trigger가 발생했을 때 Reactive Resolution을 수행할 수 있는 Combat Runtime 임시 상태다. `Reactive State ≠ Prepared Action`: Prepared는 Owner의 다음 Activation에서 Execute / Fizzle하지만 Reactive는 외부 Action Trigger를 따른다. 상태, 생성, Trigger 횟수 / 소비, 만료, Resolution 직전 Eligibility 재검증 및 Cleanup은 Action Runtime이 소유한다.

개별 Action Definition은 Trigger / Effect 의미를 제공한다. Damage / Check 공식, Position 규칙, Status 의미, AI Weight와 Action별 Counter Effect는 각 Owner가 소유하며 Runtime은 각 Owner의 Eligibility 결과를 소비한다. Reactive는 Prepared Trigger / Execute / Fizzle이 아니며 Prepared Target Lock, Capacity, Fizzle Cooldown, Transition Lock을 자동 상속하지 않는다.

개념적 Reactive State는 Source Action ID, Owner Participant, Trigger Type, Remaining Trigger Count, Created Round / Activation Context와 Expire Boundary를 가질 수 있다. 이는 Prepared와 별도 상태이며 C# DTO, enum, 직렬화 / Save Schema가 아니다. 정확한 표현은 TECH_SPEC가 정의한다.

## 23.2 Creation / Valid Attempt / Resolution Order

Reactive State는 Source Action Resolution이 성공적으로 완료된 뒤 생성할 수 있다. 첫 Consumer `SK_WaryStep`은 Setup Check 없이 정상 Activation에서 해결된 뒤 Counter Ready를 생성한다. WaryStep의 Trigger는 해당 Monster에 대한 Survivor의 유효한 Hostile Attack Attempt이며 공격 시점 Attacker가 Close여야 한다.

```text
상대가 Hostile Attack 선언
→ Target / Action / 기본 Eligibility 검증
→ 유효한 Attack Attempt 성립
→ Reactive Trigger 검사 및 해당 시도에 Trigger 소비 / Resolution 예약
→ 원 Action Resolution 완료
→ Reactive Eligibility 재검증
→ Counter Resolution 또는 취소
```

기본 Eligibility가 실패하여 원 Action이 invalid이면 Attack Attempt가 성립하지 않아 Reactive Trigger도 발생하지 않는다. 원 Action이 먼저 해결되고 Counter가 그 뒤에 해결된다. Counter는 원 Action을 선제 취소하는 Interrupt가 아니다. Trigger는 Hit가 아닌 Attempt 기준이므로 원 공격이 Miss해도 재검증을 통과하면 Counter를 해결할 수 있다.

## 23.3 Revalidation / Consumption

원 Action 해결 후 Counter 직전에 Reactive Owner가 여전히 유효하고 반격 가능하며 Triggering Attacker가 유효한지, Action별 Position 조건 및 다른 필수 Owner 제공 Eligibility가 유지되는지 재검증한다. Owner Death / Removal, Combat 종료, Owner가 반격 불가능한 상태 또는 필수 조건 실패 시 Counter를 취소한다. Status ID를 Runtime에 하드코딩하지 않는다.

WaryStep의 Attacker Close 조건은 Trigger 시점과 Counter 직전에 각각 확인한다. 예를 들어 Trigger 시 Close였더라도 원 Action 해결 후 Mid가 되어 조건이 실패하면 Counter를 취소한다. Position Owner의 결과를 소비한다.

WaryStep은 Trigger Count 1을 가진다. 첫 유효 Trigger에서 해당 Counter 시도에 소비되며, 이후 재검증 취소 또는 Counter Check Failure / Miss / Effect Failure가 발생해도 다시 사용할 수 없다. Count 1이면 먼저 해결 순서에 도달한 유효 Attacker만 Trigger하고 이후 Attacker는 같은 상태로 Counter하지 않는다. 별도 Priority System을 추가하지 않는다. 기본적으로 한 Action Attempt는 한 Trigger 기회이며 Multi-hit의 각 Hit마다 재발동하지 않는다. Action-specific override는 별도 승인한다.

## 23.4 Expiration / Activation / Cooldown

WaryStep Counter Ready는 Setup Resolution 후 시작하여 Owner의 다음 정상 Activation이 시작하기 직전에 미사용 상태가 만료된다. Counter는 다음 정상 Activation을 소비하지 않는다. Reactive Resolution은 Weighted Random, AI Profile, 일반 후보 선택이나 Fallback 선택을 수행하지 않고 Source Action이 정의한 Reactive Effect를 해결한다.

Source Action의 Cooldown은 정상 사용 / Resolution 시 기존 계약에 따라 등록한다. 이후 Counter Trigger만으로 같은 Source Action의 Cooldown을 다시 등록하지 않는다. Counter Resolution이 별도 Action ID를 가지지 않으면 별도 Cooldown도 만들지 않는다.

첫 Consumer인 WaryStep의 개별 Effect는 `DATA_Monster_Action_Catalog`가 제공한다. Counter Resolution에서 Combat Check 한 번을 요청하고 성공 시 Triggering Attacker에게 Damage만 요청하며, 별도 Status를 요청하거나 `SK_Bite`를 내부 호출하지 않는다. Damage와 Check Difficulty 같은 수치는 Balance 검토까지 보류한다. 이는 모든 Reactive Effect가 Combat Check 또는 Damage를 사용한다는 범용 규칙이 아니다.

## 23.5 Cleanup / Log / Host Authority

Combat 종료 시 Reactive State, Trigger Reservation과 전투 전용 Reactive Context를 폐기하고 다음 Encounter로 넘기지 않는다. 강제 Encounter 종료, Owner Death 또는 Participant Removal 등으로 유효하지 않은 상태는 제거할 수 있으며 Reactive State는 Combat 종료를 막지 않는다.

Combat Log는 Reactive State Created, Trigger Matched / Consumed, Resolution Started / Cancelled / Completed 및 State Expired 사건을 기록할 수 있다. Log는 Runtime State의 Source of Truth가 아니며 Event Schema는 TECH_SPEC가 정한다. 향후 Multiplayer에서 Trigger Confirm, Consumption, Cancellation을 포함한 Reactive Runtime은 Host Authoritative이고 Network Sync 상세는 TECH_SPEC 범위다.

## 23.6 ClawLunge Boundary

`SK_ClawLunge`는 Reactive Action이 아니다. 정상 Monster Activation에서 일반 AI 선택을 수행하며 Target Band는 Close + Mid다. 직전 Player Action에서 실제로 Close → Mid로 이동한 Survivor는 Target Eligibility 예외가 아니라 Target Preference 입력이다. 해당 Context가 없거나 최근 후퇴 대상이 없어도 현재 유효한 Close / Mid Target이 있으면 ClawLunge를 사용할 수 있다.

Monster–Survivor 쌍별 Engagement 상태, 이전 공격 대상 또는 AI Current Target을 최근 후퇴 판정에 사용하지 않는다. 각 Monster는 정상 Activation 시작 시 현재 교전 상황을 다시 평가한다.

### 23.6.1 Latest Player Action Boundary

Combat 전체에서 가장 최근에 정상 실행되고 종료 결과에 도달한 Player Action 하나를 기준으로 한다. 정상 Player Activation 또는 Action Economy를 소비했다면 성공, 실패, Fizzle 또는 실행 진입 후 취소 여부와 무관하게 새 Context를 발행한다. 실행 전에 거부된 선언, UI 취소, Passive, Monster Action과 Line Compression은 이 Context를 교체하지 않는다.

### 23.6.2 Movement Attribution

원 Player Action 시작 시 Close이고 원 Action Resolution 종료 시 Mid이며 Position 변경이 실제 적용된 Survivor를 Recent Close-to-Mid 집합에 포함한다. 원 Action의 직접 Movement와 직접 귀속된 Action Effect / Forced Movement를 포함하되 Reactive, Counter, Compression, 자동 처리와 별도 후속 Action 이동은 포함하지 않는다.

Positioning Owner가 실제 적용 결과, 전후 Band와 Movement Source를 제공한다. Action Runtime은 Positioning 규칙을 재정의하지 않고 해당 결과가 어느 Player Action에 귀속되는지 관리한다.

### 23.6.3 Pending / Latest Lifecycle

Action Runtime은 Combat마다 Pending Player Action Context와 Latest Player Action Context를 논리적으로 관리한다. Pending은 Monster AI에 공개하지 않는다. 원 Player Action의 이동 사실을 수집하고 연결된 Reactive / Counter Resolution까지 종료된 뒤 Latest Context를 한 번에 교체·공개한다. 원 Action과 Reactive 사이에는 다음 정상 Activation이나 일반 AI 선택을 시작하지 않는다.

Latest Context는 여러 Monster가 순차 Activation에서 독립적으로 읽으며 ClawLunge 사용이나 Target 평가로 소비하지 않는다. 다음 정상 Player Action 종료 시 이동이 없는 Context를 포함해 교체하고 Combat 종료 시 폐기한다. Combat Log를 Source of Truth로 사용하지 않는다.

최소 논리 정보는 Action 실행 식별, Player Action / Actor, 종료 결과, 영향받은 Survivor, 시작 / 종료 Band, 실제 적용 결과, Movement Source와 파생된 Recent Close-to-Mid 집합이다. 현재 Position, Status, Eligibility, AI Target / Weight, Action Definition과 정확한 C# DTO / Save / Network Schema는 이 Context가 소유하지 않는다. 상세 구현 경계는 `TECH_SPEC_ClawLunge_Recent_Action_Context`를 따른다.

---

# 24. Combat End Cleanup

Combat 종료 후 전투 전용 Action Runtime은 기본적으로 폐기한다.

```text
Cooldown Remaining
Prepared Action / Prepared Target
Temporary Lock
Combat Usage Count if combat-scoped
Reactive State / Reactive Trigger Reservation / Reactive Temporary Context
Pending / Latest Player Action Context
```

Cooldown을 다음 Encounter까지 유지하지 않는다.
Boss Phase 전환이나 동일 Combat 내부의 연속 Phase에서 Combat이 종료되지 않았다면 Runtime을 유지할 수 있다.
정확한 Combat / Encounter 경계는 Combat Owner가 제공한다.

---

# 25. Combat Log Events

Combat Log는 다음 사건을 기록할 수 있다.

```text
Action Used / Action Result
Cooldown Started / Cooldown Overridden
Telegraph Triggered / Prepared Action Created
Prepared Requirement Failed / Prepared Action Fizzled / Prepared Action Executed
Reactive State Created / Trigger Matched / Trigger Consumed
Reactive Resolution Started / Cancelled / Completed / State Expired
```

로그는 플레이어 전투 기록, QA, 재현, AI 결정 조사와 밸런스 분석에 활용할 수 있다.
필요하면 AI Debug Log와 분리한다. Logging Schema는 TECH_SPEC가 정의한다.
로그는 Runtime State의 권위 있는 원본이 아니다.

---

# 26. Runtime State Concept

Action Runtime이 가질 수 있는 개념:

```text
Action ID
Cooldown Remaining
Last Used Round
Usage Count
Temporary Lock
```

Monster / Participant 단위 Prepared Runtime이 가질 수 있는 개념:

```text
Prepared Action ID
Prepared Target
Prepared Trigger Source
Prepared Created Round
```

별도 Reactive Runtime 개념은 §23.1의 Source Action ID, Owner, Trigger Type,
Remaining Trigger Count, Created Context와 Expire Boundary를 따른다.

이는 Data Contract의 개념이며 정확한 C# Schema는 TECH_SPEC가 정의한다.

---

# 27. Monster AI / Action Runtime Boundary

Action Runtime은 Eligibility / Cooldown / Prepared 데이터를 제공하고 Monster AI는 Action을 선택한다.

AI는 `Prepared Action present?`, `Action available?`, `Cooldown active?`를 소비한다.
Cooldown을 직접 감소시키거나 Prepared Runtime을 직접 생성 / 삭제하지 않는다.
Cooldown과 Prepared Action을 Monster AI State에 중복 저장하지 않는다.

---

# 28. Position / Status / Encounter Boundary

Prepared Requirement나 Eligibility는 Distance / Position과 Status를 참조할 수 있다.
Positioning 규칙은 본 시스템이 소유하지 않는다. Positioning Owner는 `MECH_Combat_Positioning_System`이다.

예를 들어 Target의 ST_Bound 유효성은 Status / Requirement Owner가 제공한다.
Status 의미, Duration, Removal을 Runtime에서 재정의하지 않는다.

Prepared Action은 Hostile Combat Context에서 사용된다.
Encounter State / Intent / Escalation은 `MECH_Encounter_Resolution_System`이 소유한다.

---

# 29. Save / Multiplayer / Optional Boundary

Action Runtime의 Save 방식은 Save System이 소유한다. Encounter 중 Save가 Combat Runtime 복원을 지원한다면 필요한 Cooldown, Prepared State와 Reactive State / Trigger Reservation도 저장 대상 후보에 포함할 수 있다. Reactive State를 모든 Save에서 항상 저장해야 한다는 규칙은 아니다.
본 Contract는 Save Schema를 정의하지 않는다.

향후 Multiplayer에서 Action Runtime State는 Host Authoritative다.
Client는 Cooldown Override, Prepared Creation / Fizzle 또는 Reactive Trigger Confirm / Consumption / Cancellation을 최종 확정하지 않는다.
정확한 Sync 방식은 TECH_SPEC가 소유한다.

Core Runtime은 R18 전용 규칙이나 문서에 의존하지 않는다. Optional Module은 Core 계약을 사용할 수 있다.

---

# 30. Stability Rule

다음은 일반적으로 Core Contract 수정이 필요하지 않다.

- Action별 Cooldown 값 조정
- Telegraph 문장 변경
- 특정 Strong Action 추가
- Prepared Requirement 변경
- Action-specific Fizzle Cooldown override
- 승인된 Action별 Reactive Trigger 조건, Trigger Count, Counter Effect 또는 Expire Boundary 변경

다음은 Core Contract 검토가 필요하다.

- Cooldown 의미 또는 단위 변경
- Prepared Action 우선 처리 변경
- Fizzle 시 Activation 소비 변경
- Prepared Target Lock 제거
- Telegraph ↔ Prepared 1:1 기본 규칙 변경
- Prepared Transition Lock 또는 Runtime Ownership 변경
- Reactive Resolution의 원 Action 이후 기본 순서 변경 또는 Reactive를 정상 Activation으로 취급
- Reactive와 Prepared 통합, Trigger 소비 기본 의미 변경 또는 Combat 종료 후 Reactive 유지

---

# 31. Open Items / Documentation Impact

일반 Action Runtime의 정확한 DTO / Save / Network Schema, Action별 Cooldown 값, Fallback Tie-break와
Advanced multiple-prepared 예외는 후속 작업이다. WaryStep Counter Damage / Check / Status와 개별 효과,
ClawLunge Target Preference의 정확한 AI Weight와 지능별 차이는 후속 AI Profile / Balance 작업이다.

---

# 32. Final Principle

Action Runtime System의 목적은 개별 Action의 효과나 AI 선택을 소유하는 것이 아니다.

> 전투 중 Action 상태를 일관되게 관리하고, 플레이어가 Telegraph에 대응한 결과와
> Cooldown·Prepared Action·Reactive State의 약속을 신뢰할 수 있도록 하는 것

이다.
