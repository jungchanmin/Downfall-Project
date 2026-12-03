# Food Transfer Prototype — 구현 및 검증 기록

2026-12-03. 개발 브랜치 `codex/food-flow-slice`. 범위와 임시 규칙은 `TECH_SPEC_Food_Transfer_Prototype` 참조. 이는 정식 Roster, 탐험, 장비, 식사, Save 구현이 아니다.

## 완료

- DayCycle PR #44 head `729e4f6`을 독립 프로젝트에서 EditMode 8/8 통과 후 main에 병합했다(merge `2ef6f28`).
- 임시 생존자 1명과 공용·개인 식량, Morning 보급, Noon 외출·개인 획득·외출 중 보급 거부, Evening 수동 복귀 확인을 구현했다. 첫 시연은 식량에 한정한다.
- 새 시연 장면과 UI를 만들고, 실제 Game View에서 5/0 → 3/2 → 외출 중 보급 거절 3/2 → 획득 및 복귀 후 6/0을 확인했다.
- Director가 직접 시연한 결과 해당 흐름에서 문제가 없음을 확인했다 (2026-12-03).
- Unity 6000.3.28f1 EditMode 11/11 통과: 기존 DayCycle 8개와 식량 이동 3개. 결과는 로컬 `food-results.xml`에 있다.

## 미해결 및 설정

- Editor 시작 시 `UnityEditor.Search.SearchDatabase` 인덱싱의 `ArgumentOutOfRangeException`이 나타났다. 시연 UI 조작은 성공했으나 이 Editor 오류의 원인은 미해결이다.
- Unity가 격리된 시연 프로젝트의 URP 설정 버전을 9에서 10으로 바꾸고 `PackageManagerSettings.asset`을 생성했다. 이 환경 생성 변경은 시연 코드의 요구사항으로 승인하거나 커밋하지 않는다. 원래 프로젝트의 기존 설정과 미커밋 내용은 건드리지 않았다.
- UI는 테스트용 영어 IMGUI다. 정식 UI, 접근성, 현지화, 사용자 설정과 해상도별 검증은 미완료다.
- 사망, 장비 소지 한도, 내부 이벤트의 공용 재화 사용, 자동 복귀, 허기·식사, 실제 지역과 복귀 판정, 여러 생존자, Save는 미구현이다. 임시 버튼과 수치는 실제 게임 규칙이 아니다.

## 후속

Director 화면 확인을 완료했으며 별도 브랜치의 문서·코드를 최신 main과 대조한다. 새 Owner 변경 및 로드맵은 main에 아직 통합되지 않았다. 장비의 인당 소지 한도와 실제 탐험·복귀 Owner는 별도로 설계한다.
