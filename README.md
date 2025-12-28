# My Unity Framework

Unity 프로젝트를 위한 경량 프레임워크입니다.  
Scene, Resource, Data를 관리하는 핵심 시스템을 제공합니다.

> **Unity Version**: 6000.3.2f1  
> **Target**: .NET Standard 2.1

---

## ?? 프로젝트 구조

```
Assets/
├── @Dev/                          # 개발/테스트용 씬
│   ├── LoadingScene.cs
│   └── DevScene.cs
├── @ExcelData/                    # Excel/CSV 원본 데이터
├── @Scripts/
│   ├── Data/                      # 데이터 클래스 정의
│   │   └── ItemData.cs
│   ├── Editor/                    # 에디터 도구
│   │   └── DataTransformer.cs
│   ├── Managers/                  # 싱글톤 매니저들
│   │   ├── Singleton.cs
│   │   ├── SceneManager.cs
│   │   ├── ResourceManager.cs
│   │   └── DataManager.cs
│   ├── Scenes/                    # 씬 베이스 클래스
│   │   └── BaseSecne.cs
│   └── Utils/                     # 유틸리티
│       ├── Define.cs
│       ├── Utils.cs
│       └── Extension.cs
└── Resources/
    └── Data/JsonData/             # 변환된 JSON 데이터
```

---

## ?? Scene

씬 관리 시스템입니다.

### BaseSecne
모든 씬들의 상위 클래스입니다.

| 속성 | 타입 | 설명 |
|------|------|------|
| `SceneType` | `Define.EScene` | 현재 씬의 타입 |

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

### SceneManager : Singleton\<SceneManager>
씬 전환을 관리하는 싱글톤 매니저입니다.

| 멤버 | 타입 | 설명 |
|------|------|------|
| `CurrentScene` | `BaseSecne` | 현재 씬 인스턴스 반환 |
| `CurrentSceneType` | `Define.EScene` | 현재 씬 타입 반환 |
| `LoadScene(EScene)` | `void` | 다른 씬 로드 |

```csharp
// 씬 전환
SceneManager.Instance.LoadScene(Define.EScene.DevScene);

// 현재 씬 정보
var currentScene = SceneManager.Instance.CurrentScene;
var sceneType = SceneManager.Instance.CurrentSceneType;
```

---

## ?? Resource

리소스 로딩 및 관리 시스템입니다.

### IResourceLoader (인터페이스)
리소스 로더의 기능을 정의합니다.

| 메서드 | 설명 |
|--------|------|
| `LoadAll(onProgress, onComplete)` | 모든 리소스를 메모리로 로드 |
| `Get<T>(key)` | 메모리에 로드된 리소스 참조 반환 |
| `Instantiate(key, parent)` | 프리팹을 씬에 인스턴스화 |
| `ReleaseAll()` | 모든 리소스를 메모리에서 해제 |

### ResourceManager : Singleton\<ResourceManager>
리소스 접근을 위한 싱글톤 매니저입니다.

- 내부적으로 `IResourceLoader` 구현체 사용
- **다른 프로젝트에서는 `ResourcesLoader`만 교체하면 됨** (예: Addressables)

| 메서드 | 설명 |
|--------|------|
| `LoadAll(onProgress, onComplete)` | 모든 리소스를 메모리로 로드 |
| `Get<T>(key)` | 메모리에 로드된 리소스 참조 반환 |
| `Instantiate(key, parent)` | 프리팹을 씬에 배치 |
| `ReleaseAll()` | 모든 리소스를 메모리에서 해제 |

### ResourcesLoader : IResourceLoader
`Resources` 폴더 기반의 실제 구현체입니다.

- `_resources` 딕셔너리에 로드된 리소스 캐싱
- 키 형식: `{리소스이름}_{타입이름}`

```csharp
// 리소스 로드 (보통 LoadingScene에서 호출)
ResourceManager.Instance.LoadAll(
    onProgress: (progress) => Debug.Log($"Loading: {progress * 100}%"),
    onComplete: () => Debug.Log("Complete!")
);

// 리소스 사용
GameObject prefab = ResourceManager.Instance.Get<GameObject>("Player");
TextAsset json = ResourceManager.Instance.Get<TextAsset>("ItemData");

// 프리팹 인스턴스화
GameObject player = ResourceManager.Instance.Instantiate("Player");

// 리소스 해제
ResourceManager.Instance.ReleaseAll();
```

---

## ?? Data

JSON 데이터 관리 시스템입니다.

### 데이터 흐름

```
Excel/CSV → DataTransformer → JSON → DataManager → Dictionary
```

### IValidate (인터페이스)
데이터 검증을 위한 인터페이스입니다.

| 메서드 | 설명 |
|--------|------|
| `Validate()` | 데이터 유효성 검증 (빌드 시 에러 체크) |

### IDataLoader<Key, Value> (인터페이스)
데이터 로더의 기능을 정의합니다. `IValidate`를 상속합니다.

| 메서드 | 설명 |
|--------|------|
| `MakeDict()` | 리스트 데이터를 Dictionary로 변환 |

### DataManager : Singleton\<DataManager>
게임 데이터를 관리하는 싱글톤 매니저입니다.

| 속성 | 타입 | 설명 |
|------|------|------|
| `ItemDict` | `Dictionary<int, ItemData>` | 아이템 데이터 |

| 메서드 | 설명 |
|--------|------|
| `LoadData()` | JSON 데이터 로드 및 검증 |

```csharp
// 데이터 로드 (LoadingScene에서 리소스 로드 후 호출)
DataManager.Instance.LoadData();

// 데이터 사용
foreach (var item in DataManager.Instance.ItemDict.Values)
{
    Debug.Log($"ID: {item.TemplateID}, Name: {item.NameTextID}");
}
```

### DataTransformer (에디터 도구)
CSV 파일을 JSON으로 변환하는 에디터 도구입니다.

| 기능 | 단축키 | 설명 |
|------|--------|------|
| `ParseExcel` | `Ctrl+Shift+K` | CSV → JSON 변환 |

### 새 데이터 타입 추가 방법

1. **데이터 클래스 정의** (`@Scripts/Data/`)
```csharp
[Serializable]
public class MonsterData
{
    public int TemplateID;
    public string Name;
    public int HP;
}

[Serializable]
public class MonsterDataLoader : IDataLoader<int, MonsterData>
{
    public List<MonsterData> items = new List<MonsterData>();

    public Dictionary<int, MonsterData> MakeDict()
    {
        Dictionary<int, MonsterData> dict = new Dictionary<int, MonsterData>();
        foreach (MonsterData item in items)
            dict.Add(item.TemplateID, item);
        return dict;
    }

    public bool Validate()
    {
        // 검증 로직 구현
        return true;
    }
}
```

2. **DataManager에 Dictionary 추가**
```csharp
public Dictionary<int, MonsterData> MonsterDict { get; private set; }

public void LoadData()
{
    ItemDict = LoadJson<ItemDataLoader, int, ItemData>("ItemData").MakeDict();
    MonsterDict = LoadJson<MonsterDataLoader, int, MonsterData>("MonsterData").MakeDict();
    Validate();
}
```

3. **DataTransformer에 파싱 추가**
```csharp
[MenuItem("Tools/ParseExcel %#K")]
public static void ParseExcelDataToJson()
{
    ParseExcelDataToJson<ItemDataLoader, ItemData>("Item");
    ParseExcelDataToJson<MonsterDataLoader, MonsterData>("Monster");
}
```

4. **CSV 파일 생성** (`@ExcelData/MonsterData.csv`)

5. **Unity 에디터에서 `Tools > ParseExcel` 실행** (단축키: `Ctrl+Shift+K`)

---

## ??? Utils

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

### Singleton\<T>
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

---

## ?? 사용 예시

### LoadingScene (초기화)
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

### GameScene (사용)
```csharp
public class GameScene : BaseSecne
{
    protected override void Awake()
    {
        base.Awake();
        SceneType = Define.EScene.GameScene;

        // 프리팹 생성
        ResourceManager.Instance.Instantiate("Player");

        // 데이터 사용
        var itemData = DataManager.Instance.ItemDict[1001];
    }
}
```

---

## ?? TODO

- [ ] UI Manager 추가
- [ ] Sound Manager 추가
- [ ] Object Pooling 시스템
- [ ] Addressables 기반 ResourceLoader 구현

---

## ?? License

MIT License
