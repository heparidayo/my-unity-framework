using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Newtonsoft.Json;
using System.Collections;


public class DevScene : BaseSecne
{
    protected override void Awake()
    {
        base.Awake();

        SceneType = Define.EScene.DevScene;

        ResourceManager.Instance.LoadAll(); // ��� ���ҽ� �޸𸮷� �ε�
        DataManager.Instance.LoadData();

        SoundManager.Instance.Play2D(Define.ESound.Bgm, "bgm");

        StartCoroutine(CoPlaySound());

        SaveManager.Instance.Load(); // ����� ������ �ε� (������ �ʱ�ȭ)

        SaveManager.Instance.StartAutoSave(); // �ڵ� ���� ����
    }

    IEnumerator CoPlaySound()
    {
        while (true)
        {
            yield return new WaitForSeconds(5);

            SoundManager.Instance.Play3D("explosion", gameObject, 1, 20);
        }
    }
}
