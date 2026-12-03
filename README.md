# Downfall Project

Downfall은 Unity(C#)로 개발하는 싱글플레이어 생존 RPG / 시뮬레이션 지향 게임 프로젝트다.
고립된 오벵마을에서 25일 의식 동안 생존자들을 이끌고 살아남는 이벤트 중심 코즈믹 호러를 목표로 한다.

> 이 저장소는 게임 코드와 함께 **정본(Canon) 위키 문서**를 관리한다. 설정이 충돌하면 코드나 원고가 아니라 Wiki 정본이 우선한다.

## 저장소 구조

| 경로 | 내용 |
|---|---|
| `Wiki/` | 게임이 직접 참조하는 정본 문서 (시스템, 메커닉, 세계관, 엔티티, 이벤트, 템플릿) |
| `Wiki/00_System/` | 디자인 필러, 문서 규칙, 프로젝트 캐논, 자동 생성 `Wiki_Index.md` |
| `Wiki/01_Mechanics/` | 판정·전투·자원·시간·퀴크 등 시스템 규칙 |
| `Wiki/02_World/` | 세계관과 15개 고정 지역 (`Locations/`) |
| `Wiki/03_Entities/` | 생존자·괴물 등 엔티티 |
| `Wiki/05_Events/` | 이벤트 정본 (`by_day/Day_any/` 등) |
| `Wiki/Garbage/` | 폐기된 과거 문서 보관소 (인덱스·검증 제외) |
| `Scripts/` | Unity 런타임 코드 (현재 `Core/` 하루 주기 시스템) |
| `ConfigureBook/` | Wiki 반영 전 콘텐츠 원고 (정본 등록 후 수정 중단) |
| `docs/` | 개발·기획·거버넌스·AI 운영 문서, `archive/`에 레거시 보존 |
| `tools/` | Wiki 인덱스 빌드, 문서 린트, 저장소 매니페스트 스크립트 |

## 어디서부터 읽을까

1. [`AGENTS.md`](AGENTS.md) — AI 개발 어시스턴트 작업 규칙
2. [`docs/PROJECT_INDEX.md`](docs/PROJECT_INDEX.md) — 공식 문서 탐색 지도
3. [`docs/planning/PROJECT_STATE.md`](docs/planning/PROJECT_STATE.md) — 현재 단계와 블로커
4. [`Wiki/00_System/PROJECT_CANON.md`](Wiki/00_System/PROJECT_CANON.md) — 세계관 절대 전제와 25일 캠페인 구조
5. [`Wiki/00_System/DOCUMENT_RULES.md`](Wiki/00_System/DOCUMENT_RULES.md) — 문서 소유권과 폴더 규칙
6. [`Wiki/00_System/Wiki_Index.md`](Wiki/00_System/Wiki_Index.md) — 전체 Wiki 문서 목록 (자동 생성)
7. [`docs/WIKI_MIGRATION_BACKLOG.md`](docs/WIKI_MIGRATION_BACKLOG.md) — 미정리 문서와 후속 작업

## Wiki 문서 작성 규칙 (요약)

- 모든 Wiki 문서는 YAML frontmatter(`id`, `title`, `type`, `status`, `summary`, `depends_on` 등)를 가진다.
- `id`는 저장소 전체에서 유일해야 하고, `depends_on`은 실제 존재하는 문서 `id`만 참조한다.
- 이벤트 문서(`EVT_*`)의 파일명(확장자 제외)은 frontmatter `id`와 정확히 일치해야 한다.
- 캠페인은 **25일** 기준이다. 29일 구조는 레거시이며 `docs/archive/`에만 남긴다.

## 검증 도구

```bash
pip install pyyaml
python tools/wiki/build_index.py --check   # frontmatter 스키마 검증
python tools/qa/lint_wiki_refs.py          # id 중복, depends_on, 이벤트 id/파일명 검증
python tools/wiki/build_index.py           # Wiki_Index.md 재생성
python tools/repository/build_manifest.py  # PROJECT_MANIFEST.md 재생성
python -m pytest tools                     # 도구 테스트
```

## 자동화 (GitHub Actions)

- `Build Wiki Index` — `main`에서 `Wiki/**` 변경 시 `Wiki_Index.md`와 `PROJECT_MANIFEST.md`를 갱신해 푸시한다.
- `Project Governance` — PR과 `main`/`ai/**` 푸시에서 frontmatter·참조 검증을 실행하고, `main`에서는 매니페스트를 갱신한다.
- 두 워크플로가 모두 `main`에 푸시하므로, 푸시가 거절되면 최신 `main` 위에서 산출물을 다시 만들어 재시도한다.

## 작업 흐름

- 기본 브랜치는 `main`이며 직접 커밋하지 않는다. AI 작업은 `ai/…` 등 작업 브랜치에서 PR로 진행한다.
- 자세한 규칙은 [`docs/GITHUB_WORKFLOW.md`](docs/GITHUB_WORKFLOW.md)를 따른다.
