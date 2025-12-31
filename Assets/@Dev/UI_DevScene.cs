using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_DevScene : UI_Scene
{
    enum Buttons
    {
        InfoButton,
    }

    enum Images
    {
        BG,
    }

    enum Texts
    {
        PlayerName,
        InfoButtonText,
    }

    protected override void Awake()
    {
        base.Awake();

        BindButtons(typeof(Buttons));
        BindImages(typeof(Images));
        BindTexts(typeof(Texts));

        GetButton((int)Buttons.InfoButton).onClick.AddListener(() =>
        {
            UIManager.Instance.ShowPopupUI<UI_InventoryPopup>();
        });


    }
}
