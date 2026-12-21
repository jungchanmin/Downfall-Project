# M1-05A/B 인물과 자유 대화

기준 de73b4e. 승인 DEC-2026-12-21-03과 보드 THREAD-002/006에 따라 본문 31종과 답변을 가져온다. 원본 5개의 REVIEW 헤더는 이전 표기이며 PROPOSED ID는 출처 대조용으로 보존한다.

1. 거실·주방에서 SurvivorId로 임시 모습과 초상을 찾고 대화 중 시간과 방 이동을 차단한다.
2. 조건이 없는 기본 대화와 검수 전용 열람을 분리한다. 실제 배급 편집, 신뢰 변화, 사건 실행과 밸런스 결정은 제외한다.
3. 대사와 선택지 대조, 잘못된 연결, 선택 변경, 복귀, 연속 클릭을 검사하고 Windows에서 양쪽 방과 다음 날까지 확인한다.

## 구현 및 운영

[오스틴 Survival.md](https://drive.google.com/open?id=1HBcMPRAVjy3BIKt-45MsCzXjINJHv5W9) · [오스틴 Daily.md](https://drive.google.com/open?id=1NZ3ZZV4R3Flf_BiWN2QwicZ9xe_XfBdk) · [가빈 Survival.md](https://drive.google.com/open?id=1ITLc9Tj8ol1II-zcwSCmuRho32Qy9LKV) · [가빈 Daily.md](https://drive.google.com/open?id=1gWzjdHI5PbeMCrX0fmqA_E5ezhBlxzDR) · [레이첼 Survival.md](https://drive.google.com/open?id=1hhMRDM9gRqMMVUH_YRlodeeKhpmVElcM)

- Dialogue.json은 승인 본문 31종(레이첼 11, 가빈과 오스틴 각 10)과 18개 행의 선택·응답 36쌍을 담는다. 원문 지문은 발화와 분리한다. 조건 설명은 검수용이며 수치 판정식으로 해석하지 않는다.
- 자유 대화는 거실 인사 → 답변 → 이어가기, 주방 기본 대화를 지원한다. 가빈과 오스틴의 기본 6종만 일반 경로에 연결했다. 레이첼은 기본 인사가 없어 안내를 표시한다. 일반 대사 추가는 네온·안티의 원고와 Director 승인이 필요하다. 개발 빌드에서 인물 선택 → 대사 검수 → 이전·다음으로 모든 조건부 대사를 읽고 응답을 확인한다. 사건과 배급을 강제로 실행하지 않는다.
- 대화 중 지도와 시간 진행은 차단하며 복귀하면 같은 방을 유지한다. 3인 모두 양쪽 방에서 선택 가능한 고정 시연 배치다. 이동·방별 실제 일정, 관계 효과, 미마감 배급 되돌림과 조건부 대사의 자동 발화는 후속이다.
- Assets/Hideout/Hideout.prefab의 Cast에서 ID를 유지하고 Figure와 Portrait를 개별 교체한다. 독립 이미지의 UV는 (0,0,1,1)로 설정하고 Seat와 Height로 조절한다. 레이첼과 가빈은 M0의 시트, 오스틴은 생성한 임시 그림 하나를 두 곳에 사용한다. 정식 디자인이 아니다.
- 첫 빌드는 색상이 빠져 흰 윤곽으로 보였다. 세 PNG의 Unity 가져오기 설정에 색상 채널과 투명도를 보존하도록 지정했다. 빌드 전과 런타임에서 Alpha8과 누락 참조를 거절한다. 두 슬롯에 각각 잘못된 텍스처를 넣는 회귀 테스트를 추가했다.

## 검증

Unity 6000.3.28f1. HideoutBuild.BuildWindows로 개발 빌드를 만든다. 로컬 증거는 원본 작업 폴더 Builds/M1-05 아래 Cast/Downfall-Cast.exe, verified.log, verified-*.png 14장, final-EditMode.xml(173/173), final-PlayMode.xml(3/3)이다. 초기 Hideout 빌드와 chat 캡처는 수정 전 자료다. Windows 960×540에서 양쪽 방 세 사람, 레이첼 검수 선택·응답, 가빈·오스틴 자유 대화 및 Day 2 새벽까지 확인했다. 기존 D3D12 시작·종료 경고는 별도 추적한다.
