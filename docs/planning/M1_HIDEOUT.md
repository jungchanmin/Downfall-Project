# M1-03/04 실행 계획
기준 b2c39e9, 결정 DEC-2026-12-21-01~07. M0 씬·빌드·원본 시안을 그대로 둔다.
1. 전용 세션에서 시간과 식량을 소유하고 기존 전환·세 시점 순회·이력을 호출한다. 단계와 화면 갱신 번호로 잘못된 요청과 재진입을 거절한다.
2. 별도 씬과 uGUI 프리팹에 교체 가능한 거실·주방 텍스처를 연결한다. 새벽 보고 → 지도 → 두 방 → 배급 마감 → 행동 결정 → 다음 날을 확인한다.
3. EditMode, PlayMode, Windows 두 빌드에서 흐름과 기존 기능을 검증한다. 누락 자산은 빌드 전에 거절한다.
4. 05~06에서 대화·사건 풀과 배급 편집을 연결한다. 실제 수치와 화풍은 미결이다.

## 구현과 인계

- Unity 6000.3.28f1에서 Assets/Scenes/HideoutMorning.unity를 열고 Play한다. 기본 빌드 목록을 바꾸지 않는다. Windows 빌드는 UnityProject를 대상으로 `-batchmode -nographics -quit -executeMethod HideoutBuild.BuildWindows -downfallBuildOutput <빈 폴더의 절대 exe 경로>`를 지정한다. 기존 DayOne 빌드 진입점은 유지한다.
- Assets/Hideout/Hideout.prefab의 HideoutView에서 Living Room과 Kitchen을 각각 Texture2D로 지정한다. 현재 #62의 quiet-room.png와 quiet-kitchen.png 사본이며 원본과 SHA-256이 일치한다. 배경은 종횡비를 유지하며 화면을 채운다. 화면 비율에 따라 가장자리가 잘릴 수 있다. 교체 후 Downfall/Validate Hideout으로 참조를 검사하고 양쪽 방의 실제 구도를 확인한다. 창 크기에 따른 한글 가독성은 Windows 맑은 고딕 기준으로 확인한다.
- HideoutSession만 비공개 DayCycle과 DayOneSurvival을 구동한다. 새 씬에는 별도 DayCycleHost를 배치하지 않는다. 기존 시연의 Host API는 유지한다. View는 현재 화면의 명령과 갱신 번호만 전달한다. 지도와 사건이 열려 있으면 허용된 응답 외의 진행을 거절한다.
- DEC-2026-12-21-02의 SURV_RACHEL_LOPEZ, SURV_GAVIN_JACKSON, SURV_AUSTIN_WOOD 순서를 사용한다. 고요한 날, 공용 5개, 시작 허기 0은 시연 조건이다. 판정 수치로 채택하지 않는다. 세 시점의 후보 조회는 주입 가능하며 이 실행본의 사건 풀은 비어 있다.
- DEC-2026-12-21-05의 휴식, 거점 정비·경계, 대화·면담 중 하나를 선택하고 결산한다. 수치 효과와 점심 이후 활동은 생략한다. 주방은 무배급 마감만 제공한다. 지급 API는 테스트용이고 편집 UI를 연결하기 전에 마감 전 되돌림을 지원해야 한다.

## 검증 기록

- EditMode 166/166. 새 6건은 지도 차단, 재예약 방지, 세 시점 사건 대기, 재진입, 행동별 단독 수령 이월, Day 25 종료를 다룬다. PlayMode 2/2. 전용 씬을 두 번 로드해 버튼 중복 호출과 배경 교체, 다음 날 복귀를 확인했다.
- 로컬 증거는 원래 작업 폴더의 Builds/M1-04에 있다. Hideout과 DayOne Windows 개발 빌드 성공. 새 화면의 일반 창 메시지 입력은 실패했다. 이후 960×540 게임 창의 활성 상태와 클릭 위치를 확인하며 마우스 입력을 보내 거실 → 주방 → 거실 → 주방 → 무배급 → 거점 정비·경계 → Day 2 새벽까지 검증했다. room.log 15개 상태와 room-*.png 8장 참조. 기존 DayOne은 창 메시지로 input.log 13개 상태가 M1-02와 일치했다. D3D12 시작 경고 및 종료 버퍼 64KB 경고는 남아 있다.

- Git에 포함할 UnityProject 파일만 내보내 새 Library에서 빌드 성공. FreshBuild 실행본의 freshwin.log와 최초 실행본의 15개 상태가 순서대로 일치했다. Unity가 생성한 메타데이터의 줄 끝 공백을 정리한 뒤 별도 복사본에서도 EditMode 166/166, PlayMode 2/2를 재확인했다. final 폴더의 XML 참조.

## 후속 경계

[결정 기록](https://drive.google.com/open?id=1UiUH2TpCZ9nRE-sfUNVwxhyBjcGcbVAd)과 [보드](https://drive.google.com/open?id=1cTWkmQjbnamtGoypIzBqXc_OlZY1MJ_R)의 2026-12-21 승인 기준이다.

- 05에서 3인 선택·초상·승인 대사 31종을 연결한다. 06에서 미마감 배급 되돌림·확정 이력과 레이첼 사건 조건을 검증한다. [EVT_A005](https://drive.google.com/open?id=1wZZ5DL3hDpZE6HIDx7162Fk80H2DcIgf) v1.0.0은 v0.3.1 본문과 자동 판정을 승인 반영했다. 정식 수치와 최종 미술은 보류다.
- 신뢰 단일 축, CP-1~4 원자적 저장과 버전형 DTO, CheckResolver long 전환, EVT_B005_LeaderAbsoluteCommand 통일, 명단·상태·식사 책임 분리는 승인 방향이다. 이 단계에서 전체 구현을 완료한 것으로 간주하지 않는다. 인물까지 통합 후 M0-QA-001~004와 006을 재검토하고 독립 QA를 요청한다.
