---
id: MECH_Inventory_Storage_System
title: Inventory and Storage System
type: mechanic
authority: CURRENT
status: APPROVED
version: 1.1.0
parent:
  - SYS_Design_Pillars
references:
  - MECH_Resource_System
  - MECH_Survival_Meal_System
  - MECH_NPC_Stats_System
summary: >
  식량, 금화, 부품 및 장비의 위치별 보관과 배분 경계를 정의한다.
tags:
  - mechanic
  - inventory
  - resource
last_updated: 2026-12-03
---

# Inventory / Storage System

## 책임

이 문서는 위치별 보관 상태, 식량·금화·부품 및 장비의 위치와 수량, 획득·이동·배분의 Gameplay 경계를 소유한다. 아지트 공용 보관소와 생존자 개인 소지품을 구분한다. 각 위치별 실물 수량은 단일 정본으로 유지하며 합계나 공용 수량 표시는 이를 참조한다. Resource 종류와 공통 의미는 `MECH_Resource_System`, 식사 규칙은 `MECH_Survival_Meal_System`을 따른다.

## 창고와 사용

식량, 금화, 부품, 장비는 위치별로 보관하고 외출 시 사용을 위해 배분한다. Noon에 외출한 생존자에게 아지트에서 추가 배분하거나 물품을 이동할 수 없다. Morning에는 리더가 UI로 아지트 생존자에게 외출용 물품을 배분할 수 있다.

아지트 내부 이벤트에서는 아지트에 남아 있는 가용 장비와 공용 보관소의 식량·금화 등 재화를 사용할 수 있다. 이는 외출 생존자에게 원격 배분할 수 있다는 뜻이 아니다. 생존자 고유능력 등 그 밖의 예외 가능성은 열려 있으며 구체 조건은 미정이다. 장비에는 생존자별 소지 개수 제한이 있으나 구체 한도와 판정은 미정이다.

## 탐험과 복귀

탐험 중 발견한 식량은 발견한 생존자의 개인 소지품에 들어간다. 각 지역의 탐험 절차가 끝나면 Phase 전환과 함께 복귀하며, 복귀 판정 후 아지트 공용 자원에 귀속한다. 사망 시 소지품 전부가 분실될 수 있다. 사망에 따른 구체적 분실 조건, 복귀 판정의 구현과 사건 순서는 미정이다.

## 개인 식량 예외

아지트에서 생존자가 개인 식량을 따로 보유하지 않는 것이 기본이다. 외출 시 이벤트 등에 사용할 비상 식량을 보급할 수 있으며, 도벽 등 기벽에 따른 개인 식량 보유 예외도 가능하다. 예외의 발동·탐지·회수와 실제 기벽 효과는 미정이다.

## 미정 범위

용량, 무게, 이동·지급 제약, 사망 후 회수, 위치별 자산에 대한 구체적인 예외, 단서·명성의 저장 모델 및 Save Schema는 이 문서로 확정하지 않는다. 실물 자원의 구체적인 구현 API는 별도 구현 승인과 명세가 필요하다.
