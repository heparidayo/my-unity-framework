using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class UI_InventoryPopup : UI_Popup
{
    enum GameObjects
    {
        Content,
    }

    enum Buttons
    {
        DetailButton,
        CloseButton,
    }

    enum Images
    {
        BG,
    }

    enum Texts
    {
        DetailButtonText,
        CloseButtonText,
    }

    // content하위에 item들은 List로 관리
    Transform _content; 
    List<UI_InventoryPopup_Item> _items = new List<UI_InventoryPopup_Item>();

    // 1. 바인드
    protected override void Awake()
    {
        base.Awake();

        BindObjects(typeof(GameObjects));
        BindButtons(typeof(Buttons));
        BindImages(typeof(Images));
        BindTexts(typeof(Texts));

        _content = GetObject((int)GameObjects.Content).transform;

        GetButton((int)Buttons.DetailButton).onClick.AddListener(() =>
        {
            UIManager.Instance.ShowPopupUI<UI_DetailPopup>();
        });

        GetButton((int)Buttons.CloseButton).onClick.AddListener(() =>
        {
            UIManager.Instance.ClosePopupUI();
        });

        SetInfo();
    }

    // 2. 초기 정보 설정
    public void SetInfo()
    {
        _content.DestroyChildren();

        for (int i = 0; i < 10; i++)
        {
            UI_InventoryPopup_Item item = UIManager.Instance.ShowUI<UI_InventoryPopup_Item>();
            item.transform.SetParent(_content); // content에 아이템들 추가

            item.SetInfo(i); // 아이템 정보 설정

            _items.Add(item);
        }
    }

}
