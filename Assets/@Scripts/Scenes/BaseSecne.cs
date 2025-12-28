using UnityEngine;

// 모든 씬들은 BaseScene을 상속받아 구현한다.
public class BaseSecne : MonoBehaviour
{
    public Define.EScene SceneType { get; protected set; } = Define.EScene.Unknown;

    protected virtual void Awake()
    {   

    }

}
