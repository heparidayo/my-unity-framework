# Save

JSON 기반 게임 데이터 저장/로드 시스템입니다.

[메인으로 돌아가기](./README.md)

---

## 개요

### 구성 요소

```
GameManager (게임 상태 관리)
└── GameData (직렬화 대상)
    ├── Gold
    ├── Level
    └── ...

SaveManager (저장/로드 담당)
├── Save() -> JSON 파일 저장
├── Load() -> JSON 파일 로드
└── AutoSave (코루틴)
```

### 저장 경로

```
// Application.persistentDataPath
Windows: C:/Users/{username}/AppData/LocalLow/{company}/{product}/GameData.json
Android: /data/data/{package}/files/GameData.json
iOS: /var/mobile/Containers/Data/Application/{guid}/Documents/GameData.json
```

---

## GameData

저장할 게임 데이터 클래스입니다.

> `Assets/@Scripts/Managers/GameManager.cs`

```csharp
[Serializable]
public class GameData
{
    public int Gold;
    public int Level;
    public List<int> UpgradeCount;
    // 필요한 데이터 추가
}
```

---

## GameManager

게임 상태를 관리하는 싱글톤 매니저입니다.

> `Assets/@Scripts/Managers/GameManager.cs`

### 속성

| 속성 | 타입 | 설명 |
|------|------|------|
| `GameData` | `GameData` | 현재 게임 데이터 |
| `Gold` | `int` | 골드 (변경 시 이벤트 발행) |

```csharp
public int Gold
{
    get { return _gameData.Gold; }
    set 
    { 
        _gameData.Gold = value;
        EventManager.Instance.TriggerEvent(Define.EEventType.GoldChanged);
    }
}
```

---

## SaveManager

게임 데이터를 파일로 저장/로드하는 싱글톤 매니저입니다.

> `Assets/@Scripts/Managers/SaveManager.cs`

### 속성

| 속성 | 타입 | 설명 |
|------|------|------|
| `SavePath` | `string` | 저장 파일 경로 |

### 메서드

| 메서드 | 설명 |
|--------|------|
| `Save()` | 현재 GameData를 JSON으로 저장 |
| `Load()` | JSON에서 GameData 로드 |
| `Reset()` | 기본값으로 초기화 |
| `Delete()` | 저장 파일 삭제 |
| `StartAutoSave()` | 자동 저장 시작 |
| `StopAutoSave()` | 자동 저장 중지 |

---

## 사용 예시

### 초기화 (LoadingScene)

```csharp
public class LoadingScene : BaseSecne
{
    void OnComplete()
    {
        // 1. 데이터 로드
        DataManager.Instance.LoadData();

        // 2. 세이브 로드
        SaveManager.Instance.Load();

        // 3. 자동 저장 시작
        SaveManager.Instance.StartAutoSave();
        
        SceneManager.Instance.LoadScene(Define.EScene.GameScene);
    }
}
```

### 수동 저장

```csharp
// 중요한 시점에 수동 저장
SaveManager.Instance.Save();
```

### 게임 데이터 접근

```csharp
// 골드 사용
GameManager.Instance.Gold -= 100;

// 레벨 업
GameManager.Instance.GameData.Level++;
SaveManager.Instance.Save();
```

### 게임 리셋

```csharp
// 데이터 초기화 (새 게임)
SaveManager.Instance.Reset();
```

---

##자동 저장

### 설정

```csharp
private const float AUTO_SAVE_INTERVAL = 10f; // 10초마다 자동 저장
```

### 시작/중지

```csharp
// 게임 시작 시
SaveManager.Instance.StartAutoSave();

// 게임 종료 또는 일시정지 시
SaveManager.Instance.StopAutoSave();
```

---

## GameConfig 연동

초기값은 GameConfig에서 관리합니다.

> `Assets/@Scripts/Config/GameConfig.cs`

```csharp
[CreateAssetMenu(fileName = "GameConfig", menuName = "Config/GameConfig")]
public class GameConfig : ScriptableObject
{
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

### Reset에서 사용

```csharp
public void Reset()
{
    GameData gameData = new GameData()
    {
        Gold = DataManager.Instance.GameConfig.InitialGold,
        Level = DataManager.Instance.GameConfig.InitialLevel
    };

    GameManager.Instance.GameData = gameData;
    Save();
}
```

---

## 에디터 도구

> `Assets/@Scripts/Editor/SaveManagerEditor.cs`

### 저장 파일 삭제

| 기능 | 단축키 | 메뉴 |
|------|--------|------|
| 저장 파일 삭제 | `Ctrl+Shift+L` | `Tools > DeleteSaveFile` |

```csharp
[MenuItem("Tools/DeleteSaveFile %#L")]
public static void DeleteSaveFile()
{
    if (File.Exists(SaveManager.SavePath))
    {
        File.Delete(SaveManager.SavePath);
        Debug.Log($"Save File Deleted : {SaveManager.SavePath}");
    }
}
```

---

## 새 데이터 필드 추가

### 1. GameData에 필드 추가

```csharp
[Serializable]
public class GameData
{
    public int Gold;
    public int Level;
    public List<int> UpgradeCount;
    public int HighScore;           // 추가
    public Define.ELanguage Language; // 추가
}
```

### 2. Reset에서 초기화

```csharp
public void Reset()
{
    GameData gameData = new GameData()
    {
        Gold = DataManager.Instance.GameConfig.InitialGold,
        Level = DataManager.Instance.GameConfig.InitialLevel,
        HighScore = 0,
        Language = Define.ELanguage.KOR
    };

    GameManager.Instance.GameData = gameData;
    Save();
}
```

---

## 저장 파일 형식

> `GameData.json`

```json
{
    "Gold": 1500,
    "Level": 5,
    "UpgradeCount": [1, 2, 0, 3],
    "HighScore": 10000,
    "Language": 0
}
```

---

## 주의사항

### 1. Newtonsoft.Json 필요

```csharp
using Newtonsoft.Json;

string json = JsonConvert.SerializeObject(gameData);
GameData data = JsonConvert.DeserializeObject<GameData>(json);
```

### 2. 앱 종료 시 저장

```csharp
void OnApplicationQuit()
{
    SaveManager.Instance.Save();
}

void OnApplicationPause(bool pause)
{
    if (pause)
        SaveManager.Instance.Save();
}
