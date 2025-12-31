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

        ResourceManager.Instance.LoadAll(); // 모든 리소스 메모리로 로드

        // UI
        UIManager.Instance.ShowSceneUI<UI_DevScene>();
    }
}
