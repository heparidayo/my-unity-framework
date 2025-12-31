# My Unity Framework

Unity 프로젝트를 위한 경량 프레임워크입니다.  
Scene, Resource, Data, UI를 관리하는 핵심 시스템을 제공합니다.

> **Unity Version**: 6000.3.2f1  
> **Target**: .NET Standard 2.1

---

## ?? 문서

| 문서 | 설명 |
|------|------|
| [Scene](./Scene.md) | 씬 관리 시스템 |
| [Resource](./Resource.md) | 리소스 로딩 및 관리 |
| [Data](./Data.md) | JSON 데이터 관리 |
| [UI](./UI.md) | UI 시스템 (Scene UI, Popup UI) |

---

## ?? 프로젝트 구조

```
Assets/
├── @Dev/                           # 개발/테스트용
│   ├── LoadingScene.cs
│   ├── DevScene.cs
│   ├── UI_DevScene.cs
│   ├── UI_InventoryPopup.cs
│   ├── UI_InventoryPopup_Item.cs
│   └── UI_DetailPopup.cs
├── @ExcelData/                     # Excel/CSV 원본 데이터
├── @Scripts/
│   ├── Data/                       # 데이터 클래스 정의
│   │   └── ItemData.cs
│   ├── Editor/                     # 에디터 도구
│   │   └── DataTransformer.cs
│   ├── Managers/                   # 싱글톤 매니저
│   │   ├── Singleton.cs
│   │   ├── SceneManager.cs
│   │   ├── ResourceManager.cs
│   │   ├── DataManager.cs
│   │   └── UIManager.cs
│   ├── Scenes/                     # 씬 베이스 클래스
│   │   └── BaseSecne.cs
│   ├── UI/                         # UI 시스템
│   │   ├── UI_Base.cs
│   │   ├── Scene/
│   │   │   └── UI_Scene.cs
│   │   └── Popup/
│   │       └── UI_Popup.cs
│   └── Utils/                      # 유틸리티
│       ├── Define.cs
│       ├── Utils.cs
│       └── Extension.cs
└── Resources/
    ├── Prefabs/                    # UI 프리팹
    └── Data/JsonData/              # 변환된 JSON 데이터
```

---

## ?? Quick Start

### 1. LoadingScene (초기화)

```csharp
public class LoadingScene : BaseSecne
{
    protected override void Awake()
    {
        base.Awake();
        SceneType = Define.EScene.LoadingScene;

        // 1. 리소스 로드
        ResourceManager.Instance.LoadAll(OnProgress, OnComplete);
    }

    void OnProgress(float value)
    {
        Debug.Log($"Loading: {value * 100}%");
    }

    void OnComplete()
    {
        // 2. 데이터 로드
        DataManager.Instance.LoadData();
        
        // 3. 다음 씬으로 이동
        SceneManager.Instance.LoadScene(Define.EScene.DevScene);
    }
}
```

### 2. GameScene (사용)

```csharp
public class GameScene : BaseSecne
{
    protected override void Awake()
    {
        base.Awake();
        SceneType = Define.EScene.GameScene;

        // 리소스 사용
        ResourceManager.Instance.Instantiate("Player");

        // Scene UI 표시
        UIManager.Instance.ShowSceneUI<UI_GameScene>();

        // Popup UI 표시
        UIManager.Instance.ShowPopupUI<UI_InventoryPopup>();

        // 데이터 사용
        var itemData = DataManager.Instance.ItemDict[1001];
    }
}
```

---

## ??? Utils

### Singleton\<T\>

MonoBehaviour 싱글톤 베이스 클래스입니다.

- 인스턴스가 없으면 자동 생성
- `DontDestroyOnLoad` 자동 적용
- GameObject 이름: `@{타입이름}`

```csharp
public class MyManager : Singleton<MyManager>
{
    // 자동으로 싱글톤이 됨
}

// 사용
MyManager.Instance.DoSomething();
```

### Utils

유틸리티 정적 메서드 모음입니다.

| 메서드 | 설명 |
|--------|------|
| `GetOrAddComponent<T>(go)` | 컴포넌트 Get 또는 Add |
| `FindChildGameObject(go, name, recursive)` | 자식 GameObject 검색 |
| `FindChildComponent<T>(go, name, recursive)` | 자식 컴포넌트 검색 |

### Extension

GameObject/Transform 확장 메서드입니다.

| 메서드 | 설명 |
|--------|------|
| `go.GetOrAddComponent<T>()` | 컴포넌트 Get 또는 Add |
| `go.DestroyChildren()` | 모든 자식 오브젝트 삭제 |
| `transform.DestroyChildren()` | 모든 자식 오브젝트 삭제 |

### Define

enum 정의 전용 클래스입니다.

```csharp
public static class Define
{
    public enum EScene
    {
        Unknown,
        LoadingScene,
        DevScene,
    }
}
```

---

## ?? Progress

- [x] Scene Manager
- [x] Resource Manager
- [x] Data Manager
- [x] UI Manager
  - [x] Scene UI
  - [x] Popup UI (Stack 기반)
  - [x] Sub Item UI
- [ ] Sound Manager
- [ ] Object Pooling 시스템
- [ ] Addressables 기반 ResourceLoader

---

## ?? License

MIT License
