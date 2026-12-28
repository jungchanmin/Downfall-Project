# Downfall — Current Context Recovery

Last reviewed: 2026-12-29 (P0-A/B/C expedition prototype)

이 문서는 세션 복구용 현재 상태 요약이다. **Gameplay Rule의 Authoritative Owner가 아니다.** 최신 Director 지시와 `PROJECT_INDEX`가 가리키는 실제 Owner를 확인하고 충돌은 보고한다. 이 요약으로 Candidate를 승인하거나 구현 요구사항을 새로 만들지 않는다.

역할: `AGENTS.md` = 운영 규칙; `PROJECT_CHARTER` = 프로젝트 방향; `PROJECT_INDEX` = Authority 경로; `CONTEXT_CURRENT` = 현재 상태 복구; Owner 문서 = 정본 규칙; Git History = 변경 이력.

## Current Team Structure / AI Coordination

2026-12-12 Director 결정 DEC-2026-12-12-01에 따른 역할 분담은 [Charter §5](governance/PROJECT_CHARTER.md), 인계 절차는 [AGENTS.md §§7, 29](../AGENTS.md)를 따른다.

- Gemini Desktop(네온)은 설정·관계·대사·이벤트 본문을 창작한다.
- Antigravity(안티)는 기존 Argon의 창작 관리와 Sol·Claude의 관련 설계 검토 및 독립 QA를 승계한다. Creative_Workspace/에서 상세 분기, 조건·효과·확률 요구사항과 메커니즘 문서를 정리해 인계한다.
- GPT/Codex는 전체 개발 계획과 우선순위 제안, 데이터 구조, Unity·C# 구현, 자동 테스트와 빌드를 주관한다.
- Director가 최종 결정한다. 과거 작성·승인 이력과 기존 Owner를 보존한다. 신규 설정·규칙은 승인 여부를 확인하고 충돌은 Director에게 보고한다.

병행 작업 시 파일별 편집 담당자를 정하고 변경 요청은 담당자에게 인계한다. 별도 승인된 안티의 Git 작업은 전용 브랜치와 작업 트리에서 진행한다. Codex의 검증 결과와 안티의 독립 QA에는 검토한 빌드 또는 소스 기준을 명시한다.

원본 `claude/project-thread-k6m9zq`의 미커밋 기록과 PR #53·#58~62를 `codex/m0-integration-validation`에서 대조했다. Director 승인 후 2026-12-21 main에 b06fe74를 반영했다. fadc200은 후속 자동 문서 갱신이다.

### 직접 플레이 검수 운영

[AGENTS.md §16](../AGENTS.md#16-testing-policy)에 따라 Codex는 컴파일, EditMode·PlayMode 등 자동 회귀 검증과 빌드·패키지 확인을 담당한다. 실제 플레이와 최종 판정은 Director가 맡는다. 해당 작업에서 Director가 명시적으로 요청한 경우에만 Codex가 실행본을 조작하거나 플레이를 녹화·캡처한다.

- 플레이어가 변화를 체감할 수 있을 때만 Unity Editor 없이 실행하는 Windows 원클릭 빌드, 실행 링크와 한글 안내를 제공한다. 내부 수정만으로 직접 검수를 요청하지 않는다.
- 기본은 **대표 플레이 1회 + 선택 체험 1회 + 상세 검수 숨김**이다. 첫 화면은 예상 시간과 경험 중심 질문 1~3개로 줄인다. 선택 체험과 자유 플레이를 생략해도 통과할 수 있다. 분기별 조건·기대 결과·강제 재현은 펼쳐 보는 도구에 둔다. 재시작·직접 캡처·통과 및 문제 기록·요약 복사·저장 위치 안내는 유지한다.
- 수량·경계값·중복 입력·전환·분기 조합은 Codex 자동 회귀로 검증하고, 안티는 주요 통합과 계약을 독립 검토한다. 전체 분기 반복 플레이와 호환성 검수는 알파·베타에 별도로 진행한다.
- 인계 시 기준 커밋·빌드, 자동 검증, 패키지 확인, 안티 독립 QA, Director 직접 판정을 구분한다. 직접 판정 전에는 ‘감독 검수 대기’로 기록한다.

## Current Phase

2026-12-10 Director 결정: 생존자별 아침 돌발 발생 확률은 기본 30%에 Day Type 가산(고요 +0%p, 전조 +10%p, 멸망 +20%p)을 더한다. 발생 시 배급 전·배급 후·아침행동 후 세 시점을 균등 선택하고, 같은 시점의 생존자는 목록 순서대로 각각 처리한다. 후보는 조건에 맞는 사건 중 균등 무작위 선택하고 후보가 없으면 그 생존자의 그날 사건은 발생하지 않는다. 기존 두 시점 결정은 대체됐다. 아침 흐름은 배급 전 사건 → 식사 → 배급 후 사건 → 아침행동 결정 → 아침행동 후 사건 → 아침행동 결산 → 점심행동 결정이다. 아침행동 결정 전 Morning 종료 요청 시 행동 결정을 먼저 요구한다. 기존 두 시점 시연과 별도로 이 종료 경계를 포함한 세 시점 시험 UI가 추가됐다.

정신력 Check Source는 Director가 가리킨 `c6dba236ef5c2db01497a9e1f831a69c0bb822fd`의 D03 결정에 따라 `2 + floor(정신력 / 20)`이다. 사건별 요구치·효과는 미정이다. 저장은 자동저장과 강제 종료 시 리롤 방지가 목표이나, DEC-2026-12-21-06으로 CP-1~4 원자적 저장과 마감 전 배급 되돌림 방향이 승인됐다. 강제 종료 복구와 실제 저장 구현은 후속이다. 두 식량 시연은 당분간 별도 상태·씬을 유지해 검토한다.

Director는 효과 없는 아침행동 결정·결산 단계를 세 시점 시험 화면에 추가하도록 승인했다. 별도 시연은 두 가상 생존자의 발생을 강제하며 실제 행동 종류·효과, Day Type과 정식 저장은 후속 작업이다. 격리 EditMode 135/135, 기존 씬 PlayMode 1/1 통과 및 Windows 개발 빌드 성공. GUI에서 행동 결정 전 종료 거부 → 행동 후 시험 사건 → 결산 → Noon 전환을 확인했다. 고정 시점 시험으로 통조림 성공·실패 결과 표시와 배급 후 두 가상 생존자의 A→B 사건 순서를 확인했다. 수치는 임시 시험값이며 정식 확률·저장을 검증한 것은 아니다. 사건별 수치·효과는 별도 밸런스 세션에서 논의한다. 연계 퀘스트 구현은 지시되지 않았으며 비주얼·UI·리소스 해결이 출시 범위 결정의 우선 과제다.

2026-12-09 Director는 첫 아침 사건의 기술 방향 A를 선택했다: 사건 정의, 아침 예약, 시점별 후보 선택, 사건 실행, 결과 이력의 책임을 구분한다. 이는 전체 Event Contract·실제 생존자 ID·저장 형식·정식 수치의 승인이 아니다. [기술 명세 초안](planning/DRAFT_Morning_Incident_Tech_Spec.md)은 상세 계약의 DRAFT를 유지한다.

아침 돌발 추가 Director 결정: 같은 시점에 여러 생존자의 사건이 예정되면 생존자 목록 순서대로 한 건씩 처리하고, 각 생존자의 차례에 후보 조건을 평가해 앞 사건의 결과를 반영한다. [기술 명세 초안](planning/DRAFT_Morning_Incident_Tech_Spec.md)은 DRAFT다.

아침 판정 연결은 별도 조정 계층에서 필요한 Dawn 정산 → 사건 판정 → 기존 시간 전환을 호출하는 방향으로 Director가 선택했다. 시험 어댑터의 콜백 순서를 포함해 Unity EditMode 114/114 통과. 실제 정산 목록·실패 정책·Host 통합 및 Event Contract는 미완료다.

2026-12-08 이후 현재 우선 경로와 정식 구현·출시 게이트는 [로드맵의 현재 우선 경로](planning/IMPLEMENTATION_ROADMAP.md#현재-우선-경로--2026-12-08-검토용)를 참조한다. 통조림 시연은 정식 Event 계약과 실제 캐릭터·저장 연결을 대체하지 않는다.

중단 전 두 가상 생존자 통합 사례를 추가한 Unity EditMode 실행은 117/117 통과했다. 앞 사건 결과에 따른 가상 후속 후보와 다음 날 통조림 재선택 제외를 시험한 결과이며, 실제 인물·정식 연계 사건·저장 검증은 아니다. [시험 보고](planning/REPORT_Morning_Incident_Prototype.md).

레이첼 사건 원본의 `LORE_CHAR_Rachel_Lopez`는 레이첼 가이드의 창작 문서 ID와 일치한다. 현재 Unity Scripts 범위에서 정식 Survivor / Roster / Save 구현은 확인되지 않았으며, 해당 문서 ID를 런타임이나 저장 ID로 간주하지 않는다. [식별 경계 조사](planning/DRAFT_Morning_Incident_Tech_Spec.md#레이첼-식별-경계--현재-저장소-조사).

첫 아침 사건의 정의·예약·시점 처리·실행·외부 시스템·생애주기 경계에 관한 기술 제안은 [아침 돌발 기술 명세 초안](planning/DRAFT_Morning_Incident_Tech_Spec.md#첫-정식-세로-기능의-계약-형태--기술-제안--미승인)에 정리했다. Event System Contract나 공개 ID·저장 형식을 승인한 문서가 아니다.

2026-12-08 아침 돌발 시험의 현재 구현·검증·정식 흐름과의 차이는 [시험 구현 보고](planning/REPORT_Morning_Incident_Prototype.md)를 참조한다. 풀 시연의 배급 시작 후 통조림 실행 차단을 포함해 격리 프로젝트 Unity EditMode 102/102가 통과했다. 화면의 두 시점 통합을 검증한 것은 아니다. 아래 날짜별 기록은 당시 상태이며 이후 결정과 구현으로 대체될 수 있다.

Director approval on 2026-11-12: `TECH_SPEC_DayCycle_Prototype` is APPROVED for the existing prototype scope, including no initialization events, isolated subscriber failures, scene-lifetime `DayCycleHost`, and no save or cross-scene persistence. `DownfallExternalRefresh` is approved as a shared development tool. Unity Assistant, Inference, Pipeline and other uncommitted environment settings remain outside that approval and require separate review. See `PROJECT_INDEX` for the specification path; `MECH_Time_System` remains the Gameplay Owner.

Combat System Refactor → Core Contract 정리 완료 단계 → Monster Action vNext Migration 준비. 다음 단계는 밸런스보다 구조 / 의미 Migration을 우선한다.

다음 Owner는 로컬에서 `CURRENT / APPROVED`다: `MECH_Combat_System`, `MECH_Check_System`, `MECH_Combat_Action_System`, `MECH_Combat_Action_Runtime_System`, `MECH_Combat_Positioning_System`, `MECH_Combat_Status_Effect_System`, `MECH_Monster_AI`, `MECH_Encounter_Resolution_System`. 경로와 최신 상태는 `PROJECT_INDEX` 및 각 문서에서 재확인한다.

## Approved Check / NPC Context

- 기본: `1d12 + Check Source Value + Modifiers >= Requirement`; 최종 Modifier는 `Clamp(Sum(raw modifiers), -3, +3)`.
- Difficulty: Very Easy 7, Easy 9, Normal 11, Hard 13, Very Hard 15, Impossible 17. Natural Critical은 없다.
- 불확실한 Check의 기본 성공 확률이 정확히 100% 또는 0%일 때만 Fate Override `1d100`을 굴린다. 1–2이면 각각 Failure 또는 Success로 반전하고 3–100이면 기본 결과를 유지한다. 그 밖의 확률에는 추가 Roll이 없으며 확정 상황은 Check를 생략할 수 있다.
- 기본 Composite: `Floor(Average(required Source Values))`, Equal Weight. Opposed Formula, Weighted Composite, Universal Great Success / Failure Threshold 및 Fractional Modifier는 미확정이다.
- 최신 Director 지시의 NPC Ability: Combat, Exploration, Dialogue, Care, Craft, Technique, Charm, Intelligence. Legacy `Search`, `Knowledge`를 Current 명칭으로 추정하지 않는다.

## Positioning / Action Runtime

- Positioning: `Close / Mid / Far` 추상 Combat Formation. Position Change ≠ Universal Dodge. 기본 Movement는 1 Action당 1 Band; Survivor 후퇴에는 이동 후 더 가까운 Band에 다른 유효 Survivor의 Frontline Anchor가 필요하다. Director 승인에 따라 `SK_Base_Backstep` 및 Monster 기본 Backstep에는 Survivor Frontline Anchor를 적용하지 않는다. Positioning Owner의 표현은 이 결정과 후속 정합화가 필요하다.
- Hostile Combat 중 Close가 비면 Survivor Formation의 Line Compression이 가능하며 최대 1 Band / Round다. Far는 영구 안전지대가 아니고 Cover는 Positioning v1 범위 밖이다.
- Cooldown N은 사용 후 N개의 완전한 Round 동안 재사용을 막는다. 일반 후보가 0일 때만 Cooldown을 제외한 모든 조건이 유효한 후보를 Fallback 대상으로 삼으며 가장 오래 사용하지 않은 후보를 복구한다. 해당 후보도 없을 때 최종 처리는 미정이다.
- Prepared는 선행 Action Resolution 성공과 Trigger 충족 후 생성된다. 기본적으로 Telegraph 하나가 Prepared Action 하나에 대응한다. 다음 유효 Activation에서 Target과 Requirement를 재검증하고 실행 또는 Fizzle한다. Fizzle은 Activation을 소비하고 기본 Full Cooldown을 적용한다(승인된 Action별 override 가능). Combat 종료 시 전투 전용 Runtime을 폐기한다.
- Reactive State는 Prepared와 별개다. 유효한 상대 Attack Attempt에서 Trigger를 소비 / 예약하고 원 Action을 먼저 해결한 뒤 Owner / Attacker / Position Eligibility를 재검증해 Counter를 실행 또는 취소한다. 원 공격의 Miss는 반격을 자동 취소하지 않는다. Combat 종료 시 Reactive 상태와 예약을 폐기한다.
- ClawLunge Recent Player Action Context는 Combat 공용 Pending / Latest Runtime으로 관리한다. 원 Player Action의 직접 귀속 이동만 수집하고 연결 Reactive Chain 종료 후 Latest를 공개한다. 여러 Monster가 순차 Activation에서 비소비성으로 공유하며 다음 정상 Player Action 종료 시 교체하고 Combat 종료 시 폐기한다.

## Monster AI / Status

Monster Activation → Hostile Context → Prepared Action 확인 → Available Action IDs → Eligibility → Target → Context → Profile → Weight → Weighted Random → Selected Action / Resolver. Prepared가 있으면 일반 선택보다 우선한다. Simple AI는 기본 평가 흐름, Advanced AI는 명시적 확장이다. AI는 Action Effect를 소유하지 않는다.

`MECH_Combat_Status_Effect_System`은 `CURRENT / APPROVED`, `DATA_Combat_Status_Effect_Catalog`는 `CURRENT_CANDIDATE / REVIEW`, `MECH_Status_Effect_DB`는 Legacy Migration Source다. NPC Stats의 Abnormality Susceptibility와 Combat Status Effect는 다르다.

## Monster Action Candidate

Catalog 자체는 `CURRENT_CANDIDATE / REVIEW`다. vNext Schema 방향은 Director 승인 완료이며 §8 문서 반영도 완료됐다.

`DATA_Monster_Action_Catalog`의 Version은 `1.5.1`이며 기존 Action 18개를 보존한다. Batch 1 / 2 / 3의 Check 방향은 승인됐고 필요한 Check의 미확정 설정은 `REBALANCE_REQUIRED`, Legacy Damage는 `LEGACY_BALANCE`다.

**CLAWLUNGE, TAILSWIPE, WARYSTEP AND WEAPON-BASED SINGLE-TARGET ACTION STRUCTURE / MEANING REVIEWS APPROVED AND DOCUMENTED.** `SK_Stab`, `SK_Brandmark`, `SK_AimedShot`은 구조·의미 승인 및 Balance 보류 상태다. `SK_StunGun`은 Close 단일 대상과 장비·Check·상호 배타적 Status 후보 방향이 승인됐고 Status Selector만 보류한다. 18개 기록의 Migration Metadata와 원문을 보존하며 Balance Pass는 시작하지 않았고 Catalog는 `CURRENT_CANDIDATE / REVIEW`에서 승격되지 않았다.

- Batch 1: Strike는 Single Enemy / Target Close / Damage / Check Required, Source Combat이다. Threaten은 Single Enemy / Target Close + Mid / Check Required, 단일 Source Dialogue이며 성공 시 ST_Cower 적용을 요청한다. 둘 다 무기가 필요 없으며 추가 Actor Band 제한 없이 일반 Eligibility를 따른다.
- Brace는 Self / Position Not Applicable / Defensive Mitigation / Check Not Applicable이다. 첫 유효 피격 시 완화를 적용하고 소비하며, 피격이 먼저 없으면 사용자 다음 Activation 시작 시 만료한다. 중첩하지 않으며 재사용 시 처리와 Runtime 저장 방식은 미정이다.
- Backstep은 Self / 후방 1 Band 이동 / Check Not Applicable이다. Actor Action 가능, Movement 가능, 뒤쪽 Band 존재를 Owner 제공 Eligibility로 확인한다. Far에는 뒤쪽 Band가 없어 Eligibility false다. Monster 기본 Backstep에 Survivor Anchor를 적용하지 않고 범용 회피를 부여하지 않는다.
- Batch 2: Swing은 Single Enemy / Target Close / Weapon Held / Damage / Combat Check, Shout은 Multiple Enemies AoE / Target Close + Mid / ST_Cower / Dialogue Check다. Shout의 Legacy 증원 분기는 현재 Effect에서 분리했다.
- Grab은 Single Enemy / Target Close / ST_Bound / Combat Check이며 Gate B나 Prepared 후속 행동을 자동 생성하지 않는다. LootEquip은 Single Enemy / Target Close / Bound와 제거 가능한 장비 요구 / Technique Check 후 Item / Equipment Owner에게 제거·이전을 요청한다.
- Shout은 Action당 Dialogue Check 한 번을 굴리고 성공 시 유효한 Close / Mid 적 모두에게 ST_Cower 적용을 요청한다. 실제 적용 가능 여부는 Status Owner가 결정한다. Grab의 Bound는 이후 일반 Eligibility / AI 선택을 통해 후속 Action을 가능하게 할 수 있다.
- LootEquip의 제거 가능한 장비 존재 여부는 Item / Equipment Owner가 제공한다. Swing은 Weapon Held와 Damage 요청을 소유하며 필요한 장착 무기 Context는 Resolver에 제공될 수 있다. 무기 수치·속성은 Weapon / Item Owner 영역이며 구체 Owner 계약은 후속 작업이다.
- Batch 3: Bite는 Close 단일 대상 Combat Check 후 Damage / ST_Bound 요청이며 자동 후속 행동이 없다. TailSwipe는 주 대상 1명과 추가 유효 Close 대상 최대 1명, 총 2명의 Small AoE다. Action당 Combat Check 한 번을 공유하고 성공 시 각 유효 대상에게 Damage / ST_Stagger 적용을 개별 요청한다. 일부 대상 무효화 시 남은 유효 대상을 해결하며 Cover 효과는 `LEGACY_ONLY`다.
- ClawLunge는 정상 Monster Activation에서 선택하는 Close + Mid Single Enemy Attack이며 Monster Actor Band 추가 제한, Action-specific Requirement, Usage Limit, Telegraph, Prepared Trigger와 Special Handler가 없다. Reaction이 아니고 양측 Position을 이동하지 않는다. Monster–Survivor 쌍별 Engagement를 사용하지 않으며 최근 Close → Mid Survivor는 Eligibility나 Action Weight가 아닌 soft positive Target Preference 입력이다. Combat Check 1회의 성공을 Damage / ST_Pain 요청이 공유한다. ClawLunge는 Signature가 아니며 Basic / Advanced, Threat, Damage, Cooldown, Check Requirement / Difficulty와 정확한 Preference Weight는 Balance / 분류 검토까지 보류한다.
- WaryStep은 이동과 Setup Check가 없는 Self Defense setup이며 Counter Ready ≠ Prepared다. 다음 Monster Activation 직전까지 Close의 Survivor가 이 Monster에 유효한 Hostile Attack을 시도하면 Hit / Miss와 무관하게 Trigger를 소비 / 예약한다. 원 공격 해결 후 Triggering Attacker와 Owner를 재검증하며, 유효하면 Combat Check 한 번 후 성공 시 Damage만 요청하고 실패하면 Effect가 없다. 다른 대상으로 재지정하지 않고 `SK_Bite`나 Status를 호출하지 않으며 Counter가 별도 Cooldown을 등록하지 않는다. 다음 Activation은 정상 진행한다.
- 2026-12-06 Director 승인(Batch 3 후속): Bound는 중첩하지 않으며 활성 중 추가 적용은 무효다. ST_Pain은 대상 Survivor의 Combat Source Check에 붙는 음의 Modifier이며 지속은 완전한 Round 단위(Round 수와 크기는 Balance), 중첩 무효, 지속 만료 또는 Combat 종료 시 해제, 전투 전용이다. Tier: Bite / TailSwipe Basic, WaryStep Advanced. Threat는 Normal / Strong 두 단계 후보로 승인하며 Bite / TailSwipe Normal, WaryStep Strong이다. ClawLunge Tier / Threat는 위 보류를 유지한다. 기존 승인된 TailSwipe 최대 2명과 ClawLunge 공용 Latest Context 방식은 변경하지 않는다.
- Stab은 Close 단일 대상에게 Combat Check 후 Damage / ST_Bleed를 요청하고 호환 단검을 요구한다. Brandmark는 Close 단일 대상에게 Combat Check 후 Damage 없이 ST_Brand만 요청하고 호환 단검을 요구한다. Equipment Owner가 실제 장비 적합성을 제공한다.
- AimedShot은 총기 전용 단일 대상 Monster Action이다. Monster Actor Band와 Survivor Target Band는 Eligibility를 제한하지 않으며 Close / Mid / Far Target이 모두 가능하다. Survivor가 사용하는 형태는 Actor가 Mid / Far일 때만 사용할 수 있고 Close Actor는 사용할 수 없지만 Close Target 자체를 금지하지 않는다. Target Band별 Accuracy 패널티는 Balance 단계까지 보류하며 Legacy Weapon Variant Handler는 승격하지 않는다.
- StunGun은 사용 가능한 스턴 장비를 요구하는 Close 단일 대상 Combat Check Control Action이다. 성공 시 Damage 없이 ST_Stun 또는 ST_Paralysis 중 정확히 하나를 요청하되 Selector 규칙은 보류한다. 더 보편적인 Control 기술은 별도 미래 Action 후보이며 StunGun 범위를 자동 확장하지 않는다.

- 최종 Definition은 Action ID, Display Name, Role, Target Rule, Position Container, Requirements와 Effects를 필수로 한다. 미확정 기록은 Migration 상태로 보류하며 빈 조건으로 확정하지 않는다.
- Position Container는 적용 여부를 구분한다. Actor / Target Bands는 Position 적용 시 조건부다. Threat Field는 Optional이며 enum은 보류한다.
- Tier는 희소성 / 특수성이며 `MECH_Combat_Action_System` §10과 정합화됐다.
- Effect의 Source Order를 보존하되 Runtime 실행 의미는 보류한다. Legacy Handler는 Migration Metadata에 유지하고 승인된 Special Handler의 Optional Definition 참조를 허용한다.
- Definition과 Migration Metadata는 논리적으로 분리하고 Runtime State는 Definition에서 제외한다. 개별 Action 값과 Optional 필드 미기재의 Gameplay 기본값은 이 결정으로 승인되지 않는다.

### High-Risk Migration Notes

- `SK_Grab` / `SK_Bite` / `SK_LootEquip`: Bound 연계가 있으나 Prepared를 자동 확정하지 않는다. Grab Gate B는 Legacy이며 LootEquip의 장비 이관은 Item / Equipment Owner가 담당한다.
- `SK_Shout`: Legacy 증원 분기는 Encounter / Swarm 또는 별도 Action의 후속 Owner 검토 대상이다.
- `SK_TailSwipe`: Cover 부분은 `LEGACY_ONLY`다. Small AoE는 주 대상과 추가 Close 대상 최대 1명, 총 2명이며 Action당 Check 한 번을 공유한다.
- `SK_WaryStep`: Reactive Runtime과 Damage-only Counter 구조·의미는 승인됐다. Legacy 자동 Bite / Claw 및 함정 정보는 승격하지 않으며 Damage, Check Difficulty와 Source Cooldown 값은 Balance 검토 대상이다.
- `SK_OminousPrayer`: Percentage Damage / Quirk Scaling 재검토.
- `SK_AimedShot`: Monster는 Band Eligibility 제한 없이 총기 전용으로 승인됐다. Target Band별 Accuracy Modifier는 Balance 검토 대상이며 Legacy Weapon Variant는 승격하지 않는다.
- `SK_CallSupport`: `ST_Reinforce`는 Consumer Migration 전 Legacy Reference; Pending Reinforcement로의 이관 후보.
- `SK_StunGun`: 장비 조건과 상호 배타적 Status 후보는 승인됐으며 `ST_Stun` / `ST_Paralysis` Selector 규칙은 미확정이다. 보편적 Control Action은 별도 미래 후보다.

## Do Not Reopen Without New Evidence

Owner와 최신 Director 지시를 확인하며 다음 승인 결정을 새 제안으로 되돌리지 않는다: 1d12 Check; Modifier Cap -3..+3; Difficulty 7/9/11/13/15/17; Natural Critical 없음; Fate Override; Equal Weight Composite `Floor(Average())`; Close / Mid / Far; 일반 Monster Action은 Actor Band를 기본 사용 제한으로 검사하지 않되 명시적 Position / Movement Action은 승인된 Definition을 따름; Position Change ≠ Universal Dodge; 기본 1 Action = 1 Band; Frontline Anchor; Line Compression 최대 1 Band / Round; Cover는 Positioning v1 범위 밖; Core의 R18 의존 금지; Round Cooldown; Prepared Fizzle의 Activation 소비; Monster AI Weighted Random; ClawLunge Close + Mid와 Recent Close → Mid soft Target Preference; Combat 공용 비소비성 Latest Player Action Context; ClawLunge 추가 Actor Band / Requirement / Usage Limit / Telegraph / Prepared / Special Handler 없음; Action당 Combat Check 1회와 Damage / ST_Pain 공유 성공 Gate; ClawLunge는 Signature가 아님; TailSwipe Small AoE 최대 2명; Action당 Combat Check 1회 공유; 대상별 Damage / ST_Stagger 적용 판정; 부분 무효화 시 남은 유효 대상 해결; Cover 효과 `LEGACY_ONLY`; WaryStep Setup Check와 이동 없음; Triggering Attacker 고정; Counter Combat Check 1회 성공 시 Damage-only; Bite / Status / 별도 Counter Cooldown 없음; Stab Damage + ST_Bleed와 단검 Requirement; Brandmark ST_Brand-only와 단검 Requirement; AimedShot Monster Actor Band Eligibility 제한 없음 / 총기 전용 / 모든 Survivor Target Band 가능; Survivor AimedShot Actor Mid/Far 전용; StunGun Close / 스턴 장비 / Damage 없음 / 두 Status 후보 중 하나.

## Current Open Items

- 18개 Monster Action별 구조 / 의미 검토와 미확정 항목 해소.
- 나머지 Action별 Band, Role / Tier / Threat와 Check Source 및 Action별 Check Requirement / Difficulty, Cooldown, Damage Balance. Batch 1 / 2의 승인된 Check Source는 Catalog를 따른다.
- Brace 완화량 / 공식 / 반복 사용 처리 / Runtime 저장 방식, ST_Cower 상세 데이터, Backstep의 Status별 판정은 관련 Owner와 후속 검토한다.
- Weapon / Item Combat Owner의 정확한 장비 Capability 계약, `SK_AimedShot` Target Band별 Accuracy Modifier, `SK_StunGun` Status Selector 규칙, 보편적 Control Action 후보와 `ST_Reinforce` 후속 Owner / Consumer Migration.
- Opposed Check Formula, Weighted Composite, Universal Great Success / Failure Threshold, Fractional Modifier.
- 일반 Action Runtime의 정확한 DTO / Save / Network Schema와 Fallback Tie-break.
- WaryStep Counter Damage 수치, Combat Check Requirement / Difficulty, Source Cooldown 값과 Reactive Runtime 정확한 DTO / Event / Sync Schema.
- ClawLunge의 Basic / Advanced Tier, Threat, Damage 공식 / 배율, Cooldown 보유 여부 / 값, Check Requirement / Difficulty와 정확한 Target Preference Weight. Monster 기본 공격력 × Skill 배율 × 판정 구조는 Proposal이며 승인 공식이 아니다.

## Current Next Task

M1-01~02에서 3인 명단·ID 조회·배급 이력을 검증했다. M1-03~04에서 [아침 진행과 거점 전용 씬](planning/M1_HIDEOUT.md)을 연결했다. [M1-05A/B](planning/M1_DIALOGUE.md)에서 3인 선택, 기본 대화 6종과 개발용 31종 검수를 연결했다. 레이첼 기본 인사는 원고가 필요하다. [M1-06](planning/M1_MEALS.md)에서 배급 편집·당일 반응·다음 날 이력과 통조림 사건을 연결했다. **M1-07 감독 플레이 검수 통과**. Director가 전체 항목을 직접 확인하고 특별한 문제가 없다고 보고한 뒤 통과 기록을 지시했다. 대상은 `70b8c10` 기반 `Builds/M1-07/Director/Downfall-Director.exe`다. 기준 소스 회귀는 EditMode 182/182, PlayMode 3/3 통과이며 감독용 패키지 구성도 확인했다. 안티 독립 QA 판정은 별도 관리한다. 기존 8개 항목은 이전 검수 방식의 기록이다.

다음 작업은 [외출·탐험·복귀 기술 명세](planning/TECH_SPEC_Expedition_Integration.md)와 [상세 개발 계획](planning/PLAN_Expedition_Integration.md)의 Unity 회귀 및 씬 검증이다. Director가 시연용 P0-A/B/C를 확정했다. 전원 잔류와 무보급 출발을 허용한다. 편성에 가빈이 있으면 가빈, 없으면 편성 첫 인물이 식량 1개를 발견한다. 편성 제외 즉시 이번 보급의 미사용 잔액을 반환하고 최종 확정 시 미출발자의 미반환 잔액만 재검사한다. 기존 개인 식량과 식사 마감을 유지한다. M1 거점 소스에 연결했다. 외부 NUnit 178건 통과, Unity 실행·신규 빌드·실제 조작 검수는 미실행이다. 정식 저장과 밸런스 수치는 후속이다.

아래는 병행 작업 후보이며 착수 순서는 최신 Director 지시와 [구현 로드맵](planning/IMPLEMENTATION_ROADMAP.md)을 대조해 정한다.

### Development / Codex

기존 DayOne A/B 시연을 보존한다. 거점의 3인 명단과 식량 상태를 재사용하고 Noon 출발과 Evening 자동 정산을 연결할 준비를 한다. 3인 영구 키는 DEC-2026-12-21-02로 확정됐고 실제 시작 수치는 미정이다.

### Creative Production / Neon

현재 플레이 목표에 연결할 캐릭터별 상황 대사와 사건 본문 초안을 작성하고 신규 설정은 정본과 구분한다.

### System Design and Independent Review / Anti

이벤트 분기·조건·효과의 미정 항목을 정리해 인계하고 식별 가능한 빌드나 소스 사본으로 독립 QA를 진행한다. 사건별 수치와 효과는 별도 밸런스 검토 대상으로 유지한다.

#### Monster Action / 별도 설계 검토

WEAPON-BASED SINGLE-TARGET ACTION REVIEW COMPLETE; STUNGUN SELECTOR PENDING → SPECIAL ACTION OWNER BOUNDARY REVIEW. 다음은 `SK_OminousPrayer`의 정신 피해 / Quirk Scaling과 `SK_CallSupport`의 Pending Reinforcement / Encounter Owner 경계를 별도 핵심 승인 묶음으로 검토한다. 새 승인 없이 배율, 확률, Duration 또는 증원 수치를 추정하지 않는다.

## Update Rule / Handoff

신규 CURRENT / APPROVED Contract, 주요 Director 승인, Phase 변경, 주요 Blocker 생성 / 해결, Candidate Promotion 또는 Next Task 변경 시 이 현재 상태를 갱신한다. 단순 오탈자, 사소한 문구, Legacy Trace만의 변경이나 Gameplay 의미가 없는 정리는 갱신을 요구하지 않는다.

긴 작업의 handoff는 허용된 파일 범위 안에서 Current Phase, 완료 작업, 승인 결정, 변경 파일, 미해결 항목과 다음 작업을 기록한다. 작업 트리의 기존 변경 사항은 `git status`로 확인하고 보존한다. 과거 상세는 Owner, Git History 및 Migration 문서에 남긴다.

## Resource / Survival Development Handoff

2026-12-03 Director 추가 지시: Noon 외출 중인 생존자에게 아지트에서 원격 배분하지 않는다. 반면 아지트 내부 이벤트에는 아지트에 남은 가용 장비와 공용 재화를 사용할 수 있다. 장비는 생존자별 소지 개수 제한이 있으나 구체 수치는 미정이다. 식량 이동 첫 시연은 Morning 수동 배분, Noon 외출·개인 획득, Evening 모의 복귀 확인 후 반환으로 한정한다. 아침 전용 수동 배분은 시연 범위다. 구현 명세 후보는 `docs/planning/TECH_SPEC_Food_Transfer_Prototype.md`.

PR #44 DayCycle은 2026-12-03 main에 병합됐다. 식량 이동 시연은 `codex/food-flow-slice`에서 구현·검증 중이며 상세와 한계는 `docs/planning/REPORT_Food_Transfer_Prototype.md`를 따른다. 로드맵은 REVIEW다.

2026-12-03 Director 결정으로 식량·금화·부품·장비는 위치별로 보관·배분한다. `MECH_Inventory_Storage_System`은 위치별 실물 수량과 보관·이동, `MECH_Survival_Meal_System`은 식사 배분과 허기 변화 규칙, `MECH_NPC_Stats_System`은 생존자 허기 상태를 소유한다. 공용 식량과 탐험자 개인 식량은 구분한다. 식량 실험은 채택하지 않는다. 허기 UI 구간과 추가 연속 효과의 수치·시점, 사망 시 분실 및 기벽 예외 상세는 미정이다. Owner 문서 경로는 Index Resource Domain을 따른다.

2026-12-06 로컬 main 확인. PR #51 병합 커밋 `4cad1ea`에 Unity DayCycle과 1d12 Check 구현 및 EditMode 테스트가 포함되어 있다. `acee780`의 격리 복사본에서 EditMode 37/37과 DayCycle Windows 실행 파일의 Day 1 Dawn → Day 2 Dawn을 검증했다. 식량 이동 시연과 Director 화면 확인 기록은 별도 `origin/codex/food-flow-slice`의 `0446480`에 있다. 식량 이동 재사용 검토 후보와 빌드 검증 결과는 [구현 로드맵](planning/IMPLEMENTATION_ROADMAP.md)에 기록했다.

같은 기준점으로 만든 `codex/food-flow-current-main` 작업트리에서 식량 이동 시연을 다시 검증했다. 격리 복사본의 EditMode는 40/40이며 Check 29, Time 8, Food Transfer 3을 포함한다.

첫 하루 빌드는 별도 `DayOneSurvivalPrototype` 씬에서 수동 식사와 시연용 외출·획득·복귀를 DayCycle에 연결한다. 격리 복사본의 EditMode 44/44와 Windows 개발 빌드에서 Day 1 Dawn → Day 2 Dawn을 검증했다. 정식 탐험·복귀 계약은 미정이다. 다음 로드맵 검토는 생존 선택이 관계나 사건에 영향을 주는 첫 대표 장면이다. 세부 범위와 증거는 [하루 생존 빌드 보고서](planning/REPORT_Day_One_Survival.md)에 기록했다.

Windows 개발 빌드는 `DownfallDevelopmentBuild.BuildDayOneWindows` 명령으로 재생성할 수 있다. 기본 빌드 씬 목록을 그대로 둔 격리 복사본에서 빌드와 Day 1 Dawn 진입, 기존 출력 경로 거부, EditMode 44/44를 검증했다. [실행 방법](planning/REPORT_Day_One_Survival.md#windows-개발-빌드-재생성)

첫 하루 내부 테스트용 Windows ZIP을 생성하고 새 폴더에서 301개 파일의 해시와 Day 1 Dawn 진입을 확인했다. 패키지 위치와 검증 범위는 [하루 생존 빌드 보고서](planning/REPORT_Day_One_Survival.md#내부-테스트-패키지)에 있다.

## Survival / Relationship Rules Handoff (2026-12-10)

Director 결정(2026-12-06 ~ 12-07)은 후보 Owner 문서에 기록되어 있다(`CURRENT_CANDIDATE / REVIEW`, 경로는 Index의 Candidate Owners). 이 요약은 복구용이며 승인된 Owner가 아니다.

- 멘탈: 최대 10, 하한 없음, NPC별 시작값. 새벽에 음수 멘탈을 정신력 1:1로 회복하며 새벽당 최대 3, 나머지는 이월한다. 정신력이 정확히 0이 되면 부분 회복 없이 사망 판정이다.
- 사망: 체력 또는 정신력 0은 Check가 아닌 확정 규칙이다. 아이템·생존자 효과의 개입이 항상 먼저다. 특수 사망은 스탯과 무관하며 사망 방지는 여전히 발동할 수 있다. 개입 횟수·순서·비용은 미정이다.
- 소지품: 아지트 사망은 아지트로, 외출 중 사망은 동행자가 자동 회수하고 없으면 소실, 유물은 항상 소실이다.
- 관계: 친밀도 0–10(방향 있는 쌍)이 넘치거나 음수가 되면 호감도(−2..+3, 한계 초과 없음)가 이월 변화한다. 표시는 경계·보통·우호이며 경계와 높은 불만도가 불만/반항을 파생한다. 리더와 동료만 대상이며 지역 NPC는 보류다. 효과 수치는 UNDEFINED다.
- 탐험 복귀: Noon 출발, Evening 전환에 자동 확정. 식량·금화·부품은 공용 보관소로, 장비는 아지트 보관소로 돌아가고 유물은 유지한다. 회수품은 편성 순서 첫 회수자의 개인 소지품이다. 첫 구현은 당일 복귀만이다. `MECH_Inventory_Storage_System` 1.2.0(PR #57)에 반영됐다.
- Check: `MECH_Check_System` 1.1.0 §30.1에 위 규칙이 Check 대상이 아님을 기록했다. 멘탈의 판정 Source 사용과 호감도 Modifier 값은 미정이다.
- 미결: 장비 소지 한도, 억류자 처리, 전유물화(차후), 호감도 효과 수치, 성격 궁합 표 값, 불만/반항 임계값, 대표 장면 선정, 원정 최소 범위의 Owner.
- 구현 참고: Day One 시연(PR #53)의 Evening 복귀 버튼은 시연용이며 정식 구현은 자동 확정이다.

## 아침 플레이 화면 인수인계 · 2026-12-13 REVIEW

PR #62의 [실행·검증 안내](planning/visual-review/room-demo/README.md)와 [화면 결정 기록](planning/REVIEW_Visual_Asset_Discovery.md)을 먼저 확인한다. 시연은 #60의 고정 커밋 386b70e를 별도 폴더에 추출한 뒤 화면을 연결한다. 저장소 UnityProject를 그대로 실행하면 이 구성이 재현되지 않는다. 일반 실행은 Builds/Playable/Downfall.exe, 자동 시험은 Builds/AutomatedTest/Downfall.exe다.

- ab68541 기준 새벽 보고와 15구역 임시 지도, SD 거실에서 세 인물 초상화 대화, 주방, 통조림과 배급, 시험 행동, 결산과 다음 날까지 검토할 수 있다. 자동 시험 9경로와 캡처 104장을 확인했다. 25일 진행은 시험 조건에서의 시간 전환 검사다.
- 대화 시안 3명과 배급 시험 A·B 2명은 아직 연결되지 않았다. 지도 배치와 표식, 아침행동 효과, 자산과 수치는 정식 사양으로 확정되지 않았다. [중단 복구 실험](planning/visual-review/room-demo/recovery/README.md)은 별도 시험이며 일반 실행본은 재시작하면 1일차부터 시작한다.
- 다음 검토 제안은 실제 마우스로 보행 중 선택과 방 이동을 확인하고, 인물 매핑과 정식 행동 범위를 Director와 확인한 뒤 UnityProject 통합 범위를 정하는 것이다. #60과 #62의 병합 여부는 별도로 확인한다.

## 아침 사건 시연 이력 (이전 검토 기록)

2026-12-06 Director는 `EVT_A005_CanInPocket` 「품속의 통조림」을 첫 사건의 선제 검토 대상으로 지정했다. 원안의 전날 배급·정신 판정·식량 이동·Stress 명칭·기억 플래그를 현행 Owner와 대조한 검토 항목은 [구현 로드맵](planning/IMPLEMENTATION_ROADMAP.md#품속의-통조림--원안과-구현-경계-검토)에 있다. 사건 조건과 효과는 검토 대상이다.

Director 테스트 지시: 정식 이벤트 풀 후보 조건은 전날 배급 수령이다. 이번 테스트는 발생 조건 없이 수동 실행하며 레이첼 정신력 판정으로 분기한다. 통조림은 재고와 무관한 이상현상 특수 식량이다. 원안의 세부 수치와 기억 플래그는 레거시이며 테스트에는 임시 수치를 사용한다. NPC Stats Owner에서 정신력은 0~100, 멘탈은 0~10이고 높을수록 양호하다. 기존 스트레스 증가 방향은 멘탈 감소 방향이다.

통조림 테스트는 첫 하루 화면의 수동 버튼으로 실행한다. 1d12 성공·실패와 중복 방지는 EditMode에서 확인했고, Windows 화면에서 사건 결과 및 다음 Phase 이후 표시 유지를 확인했다. 레이첼의 멘탈은 독립 테스트 상태이고 배급 생존자 A/B와 연결되지 않는다. 실패 시 식사 건너뛰기는 현재 결과 문구이며 배급 제한은 구현되지 않았다.

테스트 화면에는 무작위 판정, 성공 재현(1d12=6), 실패 재현(1d12=5), 사건 초기화 버튼이 있다. 이 값들은 임시 테스트 데이터다. 성공·실패 후 재고 불변과 중복 처리를 포함해 EditMode 48/48이 통과했다.

테스트 화면에 원안의 도입 상황과 임시 판정 기준을 표시했다. 갱신된 Windows 빌드가 생성됐고 EditMode 48/48이 통과했다. 이번 실행에서는 화면 배치를 확인했으며 다른 창이 입력을 가로채 분기 버튼 클릭은 수행하지 못했다.

사건 전용 임시 상태에는 정신력, 멘탈, 해당 사건의 배급 건너뜀 여부가 기록된다. 시험용 정신력은 5에서 판정한 뒤 1 감소하며 멘탈은 성공 시 2, 실패 시 1 감소한다. 재실행 시 상태가 중복 적용되지 않는 것을 EditMode에서 확인했다. 배급 건너뜀 상태는 실제 생존자 A/B의 식사 시스템과 연결되지 않는다.

갱신 빌드에서 실패 버튼 → 사건 초기화 → 성공 버튼을 실제 화면으로 확인했다. 각각 주사위 5·정신력 4·멘탈 4와 주사위 6·정신력 4·멘탈 3을 표시했고, 공용 식량 5는 유지됐다. 유효하지 않은 주사위 결과 뒤 사건이 미해결 상태로 남아 재시도 가능한 테스트를 추가해 전체 EditMode 49/49가 통과했다.

창고와 두 개인 식량이 모두 0인 별도 생존 테스트 상태에서 통조림 사건의 성공·실패 해석을 실행했다. 두 경우 사건이 해결되고 수량은 0으로 유지됐으며 전체 EditMode 51/51이 통과했다. 이 테스트의 생존 상태와 사건은 분리된 객체로, 정식 이벤트 풀이나 실제 레이첼 배급 연동을 검증하지는 않는다.

통조림 사건의 Windows 내부 테스트 ZIP은 `Builds/CanInPocket-2026-12-06/InternalQA/Downfall-CanInPocket-2026-12-06-Dev.zip`이다. 압축 해제 후 301개 파일 해시와 Day 1 Dawn 진입을 확인했다. ZIP에는 사건 분기 버튼, 임시 상태 및 미연결 배급 처리에 관한 안내가 있다.

후속 테스트 빌드에는 사건 원문의 도입 및 판정 결과 발췌를 한국어로 표시하는 별도 읽기 창을 추가했다. Windows의 맑은 고딕에 의존하는 임시 시연이며 전체 원문이나 정식 현지화 구현은 아니다. EditMode 51/51 및 빌드 생성은 통과했다. 일반 빌드에서 원문 열기·닫기와 한글 도입부를 확인했다. 원문 창을 자동으로 열도록 바꾼 격리 검증 빌드에서 성공·실패 발췌와 실패 분기 스크롤을 확인했다. 이 변경을 포함한 ZIP은 `Builds/CanInPocket-2026-12-06/KoreanQA/Downfall-CanInPocket-Korean-2026-12-06-Dev.zip`이며 압축 해제한 300개 파일의 해시와 Day 1 Dawn 진입을 확인했다.

실행 화면에서 Day 1 Morning에 식량 4개를 생존자 A의 개인 식량으로 옮기고 1개를 배급해 창고를 0으로 만든 뒤, 사건 성공과 초기화 후 실패를 각각 실행했다. 두 분기 모두 해결됐고 창고 0, A 개인 식량 4, B 개인 식량 0이 유지됐다. 이는 해당 시연 UI의 확인이며 실제 레이첼 배급 연동이나 정식 이벤트 풀 검증은 아니다.

사건 시험 초기화는 원문 스크롤도 처음으로 되돌리고, 후속 판정 시 이전 초기화 안내 대신 판정 완료를 표시한다. Windows 빌드 화면에서 두 동작을 확인했고 EditMode 54/54가 통과했다. 갱신 패키지는 `Builds/CanInPocket-2026-12-06/ResetQA/Downfall-CanInPocket-ResetQA-Dev.zip`이다. 별도 폴더에 압축 해제한 300개 파일은 빌드 산출물과 SHA-256이 모두 일치했으며, 압축 해제본에서 Day 1 Dawn 화면 진입을 확인했다.

2026-12-07 Director 결정: 통조림 사건은 배급에 관여하거나 배급금지 불만을 만들지 않는다. 아침 돌발은 생존자별 Morning당 최대 1회, 무발생 가능. 정신력 환산 방향, 사건 1회 발생, 최소 결과 기억, 식사 이력 조회 및 조건별 후보 무작위 선택을 결정했다. Day 1은 시작 전 레이첼의 전날 배급 이력으로 조건을 충족한다. 세부 확률·환산식·순서와 원문 수정은 미정이다. 상세는 [로드맵](planning/IMPLEMENTATION_ROADMAP.md#2026-12-07-director-결정).

2026-12-07 시험 구현은 `SkippedRation` 상태와 식사 생략 결과 문구를 제거하고 실패 원문에 배급 서술 수정 검토 안내를 표시한다. 원문 파일은 유지한다. EditMode 55/55가 통과했으며 Windows 화면에서 실패 결과와 안내를 확인했다. 시연용 배급 시스템은 레이첼·불만 시스템과 연결되지 않으므로 이들 정식 연동 검증은 아니다. 빌드: `Builds/CanInPocket-2026-12-07/DirectorDecisionQA/Downfall-CanInPocket-DirectorDecision-Dev.zip`.

시연용 DayOneSurvival에 생존자별 전날 배급 이력을 추가했다. 시작 이력은 명시적으로 주입하며 미지정은 미확인(null), 각 Day 시작 시 전날 실제 지급 여부로 갱신한다. Day 1 시작 전 이력을 true로 입력한 사례와 지급 성공·실패·다음 날 경계를 EditMode로 검증했고 전체 56/56이 통과했다. 레이첼 식별·초기값 실제 연결, 정식 사건 풀 및 저장은 아직 구현하지 않았다.

2026-12-07 후속 Director 결정: 아침 페이즈 시작 전 발생·미발생을 판정하고, 발생이면 사전 설정 발동 시점 중 균등 선택한 뒤 해당 시점의 사건 풀에서 조건에 맞는 후보를 무작위로 선택한다. 생존자별 아침 최대 1회. 확률 수치와 시점 목록은 미정이다. 선택된 시점에 조건을 만족하는 후보가 없으면 해당 생존자의 그날 사건은 발생하지 않는다.

아침 발동 시점 선택의 독립 시험 `MorningTimingPrototype`을 추가했다. 이미 결정된 발생 여부와 시점 수를 입력받아 무발생이면 선택하지 않고 발생이면 Random.Next로 시점을 고른다. Unity EditMode 61/61 통과. 발생 확률 판정, 생존자별 1회 제한, 실제 Phase 연결, 후보 풀·빈 풀 처리·저장은 구현하지 않았다. 정식 Event Contract는 REVIEW다.

아침 사건 후보를 조건으로 거른 뒤 선택하는 독립 `MorningCandidatePrototype`을 추가했다. 선택된 시점에 적합한 후보가 없으면 무발생하고 시점 재선택을 하지 않는 Director 결정을 시험했으며 Unity EditMode 65/65 통과. 정식 선택 정책, 생존자별 제한·Phase·Save 연결은 미구현이다.

아침 사건의 실험용 `MorningRoundPrototype`은 한 아침 인스턴스에서 생존자별 1회 예약, 선택된 시점에서 후보 필터·선택, 빈 풀 종료 및 중복 선택 차단을 연결한다. Unity EditMode 68/68 통과. 이 코드는 실제 DayCycle·레이첼·사건 효과·저장과 연결되지 않고, 발생 여부와 시점 수 및 후보 선택 정책을 주입받는다. 정식 사건 계약은 REVIEW다.

DayCycle·시연 배급 이력·아침 후보 선택·통조림 시험을 조합한 별도 EditMode 사례에서 시작 전 수령/미수령에 따른 Day 1 후보 여부, 창고 0 유지, Day 1 미급식 후 Day 2 이력 갱신을 확인했다. 전체 70/70 통과. 이는 테스트가 직접 결합한 가상 생존자 시나리오이며 레이첼의 실제 데이터 연결·정식 풀·한 플레이당 재발 방지 검증이 아니다. 기존 무조건 사건 시험은 그대로다.

`EventOutcomeHistoryPrototype`은 시험 실행 중 사건 ID별 완료 여부·성공/실패를 보관하고 최초 기록 덮어쓰기를 거부한다. 통조림 시험 성공·실패 완료 뒤 동일 이력을 다음 아침 후보 필터에 전달해 재선택되지 않는 사례를 검증했으며 전체 Unity EditMode 73/73 통과. 선택만으로 완료를 기록하지 않는다. 시험 호출자가 완료 후 기록하고 이력을 보유하므로 실제 Event 실행과 저장·불러오기에 자동 연결된 것은 아니다.

2026-12-07 Director는 아침 돌발 발생 여부 판정 시점을 Dawn 완료 후 Morning 진입 직전으로 지정했다. 독립 `MorningTransitionPrototype`은 Day 1·Day 2에 Dawn 종료 요청 시 준비 후 기존 DayCycle 전환을 시험하며 EditMode 76/76 통과. 준비 콜백이 PhaseEnded(Dawn) 알림보다 먼저 실행되므로 Dawn 종료 정산과의 실제 순서 정합성은 미검증이며 정식 Host·사건 풀에 연결되지 않았다. 오류 정책은 시험 전용이다.

Dawn 순서 추가 검증: DayOneSurvivalのDayStarted処理의 Day 2 전날 배급 이력 갱신과 허기 감소가 독립 MorningTransitionPrototype의 판정 준비 전에 반영됨을 Day 1·2에서 검증했다.Unity EditMode 77/77。이는 기존 DayStarted 처리에 한정되며 향후 PhaseEnded(Dawn) 정산이나 정식 Host 연동 순서를 보장하지 않는다.

별도 MorningSlice 통합 시험은 Day 1 사전 배급 이력→Dawn 종료 요청 시 예약→Morning 후보 선택→통조림 성공/실패→완료 이력→시연 식사→Day 2 전날 배급 충족 상태에서 완료 사건 제외를 조합해 검증한다. EditMode 79/79 통과. 가상 생존자·강제 발생·단일 임시 시점이며 실제 씬·정식 Event Contract·저장과 연결되지 않는다. 기존 무조건 사건 시험은 유지된다.

독립 무조건 사건 시험을 보존한 채 DayOneSurvivalView에 별도 `Open morning pool test` 시연을 연결했다. A는 레이첼 대역이며 첫날 이전 배급은 수령, 발생은 강제, 발동 시점은 1개로 시험한다. 기존 Host가 Dawn을 끝내기 직전 예약하며 Morning에 버튼으로 후보를 처리한다. Day 1 결과·중복 차단·배급 후 Day 2 전날 수령 및 완료 사건 제외를 Windows 화면으로 확인하고 기존 무조건 실패 버튼도 확인했다. EditMode 82/82 및 Windows 빌드 성공. 실제 레이첼·가중치·확률·복수 시점·정식 풀·저장 미구현, Dawn 종료 알림 이전 예약 및 실행 중 오류 복구 미정이다. ZIP: `Builds/CanInPocket-2026-12-07/MorningPoolQA/Downfall-CanInPocket-MorningPool-Dev.zip`.

후보 풀 시연의 성공/실패 결과를 원문 창으로 전달하는 버튼을 추가했다. 수동 사건의 결과와 풀 사건 결과는 별도다. Windows 화면에서 풀 성공→성공 원문, 수동 실패→실패 원문을 확인했고 풀 실패 결과값은 자동 테스트로 확인했다. Unity EditMode 82/82 및 빌드 성공. 풀 실패의 실제 화면은 이번에 확인하지 않았다. `Builds/CanInPocket-2026-12-07/PoolNarrationQA/Downfall-CanInPocket-PoolNarration-Dev.zip`.

풀 원문 패키지 검증: ZIP을 별도 폴더에 압축 해제하여 300개 파일 전체의 SHA-256이 빌드와 일치함을 확인했다. 압축 해제본에서 풀 실패 결과→한국어 원문→실패 분기 및 배급 서술 수정 안내를 실제 화면으로 확인했다. 원안 수정은 여전히 미승인 검토 대상이다.

후보 풀 시험에서 잘못된 주사위 값으로 사건 판정이 예외를 내면 선택만 완료되고 사건은 미해결로 남던 결함을 수정했다. 시험용 Round는 선택 처리가 성공한 뒤 시도를 완료하고 처리 중 재진입을 거절한다. 유효하지 않은 주사위 후 재시도 및 중첩 처리를 검증해 Unity EditMode 84/84와 Windows 빌드가 통과했다. UI는 예외를 로그와 시험 창에 표시한다. 이는 특정 판정 오류의 시험 복구이며 범용 부분 효과 롤백·정식 저장 원자성을 보장하지 않는다. 이 빌드의 오류 화면은 수동 확인하지 않았다. ZIP: `Builds/CanInPocket-2026-12-07/PoolRetryQA/Downfall-CanInPocket-PoolRetry-Dev.zip`.

오류 주입 전용 격리 Windows 빌드에서 유효하지 않은 첫 주사위 결과가 시험 창과 개발 로그에 오류로 표시되고, 두 번째 정상 입력에서 같은 아침 사건이 성공하는 것을 실제 화면으로 확인했다. 주입용 소스는 빌드 후 즉시 작업 공간 원본과 동일하게 복원했고 일반 배포 ZIP에는 주입하지 않았다. 이 확인은 해당 오류의 재시도에 한정되며 범용 부분 효과 롤백은 검증하지 않는다.

아침 후보 풀 시연에 무작위·시험 성공(주사위 6)·시험 실패(5) 버튼을 제공한다. 후보 조건과 한 번 발생하는 시험 이력은 유지되므로 다른 분기를 보려면 시연 재실행이 필요하다. Windows 화면에서 실패 버튼과 실패 원문을 확인했고 Unity EditMode 84/84, Windows 빌드가 통과했다. 성공 버튼의 실제 화면 조작은 이번 빌드에서 확인하지 않았으며 기존 관련 자동 테스트는 통과했다. `Builds/CanInPocket-2026-12-07/PoolBranchQA/Downfall-CanInPocket-PoolBranch-Dev.zip`.

후보 풀 분기 버튼 ZIP을 압축 해제해 300개 파일 SHA-256을 빌드와 대조했으며 모두 일치했다. 압축 해제본의 실제 화면에서 성공(6) 버튼 → 성공 결과 → 한국어 성공 원문을 확인했다. 실패 버튼 및 실패 원문은 같은 빌드 산출물에서 앞서 확인했다.

2026-12-07 Director 결정: 아침 발동 시점은 배급 전·후 두 개, 균등 선택. 배급 후는 명시적 배급 완료 직후이며 완료 전 Morning 종료 요청은 배급 완료로 간주한다. 통조림은 배급 전 풀이다. 후속 결정으로 완료 후 추가 식사 배분은 금지되며 Morning 종료 요청으로 발생한 배급 후 사건을 마칠 때까지 Morning을 유지한다.

`MorningMealMilestonesPrototype`은 생존자별 시험 아침에서 발동 시점 두 개를 선택하고 배급 전 풀과 배급 완료 후 풀을 분리한다. 명시적 완료와 Morning 종료 요청은 동일한 완료 시점으로 연결하며, 미급식·빈 풀·중복 호출을 시험했다. Unity EditMode 89/89 통과. 실제 UI·DayCycle·레이첼·정식 사건 데이터 연결은 아직 없다. 당시에는 추가 배급 제한과 사건 표시 중 Phase 상태가 미정이었으며 2026-12-07 후속 Director 결정으로 확정되었다.

2026-12-07 Director 추가 결정: 배급 완료 후 추가 식사 배분 금지. Morning 종료 요청으로 배급 후 사건이 발생하면 마칠 때까지 Morning 유지. 통조림의 분기와 배급 금지 불만은 무관하다. Meal Owner에 기록했다.

DayOneSurvival 시연은 Morning 식사 배분 완료 후 추가 식사 지급을 거부하고, 배급 없이 완료 가능하며 다음 날 초기화한다. 시연 화면은 완료 버튼과 Morning 종료 요청 시 자동 완료를 제공한다. Unity EditMode 91/91, Windows 빌드 및 배급 없이 완료→추가 식사 거절 화면 확인. 배급 후 사건 선택·표시 중 Morning 유지 기능은 아직 연결되지 않았으며 자동 완료는 이 화면의 Host 요청 경로에 한정된다. 별도 탐험 보급은 식사 배분 완료로 제한하지 않았다. ZIP: `Builds/CanInPocket-2026-12-07/MealCompletionQA/Downfall-CanInPocket-MealCompletion-Dev.zip`.

독립 `MorningExitPrototype`은 Morning 종료 요청 시 배급 완료 후 시험 배급 후 사건이 선택되면 끝날 때까지 Morning을 유지하고, 사건 완료 뒤 Noon으로 전환한다. 별도 명시 완료로 사건이 선택된 경우 완료 후에도 Morning에 남아 종료 요청을 기다린다. 빈 풀은 무발생으로 종료한다. 실제 DayCycle·DayOneSurvival을 조합한 Unity EditMode 94/94 통과. 가상 사건과 강제 배급 후 시점이며 실제 Host·씬·정식 사건 표시·저장에는 연결하지 않았다.

DayOneSurvivalViewの `Open morning pool test` から明示有効化する独立した仮の配給後事件テストを追加した。Morning終了要求→配給完了→試験事件表示中はMorning→終了後NoonをWindows画面で確認。名目上の缶詰事件とは独立した強制発生の技術試験で創作正本ではない。時間進行は既存DayCycleHostへ委譲する。Unity EditMode 95/95。明示的配給完了側は自動テストで確認し実画面未確認。保存・正式事件プール・シーン横断や本番の1人1回統合は未実装。ZIP: `Builds/CanInPocket-2026-12-07/AfterMealQA/Downfall-AfterMeal-Dev.zip`。

AfterMealQA ZIP을 별도 압축 해제해 300개 파일 SHA-256 일치를 확인했다. 실제 화면에서 명시적 배급 완료→가상 사건 표시 중 Morning→사건 종료 후에도 Morning→추가 식사 거부(식량 불변)→별도 종료 요청 후 Noon을 확인했다. 가상 사건은 통조림과 별도인 시험이다.

## Governance / CI Status

2026-12-02 Director 승인: Project Governance CI 차단 요인(`MECH_NPC_Stats_System` Frontmatter `----` 오류, Lifecycle Status 미허용, `data` Type 미지원)을 `DF-OPS-P0-GOVERNANCE-REPAIR-01` / PR #45로 해결해 main에 병합했다. `tools/wiki/build_index.py`는 DOCUMENT_GOVERNANCE §5 Lifecycle Status와 §6 Legacy 상태를 함께 허용하며 `complete`는 `APPROVED`와 구분된다. Authority 필수화는 범위 밖이다. 남은 운영 과제는 `Build Wiki Index`와 `Project Governance` 워크플로가 main에 동시에 자동 커밋을 push할 때 발생하는 경쟁 실패다.

후속 원문 테스트는 Wiki 원본을 수정하지 않고 도입·성공·실패 서술 전문을 시험 전용 Resources로 복사해 결과에 따라 표시한다. Windows 개발 빌드 생성 및 EditMode 54/54가 통과했다. 압축을 푼 빌드에서 도입부와 성공·실패 분기 전문을 스크롤해 화면 표시를 확인했고, 빌드 파일 해시도 대조했다. 배급 시스템은 여전히 연결되지 않는다.
