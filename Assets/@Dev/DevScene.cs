using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Newtonsoft.Json;


public class DevScene : BaseSecne
{
    protected override void Awake()
    {
        base.Awake();

        SceneType = Define.EScene.DevScene;

        // TODO
        // GameObject playerPrefab = ResourceManager.Instance.Get<GameObject>("Player");

        ResourceManager.Instance.Instantiate("Player");

        Debug.Log("데이터 읽어와보기!!!");
        // 리소스 매니저로 로드가 완료되었으면, 이런식으로 사용 가능
        foreach (var item in DataManager.Instance.ItemDict.Values)
            Debug.Log($"Item TemplateID: {item.TemplateID}, NameTextID: {item.NameTextID}");

    }
}
