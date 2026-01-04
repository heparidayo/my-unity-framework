using UnityEditor;
using UnityEngine;
using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Linq;

public class DataTransformer : EditorWindow
{
#if UNITY_EDITOR
    [MenuItem("Tools/ParseExcel %#K")] // Ctrl/Cmd + Shift + K
    public static void ParseExcelDataToJson()
    {
        // 각 데이터 타입별로 CSV -> JSON 변환 호출
        // 사용법: ParseExcelDataToJson<LoaderType, DataType>("FilenameWithoutExtension");
        ParseExcelDataToJson<ItemDataLoader, ItemData>("Item");
        ParseExcelDataToJson<TextDataLoader, TextData>("Text");

        Debug.Log("CSV to JSON 변환 완료!");
    }

    private static void ParseExcelDataToJson<Loader, LoaderData>(string filename) where Loader : new()
    {
        // CSV 파일 경로
        string csvPath = $"{Application.dataPath}/@ExcelData/{filename}Data.csv";
        // JSON 출력 경로
        string jsonPath = $"{Application.dataPath}/Resources/Data/JsonData/{filename}Data.json";

        // 폴더가 없으면 생성
        string jsonDir = Path.GetDirectoryName(jsonPath);
        if (!Directory.Exists(jsonDir))
            Directory.CreateDirectory(jsonDir);

        if (!File.Exists(csvPath))
        {
            Debug.LogError($"CSV 파일을 찾을 수 없습니다: {csvPath}");
            return;
        }

        try
        {
            // CSV 파일 파싱
            List<Dictionary<string, string>> csvData = ParseCsvFile(csvPath);

            if (csvData == null || csvData.Count == 0)
            {
                Debug.LogWarning($"CSV 파일에 데이터가 없습니다: {filename}");
                return;
            }

            // LoaderData 타입의 필드 정보 가져오기
            Type loaderDataType = typeof(LoaderData);
            FieldInfo[] fields = loaderDataType.GetFields(BindingFlags.Public | BindingFlags.Instance);

            // 데이터를 LoaderData 객체 리스트로 변환
            List<LoaderData> dataList = new List<LoaderData>();

            foreach (var row in csvData)
            {
                LoaderData data = Activator.CreateInstance<LoaderData>();

                foreach (var field in fields)
                {
                    if (row.TryGetValue(field.Name, out string value))
                    {
                        object convertedValue = ConvertValue(value, field.FieldType);
                        field.SetValue(data, convertedValue);
                    }
                }

                dataList.Add(data);
            }

            // Loader 객체 생성 및 데이터 설정
            Loader loader = new Loader();
            
            // Loader에서 List 필드 찾기 (items, datas 등)
            FieldInfo listField = typeof(Loader).GetFields(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(f => f.FieldType == typeof(List<LoaderData>));

            if (listField != null)
            {
                listField.SetValue(loader, dataList);
            }

            // JSON으로 변환 및 저장
            string json = JsonUtility.ToJson(loader, true);
            File.WriteAllText(jsonPath, json, Encoding.UTF8);

            Debug.Log($"[{filename}] CSV -> JSON 변환 완료: {jsonPath}");
        }
        catch (Exception e)
        {
            Debug.LogError($"CSV 파싱 오류 ({filename}): {e.Message}\n{e.StackTrace}");
        }

        AssetDatabase.Refresh();
    }

    /// <summary>
    /// CSV 파일을 파싱하여 Dictionary 리스트로 반환
    /// </summary>
    private static List<Dictionary<string, string>> ParseCsvFile(string filePath)
    {
        List<Dictionary<string, string>> result = new List<Dictionary<string, string>>();

        string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

        if (lines.Length < 2)
            return result;

        // 첫 번째 행은 헤더 (필드명)
        string[] headers = ParseCsvLine(lines[0]);

        // 두 번째 행부터 데이터
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            
            // 빈 줄 스킵
            if (string.IsNullOrEmpty(line))
                continue;

            string[] values = ParseCsvLine(line);
            Dictionary<string, string> rowData = new Dictionary<string, string>();

            for (int j = 0; j < headers.Length; j++)
            {
                string header = headers[j].Trim();
                if (!string.IsNullOrEmpty(header))
                {
                    string value = j < values.Length ? values[j] : "";
                    rowData[header] = value;
                }
            }

            // 빈 행 스킵
            if (rowData.Values.Any(v => !string.IsNullOrEmpty(v)))
            {
                result.Add(rowData);
            }
        }

        return result;
    }

    /// <summary>
    /// CSV 한 줄을 파싱 (따옴표로 감싸진 값과 쉼표 처리)
    /// </summary>
    private static string[] ParseCsvLine(string line)
    {
        List<string> values = new List<string>();
        StringBuilder currentValue = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (inQuotes)
            {
                if (c == '"')
                {
                    // 연속된 따옴표는 이스케이프된 따옴표
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        currentValue.Append('"');
                        i++; // 다음 따옴표 스킵
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    currentValue.Append(c);
                }
            }
            else
            {
                if (c == '"')
                {
                    inQuotes = true;
                }
                else if (c == ',')
                {
                    values.Add(currentValue.ToString().Trim());
                    currentValue.Clear();
                }
                else
                {
                    currentValue.Append(c);
                }
            }
        }

        // 마지막 값 추가
        values.Add(currentValue.ToString().Trim());

        return values.ToArray();
    }

    /// <summary>
    /// 문자열 값을 지정된 타입으로 변환
    /// </summary>
    private static object ConvertValue(string value, Type targetType)
    {
        if (string.IsNullOrEmpty(value))
        {
            if (targetType == typeof(string))
                return "";
            if (targetType.IsValueType)
                return Activator.CreateInstance(targetType);
            return null;
        }

        try
        {
            if (targetType == typeof(int))
                return int.Parse(value);
            if (targetType == typeof(float))
                return float.Parse(value);
            if (targetType == typeof(double))
                return double.Parse(value);
            if (targetType == typeof(bool))
                return value == "1" || value.ToLower() == "true";
            if (targetType == typeof(long))
                return long.Parse(value);
            if (targetType == typeof(string))
                return value;

            return Convert.ChangeType(value, targetType);
        }
        catch
        {
            Debug.LogWarning($"값 변환 실패: '{value}' -> {targetType.Name}");
            if (targetType.IsValueType)
                return Activator.CreateInstance(targetType);
            return null;
        }
    }
#endif
}
