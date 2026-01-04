using UnityEngine;

public class ObjectBase : MonoBehaviour
{
    public bool Pooling { get; set; } = false;

    public virtual void Awake()
    {
        Init(); // ���� 1���� ������ �ʱ�ȭ
    }

    public virtual void Init()
    {

    }
}
