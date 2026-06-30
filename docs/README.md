# My Unity Framework

Unity 프로젝트를 위한 경량 프레임워크입니다.  
Scene, Resource, Data, UI, Event, Object, Pool, Sound, Localization, Save, Camera, Presentation을 관리하는 핵심 시스템을 제공합니다.

> **Unity Version**: 6000.3.2f1  
> **Target**: .NET Standard 2.1

---

## 문서

### Core Systems
| 문서 | 설명 |
|------|------|
| [Scene](./Scene.md) | 씬 관리 시스템 |
| [Resource](./Resource.md) | 리소스 로딩 및 관리 |
| [Data](./Data.md) | JSON 데이터 및 Config 관리 |
| [UI](./UI.md) | UI 시스템 (Scene UI, Popup UI) |

### Game Systems
| 문서 | 설명 |
|------|------|
| [Event](./Event.md) | 이벤트 시스템 (Observer 패턴) |
| [Object](./Object.md) | 게임 오브젝트 생성/관리 (Factory 패턴) |
| [Pool](./Pool.md) | 오브젝트 풀링 시스템 |
| [Sound](./Sound.md) | 2D/3D 사운드 관리 |
| [Localization](./Localization.md) | 다국어 지원 시스템 |
| [Save](./Save.md) | 게임 데이터 저장/로드 |
| [Camera](./Camera.md) | 3인칭 카메라 및 타깃 추적 |
| [Presentation](./Presentation.md) | 저폴리 시각 스타일 기본값 |

### AI Agent
| 문서 | 설명 |
|------|------|
| [AI-Agent-Guide](./AI-Agent-Guide.md) | Claude Code 같은 에이전트용 작업 지침 |
| [StarterGuide](./StarterGuide.md) | 프레임워크 시작/프롬프트 사용 가이드 |

---

## 프로젝트 구조

```
Assets/
+-- @Dev/                           # 개발/테스트용
+-- @ExcelData/                     # Excel/CSV 원본 데이터
+-- @Scripts/
|   +-- Config/                     # ScriptableObject 설정
|   |   +-- GameConfig.cs
|   |   +-- LocalizationConfig.cs
|   |   +-- PresentationConfig.cs
|   +-- Camera/                     # 카메라 컨트롤러
|   |   +-- ThirdPersonCameraController.cs
|   +-- Controllers/                # 게임 오브젝트 컨트롤러
|   |   +-- ObjectBase.cs
|   |   +-- Creature/
|   |       +-- Creature.cs
|   |       +-- Player.cs
|   |       +-- Monster.cs
|   |       +-- Npc.cs
|   +-- Data/                       # 데이터 클래스 정의
|   |   +-- ItemData.cs
|   |   +-- TextData.cs
|   +-- Editor/                     # 에디터 도구
|   |   +-- DataTransformer.cs
|   |   +-- SaveManagerEditor.cs
|   +-- Managers/                   # 싱글톤 매니저
|   |   +-- Singleton.cs
|   |   +-- SceneManager.cs
|   |   +-- ResourceManager.cs
|   |   +-- DataManager.cs
|   |   +-- CameraManager.cs
|   |   +-- PresentationManager.cs
|   |   +-- UIManager.cs
|   |   +-- EventManager.cs
|   |   +-- ObjectManager.cs
|   |   +-- PoolManager.cs
|   |   +-- GameManager.cs
|   |   +-- SoundManager.cs
|   |   +-- LocalizationManager.cs
|   |   +-- SaveManager.cs
|   +-- Scenes/                     # 씬 베이스 클래스
|   |   +-- BaseSecne.cs
|   +-- UI/                         # UI 시스템
|   |   +-- UI_Base.cs
|   |   +-- Scene/
|   |   +-- Popup/
|   +-- Utils/                      # 유틸리티
|       +-- Define.cs
|       +-- Utils.cs
|       +-- Extension.cs
+-- Resources/
    +-- Prefabs/
    +-- Sounds/
    +-- Config/
    +-- Data/JsonData/
```

---

## Quick Start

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

    void OnComplete()
    {
        // 2. 데이터 로드
        DataManager.Instance.LoadData();

        // 3. 세이브 로드
        SaveManager.Instance.Load();
        SaveManager.Instance.StartAutoSave();
        
        // 4. 다음 씬으로 이동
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

        // 오브젝트 스폰 (풀링 사용)
        PoolManager.Instance.Reserve("Monster", 10);
        ObjectManager.Instance.SpawnMonster("Monster", pooling: true);

        // UI 표시
        UIManager.Instance.ShowSceneUI<UI_GameScene>();

        // 사운드 재생
        SoundManager.Instance.Play2D(Define.ESound.Bgm, "BgmMain");

        // 이벤트 구독
        EventManager.Instance.AddEvent(Define.EEventType.GoldChanged, OnGoldChanged);
    }

    void OnGoldChanged()
    {
        Debug.Log($"Gold: {GameManager.Instance.Gold}");
    }
}
```

---

## Utils

### Singleton of T

MonoBehaviour 싱글톤 베이스 클래스입니다.

- 인스턴스가 없으면 자동 생성
- DontDestroyOnLoad 자동 적용
- GameObject 이름: @타입이름

```csharp
public class MyManager : Singleton<MyManager>
{
    // 자동으로 싱글톤이 됨
}
```

### Utils

| 메서드 | 설명 |
|--------|------|
| GetOrAddComponent | 컴포넌트 Get 또는 Add |
| FindChildGameObject | 자식 GameObject 검색 |
| FindChildComponent | 자식 컴포넌트 검색 |
| GetRootTransform | 루트 Transform 가져오기/생성 |

### Extension

| 메서드 | 설명 |
|--------|------|
| go.GetOrAddComponent | 컴포넌트 Get 또는 Add |
| go.DestroyChildren | 모든 자식 오브젝트 삭제 |
| transform.DestroyChildren | 모든 자식 오브젝트 삭제 |

### Define

```csharp
public static class Define
{
    public enum EScene { Unknown, LoadingScene, DevScene }
    public enum EEventType { None, GoldChanged, LanguageChanged }
    public enum ESound { Bgm, Effect, MaxCount }
    public enum ELanguage { KOR, ENG, JPN }
}
```

---

## Progress

- [x] Scene Manager
- [x] Resource Manager
- [x] Data Manager (JSON + ScriptableObject Config)
- [x] UI Manager (Scene UI, Popup UI, Sub Item UI)
- [x] Event Manager (Observer 패턴)
- [x] Object Manager (Factory 패턴)
- [x] Pool Manager (ObjectPool 활용)
- [x] Game Manager (게임 상태 관리)
- [x] Sound Manager (2D/3D 사운드)
- [x] Localization Manager (다국어 + 폰트)
- [x] Save Manager (JSON 직렬화 + 자동저장)
- [x] Camera Manager (3인칭 카메라)
- [x] Presentation Manager (시각 통일 기본값)
- [ ] Ads Manager

---

## License

MIT License
