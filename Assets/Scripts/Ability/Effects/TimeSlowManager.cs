using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

namespace Ability
{
    public class TimeSlowManager : MonoBehaviour
    {
        public static TimeSlowManager Instance { get; private set; }

        [SerializeField] private VisualEffect timeSlowVfx;

        private const float DefaultFixedDeltaTime = 0.02f;
        private Coroutine slowCoroutine;

        // 基本のゲーム速度（通常1.0f、タイムスロー中は0.25fなど）
        private static float baseTimeScale = 1.0f;
        // ポーズ状態かどうか
        public static bool IsPaused { get; private set; } = false;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                baseTimeScale = 1.0f;
                IsPaused = false;
                ApplyTimeScale();
                timeSlowVfx.gameObject.SetActive(false);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void OnDestroy()
        {
            // シーン破棄時は必ずすべてリセット
            baseTimeScale = 1.0f;
            IsPaused = false;
            ApplyTimeScale();
            if (Instance == this) Instance = null;
        }

        // ポーズの切り替え（PauseUIControllerから呼ばれる）
        public static void SetPaused(bool paused)
        {
            IsPaused = paused;
            ApplyTimeScale();
        }

        // タイムスローの開始（TimeSlowUltDataから呼ばれる）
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
            baseTimeScale = slowFactor;
            ApplyTimeScale();

            timeSlowVfx.gameObject.SetActive(true);

            // ポーズ中（IsPaused == true）はタイムスローの残り時間も進まないように待機する
            float elapsed = 0f;
            while (elapsed < duration)
            {
                if (!IsPaused)
                {
                    elapsed += Time.unscaledDeltaTime;
                }
                yield return null;
            }

            timeSlowVfx.gameObject.SetActive(false);
            baseTimeScale = 1.0f;
            ApplyTimeScale();
            slowCoroutine = null;
        }

        private static void ApplyTimeScale()
        {
            if (IsPaused)
            {
                Time.timeScale = 0f;
            }
            else
            {
                Time.timeScale = baseTimeScale;
                Time.fixedDeltaTime = DefaultFixedDeltaTime * baseTimeScale;
            }

            // ポーズ中 または タイムスロー中 のいずれかであればBGMをこもらせる
            bool shouldMuffle = IsPaused || (baseTimeScale < 0.99f);
            if (Common.SoundManager.Instance != null)
            {
                // ポーズ時は素早く(0.15秒)、タイムスロー時は少し余韻を持たせて(0.3秒)切り替え
                float transitionTime = IsPaused ? 0.15f : 0.3f;
                Common.SoundManager.Instance.SetMuffledSnapshot(shouldMuffle, transitionTime);
            }
        }

        public void ResetTimeScale()
        {
            Time.timeScale = 1.0f;
            Time.fixedDeltaTime = DefaultFixedDeltaTime;
        }
    }
}
