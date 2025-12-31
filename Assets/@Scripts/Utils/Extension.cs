using Unity.VisualScripting;
using UnityEngine;

public static class Extension
{
    // GameObject에 Utils의 메서드를 확장 메서드로 추가

    public static T GetOrAddComponent<T>(this GameObject go) where T : Component
    {
        return Utils.GetOrAddComponent<T>(go);
    }

    public static void DestroyChildren(this GameObject go)
    {
        go.transform.DestroyChildren();
    }

    public static void DestroyChildren(this Transform transform)
    {
        foreach (Transform child in transform)
        {
            GameObject.Destroy(child.gameObject);
        }
    }
}
