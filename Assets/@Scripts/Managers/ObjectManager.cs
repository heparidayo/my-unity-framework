using System.Collections.Generic;
using UnityEngine;

// 팩토리 패턴 느낌 (ObjectManager + Singleton)
public class ObjectManager : Singleton<ObjectManager>
{
    #region Roots
    // 계층구조 관리를 위한 루트 오브젝트 생성
    private Transform _playerRoot;
    public Transform PlayerRoot
    {
        get { return Utils.GetRootTransform(ref _playerRoot, "@Players"); }
    }

    private Transform _monsterRoot;
    public Transform MonsterRoot
    {
        get { return Utils.GetRootTransform(ref _monsterRoot, "@Monsters"); }
    }

    private Transform _npcRoot;
    public Transform NpcRoot
    {
        get { return Utils.GetRootTransform(ref _npcRoot, "@Npcs"); }
    }
    #endregion

    // 온라인 게임은 정수값 ID 관리를 위해 HashSet -> Dictionary<int, T>로 변경
    private HashSet<ObjectBase> _objects = new HashSet<ObjectBase>();
    private HashSet<Player> _players = new HashSet<Player>();
    private HashSet<Monster> _monsters = new HashSet<Monster>();
    private HashSet<Npc> _npcs = new HashSet<Npc>();

    public Player SpawnPlayer(string prefab = "Player", bool pooling = false)
    {
        GameObject go = null;
        if (pooling)
            go = PoolManager.Instance.Pop(prefab);
        else
            go = ResourceManager.Instance.Instantiate(prefab);

        go.name = prefab;
        go.transform.parent = PlayerRoot; // SetParent 고려해보자

        Player player = go.GetOrAddComponent<Player>(); // 항상 Player.cs가 붙어야 함
        _objects.Add(player); // ObjectBase 타입으로도 저장
        _players.Add(player); // Player 타입으로도 저장 (이중 관리)

        player.Pooling = pooling; // ObjectBase.Pooling에 풀링 여부 저장

        return player;
    }

    public Monster SpawnMonster(string prefab = "Monster", bool pooling = false)
    {
        GameObject go = null;
        if (pooling)
            go = PoolManager.Instance.Pop(prefab);
        else
            go = ResourceManager.Instance.Instantiate(prefab);

        go.name = prefab;
        go.transform.parent = MonsterRoot;

        Monster monster = go.GetOrAddComponent<Monster>();
        _objects.Add(monster);
        _monsters.Add(monster);

        monster.Pooling = pooling;

        return monster;
    }

    public Npc SpawnNpc(string prefab = "Npc", bool pooling = false)
    {
        GameObject go = null;
        if (pooling)
            go = PoolManager.Instance.Pop(prefab);
        else
            go = ResourceManager.Instance.Instantiate(prefab);

        go.name = prefab;
        go.transform.parent = NpcRoot;

        Npc npc = go.GetOrAddComponent<Npc>();
        _objects.Add(npc);
        _npcs.Add(npc);

        npc.Pooling = pooling;

        return npc;
    }

    public void Despawn(ObjectBase obj)
    {
        if (obj == null)
            return;

        _objects.Remove(obj);

        if (obj is Player player)
            _players.Remove(player);
        else if (obj is Monster monster)
            _monsters.Remove(monster);
        else if (obj is Npc npc)
            _npcs.Remove(npc);

        if (obj.Pooling)
        {
            obj.Init(); // 초기화를 해서 반납
            PoolManager.Instance.Push(obj.gameObject);
        }
        else
            ResourceManager.Instance.Destroy(obj.gameObject);
    }
}
