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
        // items를 하나씩 순회하면서 Dictionary로 변환
        Dictionary<int, ItemData> dict = new Dictionary<int, ItemData>();
        foreach (ItemData item in items)
            dict.Add(item.TemplateID, item);
        
        return dict;
    }

    public bool Validate()
    {
        // 검증 로직 구현
        // ex: 참조하는 프리팹이 없다면? - 빌드 단계에서 에러를 던져서 잡아줌
        return true;
        // throw new NotImplementedException();
    }
}

