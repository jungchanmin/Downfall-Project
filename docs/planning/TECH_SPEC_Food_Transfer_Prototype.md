---
id: TECH_SPEC_Food_Transfer_Prototype
title: Food Transfer Prototype Technical Specification
type: technical_specification
authority: CURRENT_CANDIDATE
status: REVIEW
version: 0.1.0
---

# Food Transfer Prototype — 시연 명세

Director의 2026-12-03 시연 지시에 따른 작업 명세다. Gameplay Owner는 `MECH_Inventory_Storage_System`, Time Owner는 `MECH_Time_System`이다. 임시 생존자와 모의 복귀 판정은 정식 Roster / Expedition 규칙이 아니다.

## 시연 범위

DayCycle의 현재 Phase와 별도 임시 생존자 위치를 이용해 아지트 공용 및 개인 Food를 표시한다. Morning에 공용에서 아지트 생존자에게 식량을 지급한다. Noon 외출 후 공용 보급 시도는 실패하고, 모의 탐험 획득은 개인 수량에 들어간다. Evening에 명시적 복귀 확인을 요청하면 생존자의 개인 식량을 공용으로 이동한다. Phase 전환 자체가 복귀 확인은 아니다.

게임의 아지트 내부 이벤트에서는 가용 장비와 공용 재화를 사용할 수 있다. 시연의 아침 전용 수동 지급 제약을 모든 내부 이벤트의 정식 Gameplay 제한으로 일반화하지 않는다. 금화·장비 이동, 장비별 소지 한도, 사망 및 실제 탐험은 구현하지 않는다.

## 동작 검증

- 예시 임시 데이터: 공용 5, 개인 0. Morning 2 지급 → 3/2. Noon 외출 시 지급 실패 → 3/2. Noon 획득 1 → 3/3. Evening 명시적 복귀 확인 → 6/0.
- 장소와 Phase 모두 실제 처리에서 검사한다. 실패 시 수량과 위치가 바뀌지 않고 이유를 표시한다. 수량 부족, 음수·0 요청, 잘못된 Phase, 외출 여부, 반복 복귀를 검사한다.
- 획득을 제외한 이동은 총량을 보존하고 복귀를 반복 처리하지 않는다. 생존자의 표시 수량과 공용 수량은 별도 상태다.
- 유저가 UI로 확인할 수 있도록 Day / Phase, 생존자 위치, 공용·개인 식량, 입력과 처리 결과를 표시한다. 임시 상태는 프로토타입임을 표시한다.
- 기존 DayCycle 동작은 유지한다. DayCycle은 시간 정보만 제공하며 직접 식량이나 위치를 변경하지 않는다. 저장·실제 캐릭터·실제 지역·사망·허기·장비·금화·Event·내부 이벤트 구현은 제외한다.

## 통합

DayCycle baseline 병합 후 별도 개발 브랜치에서 구현한다. 테스트용 초기값은 게임 밸런스가 아니다. EditMode에서 성공·실패·총량·중복과 시간 경계를 검증하고 Unity 씬에서 화면과 버튼 연결을 확인한다. 기존 미커밋 프로젝트 설정을 덮어쓰지 않는다.
