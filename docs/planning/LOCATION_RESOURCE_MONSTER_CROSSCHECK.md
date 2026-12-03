# 장소 자원·괴물 후보 대조 보고서

- 작성일: 2026-12-03
- 대상: `Wiki/02_World/Locations/` 15개 장소 문서의 `TODO — Resource/Item/Monster 대조` 항목
- 상태: **제안 (디렉터 승인 전).** 이 문서는 장소 정본을 수정하지 않고, 대조 결과와 결정이 필요한 항목만 기록한다.

## 1. 대조 기준 (현행 정본)

| 기준 | 내용 | 출처 |
|---|---|---|
| Core Resource | 식량, 부품, 금화, 명성, 단서 (5종) | `MECH_Resource_System` §3 |
| Resource 아님 | 장비, 유물, NPC, 관계값, 세력 평판 | `MECH_Resource_System` §3, §16, §21 |
| 아이템 보상 | 의료품 등은 Resource가 아닌 Item Acquisition | `MECH_Resource_System` §17 |
| 일반 괴물 원형 | `ARCH_Human_Armed`, `ARCH_Human_Anomaly`, `ARCH_Beast_Pack`, `ARCH_Undead_Horde`, `ARCH_Spectre`, `ARCH_Phenomenon`, `ARCH_Insect_Mimic`, `ARCH_Tendril_Fragment` | `MONSTER_DB` §1 |
| 등재 개체 | 약탈자, 광신도, 자경단원(말단), 거대이빨악어(네임드), 잔혹한 살점포식자(네임드) | `MONSTER_DB` §2~4 |
| 미작성 의존성 | `FACTION_DB`, Item/Artifact DB(`ITEM_Relic_DB`), 요일 유형/네임드 출현 풀, R18 세부 | `MONSTER_DB` §6, `EVT_Template_v2_Spec` |

## 2. 장소별 대조 결과

"확정 가능"은 현행 정본만으로 등록할 수 있다는 뜻이다. "보류"는 대조 대상 정본이 아직 없다는 뜻이다.

| 장소 | 자원 후보 → 정본 매핑 | 괴물·세력 후보 → 정본 매핑 |
|---|---|---|
| 아지트 `Hideout` | 식량 재배·보관 → **식량** (확정 가능). 도구 제작 → **부품** (확정 가능) | 외부 괴물 없음, 내부 갈등 중심. 괴물 등록 불필요 |
| 성당 `Cathedral` | 로어·고문서 → **단서** (확정 가능). 성물·무기고·유물 → Item/Artifact (보류) | 광신도 → `Human_Cultist` (확정 가능). 유령 → `ARCH_Spectre` (확정 가능). 보스급 존재는 보류 |
| 공원 `Foggy_Park` | 낚시·희귀 자원 → 식량/부품 중 미정. 암상인 → **금화** (확정 가능) | 안개 이상현상 → `ARCH_Phenomenon` 후보. 구체 개체 보류 |
| 버려진 폐가 `Abandoned_Cabins` | 부품 수집 → **부품** (확정 가능). 화학 재료·독극물 → Item (보류) | 납치꾼·인간형 위협 → `ARCH_Human_Armed` (확정 가능). 세력 거래는 `FACTION_DB` 대기 |
| 마을회관 `Town_Hall` | 징발·통행세 → **금화/식량** 손실로 매핑 가능. 패스권 → 보류 | 자경단 → `Human_Vigilante` (확정 가능). 고유 간부는 보류. 평판 효과는 §21 세력 평판 경계 |
| 상점가 `Shopping_District` | 식량 약탈 → **식량**, 공구·전자 부품 → **부품** (확정 가능). 의약품·연료 → Item (보류) | 자경단·악마 조직 → `Human_Vigilante` + 악마 조직 원형 미등재. 군집 위협은 `ARCH_Beast_Pack` 후보 |
| 철물점 `Hardware_Store` | 기계·바리케이드·발전기 부품 → **부품** (확정 가능). 무기급 도구 → Item/Equipment (보류) | 자경단 검문 → `Human_Vigilante`. 소음 반응 기습형 위협은 개체 미정 (보류) |
| 경찰서 `Police_Station` | 탄약·차량 부품 → Item/부품 혼재 (보류). 장부·기록 → **단서** | 악마 조직 점거 → `Human_Armed` 계열, 조직 개체 미등재. 외부 괴물 압박은 개체 미정 |
| 주거단지 `Residential_Area` | 차량 부품 → **부품**. 마스터키·기록 → **단서** | 대형 군집체 → `ARCH_Undead_Horde`/`ARCH_Tendril_Fragment` 후보. 광신도 장로·보스전은 보류 |
| 유흥가 `Nightlife_District` | 밀거래 → **금화** (비용·확률은 Economy 문서 필요). 유물·희귀 자원은 보류 | 납치·약물 위협 → `ARCH_Human_Armed`. 괴물 출전표는 `MONSTER_DB` 대조 필요. R18 분리는 모듈 이관 대기 |
| 선착장 `Dockyard` | 컨테이너 물자·유품 → **식량/부품/금화** 중 배분 필요. 유물 → 보류 | 광신도 매복 → `Human_Cultist` (확정 가능). 해양 괴물은 `MONSTER_DB`에 형태축 없음 (등재 필요) |
| 병원 `Hospital` | 의료 자원 → Item (Resource 아님, 보류). 연구 기록 → **단서** | 군집 위협 → `ARCH_Undead_Horde` 후보. 변이 의료진 → `ARCH_Human_Anomaly` 후보. 고유 의사는 보류 |
| 공장 `Factory` | 무기 부품 → **부품**. 약물·병기 → Item (보류) | 특수 병력(인형화) → 미등재 (Entity/R18 모듈 필요). 자동 터렛은 괴물 아님, Combat 함정 문서 필요 |
| 백화점 `Department_Store` | 의류·보석 → Item/**금화** 후보. 유물 → 보류 | 마네킹 감시 → `ARCH_Phenomenon`. 공중 위협 개체 미정. 광신도 시험·간부는 보류 |
| 연구소 `Research_Lab` | 기밀 문서 → **단서**. 유물 제련 → 보류 | 신격체/멸망의 괴물 프로토타입 → `MONSTER_DB`에 "멸망의 괴물" 하위 분류만 있고 개체 없음. 플레이어 괴물화 등은 디렉터 승인 필요 (`PROJECT_STATE` Blockers) |

## 3. 요약

- 15개 장소 모두 **Core Resource 5종** 중 식량·부품·단서·금화로 매핑할 수 있는 후보가 있다. 이 부분은 TODO를 해소할 수 있다.
- 장비·유물·의약품·탄약·연료·약물은 Resource가 아니므로 **Item/Artifact DB가 생기기 전에는 장소 문서에 확정 등록할 수 없다.** 이 상태는 `ITEM_Relic_DB` 미작성과 같은 원인이다.
- 괴물은 인간형(약탈자·광신도·자경단원)과 일부 원형으로 대부분 대응된다. **악마 조직 병력, 해양 괴물, 군집체, 멸망의 괴물 개체**는 `MONSTER_DB`에 없다.
- 세력(자경단·악마 조직) 연계는 `FACTION_DB` 미작성으로 모두 보류다.

## 4. 디렉터 결정이 필요한 항목

1. Item/Artifact DB(`ITEM_Relic_DB` 대체)를 별도 문서로 만들지, `MECH_Resource_System` §16~17에 범위를 한정해 둘지 결정한다.
2. `MONSTER_DB`에 악마 조직 병력, 해양 괴물, 군집체 원형을 추가할지 결정한다.
3. 확정 가능한 항목(§2의 "확정 가능")만 먼저 장소 문서에 반영하고 해당 TODO를 부분 해소할지 결정한다.
4. 연구소 원고의 정본 충돌 설정(플레이어 괴물화, 미확정 진엔딩, 고유 악신)을 폐기할지 유지할지 결정한다.
