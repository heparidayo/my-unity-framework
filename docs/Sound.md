# Sound

2D/3D 사운드 관리 시스템입니다.

[메인으로 돌아가기](./README.md)

---

## 개요

### 사운드 타입

| 타입 | 설명 | 특징 |
|------|------|------|
| `Bgm` | 배경 음악 | Loop, 1개만 재생 |
| `Effect` | 효과음 | 단발성, 중첩 가능 |

### 구조

```
@SoundRoot
├── Bgm (AudioSource)
└── Effect (AudioSource)
```

---

## SoundManager

사운드를 관리하는 싱글톤 매니저입니다.

> `Assets/@Scripts/Managers/SoundManager.cs`

### 2D 사운드 메서드

| 메서드 | 설명 |
|--------|------|
| `Play2D(ESound type, string key, float pitch)` | 키로 2D 사운드 재생 |
| `Play2D(ESound type, AudioClip clip, float pitch)` | 클립으로 2D 사운드 재생 |
| `Stop(ESound type)` | 특정 타입 사운드 정지 |

### 3D 사운드 메서드

| 메서드 | 설명 |
|--------|------|
| `Play3D(string key, GameObject obj, ...)` | 키로 3D 사운드 재생 |
| `Play3D(AudioClip clip, GameObject obj, ...)` | 클립으로 3D 사운드 재생 |

### 기타 메서드

| 메서드 | 설명 |
|--------|------|
| `Clear()` | 모든 사운드 정지 및 캐시 정리 |

---

## 사운드 타입 정의

> `Assets/@Scripts/Utils/Define.cs`

```csharp
public enum ESound
{
    Bgm,
    Effect,
    // Voice,  // 필요 시 추가
    MaxCount   // 항상 마지막에 위치
}
```

---

## 사용 예시

### BGM 재생

```csharp
// 배경 음악 재생 (루프)
SoundManager.Instance.Play2D(Define.ESound.Bgm, "BgmMain");

// BGM 변경 (자동으로 이전 BGM 정지)
SoundManager.Instance.Play2D(Define.ESound.Bgm, "BgmBattle");

// BGM 정지
SoundManager.Instance.Stop(Define.ESound.Bgm);
```

### 효과음 재생

```csharp
// 효과음 재생 (단발성)
SoundManager.Instance.Play2D(Define.ESound.Effect, "SfxClick");

// 피치 조절 (속도 변경)
SoundManager.Instance.Play2D(Define.ESound.Effect, "SfxHit", pitch: 1.2f);
```

### 3D 사운드 재생

```csharp
// 특정 오브젝트 위치에서 3D 사운드 재생
SoundManager.Instance.Play3D("SfxExplosion", enemy.gameObject);

// 거리 설정
SoundManager.Instance.Play3D(
    "SfxFootstep", 
    player.gameObject,
    minDistance: 1.0f,   // 최대 볼륨 거리
    maxDistance: 20.0f   // 들리지 않는 거리
);
```

---

## Resources 폴더 구조

```
Assets/Resources/
└── Sounds/
    ├── Bgm/
    │   ├── BgmMain.mp3
    │   └── BgmBattle.mp3
    └── Sfx/
        ├── SfxClick.wav
        ├── SfxHit.wav
        └── SfxExplosion.wav
```

---

## 3D 사운드 설정

### 파라미터

| 파라미터 | 기본값 | 설명 |
|----------|--------|------|
| `minDistance` | 1.0f | 최대 볼륨으로 들리는 거리 |
| `maxDistance` | 20.0f | 소리가 들리지 않는 거리 |
| `spatialBlend` | 1.0f | 3D 사운드 (0=2D, 1=3D) |
| `rolloffMode` | Linear | 거리에 따른 감쇠 방식 |

---

## 새 사운드 타입 추가

### 1. Define.cs에 타입 추가

```csharp
public enum ESound
{
    Bgm,
    Effect,
    Voice,     // 추가
    MaxCount
}
```

### 2. 자동으로 AudioSource 생성됨

SoundManager.Awake()에서 enum 기반으로 자동 생성:

```csharp
void Awake()
{
    string[] soundTypeNames = System.Enum.GetNames(typeof(Define.ESound));
    for (int i = 0; i < soundTypeNames.Length - 1; i++) // MaxCount 제외
    {
        GameObject go = new GameObject { name = soundTypeNames[i] };
        _audioSources[i] = go.AddComponent<AudioSource>();
        go.transform.SetParent(SoundRoot);
    }
}
```

결과:
```
@SoundRoot
├── Bgm (AudioSource)
├── Effect (AudioSource)
└── Voice (AudioSource)  <- 자동 생성
```

---

## 씬 전환 시 처리

```csharp
public class LoadingScene : BaseSecne
{
    void OnSceneChange()
    {
        // 모든 사운드 정지 및 캐시 정리
        SoundManager.Instance.Clear();
    }
}
