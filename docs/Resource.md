# ?? Resource

리소스 로딩 및 관리 시스템입니다.

[← 메인으로 돌아가기](./README.md)

---

## 개요

```
IResourceLoader (인터페이스)
└── ResourcesLoader (Resources 폴더 기반 구현)

ResourceManager (싱글톤)
└── 내부적으로 IResourceLoader 사용
```

---

## IResourceLoader

리소스 로더의 기능을 정의하는 인터페이스입니다.

> ?? `Assets/@Scripts/Managers/ResourceManager.cs`

| 메서드 | 설명 |
|--------|------|
| `LoadAll(onProgress, onComplete)` | 모든 리소스를 메모리로 로드 |
| `Get<T>(key)` | 메모리에 로드된 리소스 참조 반환 |
| `Instantiate(key, parent)` | 프리팹을 씬에 인스턴스화 |
| `ReleaseAll()` | 모든 리소스를 메모리에서 해제 |

### 확장 포인트

다른 리소스 시스템(Addressables 등)을 사용하려면 `IResourceLoader`를 구현한 새 클래스를 만들고 `ResourceManager`에서 교체하면 됩니다.

```csharp
// ResourceManager.cs 내부
IResourceLoader _loader = new ResourcesLoader();      // 기본
// IResourceLoader _loader = new AddressablesLoader(); // Addressables 사용 시
```

---

## ResourceManager

리소스 접근을 위한 싱글톤 매니저입니다.

> ?? `Assets/@Scripts/Managers/ResourceManager.cs`

### 메서드

| 메서드 | 반환 | 설명 |
|--------|------|------|
| `LoadAll(onProgress, onComplete)` | `void` | 모든 리소스를 메모리로 로드 |
| `Get<T>(key)` | `T` | 메모리에 로드된 리소스 참조 반환 |
| `Instantiate(key, parent)` | `GameObject` | 프리팹을 씬에 배치 |
| `ReleaseAll()` | `void` | 모든 리소스를 메모리에서 해제 |

### 사용 예시

```csharp
// 1. 리소스 로드 (보통 LoadingScene에서 호출)
ResourceManager.Instance.LoadAll(
    onProgress: (progress) => Debug.Log($"Loading: {progress * 100}%"),
    onComplete: () => Debug.Log("Complete!")
);

// 2. 리소스 참조 가져오기
GameObject prefab = ResourceManager.Instance.Get<GameObject>("Player");
TextAsset json = ResourceManager.Instance.Get<TextAsset>("ItemData");
Sprite icon = ResourceManager.Instance.Get<Sprite>("ItemIcon");

// 3. 프리팹 인스턴스화
GameObject player = ResourceManager.Instance.Instantiate("Player");
GameObject ui = ResourceManager.Instance.Instantiate("UI_Popup", parentTransform);

// 4. 리소스 해제 (씬 전환 시)
ResourceManager.Instance.ReleaseAll();
```

---

## ResourcesLoader

`Resources` 폴더 기반의 실제 구현체입니다.

> ?? `Assets/@Scripts/Managers/ResourceManager.cs`

### 특징

- `_resources` 딕셔너리에 로드된 리소스 캐싱
- 키 형식: `{리소스이름}_{타입이름}`
- 비활성화된 오브젝트도 검색 가능

### 로드 경로

```csharp
List<string> paths = new List<string> { "Prefabs", "Data/JsonData" };
```

새로운 리소스 폴더를 추가하려면 `LoadAll()` 메서드의 `paths` 리스트에 경로를 추가하세요.

---

## Resources 폴더 구조

```
Assets/Resources/
├── Prefabs/
│   ├── Player.prefab
│   ├── UI_DevScene.prefab
│   ├── UI_InventoryPopup.prefab
│   └── EventSystem.prefab
└── Data/
    └── JsonData/
        └── ItemData.json
```

---

## 주의사항

1. **프리팹 이름 = 코드에서 사용하는 키**
   ```csharp
   // Player.prefab → "Player"
   ResourceManager.Instance.Instantiate("Player");
   ```

2. **타입별로 같은 이름 사용 가능**
   ```csharp
   // Player.prefab과 Player.png가 있어도 구분됨
   var prefab = ResourceManager.Instance.Get<GameObject>("Player");
   var sprite = ResourceManager.Instance.Get<Sprite>("Player");
   ```

3. **LoadAll 이후에 Get/Instantiate 사용**
   - `LoadAll()`이 완료되기 전에 리소스를 사용하면 null 반환
