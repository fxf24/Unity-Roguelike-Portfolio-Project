# Roguelike Portfolio Project

## 프로젝트 소개
Unity와 C#을 활용한 로그라이크 스타일의 2D 게임입니다.  
단계가 올라갈수록 맵이 확장되고, 다양한 적과 아이템, 벽 오브젝트가 등장합니다.  
Cinemachine을 이용해 카메라가 주인공을 따라다니며, 플레이어의 행동에 따라 맵이 동적으로 변화합니다.

## 주요 기능
- 동적 맵 생성: 단계별로 맵 크기가 확장
- 적/아이템/벽 배치: 랜덤 배치 및 상호작용
- 벽 파괴 시스템: 플레이어가 벽을 공격해 파괴 가능 (`WallObject.cs`)
- 카메라 따라가기: Cinemachine으로 플레이어 추적
- 적 AI 및 아이템 획득

## 기술 스택
- Unity 2022+
- C#
- Cinemachine
- Tilemap

## 코드 구조
- `BoardManager.cs`: 맵 생성 및 오브젝트 배치 관리
- `WallObject.cs`: 벽 오브젝트, 파괴 및 타일 변경 로직
- `PlayerController.cs`: 플레이어 이동 및 상호작용
- `EnemyObject.cs`: 적 행동 및 AI

## 플레이 영상/스크린샷
(여기에 플레이 영상이나 스크린샷 첨부)

## 실행 방법
1. Unity로 프로젝트 열기
2. `Scenes/Main.unity` 실행
3. 플레이 버튼 클릭

## 개선 및 확장 아이디어
- 다양한 적 패턴 추가
- 턴 시스템 추가
- 아이템 종류 및 효과 확장
- 스킬/특수 능력 시스템
- UI/UX 개선

## 깃허브 및 배포 링크
- [GitHub 저장소](https://github.com/)
---

문의 및 피드백은 언제든 환영합니다!