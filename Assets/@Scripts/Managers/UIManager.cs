using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : Singleton<UIManager>
{
    // UI 관리용 최상위 GameObject
    Transform _root;
    Transform Root
    {
        get
        {
            if (_root == null)
                _root = new GameObject("@UI_Root").transform;

            return _root;
        }
    }

    #region Scene UI
    // Scene UI는 1개만 존재
    private UI_Scene _sceneUI;
    public UI_Scene SceneUI
    {
        get
        {
            if (_sceneUI)
                _sceneUI = FindFirstObjectByType<UI_Scene>();

            return _sceneUI;
        }
    }

    // 화면에 UI를 띄우는 함수
    public T ShowSceneUI<T>(string name = null) where T : UI_Scene
    {
        if (_sceneUI != null)
            return _sceneUI as T; // 이미 존재하면 캐스팅 후 반환

        if (string.IsNullOrEmpty(name))
            name = typeof(T).Name; // 이름이 없으면 타입 이름으로 설정

        T sceneUI = FindFirstObjectByType<T>(); // 씬에서 해당 타입의 UI를 찾음 
        if (sceneUI == null)
        {
            GameObject go = ResourceManager.Instance.Instantiate(name);
            sceneUI = Utils.GetOrAddComponent<T>(go);
        }

        sceneUI.transform.SetParent(Root); // 새UI -> @UI_Root

        _sceneUI = sceneUI;

        return sceneUI;
    }
    #endregion

    #region Popup UI
    // @UI_Root -> @PopupRoot
    Transform _popupRoot;
    Transform PopupRoot
    {
        get
        {
            if (_popupRoot == null)
            {
                GameObject go = new GameObject("@PopupRoot");
                go.transform.SetParent(Root);
                _popupRoot = go.transform;
            }
            return _popupRoot;
        }
    }

    // 한번 노출한 팝업은 메모리에 Dictionary로 보관
    private int _popupOrder = 100;
    private Stack<UI_Popup> _popupStack = new Stack<UI_Popup>();
    private Dictionary<string, UI_Popup> _popups = new Dictionary<string, UI_Popup>();

    public T ShowPopupUI<T>(string name = null) where T : UI_Popup
    {
        // 메모리에 캐싱된 팝업 체크
        if (string.IsNullOrEmpty(name))
            name = typeof(T).Name;

        // 메모리에 없으면 생성 후 캐싱
        if (_popups.TryGetValue(name, out UI_Popup popup) == false)
        {
            GameObject go = ResourceManager.Instance.Instantiate(name);
            popup = Utils.GetOrAddComponent<T>(go);
            _popups[name] = popup;
        }

        // 팝업 스택에 추가
        _popupStack.Push(popup);

        // Root에 추가 & 활성화 & sorting order 설정
        popup.transform.SetParent(PopupRoot);
        popup.gameObject.SetActive(true);
        _popupOrder++;

        // Canvas의 sorting order 설정
        popup.GetComponent<Canvas>().sortingOrder = _popupOrder;

        return popup as T;
    }

    public T GetLastPopupUI<T>() where T : UI_Popup
    {
        if (_popupStack.Count == 0)
            return null;

        return _popupStack.Peek() as T; // Peek()는 스택의 최상단 요소를 반환
    }

    public void ClosePopupUI()
    {
        if (_popupStack.Count == 0)
            return;

        UI_Popup popup = _popupStack.Pop();
        popup.gameObject.SetActive(false);
        _popupOrder--;
    }

    public void CloseAllPopupUI()
    {
        while (_popupStack.Count > 0)
            ClosePopupUI();
    }

    #endregion

    // 반환형 T인 UI 표시 함수
    public T ShowUI<T>(string name = null) where T : UI_Base
    {
        if (string.IsNullOrEmpty(name))
            name = typeof(T).Name;

        GameObject go = ResourceManager.Instance.Instantiate(name);

        return go.GetOrAddComponent<T>();
    }

    public void Clear()
    {
        CloseAllPopupUI();
        _popups.Clear(); // 메모리 캐싱된 팝업들 모두 제거

        Root.DestroyChildren(); // @UI_Root의 모든 자식들 제거

        _sceneUI = null;
    }
}
