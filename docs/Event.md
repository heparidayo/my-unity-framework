# Event

Observer 패턴 기반 이벤트 시스템입니다.

[메인으로 돌아가기](./README.md)

---

## 개요

게임 내 다양한 상태 변화를 구독/발행 패턴으로 처리합니다.

```
발행자 (Publisher)          구독자 (Subscriber)
GameManager.Gold 변경  ->  EventManager  ->  UI_GoldText 갱신
                                         ->  UI_Shop 갱신
                                         ->  Achievement 체크
```

---

## EventManager

이벤트를 관리하는 싱글톤 매니저입니다.

> `Assets/@Scripts/Managers/EventManager.cs`

### 메서드

| 메서드 | 반환 | 설명 |
|--------|------|------|
| `AddEvent(EEventType, Action)` | `void` | 이벤트 구독 |
| `RemoveEvent(EEventType, Action)` | `void` | 이벤트 구독 해제 |
| `TriggerEvent(EEventType)` | `void` | 이벤트 발행 |
| `Clear()` | `void` | 모든 이벤트 정리 |

---

## 이벤트 타입 정의

> `Assets/@Scripts/Utils/Define.cs`

```csharp
public enum EEventType
{
    None,
    GoldChanged,        // 골드 변경
    LanguageChanged,    // 언어 변경
    // 필요에 따라 추가
}
```

---

## 사용 예시

### 이벤트 구독 (Subscriber)

```csharp
public class UI_GoldText : UI_Base
{
    protected override void Awake()
    {
        base.Awake();
        
        // 이벤트 구독
        EventManager.Instance.AddEvent(Define.EEventType.GoldChanged, OnGoldChanged);
    }

    void OnDestroy()
    {
        // 구독 해제 (메모리 누수 방지)
        EventManager.Instance.RemoveEvent(Define.EEventType.GoldChanged, OnGoldChanged);
    }

    void OnGoldChanged()
    {
        // UI 갱신
        GetText((int)Texts.GoldText).text = $"{GameManager.Instance.Gold}";
    }
}
```

### 이벤트 발행 (Publisher)

```csharp
public class GameManager : Singleton<GameManager>
{
    public int Gold
    {
        get { return _gameData.Gold; }
        set 
        { 
            _gameData.Gold = value;
            // 값이 변경되면 이벤트 발행
            EventManager.Instance.TriggerEvent(Define.EEventType.GoldChanged);
        }
    }
}
```

---

## 새 이벤트 타입 추가

### 1. Define.cs에 이벤트 타입 추가

```csharp
public enum EEventType
{
    None,
    GoldChanged,
    LanguageChanged,
    PlayerDead,      // 추가
    StageCleared,    // 추가
}
```

### 2. 발행자에서 이벤트 트리거

```csharp
public class Player : Creature
{
    public void Die()
    {
        EventManager.Instance.TriggerEvent(Define.EEventType.PlayerDead);
    }
}
```

### 3. 구독자에서 이벤트 수신

```csharp
public class UI_GameOver : UI_Popup
{
    protected override void Awake()
    {
        base.Awake();
        EventManager.Instance.AddEvent(Define.EEventType.PlayerDead, OnPlayerDead);
    }

    void OnPlayerDead()
    {
        UIManager.Instance.ShowPopupUI<UI_GameOver>();
    }
}
```

---

## 주의사항

### 1. 구독 해제 필수

```csharp
void OnDestroy()
{
    // 오브젝트가 파괴될 때 반드시 구독 해제
    EventManager.Instance.RemoveEvent(Define.EEventType.GoldChanged, OnGoldChanged);
}
```

### 2. 씬 전환 시 Clear

```csharp
// 씬 전환 시 모든 이벤트 정리
EventManager.Instance.Clear();
```

---

## 활용 사례

| 이벤트 | 발행자 | 구독자 |
|--------|--------|--------|
| `GoldChanged` | GameManager | UI_Gold, UI_Shop |
| `LanguageChanged` | LocalizationManager | 모든 UI 텍스트 |
| `PlayerDead` | Player | UI_GameOver, SoundManager |
| `StageCleared` | StageManager | UI_Result, SaveManager |
