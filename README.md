# Arrow Survival

사방에서 날아오는 화살을 피해 오래 버티는 2D 생존 게임입니다.
강남대학교 게임프로그래밍 기말 프로젝트 (개인, 20조 박기범)

## 실행 방법
- 제출한 빌드의 `ArrowSurvival.app`을 실행합니다. (macOS)
- "열지 않음" 경고가 뜨면 [완료]를 누른 뒤, 시스템 설정 → 개인정보 보호 및 보안에서 [그래도 열기]를 누르고 다시 실행합니다. (Apple 개발자 서명이 없는 앱이라 뜨는 기본 경고입니다)
- 소스로 열 때: Unity 6.3 LTS (6000.3.5f2)에서 `Assets/Scenes/Main` 씬을 열고 Play 합니다.

## 조작
| 키 | 동작 |
|---|---|
| 방향키 / WASD | 이동 |
| Space | 시작 화면에서 게임 시작 |
| 이동 중 Space | 대시 (0.2초 무적, 쿨타임 1.5초, 왼쪽 위에 DASH 상태 표시) |
| Esc | 일시정지 / 다시 하기 |
| R | 게임오버 후 재시작 |

## 규칙
- 버틴 시간이 점수입니다. 화살에 맞으면 게임오버입니다.
- 시간이 지날수록 화살이 더 자주, 더 빠르게 날아옵니다. (60초에 최대)
- 최고 기록은 저장되어 다음 실행에도 남습니다.
- 시작 화면에 조작법이 나오고, Esc 일시정지 화면에서도 다시 볼 수 있습니다.

## 구조
| 파일 | 역할 |
|---|---|
| `Assets/Scenes/Main.unity` | 게임 씬 (하나) |
| `Assets/Scripts/GameController.cs` | 상태 전환(Ready → Playing ⇄ Paused → GameOver), 시간, 최고 기록, UI 글자 |
| `Assets/Scripts/PlayerMove.cs` | 이동, 화면 밖 제한, 무적 대시와 쿨타임 |
| `Assets/Scripts/PlayerHit.cs` | 화살과 충돌하면 게임오버 (대시 중엔 무시) |
| `Assets/Scripts/ArrowSpawner.cs` | 화면 가장자리에서 플레이어를 조준해 화살 생성, 난이도 상승 |
| `Assets/Scripts/Arrow.cs` | 화살 이동, 화면 밖으로 나가면 삭제 |
| `Assets/Prefabs/Arrow.prefab` | 화살 프리팹 |
| `Assets/Art/` | 캐릭터, 화살, 배경 그림 |

## 사용한 외부 자료
- 그림: `Assets/Art/`의 player, arrow, background는 ChatGPT(OpenAI) 이미지 생성으로 만든 뒤 배경 제거와 크기 조절을 거침
- 소리: 없음
- 폰트: Unity TextMesh Pro 기본 폰트(LiberationSans)
