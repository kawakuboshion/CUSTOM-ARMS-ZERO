using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio; // AudioMixerを扱うために必須

namespace Common
{
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance { get; private set; }

        [System.Serializable]
        public struct SoundData
        {
            public string key;
            public AudioClip clip;
        }

        [Header("Audio Mixer 設定")]
        [SerializeField] private AudioMixer audioMixer;
        [SerializeField] private string masterVolumeParam = "MasterVolume";
        [SerializeField] private string bgmVolumeParam = "BGMVolume"; // Exposedしたパラメータ名と一致させる
        [SerializeField] private string seVolumeParam = "SEVolume";

        [Header("オーディオソース設定 (Outputに各グループを割り当て済みであること)")]
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioSource seSource;

        [Header("BGM・SEリスト")]
        [SerializeField] private List<SoundData> bgmList;
        [SerializeField] private List<SoundData> seList;

        [Header("Audio Mixer スナップショット設定")]
        [SerializeField] private AudioMixerSnapshot normalSnapshot;   // 通常時のクリアな音質
        [SerializeField] private AudioMixerSnapshot muffledSnapshot;  // ポーズ・タイムスロー中のこもり音質


        private Dictionary<string, AudioClip> bgmDictionary = new Dictionary<string, AudioClip>();
        private Dictionary<string, AudioClip> seDictionary = new Dictionary<string, AudioClip>();

        private Coroutine bgmFadeCoroutine;
        private string currentBgmKey = string.Empty;

        // UIスライダーとの同期用にリニア値（0.0〜1.0）を保持
        public float MasterVolume { get; private set; } = 1.0f;
        public float BgmMasterVolume { get; private set; } = 0.5f;
        public float SeMasterVolume { get; private set; } = 0.5f;

        private const string MasterVolKey = "Option_MasterVolume";
        private const string BgmVolKey = "Option_BgmVolume";
        private const string SeVolKey = "Option_SeVolume";

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitDictionaries();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            // AudioMixerへのパラメータ反映はAwakeではなくStartで行う
            LoadAndApplyVolumes();
        }

        private void InitDictionaries()
        {
            foreach (var data in bgmList)
            {
                if (!bgmDictionary.ContainsKey(data.key)) bgmDictionary.Add(data.key, data.clip);
            }
            foreach (var data in seList)
            {
                if (!seDictionary.ContainsKey(data.key)) seDictionary.Add(data.key, data.clip);
            }
            if (bgmSource != null) bgmSource.loop = true;
        }

        private void LoadAndApplyVolumes()
        {
            float savedMaster = PlayerPrefs.GetFloat(MasterVolKey, 1.0f);
            float savedBgm = PlayerPrefs.GetFloat(BgmVolKey, 0.5f);
            float savedSe = PlayerPrefs.GetFloat(SeVolKey, 0.5f);

            SetMasterVolume(savedMaster);
            SetBgmMasterVolume(savedBgm);
            SetSeMasterVolume(savedSe);
        }

        // マスター全体の音量をAudioMixerへ反映・保存
        public void SetMasterVolume(float linearVolume)
        {
            MasterVolume = Mathf.Clamp01(linearVolume);
            PlayerPrefs.SetFloat(MasterVolKey, MasterVolume);
            PlayerPrefs.Save();

            if (audioMixer != null)
            {
                audioMixer.SetFloat(masterVolumeParam, LinearToDecibel(MasterVolume));
            }
        }

        // BGM音量をAudioMixerへ反映・保存（0.0〜1.0を受け取りデシベルへ変換）
        public void SetBgmMasterVolume(float linearVolume)
        {
            BgmMasterVolume = Mathf.Clamp01(linearVolume);
            PlayerPrefs.SetFloat(BgmVolKey, BgmMasterVolume);
            PlayerPrefs.Save();

            if (audioMixer != null)
            {
                audioMixer.SetFloat(bgmVolumeParam, LinearToDecibel(BgmMasterVolume));
            }
        }

        // SE音量をAudioMixerへ反映・保存（0.0〜1.0を受け取りデシベルへ変換）
        public void SetSeMasterVolume(float linearVolume)
        {
            SeMasterVolume = Mathf.Clamp01(linearVolume);
            PlayerPrefs.SetFloat(SeVolKey, SeMasterVolume);
            PlayerPrefs.Save();

            if (audioMixer != null)
            {
                audioMixer.SetFloat(seVolumeParam, LinearToDecibel(SeMasterVolume));
            }
        }

        // スライダーの値(0.0〜1.0)を人間の聴覚に合ったデシベル(-80dB〜0dB)に変換する数式
        private float LinearToDecibel(float linear)
        {
            // 0をLog10に入れると無限大(-Infinity)になるため、極小値(0.0001f)でクランプして-80dB(無音)にする
            return linear > 0.0001f ? Mathf.Log10(linear) * 20f : -80f;
        }

        // BGM再生（マスター音量はMixer側が担当するため、AudioSource自体は純粋なフェードのみ行う）
        public void PlayBGM(string key, float volume = 1.0f, float fadeDuration = 1.0f)
        {
            if (bgmSource == null) return;
            if (currentBgmKey == key && bgmSource.isPlaying) return;

            if (bgmDictionary.TryGetValue(key, out AudioClip nextClip) && nextClip != null)
            {
                currentBgmKey = key;
                if (bgmFadeCoroutine != null) StopCoroutine(bgmFadeCoroutine);
                bgmFadeCoroutine = StartCoroutine(FadeBGMCoroutine(nextClip, volume, fadeDuration));
            }
        }

        private IEnumerator FadeBGMCoroutine(AudioClip nextClip, float targetVolume, float duration)
        {
            if (bgmSource.isPlaying && duration > 0f)
            {
                float startVol = bgmSource.volume;
                float timer = 0f;
                while (timer < duration * 0.5f)
                {
                    timer += Time.unscaledDeltaTime;
                    bgmSource.volume = Mathf.Lerp(startVol, 0f, timer / (duration * 0.5f));
                    yield return null;
                }
            }

            bgmSource.clip = nextClip;
            bgmSource.volume = 0f;
            bgmSource.Play();

            if (duration > 0f)
            {
                float timer = 0f;
                while (timer < duration * 0.5f)
                {
                    timer += Time.unscaledDeltaTime;
                    bgmSource.volume = Mathf.Lerp(0f, targetVolume, timer / (duration * 0.5f));
                    yield return null;
                }
            }

            bgmSource.volume = targetVolume;
            bgmFadeCoroutine = null;
        }

        public void StopBGM(float fadeDuration = 1.0f)
        {
            if (bgmSource == null || !bgmSource.isPlaying) return;
            currentBgmKey = string.Empty;
            if (bgmFadeCoroutine != null) StopCoroutine(bgmFadeCoroutine);
            bgmFadeCoroutine = StartCoroutine(FadeOutRoutine(fadeDuration));
        }

        private IEnumerator FadeOutRoutine(float duration)
        {
            float startVol = bgmSource.volume;
            float timer = 0f;
            while (timer < duration)
            {
                timer += Time.unscaledDeltaTime;
                bgmSource.volume = Mathf.Lerp(startVol, 0f, timer / duration);
                yield return null;
            }
            bgmSource.Stop();
            bgmSource.volume = 0f;
            bgmFadeCoroutine = null;
        }

        // SE再生
        public void PlaySE(string key, float volume = 1.0f)
        {
            if (seDictionary.TryGetValue(key, out AudioClip clip) && clip != null && seSource != null)
            {
                seSource.PlayOneShot(clip, volume);
            }
        }
        
        // 音質スナップショットを滑らかに切り替えるメソッド
        public void SetMuffledSnapshot(bool isMuffled, float transitionTime = 0.25f)
        {
            if (normalSnapshot == null || muffledSnapshot == null) return;

            if (isMuffled)
            {
                // 指定時間かけてこもった音へ移行（Time.timeScaleの影響を受けずに遷移します）
                muffledSnapshot.TransitionTo(transitionTime);
            }
            else
            {
                // 指定時間かけてクリアな音へ戻す
                normalSnapshot.TransitionTo(transitionTime);
            }
        }
    }
}
