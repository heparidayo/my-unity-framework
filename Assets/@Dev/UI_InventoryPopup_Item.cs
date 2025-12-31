using UnityEngine;

public class UI_InventoryPopup_Item : UI_Base
{
    enum Buttons
    {
        UpgradeButton,
    }

    enum Images
    {
    }

    enum Texts
    {
        UpgradeButtonText,
        ItemNameText,
    }

    int _templateID;

    // 1. 바인드
    protected override void Awake()
    {
        base.Awake();

        BindButtons(typeof(Buttons));
        BindImages(typeof(Images));
        BindTexts(typeof(Texts));

        GetButton((int)Buttons.UpgradeButton).onClick.AddListener(() =>
        {
            Debug.Log("Upgrade Button Clicked!");
        });
    }


    // 2. 초기 정보 설정
    public void SetInfo(int templateID)
    {
        _templateID = templateID;
        RefreshUI();
    }

    // 3. 수정된 정보로 갱신
    public void RefreshUI()
    {
        GetText((int)Texts.ItemNameText).text = $"Item {_templateID}";
    }
}
