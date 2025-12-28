using System.Collections.Generic;
using UnityEngine;

// 검증 인터페이스
public interface IValidate
{
    bool Validate();
}

// 데이터 로더 인터페이스
public interface IDataLoader<Key, Value> : IValidate
{
    Dictionary<Key, Value> MakeDict();
}

public class DataManager : Singleton<DataManager>
{
    // 검증이 필요한 로더들
    // 로더 : JSON 데이터를 메모리로 로드하는 역할을 하는 클래스
    private HashSet<IValidate> _loaders = new HashSet<IValidate>();

    public Dictionary<int, ItemData> ItemDict { get; private set; } = new Dictionary<int, ItemData>();

    public void LoadData()
    {
        // 딕셔너리 형태로 데이터를 로드 후
        ItemDict = LoadJson<ItemDataLoader, int, ItemData>("ItemData").MakeDict();
        // TODO

        // 데이터 검증
        Validate();
    }

    private Loader LoadJson<Loader, Key, Value>(string path) where Loader : IDataLoader<Key, Value>
    {
        TextAsset textAsset = ResourceManager.Instance.Get<TextAsset>(path);

        Loader loader = JsonUtility.FromJson<Loader>(textAsset.text);
        _loaders.Add(loader);
        Debug.Log(path);

        return loader;
    }

    private bool Validate()
    {
        bool success = true;

        foreach (IValidate loader in _loaders)
        {
            if (loader.Validate() == false)
                success = false;
        }

        _loaders.Clear();

        return success;
    }
}
