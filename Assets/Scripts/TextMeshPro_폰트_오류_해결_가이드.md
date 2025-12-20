# TextMeshPro 분홍색 텍스트 오류 해결 가이드

## 문제 증상
- 모든 텍스트가 분홍색으로 표시됨
- 글자가 깨져서 보임
- TextMeshPro 폰트가 제대로 로드되지 않음

## 원인
TextMeshPro의 기본 폰트 에셋이 임포트되지 않았거나 참조가 깨진 상태입니다.

## 해결 방법

### 방법 1: TextMeshPro 기본 폰트 다시 임포트 (권장)

1. **Unity 에디터에서:**
   - Hierarchy 창에서 아무 곳이나 우클릭
   - **UI > Text - TextMeshPro** 선택
   - 처음 사용 시 나타나는 "TMP Importer" 창에서 **Import TMP Essentials** 버튼 클릭
   - 완료되면 **Import TMP Examples & Extras** (선택사항)도 클릭

2. **또는 메뉴에서:**
   - **Window > TextMeshPro > Import TMP Essential Resources** 선택
   - 임포트 완료 대기

3. **기존 TextMeshPro 텍스트 컴포넌트 수정:**
   - Scene에서 TextMeshProUGUI 컴포넌트가 있는 모든 오브젝트 선택
   - Inspector에서 **Font Asset** 필드 확인
   - 폰트가 "None (Missing)"으로 표시되면:
     - 드롭다운을 클릭
     - **LiberationSans SDF** 또는 **ThinDungGeunMo SDF** 선택
   - **Material** 필드도 확인 (폰트와 함께 자동으로 설정됨)

### 방법 2: 폰트 에셋 수동 설정

1. **Project 창에서:**
   - `Assets/TextMesh Pro.backup/Resources/Fonts & Materials/` 폴더로 이동
   - **LiberationSans SDF** 폴트 에셋 찾기

2. **Scene의 TextMeshPro 컴포넌트:**
   - 각 TextMeshProUGUI 컴포넌트 선택
   - Inspector에서 **Font Asset** 필드를 **LiberationSans SDF**로 드래그 앤 드롭

3. **또는 프로젝트의 폰트 사용:**
   - `Assets/Fonts/ThinDungGeunMo SDF.asset` 사용
   - TextMeshProUGUI의 **Font Asset**에 할당

### 방법 3: Prefab 수정

1. **Prefab 파일 수정:**
   - `Assets/Prefabs/MiniGameCanvas.prefab` 열기
   - TextMeshProUGUI 컴포넌트 선택
   - Font Asset을 올바른 폰트로 설정

2. **Scene에서 Prefab 인스턴스 업데이트:**
   - Prefab 오버라이드 적용 또는 Prefab 다시 연결

## 확인 사항

### TextMeshPro 리소스가 제대로 임포트되었는지 확인:
- `Assets/TextMesh Pro/Resources/` 폴더가 존재하는지 확인
- `Assets/TextMesh Pro/Resources/Fonts & Materials/` 폴더에 폰트 에셋이 있는지 확인

### Scene의 모든 TextMeshPro 컴포넌트 확인:
1. Scene 뷰에서 모든 TextMeshPro 텍스트 선택
2. Inspector에서 Font Asset이 "None (Missing)"이 아닌지 확인
3. Material도 함께 설정되어 있는지 확인

## 빠른 수정 스크립트 (선택사항)

Unity 에디터에서 실행할 수 있는 스크립트를 만들어서 자동으로 폰트를 설정할 수도 있습니다.

## 추가 문제 해결

### 여전히 분홍색으로 표시되는 경우:
1. **Material 확인:**
   - TextMeshProUGUI의 Material 필드가 비어있지 않은지 확인
   - 폰트 에셋과 함께 Material도 자동으로 설정되어야 함

2. **Shader 확인:**
   - Material의 Shader가 TextMeshPro/Distance Field인지 확인

3. **폰트 에셋 재생성:**
   - Window > TextMeshPro > Font Asset Creator
   - 원하는 폰트로 새 Font Asset 생성
   - 생성된 Font Asset을 TextMeshPro 컴포넌트에 할당

## 완료 후 확인

1. Play 모드 실행
2. 모든 텍스트가 정상적으로 표시되는지 확인
3. 분홍색이 사라지고 글자가 정상적으로 보이는지 확인

