# 거실에서 대화하기 · 2026-12-12 REVIEW

## Windows 고정 실행 경로 · 2026-12-12

일반 시연은 Builds/Playable/Downfall.exe, 자동 시험은 Builds/AutomatedTest/Downfall.exe를 사용한다. 기존 실행본을 종료한 뒤 이 폴더에서 PowerShell 7로 실행한다. 아래 경로 변수는 절대 경로로 지정한다. 최초 준비 시 두 프로젝트에 각각 별개의 새 폴더를 사용한다.

PR #62와 별도로 PR #60의 386b70ec126587a4bd13438c254471983f673c78 커밋이 필요하다. 이 프로젝트의 origin에서 해당 커밋을 확보한다. 준비 스크립트는 로컬에 해당 커밋이 없는 경우 새 폴더를 만들기 전에 중단한다. Unity 버전은 6000.3.28f1이다.

~~~powershell
$repo = git rev-parse --show-toplevel
$play = Join-Path $env:TEMP ("df-play-" + [guid]::NewGuid())
$test = Join-Path $env:TEMP ("df-test-" + [guid]::NewGuid())
git -C $repo cat-file -e '386b70ec126587a4bd13438c254471983f673c78^{commit}'
if ($LASTEXITCODE) { git -C $repo fetch origin refs/pull/60/head }
./PrepareMorningReview.ps1 -Repository $repo -Destination $play
./PrepareMorningReview.ps1 -Repository $repo -Destination $test
./PrepareRoomSmoke.ps1 -Project "$test/UnityProject"
./BuildReview.ps1 -Channel Playable -Builds "$repo/Builds" -Project "$play/UnityProject"
./BuildReview.ps1 -Channel AutomatedTest -Builds "$repo/Builds" -Project "$test/UnityProject"
./TestReview.ps1 -Builds "$repo/Builds"
~~~

TestReview.ps1은 고정 AutomatedTest를 창 모드로 순차 실행한다. Builds/Review-실행시각에 각 경로의 로그를 따로 기록한다. 성공·실패, 무배급, 행동 후 사건, A만 지급, 25일, 좌표 입력 3개 해상도까지 PASS 9개를 확인한다. 종료 코드와 성공 문구, 예외, 이튿날 배급 이력을 검사한다. 실행 폴더에서 갱신된 PNG를 각 로그와 같은 이름의 하위 폴더에 복사하고 주요 화면의 존재와 해상도를 검사한다. success/result.png와 failure/result.png에서 두 분기를 비교한다. 2026-12-13 재시험은 9개 경로 통과, 캡처 80장 보관, 두 결과 화면 육안 확인까지 완료했다. 캡처 내용 전체를 자동 비교하지는 않는다. 시간 초과 시에는 표시된 PID와 해당 로그를 확인하고 실행 중인 시험을 중복 실행하지 않는다.

2026-12-13 새 복사본 입력 비교에서 일반 71개, 자동 시험 73개 파일의 SHA-256이 기존 프로젝트와 일치했다. 비교 범위는 Assets 아래 cs, png, asmdef, unity, txt다. 캐시가 있는 일반 프로젝트로 새 Builds 폴더 설치를 확인했고 기존 자동 시험본에서 9개 경로를 통과했다. 별도 PC의 Unity 설치와 라이선스까지 검증한 결과는 아니다.

동일한 소스 재빌드는 해당 BuildReview 명령만 반복한다. 시연 소스 변경 시 새 복사본을 준비한다. Playable은 직접 조작용이고 AutomatedTest는 실행 후 자동 종료한다. 두 채널 모두 BuildOptions.None을 사용한다. 기존 자동 시험용 코드는 시연본에 넣지 않는다. 자동 시험을 구분하는 successCase 속성명 변경 시 빌드 검사도 갱신한다.

빌드에 실패하면 .stage-채널 폴더와 로그를 먼저 확인한다. 성공한 준비 폴더를 수동 설치할 때만 -InstallStaged를 사용한다. 기존 버전은 Archive에 ZIP과 복구용 폴더로 보관하므로 장기 사용 시 디스크 점검이 필요하다. 방화벽 예외는 추가하지 않는다.

최초 실행 및 동일 경로 재빌드 뒤 실행에서 방화벽 창이 관찰되지 않았다. 두 번 모두 실행 약 5초 후 해당 프로세스의 TCP 및 UDP 항목이 없었다. 재실행 후 아침 시작 클릭으로 새벽 보고까지 확인했다. 네트워크를 물리적으로 끊는 시험은 하지 않았다. 자동 시험도 네 경로 모두 통과했다.

### 일반 실행본 직접 조작 검증 · 2026-12-12

4bcbe2b의 고정 경로 Playable을 960×540 창 모드에서 조작했다. 배급 전 선택 → 새벽 보고 → 거실 소파의 생존자와 안부 대화 → 거실 복귀 → 미니맵 주방 → 식사 시작 → 도입부 스크롤바 두 번 클릭으로 마지막 문장 확인 → 정신 판정 성공과 결과 첫 줄 복귀 → 배급 진입 시 재고 5 → A 지급 후 재고 4, 포만도 2에서 4 → 마감 → 시험 행동 → 결산 → 1일차 점심 재고 4를 확인했다. 추가 검증에서 일반 Playable 960×540의 도입 원문을 마우스 휠로 끝까지 내리고 첫 문장으로 복귀했다.

### 좌표 입력 회귀 시험

PrepareRoomSmoke.ps1이 PrepareRoomPointer.ps1을 호출한다. 새 자동 시험 프로젝트를 준비한 뒤 기존 BuildReview.ps1 AutomatedTest 경로를 사용한다. 일반 Playable에는 두 시험 모듈이 포함되지 않는다.

AutomatedTest/Downfall.exe 실행 시 -pointer -screen-fullscreen 0 -screen-width 960 -screen-height 540 인자를 사용하고 높이 720으로도 반복한다. 회차별 -logFile을 지정해 POINTER PASS와 예외 부재를 함께 확인한다. 960×540과 960×720에서 소파 대화, 미니맵, 원문 스크롤바 끝, 판정 후 스크롤 초기화, 결과 스크롤바, 식량 지급 및 점심 진입을 통과했다. 원문 하단 위치는 두 경우 모두 954였다. 기존 네 자동 시험도 다시 통과했다. 이후 새벽과 아침 화면에 한해 16:9 영역 밖의 파란 여백을 검정으로 수정했다. 원본 비율과 입력 좌표는 유지한다. 수정 후 높이 540, 720, 450에서 각각 -pointer로 점심 진입을 재확인했다. 960×720 위아래 19,200개와 960×450 좌우 7,950개 표본이 모두 검정이었다. 일반 Playable에서도 960×720 새벽 화면을 직접 확인했다. 점심 개발 패널은 변경하지 않았다.

이 모드는 Unity 화면 변환 뒤 시험 좌표를 적용하고 GUI.Button 및 스크롤바에 MouseDown과 MouseUp을 보낸다. 화면 배치 이벤트를 복원해 점심 패널까지 검사한다. OS 휠 입력은 위 일반 실행본에서 별도로 확인했다.

종료 로그에서 ComputeBuffer 자동 회수 및 D3D12 미해제 자원 4096바이트 경고를 관찰했다. 발생 주체와 반복 실행 시 누적 여부는 미확인이다. 점심은 개발용 패널이다.

## 2026-12-13 캠페인 시간 경계 시험

AutomatedTest/Downfall.exe -campaign -screen-fullscreen 0 -screen-width 960 -screen-height 540 -logFile <절대 로그 경로> 로 재현한다. 새벽에서 배급 후 강제 발생을 선택하고 매일 무배급, 두 명의 사건 처리, 효과 없는 행동, 외출 생략으로 25일을 진행한다. 이 경로는 생존 가능성이나 밸런스를 검증하지 않는다.

기존 Time_System.md와 DayCycle의 종료 상태를 읽어서 25일차 밤 이후에 한글 시연 종료 화면을 표시한다. 25회 일 종료, 추가 일 시작 24회, 사건 50건과 추가 시간 전환 요청 후에도 캠페인 종료 1회를 확인했다. CAMPAIGN PASS 및 campaign-end.png 확인. 자동 시험은 캡처 후 종료하므로 일반판 게임 닫기 버튼 클릭은 검증 범위에서 제외한다. D3D12 info queue 조회 실패 로그는 별도 진단 대상이다. 정식 승패와 엔딩을 부여하지 않는다.

## 2026-12-13 하루 진행 시연 · REVIEW

RoomSupplies.cs에서 기존 DayOneSurvival의 식량 이동을 표시한다. 아침행동 선택 화면 왼쪽에서 외출용 식량 2개 지급 → 점심에 외출하기 → 식량 1개 발견 → 저녁으로 → 복귀 확인 → 밤으로 → 하루 마치기 → 다음 날 아침 시작 순서다. 외출용 지급은 식사와 별개다.

TECH_SPEC_Food_Transfer_Prototype.md의 첫 시연 범위에 따라 저녁에 직접 복귀를 확인한다. 확인 없이 넘기면 외출 상태가 유지된다. 정식 Inventory Owner의 자동 귀환과 예외 처리는 미구현이다. 식량 발견은 반복 가능한 시험 버튼이다. 시간대별 별도 배경과 실제 탐험·전투·야간 사건, 캠페인 종료 연출은 포함하지 않는다.

960×540과 960×720에서 -pointer가 식사 후 창고 4 → 외출용 지급 후 2 / 개인 2 → 발견 후 2 / 개인 3 → 귀환 후 5 / 개인 0을 확인한다. 외출 전 발견 실패, 중복 복귀 차단, 둘째 날 새벽 진입도 확인했다. 기존 다섯 경로는 점심부터 밤까지 화면 버튼으로 진행해 둘째 날 보고를 검증했다.

## 2026-12-13 아침 할 일

통합 실행본의 거실과 주방에서 왼쪽 아래 식사 시작을 선택한다. 대화 중에는 목록을 숨긴다. 배급 마감 후 예정된 사건을 모두 닫으면 아침행동 선택이 열린다. 왼쪽 목록과 중앙 시험 행동 버튼은 같은 효과 없는 행동을 선택한다. 목록은 기존 단계에서 표시 상태를 읽으며 별도 완료 기록을 저장하지 않는다.

960×540과 960×720의 -pointer 시험은 주방에서 대기 행을 눌러도 자유 탐색이 유지되는지, 식사와 행동을 각각 목록에서 선택해 점심에 도달하는지 검사한다. 중앙 버튼을 이용하는 다섯 경로는 둘째 날까지 통과했다. 캡처는 AutomatedTest/room.png와 action.png다.

## 통합 시연 RoomFlow-1212 진행 방법

아래의 PrepareMorningReview.ps1로 새 Unity 프로젝트를 만들고 일반 빌드를 먼저 생성한다. 이전 RoomCan과 RoomMeals의 진입 방법은 당시 빌드에만 적용된다. 현재 새벽 시작 화면의 사건 시점을 누르면 무작위 → 배급 전 → 배급 후 → 아침행동 후 순으로 바뀐다. 첫날 통조림 재현은 강제 시험과 배급 전을 함께 선택한다.

새벽의 사건 발생 버튼은 강제 시험(기본) → 고요의 날 30% → 전조의 날 40% → 멸망의 날 50% 순으로 순환한다. 날 유형과 무작위를 선택하면 아침 시작 시 각 생존자의 발생 여부를 판정하고 세 시점 중 하나를 균등 선택한다. 적격 후보가 없으면 건너뛰므로 표시 확률은 사건을 실제로 읽게 될 확률과 다를 수 있다. 확률 시험 중에는 풍경을 고정한다. 강제 시험에서는 아지트에서 풍경만 변경할 수 있다. 날 유형은 직접 선택하는 검토용 입력이며 다음 새벽에 바꿀 수 있다.

검증 기록 — 960×540과 960×720에서 -pointer로 네 모드 순환, 날 이름과 판정 모드 일치, 강제 시험 복귀 후 점심 진입을 확인했다. 별도로 MorningTimingPrototype.ChooseDemoOccurrence에 각 모드별 0~99를 모두 입력해 강제 100, 고요 30, 전조 40, 멸망 50건과 각 경계값을 확인했다.

아침 시작 → 새벽 보고 → 아지트 살펴보기 → 식사 시작 → 배급 전 사건 → 배급 → 배급 후 사건 → 시험 행동 선택 → 아침행동 후 사건 → 결산 확인 → 점심으로. 사건은 해당 시점에 적격자가 있어야 보인다. RoomMorning.cs에서 새벽과 행동 화면을 그리며 기존 시간과 사건 상태를 사용한다. 점심부터 식량 이동 시연으로 이어진다. 거실의 세 인물과 배급 대상 두 명은 아직 별개다. 정식 지도와 실제 밤사이 사건, 실제 행동 효과, 캠페인의 자동 날 유형 결정은 미연결이다.

### 자동 검증

일반 빌드 생성 뒤 임시 프로젝트에만 PrepareRoomSmoke.ps1 -Project <절대 경로/UnityProject> 적용 후 별도 폴더에 빌드한다. 960×540 창 모드에서 각 인자를 따로 사용하고 실행별 -logFile 경로를 지정한다. 자동 시험은 버튼 반환값을 대체하므로 마우스 및 스크롤 검증은 별도다. 출력 폴더의 화면 캡처는 같은 이름으로 갱신된다.

| 인자 | 경로 | 점심 진입 시 식량 | 결과 |
|---|---|---|---|
| 없음 | 배급 전 실패, A 중복 제한, B 지급 | 3 | 통과 |
| -successCase | 배급 전 성공, A 중복 제한, B 지급 | 3 | 통과 |
| -postMeals | 무배급 마감, 배급 후 A → B | 5 | 통과 |
| -postAction | 두 명 지급, 행동 후 A → B | 3 | 통과 |

자동 시험 실행 시 RoomSmoke.VerifyOccurrenceModes가 네 모드별 0~99 판정을 전수 검사한다. 강제 모드에서 난수 호출 0회, 확률 모드에서 판정당 1회도 검사한다. 네 경로에서 OCCURRENCE PASS 400 cases 및 SMOKE PASS를 확인했다. 실제 캠페인의 날 배정과 사건 후보 수는 이 검사 범위에 포함되지 않는다.

각 경로에서 결산 직후까지 Morning 유지 및 명시적 점심 전환을 검사했다. 직접 입력 검증은 위 기록을 참조한다. ### 2026-12-13 새벽 보고 · REVIEW

날 유형과 재고 아래에 두 시험 생존자의 ReceivedMealPreviousDay를 표시한다. 첫날 A는 시작 전 지급, B는 기록 없음이다. DayOneSurvival.OnDayStarted가 갱신하는 값만 읽는다. 이 표시는 시연용이며 정식 보고의 공개 범위는 확정하지 않았다.

자동 시험은 점심에서 저녁·밤을 화면 버튼으로 진행하고 둘째 날 새벽 보고까지 확인한다. 기존 네 경로와 -postAction -onlyA 경로가 모두 통과했다. 두 명 지급 시 재고 3, 무배급 시 5, A만 지급 시 4와 B 미지급을 확인했다. 캡처는 briefing-day2-onlyA.png다. 자동 시험 전용으로 백그라운드 실행을 켰다. 일반 실행본에서는 점심 이후 저녁으로 → 밤으로 → 하루 마치기를 선택하고 다음 새벽에 아침 시작을 누른다.

### 2026-12-13 오벵마을 지도 시연 · REVIEW

Director가 15개 구역의 임시 배치와 시험용 표식 표시를 선택했다. 새벽 보고 왼쪽에서 구역을 누르면 오른쪽 설명이 바뀐다. 아지트는 거점, 공장은 괴물 예시, 상점가는 교류 예시다. 표식은 매일 같은 위치에 표시한다. 밤사이 소식 두 줄은 지도 예시에서 장소 이름과 표식 종류를 읽는다. 소식의 지도 보기를 누르면 해당 구역이 선택되고, 지도에서 구역을 선택하면 관련 소식이 강조된다. 실제 사건이나 이동 기록은 생성하지 않는다. 종류별 표식은 하나씩만 지원한다. RoomVillage.cs의 화면 좌표와 장식 블록은 경로, 이동 가능성, 탐험 여부 및 실제 출현 정보를 정의하지 않는다. 선택은 보고를 닫을 때 해제된다.

[8. 마을 지도](https://drive.google.com/file/d/1ps2yps4qUCkRTJYj1HcpsaiUMk5uIjEX/view)와 [19. 오벵마을 탐험요령](https://drive.google.com/file/d/1bTRpXh8EwsUkFQHVV_JDqRSt5Ih3yDxg/view)은 2024년 참고 자료다. 전자는 날짜, 탐험 상태, 괴물과 교류 장소 등을 설명하나 확인한 HTML에는 지도 그림과 좌표가 없었다. 과거 이동 및 공개 규칙은 시연에 도입하지 않았다.

ConfigureBook/Place 원고의 병원 북쪽, 선착장 남쪽, 경찰서 서북부, 공원 동쪽 등의 표현은 배치 참고용이다. Department_Store.md의 마을 중심부와 Obeng_Village_Lore.md의 외곽 심부가 같은 지리 척도인지 미확인이다. 백화점은 시연에서만 우하단에 배치했다. 실제 연결 전 지도 원본 및 정식 위치, 플레이어에게 공개되는 정보의 공급원이 필요하다.

위키 구역명 15건과 코드의 고유 명칭 15건을 대조했다. 960×540 및 960×720에서 -pointer로 공장과 상점가를 선택한 뒤 새벽 보고 유지, 재고 5 유지, 점심 진입을 확인했다. 두 소식 버튼으로 구역 재선택, 보고 종료 시 선택 초기화 및 둘째 날 배급 이력 다섯 경로도 검증했다. 캡처는 AutomatedTest/village.png다.

지도 연결 전 확인 사항
- Wiki/01_Mechanics/Time_System.md §6은 새벽 전환을 제공한다. 괴물 출현과 지역 상태 갱신은 다른 시스템의 책임이다.
- Wiki/02_World/Obeng_Village_Lore.md와 Locations/LOCATION_INDEX.md는 WIP다. 15개 구역의 중심성 분류와 [Drive 지역 자료](https://drive.google.com/file/d/1Wn_Z90fUDzqt0c4fopOlic-GGYfw5gvX/view)의 위험도만으로 좌표를 추정하지 않는다.
- 기준 386b70e의 시연에서는 실제 괴물 이동 보고 및 마커 좌표 공급원을 확인하지 못했다. 다음 작업은 지도 원본, 구역별 좌표와 플레이어가 볼 수 있는 새벽 사건 기록의 공급원 확인이다. 미연결 상태를 사건 없음으로 표시하지 않는다.

## 독립 거실 시연과 이전 빌드 기록

[구도 비교](../room-abc.png) · [탐색 화면 원화](room.png) · [대화 인물 3종](people.png) · [공통 배경](interior.png) · [SD 인물](avatars.png)

별도 Windows 시연이다. 압축을 전부 풀고 DownfallRoom.exe를 실행한다. 소파, 러그, 벽난로 순으로 각각 생존자를 선택하고 아래 항목을 확인한다.

- 책을 읽는 인물, 붉은 목도리 인물, 벽난로 옆 인물이 각각 책, 머그잔, 양털 깃이 있는 초상화로 이어지는가?
- 안부를 물으면 답변이 바뀌고 거실로 돌아오거나 Esc를 누르면 다시 세 사람을 선택할 수 있는가? 같은 사람을 다시 만나면 첫 문장부터 시작하는가?
- 창 크기를 바꿔도 초상화와 글자가 겹치지 않고 인물 위치에 선택 영역이 맞는가?

탐색은 공통 거실에 세 인물을 각각 그린다. 붉은 목도리 인물만 이동하며 소파와 벽난로 인물은 정지 포즈다. 대화는 같은 거실에서 SD 인물을 숨기고 배경을 어둡게 하고 투명 초상화의 해당 구역을 표시한다.  대사는 임시이며 진행 상태를 바꾸지 않는다. 두 방의 연결만 시연하며 실제 아침 단계와는 분리되어 있다.

## 재현

Unity 6000.3.28f1과 Windows 맑은 고딕을 사용한다. 별도 복사한 UnityProject에서만 실행한다. 빌드 도구가 복사본의 제품명, 화면 설정과 Assets/RoomReview.unity를 변경한다. RoomReview.cs를 Assets에, BuildRoomReview.cs를 Assets/Editor에 복사한다. interior.png, kitchen.png, avatars.png, people.png, walk.png, quiet-room.png, quiet-kitchen.png, omen-room.png, omen-kitchen.png를 원래 파일명으로 Assets/StreamingAssets에 복사한다. Unity의 -batchmode -nographics -quit -projectPath <복사본> -executeMethod BuildRoomReview.Build 로 실행하면 프로젝트 상위 Player 폴더에 빌드된다.

## 생성 기록

내장 이미지 도구로 기존 3단계 거실 비교를 참조해 room-abc.png를 생성했다. 아래 탐색 그림은 room-abc.png에서, 투명 초상화는 room.png와 room-abc.png에서 생성했다. 시드와 모델 버전은 확인되지 않았다.

~~~text
Produce one full-bleed landscape 16:9 game background screenshot from ONLY the middle B row of reference. No letters, no UI, no minimap, no indicators, no text, no frames. Keep the very same eye height wide interior perspective, whole living room, blue sofa on left with knitted throw, dark TV and bookcase centered, lit fireplace on right and green door at far right. Muted red sky with hazy immense antlered creature silhouette behind trees, amber cozy lights. Exactly THREE separated small appealing adult SD chibi characters as follows: LEFT on blue sofa seated naturally reading book is the blonde woman with glasses and mustard sweater from A. CENTER walking on rug is same teal bob woman gold hair clip red scarf black jacket as B. RIGHT kneeling examining fireplace is a third person, handsome young adult man with short messy brown hair and olive shearling jacket. All three similar SD proportions, readable faces, well separated. Keep bottom 12 percent clear floor. Refined cel shaded atmospheric ink anime horror game art. Single screen.

Create a wide landscape 3:1 transparent PNG sprite atlas of the THREE characters of the first reference, drawn as beautiful adult normal proportions in exactly the sophisticated C bottom panel portrait style of second reference. Three isolated waist-up dialogue portraits evenly centered in their respective equal thirds at 16.67%,50%,83.33%. Transparent gaps between, never touching. No background, no text, no frames. All face viewer with natural conversational expression. LEFT blonde messy bun adult woman round glasses mustard sweater holding book. CENTER dark teal bob golden hairclip adult woman red scarf black jacket holding steaming mug. RIGHT handsome tousled brown hair adult man olive jacket shearling collar short stubble. Warm rim lighting, crisp graphic ink anime. Keep heads fully visible and aligned; no chibi.
~~~


## 분리 버전 검증

2026-12-12 Windows 1280×720에서 세 SD 인물이 표시되며 벽난로 옆 인물을 클릭하면 같은 붉은 하늘과 가구가 유지되고 초상화와 대화창 사이에 여백이 보였다. 나머지 두 인물과 안부 및 복귀는 이전 버전에서 확인했다. 인물 아래 접촉 그림자와 다른 해상도는 추가 검토 대상이다.

room.png를 입력으로 사용해 배경과 SD 시트를 각각 생성한 문구를 아래에 남긴다.

~~~text
Remove only the three people, their books held in hands, and their shadows from this exact wide landscape game room. Fill in sofa seat, floor rug and hearth. Preserve all furniture, architecture, red sky, distant silhouette, window, camera, lighting and 16:9 composition unchanged. Empty room, no people, no UI.

Isolate the same three full body SD characters in their EXACT poses, clothing, hair, proportions and lighting onto a transparent wide 3:1 sprite sheet, no environment or furniture, no text. Three equal square columns with generous transparent gutters. Center each within its own column at x 16.7%, 50%, 83.3%, feet near bottom. Left blonde glasses woman sitting crosslegged reading book (keep book, no couch), center teal bob woman red scarf walking right black boots, right brown hair man shearling jacket crouching facing right (no fireplace). Whole bodies visible, equal head sizes, tallest walking figure fills height. Crisp anime ink.
~~~


## 두 방 이동 검증

2026-12-12 Windows 1280×720에서 거실 오른쪽 문 → [주방](kitchen.png) → 냉장고와 식탁 관찰 → 우측 상단 평면도의 거실 선택 → 붉은 목도리 생존자 대화까지 직접 확인했다. 방에 따라 금색 표시와 위치 점이 바뀐다. 주방 왼쪽 문과 평면도의 주방 칸도 이동을 지원하나 해당 방향은 이번에 직접 클릭하지 않았다. 관찰 문구는 임시이며 재고와 배급에 영향이 없다.

주방 생성 입력은 interior.png 한 장과 아래 문구다.

~~~text
Illustrate the adjoining EMPTY KITCHEN in the same house as this game living room. Full bleed 16:9 single eye level first person interior, matching detailed ink anime illustration, exact same warm honey light and eerie muted red rainy morning sky through a window showing rooftops pines and powerlines. On FAR LEFT EDGE same dark green door with brass handle, fully visible. Fridge with magnets left, kitchen sink beneath central window, wood cabinets, kettle on stove on right, breakfast table with steaming coffee and toast at right foreground, amber pendant light. Clear open tiled floor in center. Inviting modest modern Korean rural home. No people, no lettering, no UI, no horror props, no sofa, no TV.
~~~


## 거실 이동 시험

붉은 목도리 인물은 러그 위를 왕복하고 양쪽 끝에서 컵을 든다. [동작 시트](walk.png)는 걷기 네 컷과 휴식 두 컷이다. 왼쪽 이동은 좌우 반전이라 머리핀 방향도 바뀐다. 마우스를 올리거나 대화 또는 주방 진입 시 재생을 멈추는 시험 연출이다. 실제 행동 일정과 시간 소모는 없다.

Windows 1280×720에서 오른쪽 끝의 음용 동작, 왼쪽으로 걷는 모습, 왼쪽에서 인물을 눌러 해당 초상화로 전환되는 것을 확인했다. 발 미끄러짐, 컵의 등장과 소멸, 포즈 사이의 연결은 추가 검토가 필요하다.

avatars.png를 참고한 생성 입력

~~~text
Generate transparent landscape sprite sheet 3:2 EXACT 3 columns 2 rows of SIX full body images, no text, no shadows or floor. Only the CENTER character in reference, adult teal bob gold hairclip red scarf black jacket brown cargo trousers black boots chibi woman. Identical size each, ample clear borders, center each in its square, ankles aligned to same baseline within row. Every pose facing RIGHT profile. Top row 1 walking wide stride left leg forward, 2 passing pose legs together right knee bent lifting, 3 opposite wide stride right leg forward. Bottom row 4 passing pose legs together left knee bent lifting, 5 standing holding warm mug at waist, 6 standing sipping mug to lips. Exact reference polished chibi anime. No other people.
~~~


## 날 유형별 풍경 비교

왼쪽 위 날짜 유형을 클릭하면 고요 → 전조 → 멸망 → 고요 순으로 풍경이 바뀐다. 검토 전용 버튼이며 실제 날짜, 배급, 사건 확률과 무관하다. 고요가 초기 화면이다. 두 방에 각각 전체 그림 세 장을 사용하므로 소품이나 창밖 지형이 조금씩 달라진다.

Windows 1280×720에서 고요 거실 → 전조 거실 → 미니맵으로 전조 주방 → 멸망 주방 → 왼쪽 문으로 멸망 거실 → 고요 거실 → 오른쪽 문으로 고요 주방 → 시연 종료를 확인했다.

멸망 배경인 interior.png와 kitchen.png에서 각각 고요 배경을 생성하고, 각 고요 배경에서 전조 배경을 생성했다. 순서대로 입력한 문구는 아래와 같다.

~~~text
Edit the provided single game background to peaceful early morning. Keep EXACT same wide 16:9 composition, camera, geometry, ALL furniture, textures, walls, interior colors, lamps and object positions pixel aligned as closely as possible. Change only the view through the windows to a peaceful soft pale blue sky with wispy white clouds over the same green pine trees and same village, no monster, no silhouette, no rain, no red, with subtle soft morning light. Empty room. No text or UI.

Subtle ominous overcast dawn. Keep EXACT composition, framing and all furniture pixel aligned. Only change the sky through the window to darkening gray layered clouds with a thin eerie dusty salmon pink strip along horizon over the same village and trees. Slightly cooler interior shadows but preserve warm lamps. No creature. No people or text. 16:9.
~~~

## 아침 단계 연결 시험

기존 독립 시연과 별도로 #60의 386b70e를 사용한다. 해당 커밋이 로컬에 있는 저장소에서 PowerShell로 이 폴더의 PrepareMorningReview.ps1 -Repository <저장소> -Destination <새 폴더> 를 실행한다. 새 폴더의 UnityProject에만 시연용 코드를 적용한다. Unity 6000.3.28f1에서 -batchmode -nographics -quit -projectPath <새 폴더/UnityProject> -executeMethod DownfallDevelopmentBuild.BuildDayOneWindows -downfallBuildOutput <빈 출력 폴더/Downfall.exe> 로 빌드한다. 경로는 절대 경로로 지정한다. 연결부는 특정 소스 문구를 치환하므로 기준 커밋 변경 시 재검토한다.

Day 1 Dawn에서 Open morning pool test로 Forced와 Before meals를 선택하고 창을 닫는다. Complete phase → Finish test briefing → 아지트 탐색 → 식사 시작 → 통조림 판정과 종료 → 배급 가능 여부를 확인한다. 세 시점 시험은 기본으로 켰다. 자유 탐색 중에는 별도 종료 버튼을 제공하지 않는다. 정식 종료 정책은 미결정이다. 화면의 세 인물과 사건 시험의 두 생존자는 연결하지 않았다. 날 유형 버튼은 풍경만 변경한다.

### 2026-12-12 Windows 통합 빌드 수동 검증

- 배급 전 강제 발생 시험에서 통조림 판정 실패 후 재고 5 유지, 식사 지급으로 4 감소, 배급 마감 후 추가 지급 차단을 확인했다.
- 별도 실행에서 Day 1 After action 강제 설정 후 거실에서 식사를 시작했다. 무배급 종료 후 행동 미선택 시 점심 진입이 차단됐다. 시험 행동을 선택하자 A와 B 사건이 순서대로 열렸고 결산 후 점심으로 넘어갔다.
- 같은 실행에서 저녁과 밤을 넘기고 Day 2 Dawn에 전날 미배급 표시를 확인했다. After meals 강제 설정 후 거실에서 주방으로 이동해 식사를 시작했다. 무배급 마감 후 A와 B 사건 처리 중 Morning을 유지했고 이후 행동 선택 단계로 넘어갔다.
- 식사부터 개발용 패널이 노출된다. 실제 행동 효과, 자연 발생률, 저장 복원, 오후 콘텐츠는 이번 검증 범위에서 제외했다.

### 주방 배급 화면 후속 빌드 RoomMeals-1212 · REVIEW

위 검증은 이전 RoomMorning 빌드 기준이다. 새 빌드는 세 시점 시험의 Meals 단계에서 RoomMeals.cs를 호출한다. 거실에서 시작해도 배급은 주방으로 전환한다. 생존자 A와 B의 수치는 DayOneSurvival에서 읽고 지급은 ServeMeal, 마감은 RequestThreeTimingEnd에 위임한다. 원정용 식량 지급과 시험 설정은 새 배급 패널에서 생략했다. 사건과 행동 선택에는 기존 시험 화면을 쓴다.

Windows 빌드 및 Day 1 Dawn 실행 확인. 별도 창이 입력을 가려 아래 항목은 새 빌드에서 재검증해야 한다.

1. 새벽 종료 → 보고 닫기 → 식사 시작 → 예정된 사건이 있으면 종료 → 주방 배경과 한글 지급 패널 확인.
2. A 지급 시 식량 5 → 4, A 재지급 시 제한 안내와 재고 4 유지, B 지급 시 3 확인.
3. 배급 완료 후 예정된 사건을 모두 처리하고 아침행동 선택 단계 확인. 무배급 완료도 별도 확인.

### 통조림 사건과 배급 통합 RoomCan-1212 · REVIEW

일반 빌드에서 Open morning pool test → Forced → Before meals 설정 후 창을 닫고 새벽 종료 → 보고 닫기 → 식사 시작으로 진입한다. 정신 판정은 기존 무작위 주사위를 사용한다. RoomCan.cs가 원문 사본과 시험 수치를 표시한다. 실패 원문 중 자기 몫을 넣는 문구는 원문 그대로이며 결과 안내에 당일 배급 가능 여부를 명시했다. 시험용 생존자 A가 레이첼을 대리한다. 실제 인물 매핑은 미적용이다.

자동 검증은 별도로 준비한 임시 프로젝트에서만 PrepareRoomSmoke.ps1 -Project <절대 경로/UnityProject> 적용 후 위 Windows 빌드 명령을 다른 출력 폴더에 실행한다. 테스트 코드가 들어간 실행본은 배포하지 않는다. 창 모드 960×540에서 인자 없이 실패, -successCase로 성공을 실행한다. 각 실행에 별도 -logFile 경로를 사용하고 출력 폴더 step1~5.png는 다음 실행 전에 보관한다. 숨김 창에서는 Repaint가 없어 첫 입력에서 실패했다.

두 분기 모두 SMOKE PASS 확인. RoomSmoke.cs가 시험 주사위와 버튼 반환값을 제어해 화면 콜백, 사건 이력과 재고 5 → 4 → 4 → 3, 포만도 A 4 / B 2, 배급 마감 및 ActionDecision 진입을 검사했다. 실패 결과와 중복 지급 안내 캡처를 확인했다. 실제 마우스 클릭, 스크롤 및 무배급은 이번 자동 시험 대상에서 제외했다. 앞선 일반 빌드 수동 시험과 구분한다.

[통조림 판정 중단·복구 별도 시험](recovery/README.md) — 시연본의 저장 기능과 분리해 검증했다.

### 거실 탐색과 대화 전환 검증 · 2026-12-13

자동 시험본을 다시 빌드한 후 9개 경로를 통과했다. pointer-540, pointer-720, pointer-450 폴더에서 lounge.png → portrait.png → reply.png → kitchen.png 순으로 비교한다. 기존 시험본은 추가 캡처가 없어 새 검사에서 실패하므로 자동 시험본을 갱신한다. 일반 실행본에는 변경이 없다.

960×450에서 책을 읽는 생존자의 안경·책·노란 상의와 거실 창문이 전환 후에도 이어지고, 답변과 복귀 버튼이 잘리지 않는 것을 확인했다. 후속 시험에서 붉은 목도리와 벽난로 옆 생존자까지 확장했다. portrait-scarf / reply-scarf와 portrait-fire / reply-fire가 각 인물의 인사와 답변이다. 960×450에서 두 인물의 문구와 복귀 버튼을 육안 확인했다.

세 해상도에서 인물별로 첫 인사 상태, 답변 상태, 거실 자유 상호작용 복귀를 확인했다. 전체 9개 경로 통과, 104장 보관. 움직이는 생존자는 시험에서 보행 시간으로 위치를 추정하므로 Walker 이동 경로 변경 시 RoomPointer도 점검한다. 실제 마우스 입력과 보행 전 구간의 선택 성공률은 검증하지 않았다.
