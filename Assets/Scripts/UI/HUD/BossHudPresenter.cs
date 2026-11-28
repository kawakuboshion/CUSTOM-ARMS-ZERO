using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Enemy;
using Common;

namespace UI.HUD
{
    public class BossHudPresenter : MonoBehaviour
    {
        [Header("WARNING アラート演出用UI")]
        [SerializeField] private GameObject warningPanel;      // 赤い帯や「WARNING!!」文字の親パネル
        [SerializeField] private CanvasGroup warningCanvasGroup; // 点滅アニメーション用
        [SerializeField] private float warningDuration = 3.0f;   // 警告を表示する秒数
        [SerializeField] private string warningSeKey = "WarningAlarmSE";
        [SerializeField] private string bossBgmKey = "Boss_BGM";

        [Header("画面上部のボスHPバーUI")]
        [SerializeField] private GameObject bossHpBarPanel;    // HPバー全体の親パネル
        [SerializeField] private TMP_Text bossNameText;        // ボスの名前表示
        [SerializeField] private Image hpFillImage;            // HPゲージ本体（Image Type = Filled）
        [SerializeField] private Image hpDamageDelayImage;     // 遅れて減る赤いダメージ演出ゲージ（任意）

        private EnemyStatus currentBoss;
        private float targetFillAmount = 1f;

        private void OnEnable()
        {
            EnemyStatus.OnBossSpawned += HandleBossSpawned;
            EnemyStatus.OnBossHpChanged += HandleBossHpChanged;
            EnemyStatus.OnBossDefeated += HandleBossDefeated;
        }

        private void OnDisable()
        {
            EnemyStatus.OnBossSpawned -= HandleBossSpawned;
            EnemyStatus.OnBossHpChanged -= HandleBossHpChanged;
            EnemyStatus.OnBossDefeated -= HandleBossDefeated;
        }

        private void Start()
        {
            if (warningPanel != null) warningPanel.SetActive(false);
            if (bossHpBarPanel != null) bossHpBarPanel.SetActive(false);
        }

        private void Update()
        {
            // 遅れて減るダメージゲージ（赤い残像バー）を滑らかに追従させる
            if (bossHpBarPanel != null && bossHpBarPanel.activeSelf && hpDamageDelayImage != null)
            {
                if (hpDamageDelayImage.fillAmount > targetFillAmount)
                {
                    hpDamageDelayImage.fillAmount = Mathf.MoveTowards(
                        hpDamageDelayImage.fillAmount,
                        targetFillAmount,
                        Time.deltaTime * 0.5f
                    );
                }
            }
        }

        // ボス出現時のイベント受信
        private void HandleBossSpawned(EnemyStatus boss)
        {
            currentBoss = boss;
            targetFillAmount = 1f;

            if (bossNameText != null) bossNameText.text = boss.EnemyName;
            if (hpFillImage != null) hpFillImage.fillAmount = 1f;
            if (hpDamageDelayImage != null) hpDamageDelayImage.fillAmount = 1f;

            // WARNING演出とBGM切り替えコルーチンを開始
            StartCoroutine(WarningSequenceRoutine());
        }

        private IEnumerator WarningSequenceRoutine()
        {
            // 1. 警報SEとボス専用BGMの再生
            if (SoundManager.Instance != null)
            {
                if (!string.IsNullOrEmpty(warningSeKey)) SoundManager.Instance.PlaySE(warningSeKey);
                if (!string.IsNullOrEmpty(bossBgmKey)) SoundManager.Instance.PlayBGM(bossBgmKey, 0.7f, 0.5f);
            }

            // 2. WARNINGパネルを表示して点滅させる
            if (warningPanel != null) warningPanel.SetActive(true);

            float elapsed = 0f;
            while (elapsed < warningDuration)
            {
                elapsed += Time.deltaTime;
                if (warningCanvasGroup != null)
                {
                    // Sin波を使って 0.2 〜 1.0 の間で素早く点滅させる
                    warningCanvasGroup.alpha = 0.6f + Mathf.Sin(elapsed * 12f) * 0.4f;
                }
                yield return null;
            }

            if (warningPanel != null) warningPanel.SetActive(false);

            // 3. 警告終了後、画面上部にボスHPバーを表示（すでに撃破されていなければ）
            if (currentBoss != null && currentBoss.CurrentHp > 0 && bossHpBarPanel != null)
            {
                bossHpBarPanel.SetActive(true);
            }
        }

        // ボスのHP変動時の更新
        private void HandleBossHpChanged(EnemyStatus boss)
        {
            if (boss != currentBoss) return;

            float ratio = (boss.MaxHp > 0) ? (float)boss.CurrentHp / boss.MaxHp : 0f;
            targetFillAmount = Mathf.Clamp01(ratio);

            if (hpFillImage != null)
            {
                hpFillImage.fillAmount = targetFillAmount;
            }
        }

        // ボス撃破時の非表示処理
        private void HandleBossDefeated(EnemyStatus boss)
        {
            if (boss != currentBoss) return;

            currentBoss = null;
            if (bossHpBarPanel != null) bossHpBarPanel.SetActive(false);
            if (warningPanel != null) warningPanel.SetActive(false);
        }
    }
}
