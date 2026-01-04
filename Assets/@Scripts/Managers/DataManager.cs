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
    // 데이터 검증에 필요한 로더들
    // 로더 : JSON 데이터를 메모리로 로드하는 역할을 하는 클래스
    private HashSet<IValidate> _loaders = new HashSet<IValidate>();

    public GameConfig GameConfig { get; private set; }
    public LocalizationConfig LocalizationConfig { get; private set; }

    public Dictionary<string, TextData> TextDict { get; private set; } = new Dictionary<string, TextData>();
    public Dictionary<int, ItemData> ItemDict { get; private set; } = new Dictionary<int, ItemData>();

    public void LoadData()
    {
        // ScriptableObject 설정 데이터 로드
        GameConfig = LoadScriptableObject<GameConfig>("GameConfig");
        LocalizationConfig = LoadScriptableObject<LocalizationConfig>("LocalizationConfig");

        // JSON 게임 데이터 로드
        TextDict = LoadJson<TextDataLoader, string, TextData>("TextData").MakeDict(); 
        ItemDict = LoadJson<ItemDataLoader, int, ItemData>("ItemData").MakeDict(); 
        // TODO

        Validate(); // 데이터 검증
    }

    private T LoadScriptableObject<T>(string path) where T : ScriptableObject
    {
        T asset = ResourceManager.Instance.Get<T>(path);
        if (asset == null)
            Debug.LogError($"Failed to load ScriptableObject at path: {path}");

        Debug.Log(path);
        return asset;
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
