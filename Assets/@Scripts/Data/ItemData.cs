using System;
using UnityEngine;
using System.Collections.Generic;

[Serializable]
public class ItemData
{
    public int TemplateID;
    public int ItemType;
    public string NameTextID;
    public string DescriptionTextID;
    public string IconImageID;
    public string PrefabNameID;
}

[Serializable]
public class ItemDataLoader : IDataLoader<int, ItemData>
{
    public List<ItemData> items = new List<ItemData>();

    public Dictionary<int, ItemData> MakeDict()
    {
        // items�� �ϳ��� ��ȸ�ϸ鼭 Dictionary�� ��ȯ
        Dictionary<int, ItemData> dict = new Dictionary<int, ItemData>();
        foreach (ItemData item in items)
            dict.Add(item.TemplateID, item);
        
        return dict;
    }

    public bool Validate()
    {
        // ���� ���� ����
        // ex: �����ϴ� �������� ���ٸ�? - ��� �ܰ迡�� ������ ������ �����
        return true;
        // throw new NotImplementedException();
    }
}

