using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScene : BaseSecne
{
    protected override void Awake()
    {
        base.Awake();

        SceneType = Define.EScene.LoadingScene;

        ResourceManager.Instance.LoadAll(OnProgress, OnComplete);
    }

    void OnProgress(float value)
    {
        Debug.Log($"Loading Progress: {value * 100}%");
    }

    void OnComplete()
    {
        Debug.Log("Loading Complete!");
        DataManager.Instance.LoadData(); // 리로스 매니저가 수행이 완료된 후 데이터 매니저의 데이터를 로드
        SceneManager.Instance.LoadScene(Define.EScene.DevScene);
    }
}