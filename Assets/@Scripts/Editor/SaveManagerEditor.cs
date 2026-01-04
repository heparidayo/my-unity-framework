using System.IO;
using UnityEditor;
using UnityEngine;

public class SaveManagerEditor : EditorWindow
{
#if UNITY_EDITOR

    // 유니티 메뉴에 "Tools/Delete Save File" 항목 추가
    [MenuItem("Tools/DeleteSaveFile %#L")] // Ctrl+Shift+L
    public static void DeleteSaveFile()
    {
        if (File.Exists(SaveManager.SavePath))
        {
            File.Delete(SaveManager.SavePath);
            Debug.Log($"Save File Deleted : {SaveManager.SavePath}");
        }
        else
        {
            Debug.Log("No Save File Found");
        }
    }
#endif
}
