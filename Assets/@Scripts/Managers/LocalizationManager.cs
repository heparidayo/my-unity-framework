using TMPro;
using UnityEngine;
using static Define;

public class LocalizationManager : Singleton<LocalizationManager>
{
    private ELanguage _currentLanguage = ELanguage.KOR; 
    public ELanguage CurrentLanguage
    {
        get { return _currentLanguage; }
        set
        {
            _currentLanguage = value;
            _currentFontAsset = null; // 언어 변경 시 폰트 자산 초기화
            EventManager.Instance.TriggerEvent(EEventType.LanguageChanged); // 이벤트 (구독자들에게 알림) 트리거
        }
    }

    private TMP_FontAsset _currentFontAsset;
    public TMP_FontAsset CurrentFontAsset
    {
        get
        { 
            if (_currentFontAsset == null)
                _currentFontAsset = DataManager.Instance.LocalizationConfig.GetFontAsset(_currentLanguage);

            return _currentFontAsset;
        }
    }

    public string GetLocalizedText(string templateID)
    {
        if (DataManager.Instance.TextDict.TryGetValue(templateID, out TextData textData))
        {
            return _currentLanguage switch
            {
                ELanguage.KOR => textData.KOR,
                ELanguage.ENG => textData.ENG,
                _ => textData.KOR, // 기본적으로 한글어 반환
            };
        }

        Debug.LogWarning($"LocalizationManager: Text key not found: {templateID}");
        return string.Empty;
    }
}
