# My Unity Framework

Unity ������Ʈ�� ���� �淮 �����ӿ�ũ�Դϴ�.  
Scene, Resource, Data, UI, Event, Object, Pool, Sound, Localization, Save�� �����ϴ� �ٽ� �ý����� �����մϴ�.

> **Unity Version**: 6000.3.2f1  
> **Target**: .NET Standard 2.1

---

## ����

### Core Systems
| ���� | ���� |
|------|------|
| [Scene](./Scene.md) | �� ���� �ý��� |
| [Resource](./Resource.md) | ���ҽ� �ε� �� ���� |
| [Data](./Data.md) | JSON ������ �� Config ���� |
| [UI](./UI.md) | UI �ý��� (Scene UI, Popup UI) |

### Game Systems
| ���� | ���� |
|------|------|
| [Event](./Event.md) | �̺�Ʈ �ý��� (Observer ����) |
| [Object](./Object.md) | ���� ������Ʈ ����/���� (Factory ����) |
| [Pool](./Pool.md) | ������Ʈ Ǯ�� �ý��� |
| [Sound](./Sound.md) | 2D/3D ���� ���� |
| [Localization](./Localization.md) | �ٱ��� ���� �ý��� |
| [Save](./Save.md) | ���� ������ ����/�ε� |

---

## ������Ʈ ����

```
Assets/
������ @Dev/                           # ����/�׽�Ʈ��
������ @ExcelData/                     # Excel/CSV ���� ������
������ @Scripts/
��   ������ Config/                     # ScriptableObject ����
��   ��   ������ GameConfig.cs
��   ��   ������ LocalizationConfig.cs
��   ������ Controllers/                # ���� ������Ʈ ��Ʈ�ѷ�
��   ��   ������ ObjectBase.cs
��   ��   ������ Creature/
��   ��       ������ Creature.cs
��   ��       ������ Player.cs
��   ��       ������ Monster.cs
��   ��       ������ Npc.cs
��   ������ Data/                       # ������ Ŭ���� ����
��   ��   ������ ItemData.cs
��   ��   ������ TextData.cs
��   ������ Editor/                     # ������ ����
��   ��   ������ DataTransformer.cs
��   ��   ������ SaveManagerEditor.cs
��   ������ Managers/                   # �̱��� �Ŵ���
��   ��   ������ Singleton.cs
��   ��   ������ SceneManager.cs
��   ��   ������ ResourceManager.cs
��   ��   ������ DataManager.cs
��   ��   ������ UIManager.cs
��   ��   ������ EventManager.cs
��   ��   ������ ObjectManager.cs
��   ��   ������ PoolManager.cs
��   ��   ������ GameManager.cs
��   ��   ������ SoundManager.cs
��   ��   ������ LocalizationManager.cs
��   ��   ������ SaveManager.cs
��   ������ Scenes/                     # �� ���̽� Ŭ����
��   ��   ������ BaseSecne.cs
��   ������ UI/                         # UI �ý���
��   ��   ������ UI_Base.cs
��   ��   ������ Scene/
��   ��   ������ Popup/
��   ������ Utils/                      # ��ƿ��Ƽ
��       ������ Define.cs
��       ������ Utils.cs
��       ������ Extension.cs
������ Resources/
    ������ Prefabs/
    ������ Sounds/
    ������ Config/
    ������ Data/JsonData/
```

---

## Quick Start

### 1. LoadingScene (�ʱ�ȭ)

```csharp
public class LoadingScene : BaseSecne
{
    protected override void Awake()
    {
        base.Awake();
        SceneType = Define.EScene.LoadingScene;

        // 1. ���ҽ� �ε�
        ResourceManager.Instance.LoadAll(OnProgress, OnComplete);
    }

    void OnComplete()
    {
        // 2. ������ �ε�
        DataManager.Instance.LoadData();

        // 3. ���̺� �ε�
        SaveManager.Instance.Load();
        SaveManager.Instance.StartAutoSave();
        
        // 4. ���� ������ �̵�
        SceneManager.Instance.LoadScene(Define.EScene.DevScene);
    }
}
```

### 2. GameScene (���)

```csharp
public class GameScene : BaseSecne
{
    protected override void Awake()
    {
        base.Awake();
        SceneType = Define.EScene.GameScene;

        // ������Ʈ ���� (Ǯ�� ���)
        PoolManager.Instance.Reserve("Monster", 10);
        ObjectManager.Instance.SpawnMonster("Monster", pooling: true);

        // UI ǥ��
        UIManager.Instance.ShowSceneUI<UI_GameScene>();

        // ���� ���
        SoundManager.Instance.Play2D(Define.ESound.Bgm, "BgmMain");

        // �̺�Ʈ ����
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

### Singleton\<T\>

MonoBehaviour �̱��� ���̽� Ŭ�����Դϴ�.

- �ν��Ͻ��� ������ �ڵ� ����
- `DontDestroyOnLoad` �ڵ� ����
- GameObject �̸�: `@{Ÿ���̸�}`

```csharp
public class MyManager : Singleton<MyManager>
{
    // �ڵ����� �̱����� ��
}
```

### Utils

| �޼��� | ���� |
|--------|------|
| `GetOrAddComponent<T>(go)` | ������Ʈ Get �Ǵ� Add |
| `FindChildGameObject(go, name, recursive)` | �ڽ� GameObject �˻� |
| `FindChildComponent<T>(go, name, recursive)` | �ڽ� ������Ʈ �˻� |
| `GetRootTransform(ref root, name, parent)` | ��Ʈ Transform ��������/���� |

### Extension

| �޼��� | ���� |
|--------|------|
| `go.GetOrAddComponent<T>()` | ������Ʈ Get �Ǵ� Add |
| `go.DestroyChildren()` | ��� �ڽ� ������Ʈ ���� |
| `transform.DestroyChildren()` | ��� �ڽ� ������Ʈ ���� |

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
- [x] Event Manager (Observer ����)
- [x] Object Manager (Factory ����)
- [x] Pool Manager (ObjectPool Ȱ��)
- [x] Game Manager (���� ���� ����)
- [x] Sound Manager (2D/3D ����)
- [x] Localization Manager (�ٱ��� + ��Ʈ)
- [x] Save Manager (JSON ����ȭ + �ڵ�����)
- [ ] Ads Manager

---

## License

MIT License
