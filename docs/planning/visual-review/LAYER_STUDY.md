# 대화 화면 분리 시안 — 실험 기록

상태: 임시 비정본. 생성된 인물은 정식 NPC가 아니며, 배경도 확정된 아지트 디자인이 아니다. 실제 합성 화면·애니메이션·사용성은 아직 검증하지 않았다.

입력: 기존 [임시 캐릭터·단면도 시안](character-style-exploration.png). 두 결과 모두 내장 이미지 생성 도구를 사용했다. 모델 세부 버전과 시드는 도구가 제공하지 않았다. 결과는 동일 입력으로 재현된다고 보장할 수 없다.

[레이어 겹치기 검토 화면](layer-preview.html)은 별도 배경과 인물을 표시하며 초상화 표시 여부·크기·위치를 바꿀 수 있는 오프라인 시안이다. 브라우저에서 직접 표시된 결과는 보안 제약으로 확인하지 못했다. 스크립트 구문과 이미지 파일 참조, 모의 DOM에서의 초기값·조절·초기화는 확인했으나 실제 화면 배치·사용성을 증명하지 않는다. 이 파일은 정식 게임과 연결되지 않는다.

## 인물 후보

파일: [portrait-cutout-study.png](portrait-cutout-study.png). 투명 PNG이며 좌측 위 픽셀의 알파는 0으로 확인했다. 옷과 자세·얼굴의 다른 시안과의 일관성, 경계 품질은 아직 감독 검토가 필요하다.

```text
Using the reference image's ORIGINAL fictional adult woman character, create a single reusable dialogue portrait CUTOUT on a truly transparent background. Preserve her clearly recognizable face and appealing expression, mature anime illustration style with bold crisp lines and graphic cel shading, dark teal asymmetric shoulder-length hair, gold geometric hairpin, amber eyes, practical dark jacket, ivory shirt and red scarf. Neutral standing waist-up pose, both shoulders and jacket visible, facing slightly toward viewer, expressive but calm approachable smile. Full hair silhouette and both upper arms clearly within frame, no cropping of head or hair; lower body can end at lower torso. No chair, no environment, no UI, no frames, no text, no shadow behind character, transparent alpha background; not a background-colored cutout. Maintain style continuity with the reference but make an independently compositable character layer. No resemblance to existing characters. This is a provisional noncanonical design study, not a final sprite.
```

## 배경 후보

파일: [living-room-background-study.png](living-room-background-study.png). 인물이 없는 독립 이미지이며, 기존 단면도와 공간 배치가 완전히 같은지 검증된 자산은 아니다.

```text
Create a clean reusable BACKGROUND PLATE for the same provisional contemporary hideout living room in the reference image, matching its polished bold illustrated 2D anime game art, crisp linework, graphic cel-shading, strong dark teal / warm amber lighting. View the living room at a comfortable eye-level dialogue camera angle: recognizable blue sofa in the middle, broad rain-streaked window behind it, warm floor lamp on the left, television and shelving on the right, subtle glimpse of adjoining kitchen. Maintain coherent room perspective, moody modern isolation and subtle unsettling atmosphere. No human beings or body parts anywhere, no portraits, no human silhouettes, no text, no UI, no HUD, no dialog box, no labels or frames. Full-bleed widescreen background, deliberately leave useful empty foreground space on the LEFT to layer an independent waist-up character portrait later while keeping sofa, lamp, window, and TV readable. This is a noncanonical art-direction experiment, no lore changes. No gothic castle, no magical symbols, no fantastical architecture.
```
