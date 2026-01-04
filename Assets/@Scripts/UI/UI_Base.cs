using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// ��� UI�� ����/������ ���� UI_Base�� ��ӹ޴´�
public class UI_Base : MonoBehaviour
{
    protected Dictionary<Type, Object[]> _objects = new Dictionary<Type, Object[]>();

    protected virtual void Awake()
    {
        // EventSystem�� ���� ������ ���� (��ư ���� ���� ����)
        if (Object.FindAnyObjectByType<EventSystem>() == null)
            ResourceManager.Instance.Instantiate("EventSystem");
    }

    protected virtual void Start()
    {
        RefreshUI();
    }

    protected virtual void OnEnable()
    {
        EventManager.Instance.AddEvent(Define.EEventType.LanguageChanged, RefreshUI);
    }

    protected virtual void OnDisable()
    {
        EventManager.Instance.RemoveEvent(Define.EEventType.LanguageChanged, RefreshUI);
    }

    public virtual void RefreshUI()
    {

    }

    // ���� �Լ���
    protected void BindObjects(Type type) { Bind<GameObject>(type); }
    protected void BindImages(Type type) { Bind<Image>(type); }
    protected void BindTexts(Type type) { Bind<TMP_Text>(type); }
    protected void BindButtons(Type type) { Bind<Button>(type); }

    protected GameObject GetObject(int idx) { return Get<GameObject>(idx); }
    protected Image GetImage(int idx) { return Get<Image>(idx); }
    protected TMP_Text GetText(int idx) { return Get<TMP_Text>(idx); }
    protected Button GetButton(int idx) { return Get<Button>(idx); }

    // type�� �ǳ��ָ�, C#�� reflection ����� �̿�
    // 1. enum�� ���ǵ� �̸����� names �迭�� ���� { Button: "PlayerName", "InfoButtonText" }
    // 2. names �迭�� ����, �ش� �̸��� ���� �ڽ� ������Ʈ�� ã�Ƽ� objects �迭�� ����
    protected void Bind<T>(Type type) where T : Object
    {
        string[] names = Enum.GetNames(type); // 1
        Object[] objects = new Object[names.Length]; 

        for (int i = 0; i < names.Length; i++) // 2
        {
            if (typeof(T) == typeof(GameObject))
                objects[i] = Utils.FindChildGameObject(gameObject, names[i], true);
            else
                objects[i] = Utils.FindChildComponent<T>(gameObject, names[i], true);

            if (objects[i] == null)
                Debug.Log($"Failed to bind! {names[i]}");
        }

        _objects.Add(typeof(T), objects); // Type�� key��, objects[]�� value�� ��ųʸ��� ����
    }

    // �ʿ��� ������Ʈ Get<T>(idx)�� ��������
    protected T Get<T>(int idx) where T : Object
    {
        if (_objects.TryGetValue(typeof(T), out Object[] objects) == false)
            return null;

        return objects[idx] as T; // �� ��ȯ
    }
}
