using System;
using UnityEngine;
using System.Collections.Generic;

[Serializable]
public class TextData
{
    public string TemplateID; // HELLO - 키 값은 가독성 좋게 영어 대문자 권장 사용
    public string KOR; // 안녕하세요
    public string ENG; // Hello
}

[Serializable]
public class TextDataLoader : IDataLoader<string, TextData>
{
    public List<TextData> texts = new List<TextData>();

    public Dictionary<string, TextData> MakeDict()
    {
        Dictionary<string, TextData> dict = new Dictionary<string, TextData>();
        foreach (TextData item in texts)
            dict.Add(item.TemplateID, item);

        return dict;
    }

    public bool Validate()
    {
        return true;
    }
}
