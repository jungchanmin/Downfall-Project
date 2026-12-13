# Downfall — Current Context Recovery

Last reviewed: 2026-12-06

이 문서는 세션 복구용 현재 상태 요약이다. **Gameplay Rule의 Authoritative Owner가 아니다.** 최신 Director 지시와 `PROJECT_INDEX`가 가리키는 실제 Owner를 확인하고 충돌은 보고한다. 이 요약으로 Candidate를 승인하거나 구현 요구사항을 새로 만들지 않는다.

역할: `AGENTS.md` = 운영 규칙; `PROJECT_CHARTER` = 프로젝트 방향; `PROJECT_INDEX` = Authority 경로; `CONTEXT_CURRENT` = 현재 상태 복구; Owner 문서 = 정본 규칙; Git History = 변경 이력.

## Current Phase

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

## Governance / CI Status

2026-12-02 Director 승인: Project Governance CI 차단 요인(`MECH_NPC_Stats_System` Frontmatter `----` 오류, Lifecycle Status 미허용, `data` Type 미지원)을 `DF-OPS-P0-GOVERNANCE-REPAIR-01` / PR #45로 해결해 main에 병합했다. `tools/wiki/build_index.py`는 DOCUMENT_GOVERNANCE §5 Lifecycle Status와 §6 Legacy 상태를 함께 허용하며 `complete`는 `APPROVED`와 구분된다. Authority 필수화는 범위 밖이다. 남은 운영 과제는 `Build Wiki Index`와 `Project Governance` 워크플로가 main에 동시에 자동 커밋을 push할 때 발생하는 경쟁 실패다.
