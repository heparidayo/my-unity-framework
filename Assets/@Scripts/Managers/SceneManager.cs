using UnityEngine;

public class SceneManager : Singleton<SceneManager>
{
    private BaseSecne _currentScene; // 현재 씬

    // 현재 실행중인 씬 반환
    public BaseSecne CurrentScene
    {
        get
        {
            if (_currentScene == null)
                _currentScene = FindFirstObjectByType<BaseSecne>();

            return _currentScene;
        }
    }

    // 현재 실행중인 씬의 타입 반환
    public Define.EScene CurrentSceneType
    {
        get
        {
            if (CurrentScene == null)
                return Define.EScene.Unknown;

            return CurrentScene.SceneType;
        }
    }

    // 다른 씬 로드
    public void LoadScene(Define.EScene sceneType)
    {
        string sceneName = sceneType.ToString();
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        _currentScene = null; // 씬이 변경되었으므로 현재 씬 참조를 초기화
    }

}
