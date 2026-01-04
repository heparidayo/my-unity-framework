# Pool

Unity ObjectPool 기반 오브젝트 풀링 시스템입니다.

[메인으로 돌아가기](./README.md)

---

## 개요

오브젝트를 매번 생성/파괴하지 않고 재사용하여 성능을 최적화합니다.

```
Pool (비활성화 상태)          Active (활성화 상태)
@MonsterPool                  @Monsters
├── Monster (inactive)        ├── Monster (active)
├── Monster (inactive)   <->  ├── Monster (active)
└── Monster (inactive)        └── Monster (active)
      Push (반환)                  Pop (대여)
```

---

## PoolManager

오브젝트 풀을 관리하는 싱글톤 매니저입니다.

> `Assets/@Scripts/Managers/PoolManager.cs`

### 메서드

| 메서드 | 반환 | 설명 |
|--------|------|------|
| `Reserve(prefabName, count)` | `void` | 미리 오브젝트 생성 |
| `Reserve(prefab, count)` | `void` | 미리 오브젝트 생성 |
| `Pop(prefabName)` | `GameObject` | 풀에서 오브젝트 대여 |
| `Pop(prefab)` | `GameObject` | 풀에서 오브젝트 대여 |
| `Push(go)` | `bool` | 풀에 오브젝트 반환 |
| `Clear()` | `void` | 모든 풀 정리 |

---

## Pool 클래스

개별 프리팹의 풀을 관리하는 내부 클래스입니다.

### 콜백 함수

| 콜백 | 설명 |
|------|------|
| `OnCreate()` | 새 오브젝트 생성 시 |
| `OnGet()` | 풀에서 꺼낼 때 (활성화) |
| `OnRelease()` | 풀에 반환할 때 (비활성화) |
| `OnDestroy()` | 오브젝트 파괴 시 |

```csharp
private GameObject OnCreate()
{
    GameObject go = ResourceManager.Instance.Instantiate(_prefab.name);
    go.name = _prefab.name;
    return go;
}

private void OnGet(GameObject go)
{
    go.transform.SetParent(null);
    go.SetActive(true);
}

private void OnRelease(GameObject go)
{
    go.transform.SetParent(Root);  // @{prefab}Pool 하위로 이동
    go.SetActive(false);
}
```

---

## 사용 예시

### 기본 사용

```csharp
// 1. 미리 예약 (선택사항, 성능 최적화)
PoolManager.Instance.Reserve("Monster", 10);

// 2. 풀에서 꺼내기
GameObject monster = PoolManager.Instance.Pop("Monster");

// 3. 풀에 반환
PoolManager.Instance.Push(monster);
```

### ObjectManager와 함께 사용

```csharp
// 스폰 시 pooling: true 옵션 사용
Monster monster = ObjectManager.Instance.SpawnMonster("Monster", pooling: true);

// Despawn 시 자동으로 풀에 반환
ObjectManager.Instance.Despawn(monster);
```

---

## 풀링 흐름

### 1. Reserve (예약)

```csharp
PoolManager.Instance.Reserve("Bullet", 50);
```

```
@BulletPool
├── Bullet (inactive)
├── Bullet (inactive)
├── ... (50개)
└── Bullet (inactive)
```

### 2. Pop (대여)

```csharp
GameObject bullet = PoolManager.Instance.Pop("Bullet");
bullet.transform.position = spawnPosition;
```

### 3. Push (반환)

```csharp
PoolManager.Instance.Push(bullet);
```

---

## 권장 사용 패턴

### 게임 시작 시 예약

```csharp
public class LoadingScene : BaseSecne
{
    void OnComplete()
    {
        // 자주 사용되는 오브젝트 미리 예약
        PoolManager.Instance.Reserve("Bullet", 100);
        PoolManager.Instance.Reserve("Effect_Hit", 50);
        PoolManager.Instance.Reserve("Monster", 20);
        
        SceneManager.Instance.LoadScene(Define.EScene.GameScene);
    }
}
```

### 씬 전환 시 정리

```csharp
public void OnSceneUnload()
{
    PoolManager.Instance.Clear();
}
```

---

## 계층 구조 (런타임)

```
Hierarchy
├── @BulletPool
│   ├── Bullet (inactive)
│   └── Bullet (inactive)
├── @MonsterPool
│   ├── Monster (inactive)
│   └── Monster (inactive)
├── @Monsters (활성화된 몬스터)
│   ├── Monster (active)
│   └── Monster (active)
└── ...
```

---

## 풀링 대상 권장

| 추천 | 비추천 |
|------|--------|
| 총알, 이펙트 | 플레이어 (1개) |
| 몬스터, 적 | 보스 (고유) |
| 아이템, 코인 | UI 팝업 |
| 파티클 | 배경 오브젝트 |
