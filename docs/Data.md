# ?? Data

JSON 데이터 관리 시스템입니다.

[← 메인으로 돌아가기](./README.md)

---

## 개요

### 데이터 흐름

```
Excel/CSV → DataTransformer → JSON → DataManager → Dictionary
```

### 클래스 구조

```
IValidate (검증 인터페이스)
└── IDataLoader<Key, Value> (로더 인터페이스)
    └── ItemDataLoader (실제 구현)

DataManager (싱글톤)
└── Dictionary<int, ItemData> ItemDict
```

---

## 인터페이스

### IValidate

데이터 검증을 위한 인터페이스입니다.

> ?? `Assets/@Scripts/Managers/DataManager.cs`

| 메서드 | 반환 | 설명 |
|--------|------|------|
| `Validate()` | `bool` | 데이터 유효성 검증 |

### IDataLoader\<Key, Value\>

데이터 로더의 기능을 정의합니다. `IValidate`를 상속합니다.

| 메서드 | 반환 | 설명 |
|--------|------|------|
| `MakeDict()` | `Dictionary<Key, Value>` | 리스트를 Dictionary로 변환 |

---

## DataManager

게임 데이터를 관리하는 싱글톤 매니저입니다.

> ?? `Assets/@Scripts/Managers/DataManager.cs`

### 속성

| 속성 | 타입 | 설명 |
|------|------|------|
| `ItemDict` | `Dictionary<int, ItemData>` | 아이템 데이터 |

### 메서드

| 메서드 | 반환 | 설명 |
|--------|------|------|
| `LoadData()` | `void` | JSON 데이터 로드 및 검증 |

### 사용 예시

```csharp
// 데이터 로드 (LoadingScene에서 리소스 로드 후 호출)
DataManager.Instance.LoadData();

// 데이터 사용
foreach (var item in DataManager.Instance.ItemDict.Values)
{
    Debug.Log($"ID: {item.TemplateID}, Name: {item.NameTextID}");
}

// 특정 아이템 조회
var sword = DataManager.Instance.ItemDict[1001];
```

---

## DataTransformer

CSV 파일을 JSON으로 변환하는 에디터 도구입니다.

> ?? `Assets/@Scripts/Editor/DataTransformer.cs`

| 기능 | 단축키 | 메뉴 |
|------|--------|------|
| CSV → JSON 변환 | `Ctrl+Shift+K` | `Tools > ParseExcel` |

---

## 새 데이터 타입 추가 방법

### 1. 데이터 클래스 정의

> ?? `Assets/@Scripts/Data/MonsterData.cs`

```csharp
using System;
using System.Collections.Generic;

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
        // 검증 로직 구현
        // 예: 참조하는 프리팹이 존재하는지 확인
        return true;
    }
}
```

### 2. DataManager에 Dictionary 추가

```csharp
public class DataManager : Singleton<DataManager>
{
    // ...existing code...
    
    public Dictionary<int, MonsterData> MonsterDict { get; private set; }

    public void LoadData()
    {
        ItemDict = LoadJson<ItemDataLoader, int, ItemData>("ItemData").MakeDict();
        MonsterDict = LoadJson<MonsterDataLoader, int, MonsterData>("MonsterData").MakeDict();
        
        Validate();
    }
}
```

### 3. DataTransformer에 파싱 추가

```csharp
[MenuItem("Tools/ParseExcel %#K")]
public static void ParseExcelDataToJson()
{
    ParseExcelDataToJson<ItemDataLoader, ItemData>("Item");
    ParseExcelDataToJson<MonsterDataLoader, MonsterData>("Monster");
    
    Debug.Log("CSV to JSON 변환 완료!");
}
```

### 4. CSV 파일 생성

> ?? `Assets/@ExcelData/MonsterData.csv`

```csv
TemplateID,Name,HP,Attack
1001,슬라임,100,10
1002,고블린,200,25
1003,오크,500,50
```

### 5. 변환 실행

Unity 에디터에서 `Tools > ParseExcel` 실행 (단축키: `Ctrl+Shift+K`)

---

## 파일 구조

```
Assets/
├── @ExcelData/
│   ├── ItemData.csv          # 원본 CSV
│   └── MonsterData.csv
├── @Scripts/Data/
│   ├── ItemData.cs           # 데이터 클래스 + 로더
│   └── MonsterData.cs
└── Resources/Data/JsonData/
    ├── ItemData.json         # 변환된 JSON
    └── MonsterData.json
```

---

## JSON 형식 예시

```json
{
    "items": [
        {
            "TemplateID": 1001,
            "ItemType": 1,
            "NameTextID": "ITEM_SWORD",
            "DescriptionTextID": "ITEM_SWORD_DESC",
            "IconImageID": "icon_sword",
            "PrefabNameID": "Sword"
        },
        {
            "TemplateID": 1002,
            "ItemType": 2,
            "NameTextID": "ITEM_SHIELD",
            ...
        }
    ]
}
```

---

## Validate 활용

`Validate()` 메서드를 활용하여 빌드 전 데이터 오류를 감지할 수 있습니다.

```csharp
public bool Validate()
{
    bool success = true;
    
    foreach (var item in items)
    {
        // 프리팹 존재 확인
        if (ResourceManager.Instance.Get<GameObject>(item.PrefabNameID) == null)
        {
            Debug.LogError($"프리팹을 찾을 수 없음: {item.PrefabNameID}");
            success = false;
        }
        
        // 아이콘 존재 확인
        if (ResourceManager.Instance.Get<Sprite>(item.IconImageID) == null)
        {
            Debug.LogError($"아이콘을 찾을 수 없음: {item.IconImageID}");
            success = false;
        }
    }
    
    return success;
}
```
