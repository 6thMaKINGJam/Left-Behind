# 쯔꾸르 스타일 2D 필드 시스템

## 개요
이 프로젝트는 Unity에서 쯔꾸르(RPG Maker) 스타일의 2D 필드를 구현합니다.

## 주요 기능

### 1. 플레이어 컨트롤러 (PlayerController.cs)
- WASD 키로 부드러운 이동
- 가속/감속 처리로 자연스러운 움직임
- 상호작용 가능한 오브젝트 자동 감지
- E 또는 Space 키로 상호작용

### 2. 상호작용 시스템
- **Interactable.cs**: 모든 상호작용 가능한 오브젝트의 기본 클래스
- **NPC.cs**: 대화 시스템이 있는 NPC
- **InteractableObject.cs**: 일반 상호작용 오브젝트
- **Chest.cs**: 상자 예제 (아이템 획득)

## 사용 방법

### 플레이어 설정
1. 빈 GameObject 생성
2. `PlayerController` 스크립트 추가
3. Rigidbody2D 컴포넌트 추가 (자동 추가됨)
4. Collider2D 추가 (선택사항, 충돌 감지용)
5. SpriteRenderer 추가하여 플레이어 스프라이트 설정
6. Animator 추가 (선택사항, 애니메이션용)

### NPC 설정
1. GameObject 생성
2. `NPC` 스크립트 추가
3. SpriteRenderer 추가하여 NPC 스프라이트 설정
4. Collider2D 추가 (Trigger로 설정)
5. Inspector에서 대화 내용 설정
6. Layer를 "Interactable"로 설정 (또는 원하는 Layer)

### 상호작용 오브젝트 설정
1. GameObject 생성
2. `InteractableObject` 또는 `Chest` 스크립트 추가
3. SpriteRenderer 추가
4. Collider2D 추가 (Trigger로 설정)
5. Layer를 "Interactable"로 설정

### Layer 설정
1. Edit > Project Settings > Tags and Layers
2. "Interactable" Layer 생성
3. PlayerController의 Interactable Layer에 "Interactable" 할당

## 커스터마이징

### 이동 속도 조절
PlayerController의 `moveSpeed` 값을 조절하세요.

### 상호작용 범위 조절
PlayerController의 `interactionRange` 값을 조절하세요.

### 새로운 상호작용 오브젝트 만들기
`InteractableObject`를 상속받아 `OnInteract()` 메서드를 오버라이드하세요.

```csharp
public class MyCustomObject : InteractableObject
{
    protected override void OnInteract()
    {
        // 커스텀 동작 구현
    }
}
```

## 향후 개선 사항
- 대화 UI 시스템
- 인벤토리 시스템
- 퀘스트 시스템
- 타일 기반 맵 에디터

