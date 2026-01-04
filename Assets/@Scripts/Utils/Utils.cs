using UnityEngine;

public static class Utils
{
    // ()안에 GameObject에서 T 컴포넌트를 Get/Add 해서 반환
    public static T GetOrAddComponent<T>(GameObject go) where T : Component
    {
        T component = go.GetComponent<T>();
        if (component == null)
            component = go.AddComponent<T>();

        return component;
    }

    // ()안에 GameObject의 자식 중 name과 일치하는 GameObject를 찾아 반환
    public static GameObject FindChildGameObject(GameObject go, string name, bool recursive = true)
    {
        if (go == null)
            return null;

        if (recursive == false)
        {
            // 직계 자식만 검색
            for (int i = 0; i < go.transform.childCount; i++)
            {
                Transform child = go.transform.GetChild(i);
                if (child.name == name)
                    return child.gameObject;
            }
        }
        else
        {
            // 모든 자식 검색 (비활성화된 오브젝트 포함 - 보통 처음 UI로딩시 필요함)
            Transform[] children = go.GetComponentsInChildren<Transform>(includeInactive: true); 
            foreach (Transform child in children)
            {
                if (child.name == name)
                    return child.gameObject;
            }
        }
        return null;
    }

    // ()안에 GameObject의 자식 중 T 컴포넌트를 찾아 반환
    public static T FindChildComponent<T>(GameObject go, string name = null, bool recursive = false) where T : Object
    {
        if (go == null) 
            return null;

        if (recursive == false)
        {
            // 직계 자식만 검색
            for (int i = 0; i < go.transform.childCount; i++)
            {
                Transform child = go.transform.GetChild(i);
                if (child.name == name || string.IsNullOrEmpty(name))
                {
                    T component = child.GetComponent<T>();
                    if (component != null)
                        return component;
                }
            }
            return null;

        }
        else
        {
            // 모든 자식 검색 (비활성화된 오브젝트 포함 - 보통 처음 UI로딩시 필요함)
            T[] children = go.GetComponentsInChildren<T>(includeInactive: true);
            foreach (T child in children)
            {
                if (string.IsNullOrEmpty(name) || child.name == name)
                    return child;
            }
            return null;
        }
    }

    public static Transform GetRootTransform(ref Transform root, string name, Transform parent = null)
    {
        if (root == null)
        {
            GameObject go = GameObject.Find(name);
            if (parent == null)
                go = new GameObject(name);

            root = go.transform;
            root.SetParent(parent);
        }
        return root;
    }


}
