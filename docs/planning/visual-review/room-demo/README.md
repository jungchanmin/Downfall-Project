# 거실에서 대화하기 · 2026-12-12 REVIEW

[구도 비교](../room-abc.png) · [탐색 화면 원화](room.png) · [대화 인물 3종](people.png) · [대화 배경](../living-room-background-study.png)

별도 Windows 시연이다. 압축을 전부 풀고 DownfallRoom.exe를 실행한다. 소파, 러그, 벽난로 순으로 각각 생존자를 선택하고 아래 항목을 확인한다.

- 책을 읽는 인물, 붉은 목도리 인물, 벽난로 옆 인물이 각각 책, 머그잔, 양털 깃이 있는 초상화로 이어지는가?
- 안부를 물으면 답변이 바뀌고 거실로 돌아오거나 Esc를 누르면 다시 세 사람을 선택할 수 있는가? 같은 사람을 다시 만나면 첫 문장부터 시작하는가?
- 창 크기를 바꿔도 초상화와 글자가 겹치지 않고 인물 위치에 선택 영역이 맞는가?

탐색은 인물까지 합쳐진 한 장이다. 걷기와 가구 상호작용은 정지 포즈다. 대화는 별도 거실 그림을 어둡게 하고 투명 초상화의 해당 구역을 표시한다. 두 배경의 가구 및 채광 차이를 검토한다. 대사는 임시이며 진행 상태를 바꾸지 않는다. 미니맵, 방 이동, 실제 아침 단계 연결은 이 시험에 포함되지 않는다.

## 재현

Unity 6000.3.28f1과 Windows 맑은 고딕을 사용한다. 별도 복사한 UnityProject에서만 실행한다. 빌드 도구가 복사본의 제품명, 화면 설정과 Assets/RoomReview.unity를 변경한다. RoomReview.cs를 Assets에, BuildRoomReview.cs를 Assets/Editor에 복사한다. 위 탐색 화면, 초상화, 대화 배경 PNG를 원래 파일명으로 Assets/StreamingAssets에 복사한다. Unity의 -batchmode -nographics -quit -projectPath <복사본> -executeMethod BuildRoomReview.Build 로 실행하면 프로젝트 상위 Player 폴더에 빌드된다.

## 생성 기록

내장 이미지 도구로 기존 3단계 거실 비교를 참조해 room-abc.png를 생성했다. 아래 탐색 그림은 room-abc.png에서, 투명 초상화는 room.png와 room-abc.png에서 생성했다. 시드와 모델 버전은 확인되지 않았다.

~~~text
Produce one full-bleed landscape 16:9 game background screenshot from ONLY the middle B row of reference. No letters, no UI, no minimap, no indicators, no text, no frames. Keep the very same eye height wide interior perspective, whole living room, blue sofa on left with knitted throw, dark TV and bookcase centered, lit fireplace on right and green door at far right. Muted red sky with hazy immense antlered creature silhouette behind trees, amber cozy lights. Exactly THREE separated small appealing adult SD chibi characters as follows: LEFT on blue sofa seated naturally reading book is the blonde woman with glasses and mustard sweater from A. CENTER walking on rug is same teal bob woman gold hair clip red scarf black jacket as B. RIGHT kneeling examining fireplace is a third person, handsome young adult man with short messy brown hair and olive shearling jacket. All three similar SD proportions, readable faces, well separated. Keep bottom 12 percent clear floor. Refined cel shaded atmospheric ink anime horror game art. Single screen.

Create a wide landscape 3:1 transparent PNG sprite atlas of the THREE characters of the first reference, drawn as beautiful adult normal proportions in exactly the sophisticated C bottom panel portrait style of second reference. Three isolated waist-up dialogue portraits evenly centered in their respective equal thirds at 16.67%,50%,83.33%. Transparent gaps between, never touching. No background, no text, no frames. All face viewer with natural conversational expression. LEFT blonde messy bun adult woman round glasses mustard sweater holding book. CENTER dark teal bob golden hairclip adult woman red scarf black jacket holding steaming mug. RIGHT handsome tousled brown hair adult man olive jacket shearling collar short stubble. Warm rim lighting, crisp graphic ink anime. Keep heads fully visible and aligned; no chibi.
~~~
