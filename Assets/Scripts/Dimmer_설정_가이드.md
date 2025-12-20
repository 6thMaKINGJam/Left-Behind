# Dimmer 설정 가이드

NPC와 대화할 때 화면 전체를 어둡게 하는 Dimmer 오버레이 설정 방법입니다.

## Unity에서 Dimmer 생성하기

### 1. DimmerPanel 오브젝트 생성

1. **Canvas 선택** (DialogueCanvas 등)
2. Canvas 우클릭 → **UI > Panel**
3. 이름을 **"DimmerPanel"**로 변경

### 2. DimmerPanel 설정

1. **DimmerPanel 오브젝트 선택**
2. **Rect Transform 설정**:
   - **Anchor**: Stretch-Stretch (양쪽 끝에 고정)
   - **Left**: 0
   - **Right**: 0
   - **Top**: 0
   - **Bottom**: 0
   - 이렇게 설정하면 전체 화면을 덮습니다

3. **Image 컴포넌트 설정**:
   - **Color**: 검은색 (R:0, G:0, B:0)
   - **Alpha**: 128-200 (0.5~0.78 정도의 투명도, 원하는 어두움 정도로 조절)
   - **Source Image**: None (비어있어야 함)

4. **Canvas Sort Order 확인**:
   - DimmerPanel이 DialoguePanel보다 **앞에** 있어야 함
   - Hierarchy에서 DimmerPanel을 DialoguePanel **위**에 배치
   - 또는 Canvas의 **Sort Order** 조정

### 3. DialogueUI에 Dimmer 연결

1. **DialoguePanel 오브젝트 선택**
2. Inspector에서 **DialogueUI** 컴포넌트 확인
3. **Dimmer Panel** 필드에 **DimmerPanel** 오브젝트 드래그 앤 드롭
4. **Use Dimmer** 체크박스가 체크되어 있는지 확인 (기본값: true)

### 4. Canvas 계층 구조

```
Canvas
├── DimmerPanel (가장 앞, 전체 화면 덮기)
└── DialoguePanel
    ├── NameText
    ├── DialogueText
    ├── PortraitImage
    └── ContinueIndicator
```

**중요**: DimmerPanel은 DialoguePanel보다 Hierarchy에서 **위**에 있어야 합니다.  
이렇게 하면 DimmerPanel이 DialoguePanel 뒤에 표시되어 배경만 어둡게 됩니다.

## 작동 방식

1. **NPC와 대화 시작**
   - `ShowDialogue()` 호출
   - DimmerPanel이 활성화되어 화면 전체가 어두워짐

2. **대화 중**
   - DimmerPanel은 활성화 상태 유지
   - DialoguePanel은 DimmerPanel 위에 표시됨

3. **대화 종료**
   - `HideDialogue()` 호출
   - DimmerPanel이 비활성화되어 원래 밝기로 복귀

## 설정 옵션

### DialogueUI 컴포넌트 설정

- **Dimmer Panel**: DimmerPanel 오브젝트 할당
- **Use Dimmer**: Dimmer 사용 여부 (체크 해제 시 Dimmer 비활성화)

### DimmerPanel Image 컴포넌트 설정

- **Color Alpha 값**:
  - 128 (0.5): 약간 어두움
  - 153 (0.6): 적당한 어두움 (권장)
  - 179 (0.7): 많이 어두움
  - 204 (0.8): 매우 어두움

## 문제 해결

### Dimmer가 보이지 않음
- ✅ DimmerPanel의 Rect Transform이 전체 화면을 덮는지 확인
- ✅ Image 컴포넌트의 Color Alpha 값이 0이 아닌지 확인
- ✅ DimmerPanel 오브젝트가 활성화되어 있는지 확인

### Dimmer가 DialoguePanel을 가림
- ✅ Hierarchy에서 DimmerPanel을 DialoguePanel **아래**에 배치
- ✅ Canvas Sort Order 확인

### Dimmer가 너무 어둡거나 밝음
- ✅ Image 컴포넌트의 Color Alpha 값을 조절

## 추가 팁

### 페이드 인/아웃 효과 (선택사항)

원한다면 DimmerPanel에 페이드 효과를 추가할 수 있습니다:

```csharp
// DialogueUI.cs에 추가 가능
private IEnumerator FadeInDimmer(float duration)
{
    Image dimmerImage = dimmerPanel.GetComponent<Image>();
    Color color = dimmerImage.color;
    
    for (float t = 0; t < duration; t += Time.deltaTime)
    {
        color.a = Mathf.Lerp(0, 0.7f, t / duration);
        dimmerImage.color = color;
        yield return null;
    }
}
```

현재는 즉시 표시/숨김만 구현되어 있습니다.

