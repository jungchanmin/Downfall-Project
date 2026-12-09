---
id: MECH_Mental_State_System
title: Mental State System (새벽 멘탈 회복)
type: mechanic
authority: CURRENT_CANDIDATE
status: REVIEW
version: 0.1.0

parent:
  - SYS_Design_Pillars

references:
  - MECH_NPC_Stats_System
  - MECH_Time_System
  - MECH_Check_System
  - MECH_Life_State_System

summary: >
  멘탈이 음수일 때 새벽에 정신력을 소모해 멘탈을 회복하는 규칙과
  정신력 0 도달 시 사망 판정으로 연계하는 경계를 정의하는 후보 Owner 문서.

tags:
  - mechanic
  - mental
  - dawn
  - candidate

last_updated: 2026-12-06
---

# Mental State System — 후보 Owner 문서

이 문서는 `CURRENT_CANDIDATE / REVIEW`다. Director 대화 결정(2026-12-06)을 규칙으로 옮긴 초안이며 정본 승격은 Director가 결정한다. 근거와 수락 사례는 `docs/planning/SPEC_DRAFT_Dawn_Mental_And_Affinity.md` Part 1에 있다.

## 1. 책임과 범위

- 멘탈 감소와 정신력 손실에 따른 새벽 회복 규칙을 소유한다(`MECH_NPC_Stats_System` §15).
- 멘탈, 정신력, 체력의 값 정의는 `MECH_NPC_Stats_System`이 소유한다. 이 문서는 값을 정의하지 않고 새벽 처리 규칙만 소유한다.
- 사망 판정은 `MECH_Life_State_System`이 소유한다. 이 문서는 정신력이 0이 되는 시점에 사망 판정을 요청한다.
- 새벽 신호는 `MECH_Time_System`의 Dawn 전환 신호를 사용한다. Time은 이 처리를 소유하지 않는다(§6).

## 2. 값의 전제

- 멘탈은 최대 10, 하한 없음, 높을수록 양호하다. 시작값은 NPC마다 다르다.
- 정신력은 0~100(NPC Stats §4.2)의 생존 스탯이다.
- 멘탈이 음수가 되는 원인은 이 문서가 정하지 않는다.

## 3. 새벽 회복

1. Dawn 신호에서 멘탈이 음수인 NPC에 대해 처리한다.
2. 회복량 `need = min(−멘탈, 3)`. 정신력 `need`를 소모하고 멘탈을 `need` 회복한다(비율 1:1).
3. 한 번의 새벽에 회복하는 최대량은 3이다. 3을 넘는 음수는 다음 날 새벽으로 이월되어 같은 규칙으로 처리한다.
4. 멘탈이 0 이상이면 처리하지 않는다. 회복으로 멘탈이 0을 넘지 않는다.
5. **정신력 부족:** 비용을 지불한 결과 정신력이 0 이하가 되면(정확히 0 포함) 사망 판정 요청이 발생한다. **부분 회복은 없다.** 이 경우 멘탈과 정신력은 변경하지 않는다.
6. 개입 창에서 정신력이 0을 초과하도록 회복되면 사망 판정은 일어나지 않는다. 이 개입의 규칙은 `MECH_Life_State_System`을 따른다.
7. 허기 감소 등 같은 새벽의 다른 처리와 순서는 중요하지 않다. 서로의 입력을 바꾸지 않아야 한다.
8. 부재자(외출 중)의 처리 여부는 `UNDEFINED`다.

```text
if 멘탈 < 0:
    need = min(-멘탈, 3)
    정신력 -= need
    if 정신력 <= 0:  사망 판정 요청(정신력 0)  // 부분 회복 없음, 멘탈 변경 없음
    else:            멘탈 += need
```

개입 창 처리 후 최종 값의 정확한 반영 순서(회복 vs 사망 취소)는 `UNDEFINED`다.

## 4. 표시

멘탈과 정신력의 플레이어 표시 방식(수치 vs 구간)은 `UNDEFINED`다. 허기는 구간 표시를 따르는 선례가 있다.

## 5. 미정

- 새벽 처리 순서가 NPC 간에 영향을 주는지(영향 없도록 설계).
- 멘탈이 음수가 되는 구체 원인과 크기, 멘탈에 따른 행동·판정 영향.
- 멘탈과 이벤트 임계값의 연결(이벤트 수치는 스탯 밸런스 확정 후 일괄 점검).
