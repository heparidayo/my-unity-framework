using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// 모든 UI는 참조/연동을 위해 UI_Base를 상속받는다
public class UI_Base : MonoBehaviour
{
    protected Dictionary<Type, Object[]> _objects = new Dictionary<Type, Object[]>();

    protected virtual void Awake()
    {
        // EventSystem이 씬에 없으면 생성 (버튼 먹통 현상 방지)
        if (Object.FindAnyObjectByType<EventSystem>() == null)
            ResourceManager.Instance.Instantiate("EventSystem");

    }

    // 헬퍼 함수들
    protected void BindObjects(Type type) { Bind<GameObject>(type); }
    protected void BindImages(Type type) { Bind<Image>(type); }
    protected void BindTexts(Type type) { Bind<TMP_Text>(type); }
    protected void BindButtons(Type type) { Bind<Button>(type); }

    protected GameObject GetObject(int idx) { return Get<GameObject>(idx); }
    protected Image GetImage(int idx) { return Get<Image>(idx); }
    protected TMP_Text GetText(int idx) { return Get<TMP_Text>(idx); }
    protected Button GetButton(int idx) { return Get<Button>(idx); }

    // type을 건내주면, C#의 reflection 기능을 이용
    // 1. enum에 정의된 이름들을 names 배열에 복원 { Button: "PlayerName", "InfoButtonText" }
    // 2. names 배열을 돌며, 해당 이름을 가진 자식 오브젝트를 찾아서 objects 배열에 저장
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

        _objects.Add(typeof(T), objects); // Type을 key로, objects[]을 value로 딕셔너리에 저장
    }

    // 필요한 오브젝트 Get<T>(idx)로 꺼내오기
    protected T Get<T>(int idx) where T : Object
    {
        if (_objects.TryGetValue(typeof(T), out Object[] objects) == false)
            return null;

        return objects[idx] as T; // 형 변환
    }
}
