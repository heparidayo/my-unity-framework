using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    static T _instance;
    static bool _init = false;

    
    public static T Instance
    {
        get
        {
            // T��� �̸��� ���� ���� ������Ʈ�� ���� ���� ������ ���� ����
            if (_instance == null && _init == false)
            {
                _init = true; // unity null ������ ������ ȣ��Ǵ� �� ���� 
                _instance = FindFirstObjectByType<T>();

                if (_instance == null)
                {
                    // T�� Ÿ�� �̸��� ���� ������Ʈ �̸����� ��� (typeof(T))
                    GameObject go = new GameObject($"@{typeof(T)}"); 
                    _instance = go.AddComponent<T>();
                }

                DontDestroyOnLoad(_instance.gameObject);
            }
            return _instance;
        }

    }
}
