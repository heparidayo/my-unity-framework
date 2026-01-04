using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class SoundManager : Singleton<SoundManager>
{
    private AudioSource[] _audioSources = new AudioSource[(int)Define.ESound.MaxCount];
    private Dictionary<string, AudioClip> _audioClips = new Dictionary<string, AudioClip>();

    private Transform _soundRoot;
    public Transform SoundRoot { get { return Utils.GetRootTransform(ref _soundRoot, "@SoundRoot"); } }
    
    void Awake()
    {
        // ex soundTypeNames = { "Bgm", "Effect", "Voice", "MaxCount" }
        string[] soundTypeNames = System.Enum.GetNames(typeof(Define.ESound));
        for (int i = 0; i < soundTypeNames.Length - 1; i++) // MaxCount 제외 -1
        {
            // 각 사운드 타입별로 GameObject를 생성하고
            // AudioSource 컴포넌트를 추가
            // SoundRoot의 자식으로 설정
            GameObject go = new GameObject { name = soundTypeNames[i] };
            _audioSources[i] = go.AddComponent<AudioSource>();
            go.transform.SetParent(SoundRoot);
        }

        _audioSources[(int)Define.ESound.Bgm].loop = true;
    }

    // key : Resources 폴더 내 오디오 클립 경로
    private AudioClip GetAudioClip(string key)
    {
        if (_audioClips.ContainsKey(key) == false)
        {
            AudioClip audioClip = ResourceManager.Instance.Get<AudioClip>(key);
            _audioClips.Add(key, audioClip);
        }

        return _audioClips[key];
    }

    // pitch는 소리의 속도 조절 (1.0f가 기본값)
    public void Play2D(Define.ESound type, string key, float pitch = 1.0f)
    {
        AudioClip audioClip = GetAudioClip(key);
        Play2D(type, audioClip, pitch);
    }

    // bgm은 루프로 Play2D로 재생 (항상 반복하게 울리는 효과음)
    public void Play2D(Define.ESound type, AudioClip audioClip, float pitch = 1.0f)
    {
        AudioSource audioSource = _audioSources[(int)type];

        if (type == Define.ESound.Bgm)
        {
            if (audioSource.isPlaying)
                audioSource.Stop();

            // --------------------------------------------------------------
            // audioSource.pitch = pitch; // BGM에 피치 변경 필요하면 주석 해제하기
            audioSource.clip = audioClip;
            audioSource.Play();
        }
        else
        {
            // 피치 변경 필요없다면, 그냥 직접 재생하는게 간편
            audioSource.pitch = pitch;
            audioSource.PlayOneShot(audioClip); // 단발성 재생 PlayOneShot
        }
    }

    public void Play3D(string key, GameObject soundObject, float minDistance = 1.0f, float maxDistance = 20.0f, float pitch = 1.0f)
    {
        AudioClip audioClip = GetAudioClip(key);
        Play3D(audioClip, soundObject, minDistance, maxDistance, pitch);
    }

    public void Play3D(AudioClip audioClip, GameObject soundObject, float minDistance = 1.0f, float maxDistance = 20.0f, float pitch = 1.0f)
    {
        // 2D와 달리, 3D 사운드는 특정 위치에서 재생되어야 하므로
        // soundObject(소리가 재생될 위치를 가진 게임 오브젝트)에 AudioSource 컴포넌트를 추가
        AudioSource audioSource = soundObject.GetOrAddComponent<AudioSource>();

        audioSource.clip = audioClip;
        audioSource.spatialBlend = 1.0f; 
        audioSource.minDistance = minDistance;
        audioSource.maxDistance = maxDistance;
        audioSource.rolloffMode = AudioRolloffMode.Linear; // 거리에 따른 소리 감소 방식
        audioSource.pitch = pitch;
        audioSource.Play();
    }

    public void Stop(Define.ESound type)
    {
        AudioSource audioSource = _audioSources[(int)type];
        audioSource.Stop();
    }

    public void Clear()
    {
        foreach (AudioSource audioSource in _audioSources)
            audioSource.Stop();

        _audioClips.Clear();
    }
}
