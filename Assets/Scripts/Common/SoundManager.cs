using System.Collections.Generic;
using UnityEngine;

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

        [Header("効果音リスト")]
        [SerializeField] private List<SoundData> seList;
        [SerializeField] private AudioSource seSource;

        private Dictionary<string, AudioClip> seDictionary = new Dictionary<string, AudioClip>();

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitDictionary();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void InitDictionary()
        {
            foreach (var data in seList)
            {
                if (!seDictionary.ContainsKey(data.key))
                {
                    seDictionary.Add(data.key, data.clip);
                }
            }
        }

        // 効果音を名前指定で再生する（多重再生に対応したPlayOneShotを使用）
        public void PlaySE(string key, float volume = 1.0f)
        {
            if (seDictionary.TryGetValue(key, out AudioClip clip))
            {
                if (seSource != null && clip != null)
                {
                    seSource.PlayOneShot(clip, volume);
                }
            }
            else
            {
                Debug.LogWarning($"指定されたSEが見つかりません: {key}");
            }
        }
    }
}
