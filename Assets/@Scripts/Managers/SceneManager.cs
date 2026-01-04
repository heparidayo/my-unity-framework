using UnityEngine;

public class SceneManager : Singleton<SceneManager>
{
    private BaseSecne _currentScene; // ���� ��

    // ���� �������� �� ��ȯ
    public BaseSecne CurrentScene
    {
        get
        {
            if (_currentScene == null)
                _currentScene = FindFirstObjectByType<BaseSecne>();

            return _currentScene;
        }
    }

    // ���� �������� ���� Ÿ�� ��ȯ
    public Define.EScene CurrentSceneType
    {
        get
        {
            if (CurrentScene == null)
                return Define.EScene.Unknown;

            return CurrentScene.SceneType;
        }
    }

    // �ٸ� �� �ε�
    public void LoadScene(Define.EScene sceneType)
    {
        string sceneName = sceneType.ToString();
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        _currentScene = null; // ���� ����Ǿ����Ƿ� ���� �� ������ �ʱ�ȭ
    }

}
