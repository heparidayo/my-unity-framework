# ??? UI

UI 관리 시스템입니다. Reflection 기반 자동 바인딩을 지원합니다.

[← 메인으로 돌아가기](./README.md)

---

## 개요

### UI 계층 구조

```
@UI_Root
├── UI_Scene (씬당 1개)
│   └── UI_DevScene
└── @PopupRoot
    ├── UI_InventoryPopup (sortingOrder: 101)
    │   └── UI_InventoryPopup_Item (여러 개)
    └── UI_DetailPopup (sortingOrder: 102)
```

### 클래스 상속 구조

```
UI_Base (최상위 베이스)
├── UI_Scene (씬 UI)
│   └── UI_DevScene
├── UI_Popup (팝업 UI)
│   ├── UI_InventoryPopup
│   └── UI_DetailPopup
└── UI_InventoryPopup_Item (서브 아이템)
```

---

## UI_Base

모든 UI의 최상위 베이스 클래스입니다. **Reflection 기반 자동 바인딩**을 제공합니다.

> ?? `Assets/@Scripts/UI/UI_Base.cs`

### Bind 메서드

| 메서드 | 설명 |
|--------|------|
| `BindObjects(Type)` | GameObject 바인딩 |
| `BindImages(Type)` | Image 컴포넌트 바인딩 |
| `BindTexts(Type)` | TMP_Text 컴포넌트 바인딩 |
| `BindButtons(Type)` | Button 컴포넌트 바인딩 |

### Get 메서드

| 메서드 | 반환 | 설명 |
|--------|------|------|
| `GetObject(int)` | `GameObject` | 바인딩된 GameObject |
| `GetImage(int)` | `Image` | 바인딩된 Image |
| `GetText(int)` | `TMP_Text` | 바인딩된 TMP_Text |
| `GetButton(int)` | `Button` | 바인딩된 Button |

### 바인딩 원리

```
1. enum에 정의된 이름들을 Reflection으로 추출
2. 해당 이름과 일치하는 자식 오브젝트를 자동으로 찾아 바인딩
3. Dictionary에 타입별로 저장하여 빠른 접근 가능
```

### 특징

- `Awake()`에서 EventSystem 자동 생성 (버튼 먹통 방지)
- 비활성화된 오브젝트도 검색 가능

---

## UIManager

UI를 관리하는 싱글톤 매니저입니다.

> ?? `Assets/@Scripts/Managers/UIManager.cs`

### 속성

| 속성 | 타입 | 설명 |
|------|------|------|
| `Root` | `Transform` | UI 최상위 (`@UI_Root`) |
| `PopupRoot` | `Transform` | 팝업 컨테이너 (`@PopupRoot`) |
| `SceneUI` | `UI_Scene` | 현재 씬 UI |

### Scene UI 메서드

| 메서드 | 반환 | 설명 |
|--------|------|------|
| `ShowSceneUI<T>(name)` | `T` | Scene UI 표시 |

### Popup UI 메서드

| 메서드 | 반환 | 설명 |
|--------|------|------|
| `ShowPopupUI<T>(name)` | `T` | Popup UI 표시 (Stack에 추가) |
| `GetLastPopupUI<T>()` | `T` | 최상위 팝업 반환 |
| `ClosePopupUI()` | `void` | 최상위 팝업 닫기 |
| `CloseAllPopupUI()` | `void` | 모든 팝업 닫기 |

### 일반 UI 메서드

| 메서드 | 반환 | 설명 |
|--------|------|------|
| `ShowUI<T>(name)` | `T` | 일반 UI 생성 (서브 아이템용) |
| `Clear()` | `void` | 모든 UI 정리 |

---

## Scene UI

씬당 1개만 존재하는 UI입니다.

> ?? `Assets/@Scripts/UI/Scene/UI_Scene.cs`

### 사용 예시

```csharp
// Scene에서 호출
UIManager.Instance.ShowSceneUI<UI_DevScene>();
```

### 구현 예시

```csharp
public class UI_DevScene : UI_Scene
{
    enum Buttons { InfoButton }
    enum Images { BG }
    enum Texts { PlayerName }

    protected override void Awake()
    {
        base.Awake();

        BindButtons(typeof(Buttons));
        BindImages(typeof(Images));
        BindTexts(typeof(Texts));

        GetButton((int)Buttons.InfoButton).onClick.AddListener(() =>
        {
            UIManager.Instance.ShowPopupUI<UI_InventoryPopup>();
        });
    }
}
```

---

## Popup UI

Stack 기반으로 관리되는 팝업 UI입니다.

> ?? `Assets/@Scripts/UI/Popup/UI_Popup.cs`

### 특징

- **Stack 기반**: 열린 순서대로 쌓이고, 역순으로 닫힘
- **Sorting Order 자동 관리**: 새 팝업이 항상 위에 표시
- **메모리 캐싱**: 한번 생성된 팝업은 Dictionary에 보관
- **RequireComponent**: Canvas, CanvasScaler 자동 추가

### 사용 예시

```csharp
// 팝업 열기
UIManager.Instance.ShowPopupUI<UI_InventoryPopup>();
UIManager.Instance.ShowPopupUI<UI_DetailPopup>();

// 최상위 팝업 닫기
UIManager.Instance.ClosePopupUI();

// 모든 팝업 닫기
UIManager.Instance.CloseAllPopupUI();
```

### 구현 예시

```csharp
public class UI_InventoryPopup : UI_Popup
{
    enum GameObjects { Content }
    enum Buttons { DetailButton, CloseButton }
    enum Images { BG }
    enum Texts { DetailButtonText, CloseButtonText }

    Transform _content;
    List<UI_InventoryPopup_Item> _items = new List<UI_InventoryPopup_Item>();

    protected override void Awake()
    {
        base.Awake();

        BindObjects(typeof(GameObjects));
        BindButtons(typeof(Buttons));
        BindImages(typeof(Images));
        BindTexts(typeof(Texts));

        _content = GetObject((int)GameObjects.Content).transform;

        // 다른 팝업 열기
        GetButton((int)Buttons.DetailButton).onClick.AddListener(() =>
        {
            UIManager.Instance.ShowPopupUI<UI_DetailPopup>();
        });

        // 현재 팝업 닫기
        GetButton((int)Buttons.CloseButton).onClick.AddListener(() =>
        {
            UIManager.Instance.ClosePopupUI();
        });

        SetInfo();
    }

    public void SetInfo()
    {
        _content.DestroyChildren();

        for (int i = 0; i < 10; i++)
        {
            UI_InventoryPopup_Item item = UIManager.Instance.ShowUI<UI_InventoryPopup_Item>();
            item.transform.SetParent(_content);
            item.SetInfo(i);
            _items.Add(item);
        }
    }
}
```

---

## Sub Item UI

팝업 내부의 반복되는 아이템 UI입니다.

### 구현 예시

```csharp
public class UI_InventoryPopup_Item : UI_Base
{
    enum Buttons { UpgradeButton }
    enum Texts { ItemNameText }

    int _templateID;

    protected override void Awake()
    {
        base.Awake();

        BindButtons(typeof(Buttons));
        BindTexts(typeof(Texts));

        GetButton((int)Buttons.UpgradeButton).onClick.AddListener(() =>
        {
            Debug.Log("Upgrade!");
        });
    }

    public void SetInfo(int templateID)
    {
        _templateID = templateID;
        RefreshUI();
    }

    public void RefreshUI()
    {
        GetText((int)Texts.ItemNameText).text = $"Item {_templateID}";
    }
}
```

---

## UI 프리팹 구조

### Scene UI 프리팹

```
UI_DevScene (Canvas)
├── BG (Image)
├── InfoButton (Button)
│   └── InfoButtonText (TMP_Text)
└── PlayerName (TMP_Text)
```

### Popup UI 프리팹

```
UI_InventoryPopup (Canvas + CanvasScaler)
├── BG (Image)
├── Content (Empty GameObject)
│   └── (UI_InventoryPopup_Item들이 동적 추가)
├── DetailButton (Button)
│   └── DetailButtonText (TMP_Text)
└── CloseButton (Button)
    └── CloseButtonText (TMP_Text)
```

### Sub Item 프리팹

```
UI_InventoryPopup_Item
├── UpgradeButton (Button)
│   └── UpgradeButtonText (TMP_Text)
└── ItemNameText (TMP_Text)
```

---

## 새 UI 추가 가이드

### Scene UI 추가

1. `UI_Scene`을 상속한 클래스 생성
2. 프리팹 생성 (이름 = 클래스명)
3. Scene에서 `ShowSceneUI<T>()` 호출

### Popup UI 추가

1. `UI_Popup`을 상속한 클래스 생성
2. 프리팹 생성 (Canvas 필수, 이름 = 클래스명)
3. `ShowPopupUI<T>()` 호출
4. CloseButton에 `ClosePopupUI()` 연결

### Sub Item UI 추가

1. `UI_Base`를 상속한 클래스 생성
2. 프리팹 생성 (이름 = 클래스명)
3. `ShowUI<T>()`로 생성
4. `SetParent()`로 부모 설정

---

## 바인딩 규칙

| enum 이름 | 프리팹 내 오브젝트 이름 | 일치 여부 |
|-----------|------------------------|----------|
| `InfoButton` | `InfoButton` | ? |
| `InfoButton` | `infoButton` | ? (대소문자 구분) |
| `InfoButton` | `Info_Button` | ? |

**프리팹의 자식 오브젝트 이름과 enum 값이 정확히 일치해야 합니다!**
