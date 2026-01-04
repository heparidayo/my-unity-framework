# Data

JSON 데이터 및 ScriptableObject Config 관리 시스템입니다.

[메인으로 돌아가기](./README.md)

---

## 개요

### 데이터 타입

| 타입 | 용도 | 예시 |
|------|------|------|
| JSON Data | 대량의 게임 데이터 | 아이템, 몬스터, 텍스트 |
| ScriptableObject Config | 게임 설정값 | 초기 골드, 폰트 설정 |

### 데이터 흐름

```
JSON Data:
Excel/CSV -> DataTransformer -> JSON -> DataManager -> Dictionary

Config:
Unity Inspector -> ScriptableObject -> DataManager
```

---

## DataManager

게임 데이터를 관리하는 싱글톤 매니저입니다.

> `Assets/@Scripts/Managers/DataManager.cs`

### 속성

| 속성 | 타입 | 설명 |
|------|------|------|
| `GameConfig` | `GameConfig` | 게임 설정 |
| `LocalizationConfig` | `LocalizationConfig` | 다국어 설정 |
| `ItemDict` | `Dictionary<int, ItemData>` | 아이템 데이터 |
| `TextDict` | `Dictionary<string, TextData>` | 텍스트 데이터 |

### 메서드

| 메서드 | 설명 |
|--------|------|
| `LoadData()` | 모든 데이터 로드 및 검증 |

### 사용 예시

```csharp
// 데이터 로드 (LoadingScene에서)
DataManager.Instance.LoadData();

// JSON 데이터 사용
var item = DataManager.Instance.ItemDict[1001];
var text = DataManager.Instance.TextDict["HELLO"];

// Config 사용
int initialGold = DataManager.Instance.GameConfig.InitialGold;
```

---

## ScriptableObject Config

### GameConfig

게임 초기값을 설정하는 ScriptableObject입니다.

> `Assets/@Scripts/Config/GameConfig.cs`

```csharp
[CreateAssetMenu(fileName = "GameConfig", menuName = "Config/GameConfig")]
public class GameConfig : ScriptableObject
{
    [Header("Game Settings")]
    
    [Min(500)]
    [SerializeField]
    private int initialGold = 1000;

    [Range(1, 20)]
    [SerializeField]
    private int initialLevel = 1;

    public int InitialGold => initialGold;
    public int InitialLevel => initialLevel;
}
```

#### 생성 방법

1. Project 창에서 우클릭
2. `Create > Config > GameConfig`
3. Inspector에서 값 설정

### LocalizationConfig

언어별 폰트를 설정하는 ScriptableObject입니다.

> `Assets/@Scripts/Config/LocalizationConfig.cs`

```csharp
[CreateAssetMenu(fileName = "LocalizationConfig", menuName = "Config/LocalizationConfig")]
public class LocalizationConfig : ScriptableObject
{
    [SerializeField]
    private List<FontAssetData> _fontAssets;

    public TMP_FontAsset GetFontAsset(ELanguage language) { ... }
}
```

---

## JSON Data

### 인터페이스

#### IValidate

```csharp
public interface IValidate
{
    bool Validate();
}
```

#### IDataLoader<Key, Value>

```csharp
public interface IDataLoader<Key, Value> : IValidate
{
    Dictionary<Key, Value> MakeDict();
}
```

### DataTransformer

CSV 파일을 JSON으로 변환하는 에디터 도구입니다.

> `Assets/@Scripts/Editor/DataTransformer.cs`

| 기능 | 단축키 | 메뉴 |
|------|--------|------|
| CSV -> JSON 변환 | `Ctrl+Shift+K` | `Tools > ParseExcel` |

---

## 새 JSON 데이터 추가

### 1. 데이터 클래스 정의

> `Assets/@Scripts/Data/MonsterData.cs`

```csharp
[Serializable]
public class MonsterData
{
    public int TemplateID;
    public string Name;
    public int HP;
    public int Attack;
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
        return true;
    }
}
```

### 2. DataManager에 Dictionary 추가

```csharp
public Dictionary<int, MonsterData> MonsterDict { get; private set; }

public void LoadData()
{
    // Config
    GameConfig = LoadScriptableObject<GameConfig>("GameConfig");
    LocalizationConfig = LoadScriptableObject<LocalizationConfig>("LocalizationConfig");

    // JSON
    TextDict = LoadJson<TextDataLoader, string, TextData>("TextData").MakeDict();
    ItemDict = LoadJson<ItemDataLoader, int, ItemData>("ItemData").MakeDict();
    MonsterDict = LoadJson<MonsterDataLoader, int, MonsterData>("MonsterData").MakeDict();

    Validate();
}
```

### 3. CSV 파일 생성

> `Assets/@ExcelData/MonsterData.csv`

```csv
TemplateID,Name,HP,Attack
1001,슬라임,100,10
1002,고블린,200,25
```

### 4. 변환 실행

`Tools > ParseExcel` (Ctrl+Shift+K)

---

## 파일 구조

```
Assets/
├── @ExcelData/
│   ├── ItemData.csv
│   └── TextData.csv
├── @Scripts/
│   ├── Config/
│   │   ├── GameConfig.cs
│   │   └── LocalizationConfig.cs
│   └── Data/
│       ├── ItemData.cs
│       └── TextData.cs
└── Resources/
    ├── Config/
    │   ├── GameConfig.asset
    │   └── LocalizationConfig.asset
    └── Data/JsonData/
        ├── ItemData.json
        └── TextData.json
