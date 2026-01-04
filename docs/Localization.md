# Localization

다국어 지원 시스템입니다.

[메인으로 돌아가기](./README.md)

---

## 개요

### 구성 요소

```
LocalizationManager (언어 관리)
├── CurrentLanguage (현재 언어)
├── CurrentFontAsset (현재 폰트)
└── GetLocalizedText() (번역 텍스트)

LocalizationConfig (ScriptableObject)
└── 언어별 폰트 설정

TextData (JSON)
└── 언어별 텍스트 데이터
```

### 흐름

```
언어 변경 -> EventManager.TriggerEvent(LanguageChanged) -> UI 텍스트 갱신
```

---

## LocalizationManager

다국어를 관리하는 싱글톤 매니저입니다.

> `Assets/@Scripts/Managers/LocalizationManager.cs`

### 속성

| 속성 | 타입 | 설명 |
|------|------|------|
| `CurrentLanguage` | `ELanguage` | 현재 언어 (설정 시 이벤트 발행) |
| `CurrentFontAsset` | `TMP_FontAsset` | 현재 언어의 폰트 |

### 메서드

| 메서드 | 반환 | 설명 |
|--------|------|------|
| `GetLocalizedText(templateID)` | `string` | 번역된 텍스트 반환 |

---

## 언어 타입 정의

> `Assets/@Scripts/Utils/Define.cs`

```csharp
public enum ELanguage
{
    KOR,
    ENG,
    JPN,
}
```

---

## 사용 예시

### 언어 변경

```csharp
// 언어 변경 (자동으로 이벤트 발행)
LocalizationManager.Instance.CurrentLanguage = Define.ELanguage.ENG;
```

### 번역 텍스트 가져오기

```csharp
// 번역된 텍스트 가져오기
string text = LocalizationManager.Instance.GetLocalizedText("HELLO");
// KOR: "안녕하세요", ENG: "Hello"
```

### UI에서 사용

```csharp
public class UI_Title : UI_Scene
{
    enum Texts { TitleText, StartButtonText }

    protected override void Awake()
    {
        base.Awake();
        BindTexts(typeof(Texts));

        // 언어 변경 이벤트 구독
        EventManager.Instance.AddEvent(Define.EEventType.LanguageChanged, RefreshUI);
        
        RefreshUI();
    }

    void OnDestroy()
    {
        EventManager.Instance.RemoveEvent(Define.EEventType.LanguageChanged, RefreshUI);
    }

    void RefreshUI()
    {
        var lm = LocalizationManager.Instance;
        
        // 텍스트 갱신
        GetText((int)Texts.TitleText).text = lm.GetLocalizedText("GAME_TITLE");
        GetText((int)Texts.StartButtonText).text = lm.GetLocalizedText("START");
        
        // 폰트 갱신
        GetText((int)Texts.TitleText).font = lm.CurrentFontAsset;
        GetText((int)Texts.StartButtonText).font = lm.CurrentFontAsset;
    }
}
```

---

## TextData 설정

### 1. CSV 파일 작성

> `Assets/@ExcelData/TextData.csv`

```csv
TemplateID,KOR,ENG
HELLO,안녕하세요,Hello
GAME_TITLE,나의 게임,My Game
START,시작하기,Start
SETTINGS,설정,Settings
QUIT,종료,Quit
```

### 2. JSON 변환

`Tools > ParseExcel` (Ctrl+Shift+K) 실행

> `Assets/Resources/Data/JsonData/TextData.json`

```json
{
    "texts": [
        { "TemplateID": "HELLO", "KOR": "안녕하세요", "ENG": "Hello" },
        { "TemplateID": "GAME_TITLE", "KOR": "나의 게임", "ENG": "My Game" },
        ...
    ]
}
```

### 3. TextData 클래스

> `Assets/@Scripts/Data/TextData.cs`

```csharp
[Serializable]
public class TextData
{
    public string TemplateID;  // 키 (대문자 권장)
    public string KOR;
    public string ENG;
}
```

---

## LocalizationConfig 설정

언어별 폰트를 설정하는 ScriptableObject입니다.

> `Assets/@Scripts/Config/LocalizationConfig.cs`

### 생성 방법

1. Project 창에서 우클릭
2. `Create > Config > LocalizationConfig`
3. Inspector에서 언어별 폰트 할당

### 설정 예시

```csharp
[CreateAssetMenu(fileName = "LocalizationConfig", menuName = "Config/LocalizationConfig")]
public class LocalizationConfig : ScriptableObject
{
    [SerializeField]
    private List<FontAssetData> _fontAssets = new List<FontAssetData>
    {
        new FontAssetData { language = ELanguage.KOR, fontAsset = null },
        new FontAssetData { language = ELanguage.ENG, fontAsset = null }
    };

    public TMP_FontAsset GetFontAsset(ELanguage language) { ... }
}
```

### Inspector 설정

```
LocalizationConfig (ScriptableObject)
└── Font Assets
    ├── [0] KOR - NotoSansKR-Regular SDF
    ├── [1] ENG - Roboto-Regular SDF
    └── [2] JPN - NotoSansJP-Regular SDF
```

---

## 새 언어 추가

### 1. Define.cs에 언어 추가

```csharp
public enum ELanguage
{
    KOR,
    ENG,
    JPN,
    CHN,  // 추가
}
```

### 2. TextData에 필드 추가

```csharp
[Serializable]
public class TextData
{
    public string TemplateID;
    public string KOR;
    public string ENG;
    public string JPN;
    public string CHN;  // 추가
}
```

### 3. CSV에 열 추가

```csv
TemplateID,KOR,ENG,JPN,CHN
HELLO,안녕하세요,Hello,こんにちは,你好
```

### 4. GetLocalizedText 수정

```csharp
public string GetLocalizedText(string templateID)
{
    if (DataManager.Instance.TextDict.TryGetValue(templateID, out TextData textData))
    {
        return _currentLanguage switch
        {
            ELanguage.KOR => textData.KOR,
            ELanguage.ENG => textData.ENG,
            ELanguage.JPN => textData.JPN,
            ELanguage.CHN => textData.CHN,  // 추가
            _ => textData.KOR,
        };
    }
    return string.Empty;
}
```

### 5. LocalizationConfig에 폰트 추가

Inspector에서 CHN 언어의 폰트 할당

---

## 언어 선택 UI 예시

```csharp
public class UI_LanguageSelect : UI_Popup
{
    enum Buttons { KorButton, EngButton, JpnButton }

    protected override void Awake()
    {
        base.Awake();
        BindButtons(typeof(Buttons));

        GetButton((int)Buttons.KorButton).onClick.AddListener(() =>
        {
            LocalizationManager.Instance.CurrentLanguage = Define.ELanguage.KOR;
        });

        GetButton((int)Buttons.EngButton).onClick.AddListener(() =>
        {
            LocalizationManager.Instance.CurrentLanguage = Define.ELanguage.ENG;
        });
    }
}
