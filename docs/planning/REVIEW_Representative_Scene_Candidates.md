---
id: REVIEW_Representative_Scene_Candidates
title: 첫 대표 장면 후보와 선택→관계·사건 계약 공백 검토
type: planning
authority: REFERENCE
status: DRAFT
version: 0.1.0
last_updated: 2026-12-06
---

# 첫 대표 장면 후보와 선택→관계·사건 계약 공백 검토

이 문서는 Claude의 검토 초안이다. Gameplay 규칙의 Owner가 아니며 어떤 후보도 승인하지 않는다. 장면 선정, 수치, 관계 변화량, 정본 승격은 Director 결정이다. `PROPOSAL` 표기는 승인된 사실이 아니다.

## 1. 기준과 근거

- 기준 커밋: `acee780` (main). 이 문서는 별도 브랜치 `claude/design-scene-contract`의 새 파일이며 기존 문서와 Codex 작업 트리는 수정하지 않았다.
- 읽은 문서: `AGENTS.md` 지정 순서의 `CONTEXT_CURRENT`(Codex 미커밋 갱신본 포함), `IMPLEMENTATION_ROADMAP`(미커밋 v0.4.0), `REPORT_Day_One_Survival`, `MECH_Survival_Meal_System`(APPROVED), `MECH_NPC_Stats_System`(APPROVED) §4.4·§7·§9·§15, `Time_System`, `PROJECT_INDEX` Event Domain, `Wiki/05_Events` A005·B001–B006, `Guide_Gavin_Jackson`, `Guide_Rachel_Lopez`, ConfigureBook `NMR002`, 구현 `DayOneSurvival.cs`.
- 읽지 않은 것: Google Drive의 창작 정본(Argon 자료), 승인 근거가 되는 별도 Director 대화. 이 점은 아래 후보 평가의 한계다.
- 승인 상태 요약: 생존·식사·허기·NPC 사회 상태 범위는 `CURRENT / APPROVED`. Event Domain은 `Authority UNKNOWN / UNREVIEWED`이며 Event System Contract와 Relationship System은 문서가 없다. 이벤트 문서의 `status: complete`는 작성 완료 표시이지 Authority 승인이 아니다.

## 2. 현재 구현이 이미 가진 입력

`DayOneSurvival`은 Morning 수동 식사(`ServeMeal`)의 결과를 `Outcome`으로 돌려주고 허기·식량만 바꾼다. 다음은 **없다**.

| 있는 것 | 없는 것 |
|---|---|
| 식사 성공/거절 결과 값(호출자 반환) | 그 결과를 남기는 기록. `HasReceivedMealToday`는 `DayStarted`에서 초기화되어 "어제 배급" 정보가 사라진다 |
| 생존자 두 명(A/B 시연 데이터) | 이름·성격이 있는 생존자, 관계 대상(Leader) |
| 허기 -3~10, 부재 상태 | 불만도·충성도·관계값 |
| `DayStarted` 신호 | 사건 평가 시점과 사건 기록 |

따라서 "생존 선택의 결과가 관계·사건으로 드러난다"를 만족하려면 **선택 기록 → 사건/관계 평가 → 한 번만 적용 → 다음 화면에서 읽기**의 네 연결이 모두 새로 필요하다.

## 3. 대표 장면 후보 (3개, 모두 `DIRECTOR_REVIEW_REQUIRED`)

공통 전제: 플레이어 선택은 Morning의 배급 결정(지급 / 미지급, 수량)이다. 이는 `MECH_Survival_Meal_System`이 이미 허용한다(배분 없이 Morning 종료 가능).

### 후보 C1. 품속의 통조림 (`EVT_A005`, 레이첼, 아지트 주방)

- 플레이어 선택: 전일 Morning에 레이첼 배급 여부와 수량.
- 즉시 결과: 현재 구현의 허기·식량 변화. 사건은 즉시 일어나지 않는다.
- 이후 화면에서 확인할 변화: 다음 Morning에 주방 사건이 발생하고, 분기에 따라 통조림을 서랍에 돌려놓거나(레이첼 정상 배급) 품속에 숨긴 채 자기 몫을 건너뛴다(허기 -1 원안).
- 필요한 Owner 결정: Event System Contract(발동·분기·1회성), 사건의 판정 방식, 기억 플래그 소유권, 레이첼이 첫 하루 생존자로 쓰이는지.
- 재사용 가능한 구현: DayCycle Morning/`DayStarted`, 식사 성공 결과, 허기 변경 경로. 레이첼 데이터는 재사용 불가(시연 생존자는 A/B).
- 한계: 플레이어의 선택은 사건 **전**에만 있고 사건 안에는 선택지가 없다(원안 `resolution.mode: stat_check`). 관계가 아니라 "배급 → 사건 조건" 연결을 검증한다.
- 충돌·미정(원안 기준): `스트레스`는 현행 NPC Stat 명칭이 아니다(NPC Stats §4 "Stress는 현행 NPC Stat 명칭으로 사용하지 않는다"). `dc: 12`는 승인 Difficulty 표(7/9/11/13/15/17)에 없다. `Flag_Daily_Ration_Received_Yesterday`, `Flag_Daily_Ration_Phase_Active`는 어떤 Owner에도 정의가 없다. 발동 하한 `day >= 3`은 첫 하루 빌드 밖이다.

### 후보 C2. 식량의 위화감 (ConfigureBook `NMR002`, 레이첼, Morning 식당)

- 플레이어 선택: 장면 안에서 리더 선택지 둘(`레이첼의 어깨를 붙잡고 통조림을 가리킨다` / `내용물을 짓밟으며 다그친다`). 사건 발생 전 배급 조건은 원고에 없다.
- 즉시 결과(원고 태그): 정신력·침식도 변화, `식량 공포증` 플래그(후속 배급 패널티), `Leader_종속도` 상승, 정오 탐험 명중률 저하.
- 이후 화면에서 확인할 변화: 같은 Day Noon의 성능 저하 또는 이후 Morning 배급 패널티.
- 필요한 Owner 결정: 모든 태그 수치와 용어(`종속도`, `침식도`는 현행 NPC Stat이 아님), 배급 패널티의 내용, 관계 시스템의 존재.
- 재사용 가능한 구현: 거의 없음. 정오 탐험·명중 수치가 현재 빌드에 없다.
- 한계: 원고는 `Draft`(ConfigureBook)이며 Wiki 등록·`CONFIGUREBOOK_IMPORT_TRACKER` 항목이 없다. 수치(-20, +10 등)는 `LEGACY_BALANCE`로 취급해야 한다.
- 장점: 플레이어 선택이 장면 안에 있고 관계(리더 종속) 표지가 있다.

### 후보 C3. 장부의 배급 통제 (가빈 잭슨, 승인 문서 기반 신규 장면)

- 플레이어 선택: 배급을 가빈의 통제 규칙(예: 배급량 삭감)에 맡길지 직접 배분할지, 또는 미지급.
- 근거 자료: `Guide_Gavin_Jackson`의 물자 입출고 통제, "배급량을 15% 삭감" 같은 말투 예시, 규칙 위반 시 배급 삭감. 이것은 **캐릭터 설정**이며 이벤트 문서가 아니다.
- 즉시 결과: 승인된 `NPC Stats`의 불만도·충성도(0~10)만이 소유 가능한 상태다. 변화 규칙·임계값은 NPC Behavior System 소유이며 문서가 없다(`MECH_Survival_Meal_System` 미정 범위도 "충성도·불만·이벤트의 효과와 확률"을 미정으로 둔다).
- 이후 화면에서 확인할 변화: 불만도/충성도 변화에 따른 가빈의 대사 또는 거절 반응. 정의된 것이 없다.
- 필요한 Owner 결정: 신규 `CREATIVE_SPEC`(Argon), 관계/행동 시스템 계약, 관계 대상 모델(NPC→Leader).
- 재사용 가능한 구현: 식사 결과, 허기. 나머지는 신규.
- 한계: 창작 내용이 없어 Claude가 장면을 만들 수 없다(AGENTS.md §12 서사 결정 금지). 구조만 제안 가능.

### 비교와 권고안

| 기준 | C1 품속의 통조림 | C2 식량의 위화감 | C3 장부의 배급 통제 |
|---|---|---|---|
| 선택이 장면 안에 있음 | 아니오(선택은 전일 배급) | 예 | 예(신규) |
| 관계 표지 | 약함(기억 플래그) | 있음(종속도, 레거시) | 있음(불만도/충성도, 규칙 미정) |
| 현재 구현 재사용 | 높음(식사 결과, Morning) | 낮음 | 중간 |
| 원본 자료 완성도 | 사건 문서 있음 | 원고 Draft | 설정만 있음 |
| 미정 수치·용어 수 | 중간 | 많음 | 매우 많음 |

**RECOMMENDED: C1을 첫 플레이 판정용 최소 장면으로** 선택하고 관계 변화는 후속으로 분리한다. 이유는 "승인된 선택(배급) → 기록 → 사건 조건 → 한 번 적용 → 다음 날 관찰"의 전체 연결을 가장 적은 신규 창작으로 검증하기 때문이다. 대표 장면이 "관계"를 요구한다면 C2/C3가 맞지만 선행 결정이 크다. **ALTERNATIVE: C2**를 선택하면 Event System Contract와 용어 정합화가 먼저다. 이 권고는 설계 비용 기준이며 어떤 장면이 게임의 정체성에 맞는지는 Director가 정한다.

## 4. 계약 공백 (선택을 어디서 읽고, 누가 한 번 바꾸고, 언제 다음 장면이 읽는가)

| ID | 공백 | 현재 문서/코드 | 분류 |
|---|---|---|---|
| G1 | 배급 선택(지급·미지급·수량·대상)을 어디에 기록하는가. 일 경계를 넘어 보존하는가 | Meal 규칙은 "마지막 배급 이후 시간", "연속 급식/미급식"을 참조하지만 내부 값과 초기화가 미정이다. 코드는 일 단위 플래그를 초기화한다 | `UNDEFINED REQUIREMENT` |
| G2 | Event System Contract: 발동 조건 문법, 후보 선정, 가중치, 1회성, 기록 | Event Domain `UNREVIEWED`. 원안은 `trigger.all/any/not`, `event_history`, `flag`를 쓰나 해석 규칙의 Owner가 없다 | `UNDEFINED REQUIREMENT` |
| G3 | 사건을 언제 평가하는가 | Time_System은 Dawn 신호에 반응하는 시스템이 World Event 판정과 Event Token을 만든다고 기술하고, 원안 사건은 phase `아침`에 발생한다 | 충돌 가능, §5 참조 |
| G4 | 한 번만 적용 | 원안의 `event_history`/기억 플래그가 유일한 근거. 복귀 중복 방지(`ConfirmReturn`)와 같은 종류의 멱등 계약이 없다 | `UNDEFINED REQUIREMENT` |
| G5 | 관계 데이터 모델 | NPC Stats §9: 관계는 Relationship System 소유, 친밀도/신뢰/적대는 NPC 단독 Stat이 아니다. 이벤트 원안은 `친밀도`, `호감도`, `종속도`를 stat처럼 읽는다 | 용어 충돌 + 문서 부재 |
| G6 | 사건 판정을 1d12 Check와 어떻게 연결하는가 | 원안 `stat_check dc: 12`·보정 `+2/+1/-1/-2`가 승인 Check(1d12, 난이도 7~17, 보정 상한 ±3)와 맞지 않는다. Source Value 산출 미정 | `REBALANCE_REQUIRED` |
| G7 | 생존자 정의 | 시연은 `Survivor A/B`. 이벤트는 레이첼·가빈 전용이다. R3 최소 Roster 범위 결정이 필요하다 | `DIRECTOR_REVIEW_REQUIRED` |
| G8 | 정식 탐험 복귀 확정과 식량 이전 순서 | 로드맵 R2 검토 항목과 동일. 대표 장면이 배급 선택에 한정되면 필요 없다 | 이 문서 범위 밖 |

## 5. 충돌 보고

**CONFLICT-1 — 사건 평가 시점**

- Source A: `Time_System` §6 Dawn: World Event 판정과 Event Token 생성은 Time이 소유하지 않고, 해당 시스템이 Dawn 전환 신호에 반응해 처리한다고 기록한다.
- Source B: `EVT_A005` 등 원안 사건은 `phase: 아침` 발생을 전제하고 `Flag_Daily_Ration_Received_Yesterday`를 읽는다. 배급 자체는 `MECH_Survival_Meal_System`상 Morning 행동이다.
- 충돌: 전일 배급 기록이 완성되는 시점(전일 Morning)부터 사건이 보이는 시점(다음 Morning)까지, 판정이 Dawn인지 Morning 진입인지 미정이다. 둘은 모순은 아니지만 "누가 언제 읽는가"를 하나로 정해야 한다.
- 기술 영향: 사건 평가가 `DayStarted`에 걸리면 Day 2 Dawn 허기 감소와 같은 신호를 쓴다. 평가 순서(허기 감소 → 사건 평가)에 따라 허기 조건 사건의 결과가 달라진다.
- 선택지: (A) Dawn에 Event Token만 만들고 Morning에 사건 장면을 제시한다. (B) Morning 진입 시 판정한다. (C) 사건별 지정.
- 권고안: **(A)**. 이유: Time Owner 문구와 일치하고 평가를 한 번 고정할 수 있다. Director가 결정한다.

**CONFLICT-2 — 용어** (`CONTEXT_CURRENT`/NPC Stats 대 이벤트 원안)

`스트레스`, `침식도`, `친밀도`, `호감도`, `종속도`는 현행 NPC Stat(체력·정신력·멘탈·허기·컨디션·피로도·충성도·불만도·적응도·욕구불만)에 없다. NPC Stats는 `Stress`를 현행 명칭으로 쓰지 말라고 명시한다. 이벤트를 구현 대상으로 삼기 전에 용어 대응표가 필요하다. 대응을 추정하지 않는다. 정정: `스트레스`→`멘탈`은 이름과 값 방향이 모두 바뀐 것이므로(NPC Stats §4.3) 단순 치환이 아니다. 상세는 [용어 대응 충돌 목록](REVIEW_Event_Term_Mapping.md).

## 6. 최소 계약 초안 — `PROPOSAL` (C1 기준, 승인 전 구현 금지)

아래는 Director가 C1 또는 유사 장면을 선택했을 때 Codex가 구현 가능한 형태로 만든 **제안**이다. 필드와 명칭은 승인된 것이 아니다.

1. **MealRecord**(Survival/Meal Owner가 생성). 키: Day, 생존자 ID. 값: 결과(`Served` / `NotServed`), 수량, Morning 종료 시점 확정. 입력은 `ServeMeal` 성공과 "Morning 종료까지 미지급"이다. 미지급은 호출이 아니라 Morning 종료 시 확정해야 한다(현재 코드는 이 입력이 없다). 이 기록은 Save 포맷이 아니다.
2. **평가**: CONFLICT-1 (A) 선택 시, Dawn에 사건 조건을 평가해 Token을 만든다. 조건은 MealRecord와 승인된 생존자 상태만 읽는다. 읽기만 하며 상태를 바꾸지 않는다.
3. **적용 1회**: 사건 해결 시 Event Owner가 (eventId, Day, 대상 생존자)로 한 번만 결과를 확정하고 허기·정신력 같은 값 변경은 각 Stat Owner에 요청한다. 동일 키 재요청은 상태를 바꾸지 않고 거절한다.
4. **표시**: 다음 화면에서 사건 장면 텍스트와 변화한 상태 구간을 읽는다. 내부 수치는 표시하지 않는다(Meal §허기 변화).

소유권 대응: 식사 기록 → Survival/Meal, 허기 변경 → NPC Stats가 보유·Meal이 규칙 소유, 사건 조건과 1회성 → Event System(미정), 관계/불만 변경 → Relationship/NPC Behavior(미정).

### 수락 기준 초안 (플레이 판정용, 값은 임시 시연 데이터)

| 사례 | 시작 조건 | 플레이어 행동 | 기대 결과 |
|---|---|---|---|
| 정상 | 동일 초기 데이터, 생존자 X | Day N Morning에 X에게 지급 | Day N+1에 사건 조건이 참, 사건이 한 번 제시되고 X의 상태가 한 번만 바뀐다 |
| 대조 | 위와 동일 | Day N Morning을 지급 없이 종료 | Day N+1에 해당 사건이 제시되지 않거나 미지급 분기만 제시된다(어느 쪽인지는 장면 결정 필요) |
| 실패 | X가 부재 또는 지급 거절(`InsufficientFood`) | 지급 시도 | MealRecord에 `Served`가 남지 않고 사건 조건이 참이 되지 않는다 |
| 중복 | 사건 해결 후 | 같은 Day에 평가·해결을 다시 요청 | 상태·식량·플래그가 변하지 않는다 |
| 경계 | Day 25 | Night 종료 | 25일 경계 이후 새 사건을 만들지 않는다(기존 `IsCampaignTimeEnded` 정책과 정합 확인 필요) |

## 7. Director 결정 요청

1. 첫 대표 장면: C1 / C2 / C3 / 다른 안. 권고 C1.
2. 장면에 필요한 "관계"의 최소 의미: 사건 조건만(C1) vs 관계값 변경 포함(C2/C3). 후자면 Relationship System 계약이 선행이다.
3. 사건 평가 시점: CONFLICT-1 (A)/(B)/(C).
4. 첫 사건의 생존자: 레이첼 사용 여부 또는 시연 A/B 확장.
5. 미지급 분기: 사건이 없어도 되는지, 별도 분기가 필요한지.

## 8. Codex 인계

- 구현 가능 범위(승인 후): C1 확정 시에만 MealRecord와 Dawn 평가 훅. 사건 본문, 판정, 관계 변경은 제외.
- 선행 승인: 위 §7의 1·3·4번, Event System Contract 최소 범위 승인.
- 입력: MealRecord, 현재 Day/Phase. 출력: Event Token 또는 해결 기록. 상태 소유자는 §6 소유권 대응.
- 겹치는 파일: `UnityProject/Assets/Scripts/Survival/DayOneSurvival.cs`(Codex 작업 트리의 미커밋 신규 파일). 이 문서는 Unity 파일을 수정하지 않았다. `CONTEXT_CURRENT`와 `IMPLEMENTATION_ROADMAP`은 Codex가 미커밋 수정 중이므로 이 브랜치에서 수정하지 않았다.
- 통합 접점 제안(미적용): `IMPLEMENTATION_ROADMAP` "다음 검토"의 RECOMMENDED/ALTERNATIVE 두 항목을 본 문서 C1/C2에 연결하는 링크 한 줄, `CONTEXT_CURRENT`의 다음 로드맵 검토 문장에 본 문서 링크 추가.

## 9. 검증 한계

문서만 검토했다. Unity 빌드나 테스트는 실행하지 않았다. 코드 사실(`DayOneSurvival`의 Outcome, 일 단위 플래그 초기화)은 `acee780` 이후 Codex의 미커밋 파일을 읽은 것이며 커밋 전에 바뀔 수 있다.
