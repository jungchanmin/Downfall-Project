---
id: REVIEW_Event_Term_Mapping
title: 이벤트 원안 용어와 현행 NPC Stat 대응 충돌 목록
type: planning
authority: REFERENCE
status: DRAFT
version: 0.1.0
last_updated: 2026-12-06
---

# 이벤트 원안 용어와 현행 NPC Stat 대응 충돌 목록

조사 문서다. 대응을 확정하거나 이벤트 원문을 수정하지 않는다. "대응 후보"는 Director와 Owner 검토용 `PROPOSAL`이다. 기준은 `acee780`의 `Wiki/05_Events/by_day/Day_any`(A001–A008, B001–B006) 14개 파일과 `MECH_NPC_Stats_System`(APPROVED v2.1.0)이다. 관련 검토: [대표 장면 후보 검토](REVIEW_Representative_Scene_Candidates.md) §5 CONFLICT-2.

## 1. 사용 빈도 (이벤트 14개의 trigger, stat_delta, 판정 필드)

| 원안 용어 | 사용 위치 수 | 비고 |
|---|---|---|
| 스트레스 | trigger 12, stat_delta 33 | 전체 이벤트에서 가장 많다 |
| 정신력 | stat_delta 12 | |
| 친밀도 | trigger 2+, stat_delta 10 | trigger 문법이 `stat:` 안에 있다 |
| 침식도 | trigger 6, stat_delta 7 | |
| 호감도 | trigger 1, stat_delta 2 | B005 |
| 허기 | stat_delta 3 | |
| 피로도 | trigger 1 | |
| 전투력, 탐색, 지능, 기술, 매력 | 판정 또는 조정 각 1 | |

## 2. 대응표

| 원안 용어 | 현행 승인 상태(`MECH_NPC_Stats_System`) | 판정 | 필요한 결정 |
|---|---|---|---|
| 정신력 | §4.2 `정신력 — Sanity` 존재 | 일치 | 없음. 단, 판정에서 쓰는 Source Value 산식은 Check 쪽 미정 |
| 허기 | §4.4, 범위 -3~10, 높을수록 양호 | 일치. 원안 `허기 -1`은 부정 방향 아님(수치 감소) | 방향은 일치. Owner는 Meal이 변화 규칙 소유 |
| 피로도 | §4.6 존재 | 일치 | 방향(높을수록 나쁨 여부)은 원문 확인 필요 |
| 탐색 | §5.2 Exploration (Legacy `Search`와 구분) | 일치 후보 | 이름 대응 확인 |
| 기술 | §5.6 Technique | 일치 후보 | |
| 매력 | §5.7 Charm | 일치 후보 | |
| 지능 | §5.8 Intelligence | 일치 후보 | |
| 전투력 | 현행 8능력은 `Combat`(§5.1)이며 `전투력`은 없다 | 불일치 | `전투력` → `Combat` 대응 승인 필요(추정 금지) |
| 스트레스 | §4.3: `스트레스`는 `멘탈`로 **이름과 값 방향이 모두 바뀌었다**. "스트레스 +2"는 현행 표현으로 "멘탈 -2" | **방향 반전 충돌** | 아래 §3 |
| 침식도 | NPC Stats에 정의 없음. `DOCUMENT_RULES`(draft)는 Core가 침식도를 보유한다고 적는다. Reward Appraisal은 "침식도 ±3"을 인용 | 소유 Owner 불명 | Owner 지정 필요. Core 상태인지 R18 모듈인지도 미정 |
| 친밀도 | §9와 개정 이력: NPC Stat이 아니라 Relationship System으로 이동 | 문서 없는 Owner | Relationship System 계약 선행 |
| 호감도 | 어디에도 정의 없음. `Hideout.md`는 "호감도 이벤트"를 상호작용 후보로 언급 | 정의 없음 | `친밀도`와 같은 값인지, 별개인지 결정 필요 |
| 종속도 | Wiki 정본에 없음. ConfigureBook `NMR002`의 `Leader_종속도`만 존재 | 정의 없음 | 위 Draft 원고 한정 용어 |
| 충성도, 불만도 | §7.1, §7.2 존재(0~10). 변화·임계값은 NPC Behavior System | Owner 문서 없음 | 사건에서 쓰려면 Behavior 계약 필요 |

## 3. 스트레스 → 멘탈 방향 반전 상세

이전 검토(대표 장면 후보 검토 CONFLICT-2)에서 "`스트레스`는 현행 명칭이 아니다"라고만 적었다. 정정: 문제는 이름뿐 아니라 **값 방향**이다. NPC Stats §4.3은 멘탈을 0~10, 높을수록 양호한 값으로 정의하고 `스트레스 +2`를 `멘탈 -2`로 읽는다고 명시한다.

영향 예:

| 원안 | 문자 그대로 읽은 결과 | 대응 가정 시 | 영향 |
|---|---|---|---|
| `스트레스: { gte: 2 }` (trigger, 12곳) | 멘탈 2 이상 | 스트레스가 높아야 한다면 멘탈이 **낮아야** 한다 | 단순 이름 치환(`스트레스`→`멘탈`)은 조건 의미를 정반대로 만든다 |
| `Rachel.스트레스: +2` (stat_delta, 33곳) | 멘탈 +2 | 멘탈 -2 | 이벤트 분기 결과가 반대로 구현된다 |
| `스트레스 −1` (Reward Appraisal R1) | 멘탈 -1 | 멘탈 +1 | 보상표 방향도 반전 |

또한 `gte: 2` 같은 임계값을 `멘탈 <= 8`로 옮길지 `멘탈 <= 2`로 옮길지는 스트레스 초기값·범위 의존이며 문서에 없다. 임계값 변환은 `REBALANCE_REQUIRED`이며 추정하지 않는다.

## 4. 인용된 근거의 추적 불가 항목

- `MECH_Event_Reward_Appraisal`은 "스탯 변동 상한은 `MECH_NPC_Stats_System` SECTION 6-4를 따른다"고 적지만, 현행 NPC Stats §6은 `Ability Ownership Boundary`이며 하위 6-4와 해당 상한(기본 스탯 ±3, 능력 ±1, 친밀도 ±1, 침식도 ±3)은 문서에서 확인되지 않았다. 인용 오류 또는 삭제된 절이다. 상한 값은 `LEGACY_BALANCE`로 취급한다.
- `MECH_Event_Reward_Appraisal`, `MECH_R18_Disposition_System`은 `status: complete`이며 Authority 지정이 없다. `PROJECT_INDEX`상 Event Domain은 `UNKNOWN / UNREVIEWED`다.
- `DOCUMENT_RULES.md`는 `status: draft`이므로 "Core가 침식도·친밀도를 보유한다"는 문장을 승인된 소유권으로 쓰지 않는다.

## 5. 결정 요청과 권고

1. **스트레스 이벤트 처리:** 이름 치환과 방향 반전을 사건 원안별로 승인할지, 원안은 두고 변환 계층을 둘지. 권고: 원안 본문은 건드리지 않고 승인된 대응표와 임계값을 별도 데이터 계약에 둔다. 이유: 창작 원본 수정 금지(AGENTS.md §5)와 일치.
2. **침식도 Owner:** Core 상태로 둘지, 별도 시스템(Relationship, Event 등)이 소유할지.
3. **친밀도·호감도 통합 여부**와 Relationship System의 선행 계약 범위.
4. **전투력 → Combat** 대응 확인.
5. **Reward Appraisal 상한값**의 정본 위치. 새 Owner를 정하기 전에는 구현 기본값으로 쓰지 않는다.

## 6. 영향받는 구현과 인계

- 현재 Unity 구현에는 이벤트 입력이 없다. 이 문서의 결정 전에는 이벤트 데이터 구현이 불가능하다.
- Codex 인계: 위 1~4가 승인되면 용어 대응표를 데이터 계약으로 옮기는 작업이 선행 구현 후보다. 겹치는 파일 없음(신규 문서). 편집 제안: `PROJECT_INDEX` Event Domain 항목에 본 문서 링크 추가는 Codex 통합 접점이므로 직접 수정하지 않았다.
