# ?? Scene

씬 관리 시스템입니다.

[← 메인으로 돌아가기](./README.md)

---

## 개요

```
BaseSecne (모든 씬의 베이스)
├── LoadingScene
├── DevScene
└── GameScene (사용자 정의)
```

---

## BaseSecne

모든 씬들의 상위 클래스입니다.

> ?? `Assets/@Scripts/Scenes/BaseSecne.cs`

| 속성 | 타입 | 설명 |
|------|------|------|
| `SceneType` | `Define.EScene` | 현재 씬의 타입 |

### 사용 예시

```csharp
public class MyScene : BaseSecne
{
    protected override void Awake()
    {
        base.Awake();
        SceneType = Define.EScene.MyScene;
    }
}
```

---

## SceneManager

씬 전환을 관리하는 싱글톤 매니저입니다.

> ?? `Assets/@Scripts/Managers/SceneManager.cs`

### 속성

| 속성 | 타입 | 설명 |
|------|------|------|
| `CurrentScene` | `BaseSecne` | 현재 씬 인스턴스 반환 |
| `CurrentSceneType` | `Define.EScene` | 현재 씬 타입 반환 |

### 메서드

| 메서드 | 반환 | 설명 |
|--------|------|------|
| `LoadScene(EScene)` | `void` | 다른 씬 로드 |

### 사용 예시

```csharp
// 씬 전환
SceneManager.Instance.LoadScene(Define.EScene.DevScene);

// 현재 씬 정보 확인
var currentScene = SceneManager.Instance.CurrentScene;
var sceneType = SceneManager.Instance.CurrentSceneType;
```

---

## 새 씬 추가 방법

### 1. Define.cs에 씬 타입 추가

```csharp
public static class Define
{
    public enum EScene
    {
        Unknown,
        LoadingScene,
        DevScene,
        GameScene,    // 추가
    }
}
```

### 2. 씬 클래스 생성

```csharp
public class GameScene : BaseSecne
{
    protected override void Awake()
    {
        base.Awake();
        SceneType = Define.EScene.GameScene;

        // 초기화 로직
    }
}
```

### 3. Unity에서 씬 생성

1. `File > New Scene` 으로 새 씬 생성
2. 빈 GameObject에 씬 스크립트 추가
3. `File > Build Settings`에서 씬 등록
4. **씬 파일명 = enum 이름** (예: `GameScene.unity`)

---

## 씬 흐름 예시

```
LoadingScene
    ↓ ResourceManager.LoadAll()
    ↓ DataManager.LoadData()
    ↓ SceneManager.LoadScene(DevScene)
DevScene
    ↓ UIManager.ShowSceneUI<UI_DevScene>()
    ↓ (게임 플레이)
GameScene
    ...
```
