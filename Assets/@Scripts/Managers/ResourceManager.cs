using Mono.Cecil;
using System;
using System.Collections.Generic;
using UnityEngine;

public interface IResourceLoader
{
    // 1. 모든 리소스 메모리로 로드 (float => onProgress) (void => onComplete)
    // 2. 메모리에서 특정 리소스 가져옴
    // 3. 특정 프리팹을 인스턴스화(씬에 실제 배치)
    // 4. 모든 리소스를 메모리에서 해제

    void LoadAll(Action<float> onProgress = null, Action onComplete = null);
    T Get<T>(string key) where T : UnityEngine.Object;
    GameObject Instantiate(string key, Transform aprent = null);
    void Destroy(GameObject go); // 추가
    void ReleaseAll();
}

public class ResourceManager : Singleton<ResourceManager>
{
    // 다른 프로젝트에서는, ResourcesLoader만 바꿔끼면 된다.
    IResourceLoader _loader = new ResourcesLoader(); 

    public void LoadAll(Action<float> onProgress = null, Action onComplete = null)
    {
        _loader.LoadAll(onProgress, onComplete);
    }

    public T Get<T>(string key) where T : UnityEngine.Object
    {
        return _loader.Get<T>(key);
    }

    public GameObject Instantiate(string key, Transform parent = null)
    {
        return _loader.Instantiate(key, parent);
    }

    public void Destroy(GameObject go)
    {
        _loader.Destroy(go);
    }

    public void ReleaseAll()
    {
        _loader.ReleaseAll();
    }
}

public class ResourcesLoader : IResourceLoader
{
    // 메모리에 올라간 리소스들
    private Dictionary<string, UnityEngine.Object> _resources = new Dictionary<string, UnityEngine.Object>();

    public void LoadAll(Action<float> onProgress = null, Action onComplete = null)
    {
        // 로드할 리소스들의 경로 목록
        List<string> paths = new List<string> { "Prefabs", "Config", "Data/JsonData", "Sounds" };
        int totalPaths = paths.Count;
        int loadedPaths = 0;

        foreach (string path in paths)
        {
            // 해당 경로의 모든 리소스 로드, 메모리에 저장 (_resources)
            UnityEngine.Object[] resources = Resources.LoadAll(path);
            foreach (UnityEngine.Object resource in resources)
            {
                // fullKey = 리소스이름_타입이름
                string fullKey = $"{resource.name}_{resource.GetType().Name}";
                if (_resources.ContainsKey(fullKey) == false)
                    _resources.Add(fullKey, resource);
            }

            // 로드 경로 1개 완료
            loadedPaths++;
            float progress = (float)loadedPaths / totalPaths;
            onProgress?.Invoke(progress);

            // 로드 경로 완료
            if (loadedPaths >= totalPaths)
                onComplete?.Invoke();
        }
    }

    public T Get<T>(string key) where T : UnityEngine.Object
    {
        string fullKey = $"{key}_{typeof(T).Name}";

        if (_resources.TryGetValue(fullKey, out UnityEngine.Object resource))
            return resource as T;
        return null;
    }

    public GameObject Instantiate(string key, Transform parent = null)
    {
        GameObject prefab = Get<GameObject>(key);
        if (prefab == null)
            return null;

        GameObject instance = UnityEngine.Object.Instantiate(prefab, parent);
        instance.name = prefab.name;
        return instance;

    }

    public void Destroy(GameObject go)
    {
        if (go == null)
            return;

        UnityEngine.Object.Destroy(go);
    }

    public void ReleaseAll()
    {
        foreach (UnityEngine.Object resource in _resources.Values)
            Resources.UnloadAsset(resource);

        _resources.Clear();
        Resources.UnloadUnusedAssets();
    }
}
