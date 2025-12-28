using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    static T _instance;

    
    public static T Instance
    {
        get
        {
            // T라는 이름을 가진 게임 오브젝트가 현재 씬에 없으면 새로 생성
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<T>();

                if (_instance == null)
                {
                    // T의 타입 이름을 게임 오브젝트 이름으로 사용 (typeof(T))
                    GameObject go = new GameObject($"@{typeof(T)}"); 
                    _instance = go.AddComponent<T>();
                }

                DontDestroyOnLoad(_instance.gameObject);
            }
            return _instance;
        }

    }
}
