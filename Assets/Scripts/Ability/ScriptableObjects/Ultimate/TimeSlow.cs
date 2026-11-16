using Common;
using UnityEngine;

namespace Ability
{
    [CreateAssetMenu(fileName = "TimeSlow", menuName = "ScriptableObject/Ability/Ultimate/TimeSlow")]
    public class TimeSlowUltData : AbilityData
    {
        [Header("タイムスロー設定")]
        [Tooltip("敵と弾の速度倍率（0.2なら20%の速度に減速）")]
        [Range(0.05f, 0.8f)]
        [SerializeField] private float slowFactor = 0.25f;

        [Tooltip("減速効果の持続時間（秒）")]
        [SerializeField] private float duration = 5f;

        public override void Execute(GameObject user)
        {
            SoundManager.Instance.PlaySE("TimeSlow");
            TimeSlowManager.Instance.ActivateSlow(slowFactor, duration);
        }
    }
}
