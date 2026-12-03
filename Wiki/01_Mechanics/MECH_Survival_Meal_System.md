---
id: MECH_Survival_Meal_System
title: Survival and Meal System
type: mechanic
authority: CURRENT
status: APPROVED
version: 1.0.0
parent:
  - SYS_Design_Pillars
references:
  - MECH_Inventory_Storage_System
  - MECH_NPC_Stats_System
  - MECH_Time_System
summary: >
  승인된 식량 배분, 허기 변화 및 생존 규칙의 경계를 정의한다.
tags:
  - mechanic
  - survival
  - meal
last_updated: 2026-12-03
---

# Survival / Meal System

## 책임과 범위

식사 배분과 허기 변화의 승인된 규칙을 이 문서가 소유한다. 위치별 식량 수량과 이동은 `MECH_Inventory_Storage_System`, 생존자별 허기 상태는 `MECH_NPC_Stats_System`, Day / Phase 전환은 `MECH_Time_System`이 소유한다. 여기서 승인되지 않은 생존 규칙까지 확정하지 않는다.

## 식사 배분

아지트에 있는 생존자가 식사 배분 대상이다. 부재자는 대상에서 제외하고 부재 사유를 표시한다. 플레이어는 수동으로 지급하거나 사용할 식량 수량을 지정하여 자동 배분을 요청한다. 아지트 자동 배분은 공용 보관소만 사용한다. 배분 없이 Morning을 끝낼 수 있으며, 모든 생존자가 매일 식량 1개를 반드시 받아야 하는 것은 아니다.

자동 배분은 허기가 낮은 생존자를 우선하고, 동점이면 가장 오래 배급받지 못한 생존자, 그래도 같으면 무작위로 선택한다. 동점 판단에 사용할 내부 수치, 이력 초기화와 무작위 분포의 세부 계약은 미정이다.

## 허기 변화

식량 1개는 허기를 2 회복하며 상한은 10이다. 일반적으로 생존자는 하루 식량 1개를 받을 수 있다. 허기가 음수면 추가 지급이 가능하며 지급 결과 처음 양수가 되면 그날 추가 지급을 중단한다. 예: -3 → -1 → 1, -2 → 0 → 2. 내부 허기의 하한은 -3이다. 숫자는 플레이어에게 표시하지 않고 구간별 상태를 표시한다.

Day 2부터 Dawn 진입 시 부재자를 포함한 모든 생존자의 허기가 1 감소한다. Day 1 초기 시작 시에는 감소하지 않는다. 연속 미급식은 추가 허기 감소, 연속 급식은 추가 허기 증가와 연계한다. 추가 변화량·적용 시점·연속 판정과 초기화는 미정이다.

## 미정 범위

구간별 상태 이름과 경계, 굶주림에 따른 체력 감소의 구체 수치·시점, 충성도·불만·이벤트의 효과와 확률, 허기 10에서의 배분, 다른 사건으로 다시 음수가 된 경우의 예외, 탐험 중 개인 식량 섭취 규칙은 미정이다. 해당 규칙이나 Save, Event 및 구현 계약을 추정하지 않는다.
