using Newtonsoft.Json;
using System.Collections;
using System.IO;
using UnityEngine;

// 게임의 상태는 GameManager에서 관리한다.  ~~> 직렬화가 필요
// SaveManager는 GameManager의 GameData를 파일로 저장만 한다.
public class SaveManager : Singleton<SaveManager>
{
    // 1. 저장 파일명과 경로 설정
    private const string SAVE_FILE_NAME = "GameData.json";
    public static string SavePath => Path.Combine(Application.persistentDataPath, SAVE_FILE_NAME);

    private const float AUTO_SAVE_INTERVAL = 10f; // 자동 저장 시간 config에 따로 저장
    private Coroutine _coAutoSave;

    #region AutoSave
    // --- 코루틴으로 자동 저장 기능 구현 ---
    public void StartAutoSave()
    {
        StopAutoSave();

        if (_coAutoSave == null)
        {
            _coAutoSave = StartCoroutine(CoAutoSave());
            Debug.Log($"SaveManager: Auto-save started (interval: {AUTO_SAVE_INTERVAL}s)");
        }
    }

    public void StopAutoSave()
    {
        if (_coAutoSave != null)
        {
            StopCoroutine(_coAutoSave);
            _coAutoSave = null;
            Debug.Log("SaveManager: Auto-save stopped");
        }
    }

    private IEnumerator CoAutoSave()
    {
        WaitForSeconds wait = new WaitForSeconds(AUTO_SAVE_INTERVAL);

        while (true)
        {
            Save();
            yield return wait;
        }
    }
    #endregion

    public void Save()
    {
        GameData gameData = GameManager.Instance.GameData;
        if (gameData == null)
        {
            Debug.Log("SaveManager: GameData is null, cannot save.");
            return;
        }

        string json = JsonConvert.SerializeObject(gameData); // 직렬화
        File.WriteAllText(SavePath, json);
        Debug.Log($"SaveManager: Game saved to {SavePath}");
    }

    public void Load()
    {
        if (File.Exists(SavePath) == false)
        {
            Debug.Log("SaveManager: No save file found. Starting with default data.");
            Reset(); // 게임 첫 실행 시 기본 데이터로 초기화
            return;
        }

        string json = File.ReadAllText(SavePath);
        GameManager.Instance.GameData = JsonConvert.DeserializeObject<GameData>(json);
        Debug.Log($"SaveManager: Game loaded from {SavePath}");
    }

    public void Reset()
    {
        GameData gameData = new GameData()
        {
            Gold = DataManager.Instance.GameConfig.InitialGold,
            Level = DataManager.Instance.GameConfig.InitialLevel
        };

        GameManager.Instance.GameData = gameData;
        Save(); // 첫 실행 시 초기화 후 저장
    }

    public void Delete()
    {
        if (File.Exists(SavePath) == false)
        {
            Debug.LogWarning("SaveManager: No save file to delete.");
            return;
        }

        File.Delete(SavePath);
        Debug.Log("SaveManager: Save file deleted.");
    }
}
