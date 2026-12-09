# 🗂️ Downfall Wiki Master Index

*Auto-generated on 2026-12-09T16:27:40*  
*Total entries: 77*  
*⚠️ DO NOT EDIT BY HAND — modify each file's frontmatter, then re-run build_index.py.*

---

## 📁 `./`

### ✅ `ConText_Manifest.md`
- **Title:** Downfall Project Context Manifest
- **ID:** `SYS_Manifest` | **Type:** `system`
- **Summary:** 프로젝트의 핵심 아키텍처·디자인 필러·라이팅 지침·태그 스키마를 정의한 헌법 문서.
- **Keywords:** 필러, 셜리잭슨, 태그, 리더권한

### ✅ `Wiki_Operations.md`
- **Title:** Wiki 운영 및 Frontmatter 생성 지침
- **ID:** `SYS_Wiki_Operations` | **Type:** `system`
- **Summary:** Downfall Wiki 문서에 표준 YAML frontmatter를 생성하고 Wiki Index에 등록하기 위한 운영 규칙.
- **Keywords:** Wiki, Frontmatter, YAML, Index, 문서관리
- **Depends on:** `SYS_Manifest`


## 📁 `00_System/`

### 🟢 `DESIGN_PILLARS.md`
- **Title:** Downfall Design Pillars
- **ID:** `SYS_Design_Pillars` | **Type:** `system`
- **Summary:** Downfall이 플레이어에게 제공해야 하는 핵심 경험과 게임 디자인 판단의 우선순위를 정의한다.
- **Keywords:** 관계, 25일, 반복 플레이, 생존, 불확실성, 공포, 장면

### ⚪ `DOCUMENT_RULES.md`
- **Title:** Downfall 문서 소유권 및 폴더 규칙
- **ID:** `SYS_Document_Rules` | **Type:** `system`
- **Summary:** Wiki와 docs의 역할, 정본·DB·세부 규칙·R18 모듈의 의존 방향과 단계적 이전 원칙을 정의한다.
- **Keywords:** Wiki, docs, 정본, DB, 폴더, R18, Archive, depends_on
- **Depends on:** `SYS_Project_Canon`, `SYS_Wiki_Operations`

### 🟢 `PROJECT_CANON.md`
- **Title:** Downfall Project Canon
- **ID:** `SYS_Project_Canon` | **Type:** `system`
- **Summary:** Downfall의 프로젝트 정체성, 플레이어의 기본 정본, 오벵마을의 절대 세계 전제와 25일 캠페인 구조를 정의하는 핵심 정본 문서.
- **Keywords:** Downfall, 오벵마을, 25일, 리더, 생존, 의식


## 📁 `00_Templates/`

### ✅ `EVT_Conveyor_Belt_Master_Prompt.md`
- **Title:** Downfall 이벤트 컨베이어 벨트 마스터 프롬프트 v2.2
- **ID:** `EVT_Conveyor_Belt` | **Type:** `template`
- **Summary:** 이벤트 생성 5단계 프로세스. v2 스키마(패밀리·Trigger DSL·조사 슬롯·Resolution Mode) 반영.
- **Keywords:** 이벤트 생성, 컨베이어 벨트, 프로세스, 작가 모드
- **Depends on:** `SYS_Manifest`, `SYS_EVT_Template_v2_Spec`, `TMPL_EVT_Notification`, `TMPL_EVT_Interactive`

### ✅ `EVT_Interactive.md`
- **Title:** 개입형 이벤트 (Track B) 생성 양식 v2
- **ID:** `TMPL_EVT_Interactive` | **Type:** `template`
- **Summary:** 2~3 선택지를 가진 개입형 이벤트의 v2 표준 양식. 내러티브 모듈 분리 + Trigger DSL + 조사 슬롯 + 선택지 내부 stat_check.
- **Keywords:** 이벤트, Track B, 개입형, 선택지, 판정
- **Depends on:** `SYS_Manifest`, `SYS_EVT_Template_v2_Spec`, `EVT_Conveyor_Belt`

### ✅ `EVT_Notification.md`
- **Title:** 통보형 이벤트 (Track A) 생성 양식 v2
- **ID:** `TMPL_EVT_Notification` | **Type:** `template`
- **Summary:** 선택지 없는 단일 결과 이벤트의 v2 표준 양식. 셜리 잭슨 작법 유지 + Trigger DSL + 조사 슬롯 + Resolution Mode.
- **Keywords:** 이벤트, Track A, 통보형, 셜리잭슨
- **Depends on:** `SYS_Manifest`, `SYS_EVT_Template_v2_Spec`, `EVT_Conveyor_Belt`

### ⚪ `EVT_Template_v2_Spec.md`
- **Title:** 범용 이벤트 템플릿 v2 사양 — 4대 문제 해결안
- **ID:** `SYS_EVT_Template_v2_Spec` | **Type:** `system`
- **Summary:** EVT_Notification 의 콘텐츠 다양화·맥락 필터링·한국어 조사 처리·판정 구조를 통합한 v2 템플릿 사양. v2.1: 아이템·유물 획득 블록 확장.
- **Keywords:** 이벤트, 템플릿, 필터링, 조사, 판정, DC, 유물, 아이템, relic_acquire, item_acquire
- **Depends on:** `SYS_Manifest`, `TMPL_EVT_Notification`, `TMPL_EVT_Interactive`, `MECH_Resource_System`

### 🗑️ `QA_Refactoring_Anchor_Protocol.md`
- **Title:** 품질 보증 및 검증 사양서 — 프론트매터 앵커 기반 사후 리팩토링 지원 프로토콜
- **ID:** `QA_R02_Post_Refactoring_Anchor_Protocol` | **Type:** `template`
- **Summary:** 과거 로컬 정적 분석을 전제로 사용하던 프론트매터 앵커 규격. 현재 GitHub 직접 수정 및 자동 검증 체계와 규격이 충돌하므로 역사 기록용으로만 보존하며 신규 문서에는 적용하지 않는다.
- **Depends on:** `SYS_Wiki_Operations`

### ✅ `Survivor_Lore_Bible_Template.md`
- **Title:** 생존자 로어바이블 템플릿
- **ID:** `TMPL_Survivor_Lore_Bible` | **Type:** `template`
- **Summary:** Downfall 생존자의 고정 설정, 성격 구조, 행동 기준, 관계 및 장기 변화 가능성을 기록하기 위한 표준 로어바이블 템플릿.
- **Keywords:** 생존자, 로어바이블, 캐릭터, 설정, 행동 기준, 관계, 캐릭터 아크
- **Depends on:** `MECH_NPC_Stats_System`
- **Emits:** `RUNTIME_CHAR_{Character_Name}`, `DATA_CHAR_{Character_Name}`


## 📁 `01_Mechanics/`

### 🟢 `LOG_Resource_Survival_Ownership_2026-12-03.md`
- **Title:** Resource and Survival Ownership Work Record
- **ID:** `LOG_Resource_Survival_Ownership_2026_12_03` | **Type:** `log`
- **Summary:** 2026-12-03 Director 결정에 따른 자원 위치와 식사 소유권 문서 정합화 기록.

### 🟢 `MECH_Check_System.md`
- **Title:** Downfall Check / Resolution System
- **ID:** `MECH_Check_System` | **Type:** `mechanic`
- **Summary:** Downfall 전역에서 사용되는 판정의 요청, 기본 Roll, 판정값 Source, Modifier 집계, Requirement 비교, 성공/실패 및 Margin 반환 규칙을 정의하는 공통 Resolution System.
- **Keywords:** 판정, 1d12, 요구치, 성공, 실패, Margin, Modifier, 난이도

### 🟢 `MECH_Combat_Action_Runtime_System.md`
- **Title:** Downfall Combat Action Runtime System
- **ID:** `MECH_Combat_Action_Runtime_System` | **Type:** `mechanic`
- **Summary:** Combat Action의 전투 중 Runtime State, Round 기반 Cooldown, Prepared Action, Reactive State, Latest Player Action Context, Telegraph 연계, Fizzle, 사용 이력 및 Runtime Cleanup을 정의한다.
- **Keywords:** Action Runtime, Cooldown, Prepared Action, Telegraph, Fizzle, Last Used Round, Activation

### 🟢 `MECH_Combat_Action_System.md`
- **Title:** Downfall Combat Action System
- **ID:** `MECH_Combat_Action_System` | **Type:** `mechanic`
- **Summary:** Downfall 전투에서 실행 가능한 Action의 공통 정의, 사용 가능 조건, Check 연결, Effect 처리 및 Survivor / Monster 전용 확장 경계를 정의한다.
- **Keywords:** 전투 행동, Action, Skill, Command, Target, Requirement, Check, Effect

### 🟢 `MECH_Combat_Positioning_System.md`
- **Title:** Downfall Combat Positioning System
- **ID:** `MECH_Combat_Positioning_System` | **Type:** `mechanic`
- **Summary:** Close / Mid / Far의 추상 Combat Formation을 통해 전열·후열, 무기 운용 거리, 타겟 우선순위, Movement, 실제 적용 Position Result와 Line Compression을 정의한다.
- **Keywords:** Close, Mid, Far, Formation, Movement, Line Compression, Frontline, Target Priority

### 🟢 `MECH_Combat_Status_Effect_System.md`
- **Title:** Downfall Combat Status Effect System
- **ID:** `MECH_Combat_Status_Effect_System` | **Type:** `mechanic`
- **Summary:** Downfall 전투에서 사용되는 Combat Status Effect의 정의, 적용, 유지, 중첩, 해제, 만료 및 다른 시스템과의 연결 경계를 정의한다.
- **Keywords:** 전투 상태효과, Combat Status Effect, 적용, 해제, 지속, 중첩, 만료, Status ID

### 🟢 `MECH_Combat_System.md`
- **Title:** Downfall Combat Core System
- **ID:** `MECH_Combat_System` | **Type:** `mechanic`
- **Summary:** Downfall 전투의 Encounter Lifecycle, 참가자, 명령 전달, Action 해결 흐름과 전투 종료 조건 및 다른 시스템과의 Ownership Boundary를 정의하는 Core Combat Contract.
- **Keywords:** 전투, 조우, 명령, 행동, 격파, 도주, 전투 상태효과, CombatResult

### 🟢 `MECH_Encounter_Resolution_System.md`
- **Title:** Downfall Encounter Resolution System
- **ID:** `MECH_Encounter_Resolution_System` | **Type:** `mechanic`
- **Summary:** Downfall의 Encounter 상태, 갈등 스탠스, 적대도 누적, 해결 경로 가용성, 적대/비적대 전환 및 Encounter 종료 결과를 정의한다.
- **Keywords:** Encounter, Conflict Stance, Hostile, NonHostile, Escalation, Negotiation, Alternative Resolution, Special Resolution

### ✅ `MECH_Event_Reward_Appraisal.md`
- **Title:** 핵심 시스템 사양서 — 이벤트 보상 책정기 (역방향 검수형)
- **ID:** `MECH_Event_Reward_Appraisal` | **Type:** `mechanic`
- **Summary:** 완성된 이벤트 출력물(텍스트·선택지)을 입력으로 받아 스탯 패널티·기벽·자원· 판정 난이도를 역방향으로 산정하는 총체적 보상 책정 사양서. 강도 밴드 가산점 모델, 패널티/보상 이중 사다리, 성패 4단 구조, 복합 스탯 판정, 기벽 계열 결정 트리를 규정. Downfall AI Assistant 모드 D(태그·보상·코드 통합)의 상세 사양서 역할.
- **Keywords:** 보상 책정, 패널티, 강도 밴드, 성패 분기, 복합 판정, 기벽 부여, 자원 보상, 난이도, DC
- **Depends on:** `SYS_Manifest`, `MECH_NPC_Stats_System`, `MECH_Resource_System`, `MECH_Quirk_Physical_DB`, `MECH_Quirk_Mental_DB`, `MECH_Quirk_R18_DB`

### 🟢 `MECH_Inventory_Storage_System.md`
- **Title:** Inventory and Storage System
- **ID:** `MECH_Inventory_Storage_System` | **Type:** `mechanic`
- **Summary:** 식량, 금화, 부품 및 장비의 위치별 보관과 배분 경계를 정의한다.

### 🔍 `MECH_Life_State_System.md`
- **Title:** Life / Character State System (생존 스탯 0 처리와 사망)
- **ID:** `MECH_Life_State_System` | **Type:** `mechanic`
- **Summary:** 체력·정신력 0 도달과 특수 사망으로 시작되는 사망 판정의 순서, 아이템·생존자 효과의 개입 창, 사망 위치별 소지품 처리와 사망 후 반응의 틀을 정의하는 후보 Owner 문서.

### 🔍 `MECH_Mental_State_System.md`
- **Title:** Mental State System (새벽 멘탈 회복)
- **ID:** `MECH_Mental_State_System` | **Type:** `mechanic`
- **Summary:** 멘탈이 음수일 때 새벽에 정신력을 소모해 멘탈을 회복하는 규칙과 정신력 0 도달 시 사망 판정으로 연계하는 경계를 정의하는 후보 Owner 문서.

### 🟢 `MECH_Monster_AI.md`
- **Title:** Downfall Monster Combat AI System
- **ID:** `MECH_Monster_AI` | **Type:** `mechanic`
- **Summary:** Hostile Encounter에서 Monster가 Activation마다 교전 상황을 재평가하고 사용 가능한 Combat Action과 Target을 Context, AI Profile, Action 특성 및 Weighted Random을 통해 선택하는 공통 계약을 정의한다.
- **Keywords:** Monster AI, Action Selection, Eligibility, AI Profile, Weighted Random, Telegraph, Cooldown, Prepared Action

### 🟢 `MECH_NPC_Stats_System.md`
- **Title:** NPC Survivor Stat System
- **ID:** `MECH_NPC_Stats_System` | **Type:** `mechanic`
- **Summary:** Downfall NPC가 보유하는 현재 상태, 능력, 사회·행동 상태와 기본 성격 데이터의 의미와 소유 경계를 정의하는 NPC Stat System Contract.
- **Keywords:** 체력, 정신력, 멘탈, 허기, 컨디션, 피로도, 충성도, 불만도, 적응도, 상태이상, 욕구불만, 성격

### ✅ `MECH_Quirk_Mental_DB.md`
- **Title:** 핵심 시스템 사양서 — 기벽 데이터베이스: 정신적 문제 (정신이상/욕구폭발/트라우마)
- **ID:** `MECH_Quirk_Mental_DB` | **Type:** `mechanic`
- **Summary:** 정신이상형 8종, 욕구폭발형 8종, 트라우마형 8종의 인게임 발동문 및 명확한 스탯 패널티, 간호 요구치를 정리한 정신적 기벽 마스터 데이터베이스.
- **Keywords:** 기벽, 정신적 문제, 정신이상, 욕구폭발, 트라우마, 패널티, 간호, 사치품
- **Depends on:** `SYS_Manifest`

### ✅ `MECH_Quirk_Physical_DB.md`
- **Title:** 핵심 시스템 사양서 — 기벽 데이터베이스: 육체적 문제 (신체 외/내부)
- **ID:** `MECH_Quirk_Physical_DB` | **Type:** `mechanic`
- **Summary:** 인게임 효과 발동문 규격과 정형화된 시스템 스탯 패널티, 의약품 통합 소모 규칙을 반영하여 전면 리팩토링된 육체적 기벽(외/내부 총 16종) 마스터 데이터베이스.
- **Keywords:** 기벽, 육체적 문제, 신체 외부, 신체 내부, 패널티, 간호, 의약품
- **Depends on:** `SYS_Manifest`

### ✅ `MECH_Quirk_R18.md`
- **Title:** 핵심 시스템 사양서 — R18 전용 변이 및 정신 개변 기벽 데이터베이스
- **ID:** `MECH_Quirk_R18_DB` | **Type:** `mechanic`
- **Summary:** R18 트랙과 직결되는 특수 신체 변이, 감도 개발, 성벽 및 상식 개변 기벽 24종 정의. 간호 제거를 배제하고 지속시간 및 특수 이벤트 연동형 선택지 변동 효과 탑재.
- **Keywords:** 기벽, R18, 신체 변이, 감도 개발, 성벽, 상식 개변, 침식도, 욕구불만
- **Depends on:** `SYS_Manifest`

### ✅ `MECH_R18_Disposition_System.md`
- **Title:** 핵심 시스템 사양서 — R18 성향 5대 축 및 신체 오염 시스템
- **ID:** `MECH_R18_Disposition_System` | **Type:** `mechanic`
- **Summary:** 생존자들의 심리적·성적 타락 단계를 추적하는 5대 성향 주축(Disposition Axes),  국소 부위별 성감 개발도(Anatomical Sensitivity), 육체 오염 및 도구 경험 기록 테이블의  데이터 아키텍처와 JRPG/미연시식 동적 트리거(Trigger DSL) 연동 규격을 정의한 마스터 문서.

### 🟡 `MECH_R18_Memory_Log.md`
- **Title:** 핵심 시스템 사양서 — R18 기록·변질 시스템 (메모리 로그)
- **ID:** `MECH_R18_Memory_Log` | **Type:** `mechanic`
- **Summary:** R18 경험을 변질 6축(대분류)으로 누적하고, 그 아래 신체부위 민감도(소분류·경험치형)를 곱연산으로 얹어 '개발된 부위가 약점이자 무기'가 되게 하는 시스템. 각 축은 기록→숙련→업적 3단 단계별로 텍스트 변질 묘사 + 인게임 변화(진행 규칙 수정 포함)를 발생. 진척은 괴물 주도(수동) 기본 + 굴복 페이즈·양날 커맨드로만 능동 가속. R18 기벽 DB와 해금/완화/강화 상호보완.
- **Keywords:** R18 기록, 메모리 로그, 변질 6축, 접촉, 침범, 체액, 변이, 인지, 함락, 신체부위 민감도, 경험치, 레벨, 업적, 양날, 능동 가속, 완화, 침식도
- **Depends on:** `SYS_Manifest`, `MECH_Combat_System`, `MECH_Quirk_R18_DB`, `MECH_NPC_Stats_System`

### 🟡 `MECH_R18_Skill_Catalog.md`
- **Title:** 핵심 시스템 사양서 — R18 전투 기술 카탈로그
- **ID:** `MECH_R18_Skill_Catalog` | **Type:** `mechanic`
- **Summary:** R18 전투 기술 정의의 단일 출처. 괴물 R18/굴복 커맨드(공유 풀)와 생존자 굴복 페이즈 기술 5대분류(봉사·유혹·농락·흡수·저항)를 ID로 정의. 개체/NPC는 참조만. 파일 단위로 SFW 빌드에서 제외(토글). 일반 기술 스키마(MECH_Skill_Catalog)를 확장해 R18 게이지·진척 필드를 추가.
- **Keywords:** R18 기술, 굴복 기술, 굴복 페이즈, 봉사형, 유혹형, 농락형, 흡수형, 저항형, 음담패설, 주무르기, 옷찢기, 주도권, 흥분, 성감, 진척 가속, 기술 ID
- **Depends on:** `SYS_Manifest`, `MECH_Combat_System`, `MECH_Skill_Catalog`, `MECH_R18_Memory_Log`, `MECH_Quirk_R18_DB`, `MONSTER_DB`

### 🔍 `MECH_Relationship_System.md`
- **Title:** Relationship System (친밀도·호감도)
- **ID:** `MECH_Relationship_System` | **Type:** `mechanic`
- **Summary:** 리더와 아지트 동료 사이의 방향 있는 관계쌍이 보유하는 친밀도(0~10)와 호감도(내부 6단계, 표시 3구간)의 의미, 초과·음수 이월, 표시 구간, 초기값 결정 방식, 저장 단위와 관계 태도 파생 상태를 정의하는 후보 Owner 문서.

### 🟢 `MECH_Resource_System.md`
- **Title:** Downfall Resource System
- **ID:** `MECH_Resource_System` | **Type:** `mechanic`
- **Summary:** Downfall에서 수량 또는 진행 가치로 축적·획득·소비·전환되는 Core Resource의 종류와 관리 경계를 정의한다.
- **Keywords:** 식량, 부품, 금화, 명성, 단서, 자원, 보상, 진행

### 🟡 `MECH_Skill_Catalog.md`
- **Title:** 핵심 시스템 사양서 — 일반 전투 기술 카탈로그
- **ID:** `MECH_Skill_Catalog` | **Type:** `mechanic`
- **Summary:** 괴물 일반 전투 기술(약기술·공유 준강기술)의 정의 단일 출처. 개체는 본 카탈로그를 기술 ID로 참조만 한다(정의 복사 금지). 공유되는 약기술은 카탈로그 소유, 네임드 시그니처 강기술은 개체 잔류. 단순 수치는 데이터로, 복잡한 조건부 로직은 effect_id로 코드 핸들러를 가리킨다. R18 기술은 별도 MECH_R18_Skill_Catalog 가 소유.
- **Keywords:** 기술 카탈로그, 약기술, 강기술, 공유 풀, 기술 ID, 참조, effect_id, 정의, 휘두르기, 외치기, 물기, 꼬리치기, 붙잡기, 텍스트 로그, 밸런스 패치
- **Depends on:** `SYS_Manifest`, `MECH_Combat_System`, `MONSTER_DB`

### 🟡 `MECH_Status_Effect_DB.md`
- **Title:** 핵심 시스템 사양서 — 상태이상·전투기벽 데이터베이스
- **ID:** `MECH_Status_Effect_DB` | **Type:** `mechanic`
- **Summary:** 모든 상태이상·전투기벽의 정의 단일 출처(single source of truth). 일반 전투·R18·굴복 페이즈 전용을 ID 체계로 통합 관리. 기술 카탈로그·MONSTER_DB는 status_inflict 에 본 DB의 ID를 참조만 한다. 신규 상태이상 도입은 본 DB 등록 + 디렉터 승인 게이트. 중복 정의(같은 이름 다른 효과)를 원천 차단.
- **Keywords:** 상태이상, 전투기벽, 속박, 고통, 공포, 출혈, 낙인, 최면, 홀림, 광분, 타락욕망, 무방비, 비틀거림, 은신, 절정 여운, 굴복 페이즈, 단일 출처, ID 참조
- **Depends on:** `SYS_Manifest`, `MECH_Combat_System`, `MECH_Quirk_R18_DB`

### 🟢 `MECH_Survival_Meal_System.md`
- **Title:** Survival and Meal System
- **ID:** `MECH_Survival_Meal_System` | **Type:** `mechanic`
- **Summary:** 승인된 식량 배분, 허기 변화 및 생존 규칙의 경계를 정의한다.

### 🟢 `Time_System.md`
- **Title:** Downfall Time System
- **ID:** `MECH_Time_System` | **Type:** `mechanic`
- **Summary:** Downfall의 25일 캠페인에서 현재 Day와 Phase, Phase 순서, Day 경계와 시간 전환 계약을 정의하는 Core Time System.
- **Keywords:** 25일, 새벽, 아침, 점심, 저녁, 밤, Phase, Day


## 📁 `02_World/`

### ⚪ `MOTHER_LORE.md`
- **Title:** 괴물들의 어머니와 그릇 정본
- **ID:** `LORE_WORLD_Mother` | **Type:** `lore_world`
- **Summary:** 25일 의식으로 인간 생존자가 괴물들의 어머니로 재탄생하는 조건, 인격 소멸과 장기적 종말을 정의한다.
- **Keywords:** 어머니, 그릇, 수육, 명성, 신화, 광신도의 시험, 인류멸망
- **Depends on:** `LORE_WORLD_Ritual_25_Days`

### 🟡 `Obeng_Village_Lore.md`
- **Title:** 오벵마을 15구역 로어
- **ID:** `LORE_LOC_Obeng` | **Type:** `lore_world`
- **Summary:** 오벵마을 15개 고정 구역의 위험도, 세력 영향, 환경과 상세 문서 진입점을 정의한다.
- **Keywords:** 오벵마을, Obeng Village, 성당, 상점가, 폐가, 아지트, 위험도, Locations
- **Depends on:** `LORE_WORLD_Overview`, `LORE_WORLD_Ritual_25_Days`, `LORE_LOC_Index`

### ⚪ `RITUAL_OF_25_DAYS.md`
- **Title:** 25일 의식과 오벵마을의 제련 구조
- **ID:** `LORE_WORLD_Ritual_25_Days` | **Type:** `lore_world`
- **Summary:** 오벵마을 전체를 그릇과 제물을 선별하는 의식장으로 만드는 25일 구조와 위험도 규칙을 정의한다.
- **Keywords:** 25일, 의식, 그릇, 제물, 중심부, 외곽, 제련
- **Depends on:** `LORE_WORLD_Overview`

### ⚪ `WORLD_OVERVIEW.md`
- **Title:** Downfall 세계관 개요
- **ID:** `LORE_WORLD_Overview` | **Type:** `lore_world`
- **Summary:** 오벵마을의 고립, 고정 지리, 외부 세계, 괴물과 광신도, 공포 톤의 공통 세계 규칙을 정의한다.
- **Keywords:** 오벵마을, Obeng Village, 휴양도시, 고립, 고정 지리, 광신도, 괴물, 이상현상
- **Depends on:** `SYS_Project_Canon`


## 📁 `02_World/Locations/`

### 🟡 `Abandoned_Cabins.md`
- **Title:** 버려진 폐가 상세 설정
- **ID:** `LORE_LOC_Abandoned_Cabins` | **Type:** `lore_world`
- **Summary:** 중심부 근처 폐가 단지의 은신성, 기습 위험과 납치 시드를 정의한다.
- **Keywords:** 버려진 폐가, Abandoned Cabins, 방랑자, 납치꾼, 이상현상
- **Depends on:** `LORE_LOC_Obeng`

### 🟡 `Cathedral.md`
- **Title:** 성당 상세 설정
- **ID:** `LORE_LOC_Cathedral` | **Type:** `lore_world`
- **Summary:** 중심부 근처 중립 지대인 성당의 구조, 역할과 불길한 종교적 전조를 정의한다.
- **Keywords:** 성당, Cathedral, 중립 지대, 중심부 근처, 이상현상
- **Depends on:** `LORE_LOC_Obeng`, `LORE_WORLD_Mother`

### 🟡 `Department_Store.md`
- **Title:** 백화점 상세 설정
- **ID:** `LORE_LOC_Department_Store` | **Type:** `lore_world`
- **Summary:** 괴생명체 둥지이자 광신도의 시험장으로 변한 외곽 심부 상업 폐허를 정의한다.
- **Keywords:** 백화점, Department Store, 광신도, 괴물 둥지, 시험, 이상현상
- **Depends on:** `LORE_LOC_Obeng`, `LORE_WORLD_Mother`

### 🟡 `Dockyard.md`
- **Title:** 선착장 상세 설정
- **ID:** `LORE_LOC_Dockyard` | **Type:** `lore_world`
- **Summary:** 외곽 봉쇄선이자 고위험 자원 밀집지인 선착장의 구조와 탈출 실패 시드를 정의한다.
- **Keywords:** 선착장, Dockyard, Wharf, 봉쇄선, 폐선박, 이상현상
- **Depends on:** `LORE_LOC_Obeng`, `LORE_WORLD_Overview`

### 🟡 `Factory.md`
- **Title:** 공장 상세 설정
- **ID:** `LORE_LOC_Factory` | **Type:** `lore_world`
- **Summary:** 악마 조직의 병기창이자 멸망의 괴물 출현 가능성이 있는 외곽 심부 공장을 정의한다.
- **Keywords:** 공장, Factory, 악마 조직, 병기창, 이상현상
- **Depends on:** `LORE_LOC_Obeng`, `MONSTER_DB`

### 🟡 `Foggy_Park.md`
- **Title:** 공원 상세 설정
- **ID:** `LORE_LOC_Foggy_Park` | **Type:** `lore_world`
- **Summary:** 안개 낀 공원의 방랑자 은신처, 암상인 접촉과 호수 주변 이상현상을 정의한다.
- **Keywords:** 공원, Foggy Park, 방랑자, 암상인, 호수, 이상현상
- **Depends on:** `LORE_LOC_Obeng`

### 🟡 `Hardware_Store.md`
- **Title:** 철물점 상세 설정
- **ID:** `LORE_LOC_Hardware_Store` | **Type:** `lore_world`
- **Summary:** 자경단이 관리하는 무기·부품·제작 거점인 철물점을 정의한다.
- **Keywords:** 철물점, Hardware Store, SteelFort, 제작, 부품, 무기, 이상현상
- **Depends on:** `LORE_LOC_Obeng`, `MECH_Resource_System`

### 🟡 `Hideout.md`
- **Title:** 아지트 상세 설정
- **ID:** `LORE_LOC_Hideout` | **Type:** `lore_world`
- **Summary:** 플레이어 생존자 무리의 고정 거점인 아지트의 구조, 역할, 위험과 이벤트 시드를 정의한다.
- **Keywords:** 아지트, Hideout, 중심부, 거점, 생존자, 이상현상
- **Depends on:** `LORE_LOC_Obeng`, `LORE_WORLD_Ritual_25_Days`

### 🟡 `Hospital.md`
- **Title:** 병원 상세 설정
- **ID:** `LORE_LOC_Hospital` | **Type:** `lore_world`
- **Summary:** 의약품과 의료 장비가 남아 있지만 내부 오염과 변이 생물이 위협하는 병원을 정의한다.
- **Keywords:** 병원, Hospital, 의약품, 변이 생물, 이상현상
- **Depends on:** `LORE_LOC_Obeng`, `MECH_Resource_System`

### 🟡 `LOCATION_INDEX.md`
- **Title:** 오벵마을 장소 상세 인덱스
- **ID:** `LORE_LOC_Index` | **Type:** `lore_world`
- **Summary:** 오벵마을 15개 고정 지역의 상세 문서 진입점을 제공한다.
- **Keywords:** 오벵마을, 장소, 지역, 인덱스, 고정 지리
- **Depends on:** `LORE_LOC_Obeng`

### 🟡 `Nightlife_District.md`
- **Title:** 유흥가 상세 설정
- **ID:** `LORE_LOC_Nightlife_District` | **Type:** `lore_world`
- **Summary:** 악마 조직이 통제하는 유흥가의 불법 거래, 투기장, 암시장과 함정 시드를 정의한다.
- **Keywords:** 유흥가, Nightlife District, 악마 조직, 암시장, 투기장, 이상현상
- **Depends on:** `LORE_LOC_Obeng`, `ENTITY_Index`

### 🟡 `Police_Station.md`
- **Title:** 경찰서 상세 설정
- **ID:** `LORE_LOC_Police_Station` | **Type:** `lore_world`
- **Summary:** 악마 조직이 점거한 옛 치안 중심지이자 무기 확보 위험 지역인 경찰서를 정의한다.
- **Keywords:** 경찰서, Police Station, PoliceOffice, 악마 조직, 무기창고, 이상현상
- **Depends on:** `LORE_LOC_Obeng`, `ENTITY_Index`

### 🟡 `Research_Lab.md`
- **Title:** 연구소 상세 설정
- **ID:** `LORE_LOC_Research_Lab` | **Type:** `lore_world`
- **Summary:** 괴물, 유물, 의식의 진실과 연결된 외곽 심부 비밀연구소를 정의한다.
- **Keywords:** 연구소, Research Lab, LAB, 유물, 괴물, 광신도, 진실, 이상현상
- **Depends on:** `LORE_LOC_Obeng`, `LORE_WORLD_Mother`, `MONSTER_DB`

### 🟡 `Residential_Area.md`
- **Title:** 주거단지 상세 설정
- **ID:** `LORE_LOC_Residential_Area` | **Type:** `lore_world`
- **Summary:** 광신도 의식 흔적과 생필품 탐색이 공존하는 외곽 주거단지를 정의한다.
- **Keywords:** 주거단지, Residential Area, DownTown, 광신도, 이상현상
- **Depends on:** `LORE_LOC_Obeng`, `LORE_WORLD_Ritual_25_Days`

### 🟡 `Shopping_District.md`
- **Title:** 상점가 상세 설정
- **ID:** `LORE_LOC_Shopping_District` | **Type:** `lore_world`
- **Summary:** 자원 밀집지이자 자경단과 악마 조직의 분쟁 지대인 상점가를 정의한다.
- **Keywords:** 상점가, Shopping District, Market District, 자원, 분쟁, 이상현상
- **Depends on:** `LORE_LOC_Obeng`, `ENTITY_Index`

### 🟡 `Town_Hall.md`
- **Title:** 마을회관 상세 설정
- **ID:** `LORE_LOC_Town_Hall` | **Type:** `lore_world`
- **Summary:** 자경단 본부로 쓰이는 마을회관의 통제, 보호와 강압 이벤트 시드를 정의한다.
- **Keywords:** 마을회관, Town Hall, 자경단, 통제, 이상현상
- **Depends on:** `LORE_LOC_Obeng`, `ENTITY_Index`


## 📁 `03_Entities/`

### ✅ `Entities.md`
- **Title:** Downfall 엔티티 인덱스
- **ID:** `ENTITY_Index` | **Type:** `lore_world`
- **Summary:** 생존자, 세력, 적대 집단, 광신도, 괴물과 내부 위협 문서의 분류 기준과 진입점을 제공한다.
- **Keywords:** 생존자, 세력, 적대 집단, 광신도, 괴물, 적대자
- **Depends on:** `SYS_Document_Rules`, `LORE_WORLD_Overview`


## 📁 `03_Entities/Combat/`

### 🔍 `DATA_Combat_Status_Effect_Catalog.md`
- **Title:** Downfall Combat Status Effect Catalog
- **ID:** `DATA_Combat_Status_Effect_Catalog` | **Type:** `data`
- **Summary:** Legacy Status DB의 general 전투 상태효과 13개를 공통 Status Contract에 맞게 구조화한 검토용 Definition. 수치와 미확정 Owner는 승인 정본으로 승격하지 않는다.


## 📁 `03_Entities/Monsters/`

### 🔍 `DATA_Monster_Action_Catalog.md`
- **Title:** Downfall Monster Action Catalog
- **ID:** `DATA_Monster_Action_Catalog` | **Type:** `data`
- **Summary:** Legacy Skill Catalog의 실행 Action 18개를 공통 계약에 맞게 구조화한 Migration 데이터. 기존 수치와 미확정 판정을 분리하고 Monster 고유 행동 및 Passive의 후속 이관 목록을 기록한다.

### 🟡 `MONSTER_DB.md`
- **Title:** 핵심 시스템 사양서 — 괴물 데이터베이스
- **ID:** `MONSTER_DB` | **Type:** `mechanic`
- **Summary:** 다운폴 괴물 DB. 위협 축(일반·네임드)×형태 축(인간형+비인간형 7) 2축 분류. 일반형은 원형 8종 + 파라미터로 양산(swarm 규모×개체체력), 네임드는 개별 상세. 세력 회피 훅, 보상 책정기 연계, r18_module/r18_weakness 필드. 첫 네임드 2종(거대이빨악어·잔혹한 살점포식자) 등재.
- **Keywords:** 괴물, 일반형, 네임드, 멸망, 원형, 파라미터, swarm, 규모, 적대적 생존자, 인간형, 비인간형, 거대이빨악어, 살점포식자, r18 module
- **Depends on:** `SYS_Manifest`, `MECH_NPC_Stats_System`, `MECH_Resource_System`, `MECH_Combat_System`, `MECH_Monster_AI`, `MECH_Skill_Catalog`, `MECH_R18_Skill_Catalog`, `MECH_Event_Reward_Appraisal`


## 📁 `03_Entities/Survivors/`

### ✅ `Guide_Gavin_Jackson.md`
- **Title:** 보편적 생존자 가이드 — 가빈 잭슨
- **ID:** `LORE_CHAR_Gavin_Jackson` | **Type:** `lore_char`
- **Summary:** 실리콘밸리의 투자자이자 가빈 컴퍼니 CEO였으나 가족의 배신에 맞서 자신의 제국을 스스로 파괴했다. 현재는 아지트의 물자와 자산을 독점 관리하는 신경증적 통제관.
- **Keywords:** 가빈, Gavin, Jackson, 뱅커, 회계실, 자산_통제, 강박적_수치화, 예방적_적대, 가빈_컴퍼니, 레이첼
- **Depends on:** `TMPL_Survivor_Lore_Bible`, `MECH_Quirk_Mental_DB`
- **Emits:** `Trait_강박적_수치화`, `Trait_예방적_적대`, `Trait_편집증적_마이크로_매니징`, `Flag_Past_Gavin_Company_Destroyed`, `Flag_Past_Gavin_Family_Betrayal`, `Rel_Gavin_Rachel_Conditional_Control`

### ✅ `Guide_Rachel_Lopez.md`
- **Title:** 보편적 생존자 가이드 — 레이첼 로페즈
- **ID:** `LORE_CHAR_Rachel_Lopez` | **Type:** `lore_char`
- **Summary:** 과거 '은빛 칼날' 펜싱 국가대표였으나 동료의 사보타주로 몰락. 현재는 아지트의 '사냥개'로서 자신의 오만한 자부심을 증명하기 위해 선봉에 서는 차가운 엘리트 투사.
- **Keywords:** 레이첼, Rachel, Lopez, 사냥개, 은빛 칼날, 펜싱, 피스트, 리더
- **Depends on:** `TMPL_Survivor_Lore_Bible`
- **Emits:** `Trait_비정상적_침착함`, `Trait_펜싱_룰`, `Trait_엘리트_오만함`, `Flag_Past_Rachel_Career_Broken`, `Rel_Rachel_Leader_Blind_Devotion`


## 📁 `05_Events/by_day/Day_any/`

### ✅ `EVT_A001_RibbonAnomaly.md`
- **Title:** 아침의 리본
- **ID:** `EVT_A001_RibbonAnomaly` | **Type:** `event`
- **Summary:** 레이첼이 아침 검 점검 루틴 중 보관함의 금메달 리본 색조가 어제와 미세하게 어긋난 것을 포착하고, 꺼진 TV 브라운관의 반사상과의 불일치를 목격하는 아지트 거실 단독 돌발 이벤트.
- **Keywords:** 거실, 레이첼, 금메달_리본, 브라운관_반사, 색조_불일치
- **Depends on:** `LORE_CHAR_Rachel_Lopez`, `SYS_EVT_Template_v2_Spec`
- **Emits:** `Flag_Memory_Rachel_RibbonAnomaly`, `Flag_Trace_Rachel_RibbonDoubt`, `Flag_Trace_Rachel_HandTremor_Morning`

### ✅ `EVT_A002_FleshEaterMark.md`
- **Title:** 놈은 아침을 알았다
- **ID:** `EVT_A002_FleshEaterMark` | **Type:** `event`
- **Summary:** 아침 훈련 루틴 중 레이첼이 자신의 보폭과 정확히 일치하는 간격으로 훈련 동선 위에 새겨진 U.H-028의 표식을 발견하고, 사냥감으로 지목되었음을 인지하는 아지트 수영장 인근 단독 돌발 이벤트. 정신 판정에 따라 투지 발현 또는 강박 균열로 분기.
- **Keywords:** 수영장, 레이첼, 표식, 살점포식자, UH028, 선공권, 훈련동선
- **Depends on:** `LORE_CHAR_Rachel_Lopez`, `SYS_EVT_Template_v2_Spec`, `MONSTER_DB`
- **Emits:** `Flag_Memory_Rachel_FleshEaterMark`, `Flag_Lore_UH028_Rachel_Targeted`, `Flag_Trace_Rachel_HuntingInstinct`, `Flag_Trace_Rachel_PatternAnxiety`

### ✅ `EVT_A003_MusicBox.md`
- **Title:** 아무도 이 곡을 알 수 없다
- **ID:** `EVT_A003_MusicBox` | **Type:** `event`
- **Summary:** 아침 장비 점검 중 레이첼이 작은방에서 스스로 연주하는 오르골이 국가대표 시절 훈련 루틴 곡과 정확히 일치함을 인지하는 아지트 단독 돌발 이벤트. 정신 판정에 따라 투지 발현 또는 과거 기억 침습으로 분기.
- **Keywords:** 작은방, 레이첼, 오르골, 훈련루틴, 과거침습, 커리어붕괴
- **Depends on:** `LORE_CHAR_Rachel_Lopez`, `SYS_EVT_Template_v2_Spec`
- **Emits:** `Flag_Memory_Rachel_MusicBox`, `Flag_Trace_Rachel_PastInvasion`, `Flag_Trace_Rachel_MelodyLoop`, `Flag_Trace_Rachel_CareerFlashback`

### ✅ `EVT_A004_EchoStep.md`
- **Title:** 한 박자 늦은 발소리
- **ID:** `EVT_A004_EchoStep` | **Type:** `event`
- **Summary:** 아침 순찰 중 레이첼이 복도에서 자신의 발소리를 정확히 한 박자 늦게 따라오는 정체불명의 소리를 감지하는 아지트 단독 돌발 이벤트. 탐색 판정에 따라 소리의 규칙을 읽어내거나 끝내 잡지 못하고 불안을 안은 채 순찰을 마침.
- **Keywords:** 복도, 레이첼, 발소리, 순찰, 마룻바닥, 엇박자
- **Depends on:** `LORE_CHAR_Rachel_Lopez`, `SYS_EVT_Template_v2_Spec`
- **Emits:** `Flag_Memory_Rachel_EchoStep`, `Flag_Trace_Rachel_CorridorUnease`, `Flag_Trace_Rachel_EchoAnalysis`, `Flag_Trace_Rachel_EchoMissed`

### ✅ `EVT_A005_CanInPocket.md`
- **Title:** 품속의 통조림
- **ID:** `EVT_A005_CanInPocket` | **Type:** `event`
- **Summary:** 아침 배급 준비 중 레이첼이 어제 저녁 먹었다고 확신하는 통조림이 개봉 흔적 없이 훈련복 품속에 그대로 들어있음을 발견하는 아지트 주방 단독 돌발 이벤트. 정신 판정에 따라 통조림을 확인하고 서랍에 돌려놓거나, 확인하지 못하고 품속에 은닉한 채 자신의 배급을 건너뜀.
- **Keywords:** 주방, 레이첼, 통조림, 기억붕괴, 배급, 식량
- **Depends on:** `LORE_CHAR_Rachel_Lopez`, `SYS_EVT_Template_v2_Spec`, `MECH_Resource_System`
- **Emits:** `Flag_Memory_Rachel_CanInPocket`, `Flag_Trace_Rachel_MemoryDoubt`, `Flag_Trace_Rachel_CanReturned`, `Flag_Trace_Rachel_CanKept`

### ✅ `EVT_A006_WashingMachineName.md`
- **Title:** 레이첼
- **ID:** `EVT_A006_WashingMachineName` | **Type:** `event`
- **Summary:** 아침 세탁 루틴 중 레이첼이 구형 세탁기 회전음 사이에서 자신의 이름을 웅얼대는 정체불명의 소리를 감지하는 아지트 세탁실 단독 돌발 이벤트. 정신 판정에 따라 세탁기를 멈추고 확인하거나 끝까지 멈추지 못하고 기다림.
- **Keywords:** 세탁실, 레이첼, 세탁기, 이름, 웅얼거림, 전투복
- **Depends on:** `LORE_CHAR_Rachel_Lopez`, `SYS_EVT_Template_v2_Spec`
- **Emits:** `Flag_Memory_Rachel_WashingMachineName`, `Flag_Trace_Rachel_NameHeard`, `Flag_Trace_Rachel_MachineOpened`, `Flag_Trace_Rachel_MachineNotOpened`

### ✅ `EVT_A007_WaterAnomaly.md`
- **Title:** 삼켜진 질감
- **ID:** `EVT_A007_WaterAnomaly` | **Type:** `event`
- **Summary:** 레이첼이 아침 루틴 중 주방에서 물을 마시다가 끈적하고 시큼한  이상 질감을 인지하고 강박적으로 삼켜낸 뒤, 잔을 내려놓자  다시 평범한 물로 돌아와 있는 것을 목격하는 아지트 단독 돌발 이벤트.
- **Keywords:** 주방, 레이첼, 물, 이상질감, 헛구역질
- **Depends on:** `LORE_CHAR_Rachel_Lopez`, `SYS_EVT_Template_v2_Spec`
- **Emits:** `Flag_Memory_Rachel_WaterAnomaly`, `Flag_Trace_Rachel_TasteDistortion`, `Flag_Trace_Rachel_Nausea_Morning`

### ✅ `EVT_A008_WallpaperHypnosis.md`
- **Title:** 격자무늬의 방
- **ID:** `EVT_A008_WallpaperHypnosis` | **Type:** `event`
- **Summary:** 레이첼이 큰방에서 아침 붕대 정비 중 벽지의 곰팡이 얼룩이  국가대표 시절의 규격을 연상시키는 격자무늬로 왜곡되는 최면 현상을 목격,  이에 종속되어 나신으로 충성 서약 및 불수의적 자위를 저지른 뒤  현실로 귀환하는 아지트 큰방 단독 돌발 이벤트.
- **Keywords:** 큰방, 레이첼, 벽지, 격자무늬, 최면, 자위
- **Depends on:** `LORE_CHAR_Rachel_Lopez`, `SYS_EVT_Template_v2_Spec`
- **Emits:** `Flag_Memory_Rachel_WallpaperHypnosis`, `Flag_Trace_Rachel_WallSubjection`, `Flag_Trace_Rachel_EgoErosion_Morning`

### ✅ `EVT_B001_ShowerHair.md`
- **Title:** 물소리가 잦아드는 순간
- **ID:** `EVT_B001_ShowerHair` | **Type:** `event`
- **Summary:** 아침 샤워 루틴 중 리더가 샤워실에 진입해 레이첼의 젖은 머리카락을 씻기고 수건으로 말려주는 과정에서 스킨십이 발생하는 아지트 샤워실 개입형 이벤트. 침식도에 따라 레이첼의 반응이 절제된 수용 또는 강박 붕괴로 분기됨.
- **Keywords:** 샤워실, 레이첼, 머리카락, 수건, 깨진_거울, 침식도_분기
- **Depends on:** `LORE_CHAR_Rachel_Lopez`, `SYS_EVT_Template_v2_Spec`
- **Emits:** `Flag_Memory_Rachel_ShowerHair`, `Flag_Trace_Rachel_LeaderTouchAllowed`, `Flag_Trace_Rachel_CrackingEdge`, `Flag_Trace_Rachel_DistanceReset`, `Flag_Trace_Rachel_CollapseShame`, `Rel_Rachel_Leader_Intimacy_Up`

### ✅ `EVT_B002_VerandaCorrection.md`
- **Title:** 피스트 위의 사냥개
- **ID:** `EVT_B002_VerandaCorrection` | **Type:** `event`
- **Summary:** 아침 섀도우 펜싱 훈련 중 리더가 베란다에 진입해 레이첼의 동작을 뒤에서 교정하면서 신체 접촉이 발생하는 아지트 베란다 개입형 이벤트. 친밀도에 따라 차가운 수용, 경계 붕괴, 거리 재설정, 명령 갈구 폭발로 분기됨.
- **Keywords:** 베란다, 레이첼, 섀도우펜싱, 동작교정, 안개, 흔들의자, 친밀도_분기
- **Depends on:** `LORE_CHAR_Rachel_Lopez`, `SYS_EVT_Template_v2_Spec`
- **Emits:** `Flag_Memory_Rachel_VerandaCorrection`, `Flag_Trace_Rachel_CommandAccepted`, `Flag_Trace_Rachel_BoundaryCollapse`, `Flag_Trace_Rachel_DistanceReclaimed`, `Flag_Trace_Rachel_HungerExposed`, `Rel_Rachel_Leader_Intimacy_Up`

### ✅ `EVT_B003_DaggerFound.md`
- **Title:** 먼지 없는 단검
- **ID:** `EVT_B003_DaggerFound` | **Type:** `event`
- **Summary:** 아침 장비 점검 중 레이첼이 작은 다락방 잡동사니 속에서 먼지 없이 깨끗한 이계의 단검을 발견하고, 리더에게 보고할지 숨길지 선택하는 아지트 단독 돌발 이벤트. 숨기면 유물 귀속·패널티 활성화, 보고하면 단검과 기억이 동시에 소멸하는 분기.
- **Keywords:** 작은다락방, 레이첼, 단검, 유물, 대제사장, 기억소멸, 이계
- **Depends on:** `LORE_CHAR_Rachel_Lopez`, `SYS_EVT_Template_v2_Spec`, `MECH_Resource_System`
- **Emits:** `Flag_Memory_Rachel_DaggerFound`, `Flag_Item_HighPriestDagger_Owned`, `Flag_Item_HighPriestDagger_Reported`, `Flag_Trace_Rachel_DaggerObsession`, `Rel_Rachel_Leader_Trust_Up`

### ✅ `EVT_B004_SilentRequest.md`
- **Title:** 삼켜진 말
- **ID:** `EVT_B004_SilentRequest` | **Type:** `event`
- **Summary:** 아침 작전 회의 직전 레이첼이 리더에게 무언가를 말하려다 끝내 입을 열지 못하는 아지트 거실 개입형 이벤트. 친밀도에 따라 말을 꺼내거나 지나치는 선택이 분기되며, 친밀도 높음 시 리더가 레이첼의 단어를 완성해주는 구조.
- **Keywords:** 거실, 레이첼, 리더, 침묵, 명령갈구, 삼켜진말, 친밀도
- **Depends on:** `LORE_CHAR_Rachel_Lopez`, `SYS_EVT_Template_v2_Spec`
- **Emits:** `Flag_Memory_Rachel_SilentRequest`, `Flag_Trace_Rachel_WordsUnspoken`, `Flag_Trace_Rachel_LeaderNoticed`, `Flag_Trace_Rachel_PassedBy`, `Rel_Rachel_Leader_Intimacy_Up`

### ✅ `EVT_B005_LeaderAbsoluteCommand.md`
- **Title:** 복종의 각도
- **ID:** `EVT_B005_LeaderAbsoluteCommand` | **Type:** `event`
- **Summary:** 거실에 다른 생존자들이 존재하는 상황에서, 리더가 레이첼의 오만한  자존심을 꺾기 위해 나신 노출 및 가학적 굴욕 명령을 내리고,  레이첼이 강박적 통제력과 복종심 사이에서 무너지는 R18 구역 이벤트.
- **Keywords:** 레이첼, 리더, 거실, 복종, 나신, 가학
- **Depends on:** `LORE_CHAR_Rachel_Lopez`, `SYS_EVT_Template_v2_Spec`
- **Emits:** `Flag_Memory_Rachel_PublicHumiliation`, `Flag_Trace_Rachel_SubmissiveScar`

### ✅ `EVT_B006_BasementInterrogation.md`
- **Title:** 아침의 철장 — 지하실 심문 트랙
- **ID:** `EVT_B006_BasementInterrogation` | **Type:** `event`
- **Summary:** 아침 배급 직전, 물자 도난 혐의로 지하실 의자에 결박된 레이첼을 리더가 심문하는 R18 트랙 개입형 이벤트. 레이첼은 물리적 명령에 복종하여 나신으로 결박당하면서도, 거짓 자백을 거부하고 투지로 버티는 분기와 굴복하여 거짓으로 맹세하는 분기로 대치됨.
- **Keywords:** 레이첼, 리더, 지하실, 심문, 나신, 가학, 결박
- **Depends on:** `LORE_CHAR_Rachel_Lopez`, `SYS_EVT_Template_v2_Spec`

