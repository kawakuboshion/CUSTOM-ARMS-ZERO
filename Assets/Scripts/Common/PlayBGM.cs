using UnityEngine;

namespace Common
{
    public class PlayBGM : MonoBehaviour
    {
        [SerializeField] private string bgmKey;
        public void Start()
        {
            SoundManager.Instance.PlayBGM(bgmKey);
        }
    }
}
