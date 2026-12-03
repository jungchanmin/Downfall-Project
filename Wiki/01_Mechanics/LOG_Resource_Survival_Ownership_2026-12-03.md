---
id: LOG_Resource_Survival_Ownership_2026_12_03
title: Resource and Survival Ownership Work Record
type: log
authority: REFERENCE
status: APPROVED
version: 1.0.0
summary: >
  2026-12-03 Director 결정에 따른 자원 위치와 식사 소유권 문서 정합화 기록.
tags:
  - work-record
  - resource
  - survival
last_updated: 2026-12-03
---

# 작업 기록 — 자원 보관과 식사 소유권

2026-12-03 Director는 탐험에서 얻은 식량은 개인 소지품에 보관하고 복귀 판정 후 아지트 공용 자원에 귀속하며, 사망 시 소지품 전부가 분실될 수 있다고 결정했다. 식량·금화·부품·장비는 위치별로 보관하고 배분하여 사용한다. 창고 직접 사용과 아지트 개인 식량에는 지정된 예외 가능성이 있으나 세부 규칙은 미정이다. 자동 배분은 공용 보관소만 사용한다.

식량과 허기 상태를 분리해 내부 허기 -3~10, 수치 비공개 상태 표시, 승인된 식사 배분 및 변화 규칙을 기록했다. 연속 급식·미급식 효과의 수치와 시점은 미정이다.

기존 Resource의 공용 Pool 단독 소유와 Time / NPC 문서의 허기 규칙 위임 충돌을 해소하기 위해 `MECH_Inventory_Storage_System`과 `MECH_Survival_Meal_System`을 Owner로 지정하고 Resource, Time, NPC Stats와 Project Index를 정합화했다. 상세 정본은 각 Owner를 따른다. 구현과 실험 채택은 이 문서 작업에 포함되지 않는다.

Food 소비 실험은 로컬 `codex/food-spend-prototype` 브랜치의 `545a876`에 보존되어 있으며 해당 실험 명세는 REVIEW다. 임시 시작 식량 3과 Morning 소비 실험은 현행 규칙이나 구현 기준으로 채택하지 않는다. Claude의 조사 보고에는 실험 결과 16/16이 기록됐으나 이 문서 작업에서 테스트를 재실행하지 않았다.
