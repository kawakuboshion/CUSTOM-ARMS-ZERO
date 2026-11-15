using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

namespace Ability
{
    public class TimeSlowManager : MonoBehaviour
    {
        public static TimeSlowManager Instance { get; private set; }
        [SerializeField] private VisualEffect timeSlowVfx; // プレイヤーやマネージャーに配置したVFX

        private const float DefaultFixedDeltaTime = 0.02f;
        private Coroutine slowCoroutine;

        // 現在タイムスロー中かどうかを外部から確認できるプロパティ
        public static bool IsSlowActive => Time.timeScale < 1.0f;

        private void Awake()
        {
            if (Instance == null)
            {
                timeSlowVfx.gameObject.SetActive(false);
                Instance = this;
            }
            else
            {
                TimeSlowManager.Instance.timeSlowVfx.gameObject.SetActive(false);
                Destroy(gameObject);
            }
        }

        private void OnDestroy()
        {
            // シーン遷移時や破棄時に必ず通常の時間速度へ戻す（ポーズ画面等との競合防止）
            ResetTimeScale();
            if (Instance == this) Instance = null;
        }

        public void ActivateSlow(float slowFactor, float duration)
        {
            if (slowCoroutine != null)
            {
                StopCoroutine(slowCoroutine);
            }
            slowCoroutine = StartCoroutine(SlowRoutine(slowFactor, duration));
        }

        private IEnumerator SlowRoutine(float slowFactor, float duration)
        {
            // 1. 時間速度と物理演算の更新間隔を同時に下げる（ガタつき防止）
            Time.timeScale = slowFactor;
            Time.fixedDeltaTime = DefaultFixedDeltaTime * slowFactor;

            if (timeSlowVfx != null) timeSlowVfx.gameObject.SetActive(true);

            // 2. スローの影響を受けない実時間（Realtime）で待機
            yield return new WaitForSecondsRealtime(duration);

            if (timeSlowVfx != null) timeSlowVfx.gameObject.SetActive(false);

            // 3. 元の時間速度に戻す
            ResetTimeScale();
            slowCoroutine = null;
        }

        public void ResetTimeScale()
        {
            Time.timeScale = 1.0f;
            Time.fixedDeltaTime = DefaultFixedDeltaTime;
        }
    }
}
