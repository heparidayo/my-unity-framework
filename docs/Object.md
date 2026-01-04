# Object

Factory 패턴 기반 게임 오브젝트 관리 시스템입니다.

[메인으로 돌아가기](./README.md)

---

## 개요

### 클래스 계층 구조

```
ObjectBase (모든 게임 오브젝트의 베이스)
└── Creature (생명체)
    ├── Player
    ├── Monster
    └── Npc
```

### 관리 구조

```
@Players (Root)
└── Player

@Monsters (Root)
├── Monster
├── Monster
└── ...

@Npcs (Root)
└── Npc
```

---

## ObjectBase

모든 게임 오브젝트의 베이스 클래스입니다.

> `Assets/@Scripts/Controllers/ObjectBase.cs`

### 속성

| 속성 | 타입 | 설명 |
|------|------|------|
| `Pooling` | `bool` | 풀링 사용 여부 |

### 메서드

| 메서드 | 설명 |
|--------|------|
| `Init()` | 초기화 (Awake 및 풀에서 꺼낼 때 호출) |

```csharp
public class ObjectBase : MonoBehaviour
{
    public bool Pooling { get; set; } = false;

    public virtual void Awake()
    {
        Init();
    }

    public virtual void Init()
    {
        // 상속받아 구현
    }
}
```

---

## ObjectManager

게임 오브젝트 생성/관리를 담당하는 싱글톤 매니저입니다.

> `Assets/@Scripts/Managers/ObjectManager.cs`

### 속성 (Root Transforms)

| 속성 | 설명 |
|------|------|
| `PlayerRoot` | `@Players` Transform |
| `MonsterRoot` | `@Monsters` Transform |
| `NpcRoot` | `@Npcs` Transform |

### Spawn 메서드

| 메서드 | 반환 | 설명 |
|--------|------|------|
| `SpawnPlayer(prefab, pooling)` | `Player` | 플레이어 생성 |
| `SpawnMonster(prefab, pooling)` | `Monster` | 몬스터 생성 |
| `SpawnNpc(prefab, pooling)` | `Npc` | NPC 생성 |
| `Despawn(ObjectBase)` | `void` | 오브젝트 제거/반환 |

---

## 사용 예시

### 기본 스폰 (풀링 없이)

```csharp
// 플레이어 스폰
Player player = ObjectManager.Instance.SpawnPlayer("Player");

// 몬스터 스폰
Monster monster = ObjectManager.Instance.SpawnMonster("Goblin");

// NPC 스폰
Npc npc = ObjectManager.Instance.SpawnNpc("Merchant");

// 제거
ObjectManager.Instance.Despawn(monster);
```

### 풀링 사용 스폰

```csharp
// 미리 풀에 예약
PoolManager.Instance.Reserve("Monster", 10);

// 풀링으로 스폰
Monster monster = ObjectManager.Instance.SpawnMonster("Monster", pooling: true);

// Despawn 시 풀로 반환
ObjectManager.Instance.Despawn(monster); // 파괴 대신 풀로 반환
```

---

## 새 오브젝트 타입 추가

### 1. 컨트롤러 클래스 생성

```csharp
// Assets/@Scripts/Controllers/Projectile.cs
public class Projectile : ObjectBase
{
    public float Speed { get; set; }
    public int Damage { get; set; }

    public override void Init()
    {
        Speed = 10f;
        Damage = 0;
    }

    void Update()
    {
        transform.Translate(Vector3.forward * Speed * Time.deltaTime);
    }
}
```

### 2. ObjectManager에 Spawn 메서드 추가

```csharp
public class ObjectManager : Singleton<ObjectManager>
{
    private Transform _projectileRoot;
    public Transform ProjectileRoot
    {
        get { return Utils.GetRootTransform(ref _projectileRoot, "@Projectiles"); }
    }

    private HashSet<Projectile> _projectiles = new HashSet<Projectile>();

    public Projectile SpawnProjectile(string prefab = "Projectile", bool pooling = false)
    {
        GameObject go = null;
        if (pooling)
            go = PoolManager.Instance.Pop(prefab);
        else
            go = ResourceManager.Instance.Instantiate(prefab);

        go.name = prefab;
        go.transform.parent = ProjectileRoot;

        Projectile projectile = go.GetOrAddComponent<Projectile>();
        _objects.Add(projectile);
        _projectiles.Add(projectile);

        projectile.Pooling = pooling;

        return projectile;
    }
}
```

### 3. 프리팹 생성

- `Resources/Prefabs/Projectile.prefab` 생성

---

## 계층 구조 (런타임)

```
Hierarchy
├── @Players
│   └── Player
├── @Monsters
│   ├── Goblin
│   ├── Goblin
│   └── Orc
├── @Npcs
│   └── Merchant
└── @Projectiles
    ├── Arrow
    └── Fireball
