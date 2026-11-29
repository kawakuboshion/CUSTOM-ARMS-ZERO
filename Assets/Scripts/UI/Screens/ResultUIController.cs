using Ability;
using Common;
using Pattern;
using System;
using System.Collections;
using System.Collections.Generic;
using Systems;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UI
{
    public class ResultUIController : MonoBehaviour
    {
        [Header("基本UIテキスト (TextMeshPro)")]
        [SerializeField] private TMP_Text stageTitleText;
        [SerializeField] private TMP_Text finalScoreText;

        [Header("新規アンロック通知UI")]
        [SerializeField] private GameObject unlockNotificationPanel; // 通知枠全体のパネル
        [SerializeField] private TMP_Text unlockedItemsText;         // 解放された装備一覧を表示するテキスト
        [SerializeField] private string unlockSeKey = "Unlock";    // 解放時のファンファーレSE

        [Header("遷移ボタン")]
        [SerializeField] private Button nextStageButton;
        [SerializeField] private Button stageSelectButton;

        [Header("ステージ・シーン設定")]
        [SerializeField] private int totalStagesCount = 20;
        [SerializeField] private string gameplaySceneName = "Gameplay";
        [SerializeField] private string stageSelectSceneName = "StageSelect";

        [Header("演出・サウンド設定")]
        [SerializeField] private float scoreCountDuration = 1.0f;
        [SerializeField] private string clearBgmKey = "Result";
        [SerializeField] private string buttonSeKey = "SelectSE";

        private void Awake()
        {
            if (nextStageButton != null) nextStageButton.onClick.AddListener(OnClickNextStage);
            if (stageSelectButton != null) stageSelectButton.onClick.AddListener(OnClickStageSelect);
        }

        private void Start()
        {
            if (unlockNotificationPanel != null) unlockNotificationPanel.SetActive(false);

            if (SoundManager.Instance != null && !string.IsNullOrEmpty(clearBgmKey))
            {
                SoundManager.Instance.PlayBGM(clearBgmKey, 0.6f, 0.5f);
            }

            int clearedStage = 1;
            int targetScore = 0;
            int newlyUnlockedStage = -1;

            if (StageProgressManager.Instance != null)
            {
                clearedStage = StageProgressManager.Instance.CurrentPlayingStageNum;
                targetScore = StageProgressManager.Instance.LastResultScore;
                newlyUnlockedStage = StageProgressManager.Instance.NewlyUnlockedStage;
            }

            if (stageTitleText != null)
            {
                stageTitleText.text = $"STAGE {clearedStage} CLEAR!";
            }

            if (nextStageButton != null)
            {
                bool hasNextStage = clearedStage < totalStagesCount;
                nextStageButton.gameObject.SetActive(hasNextStage);
            }

            StartCoroutine(CountUpScoreRoutine(targetScore));

            // 今回新しく解放されたステージ番号があれば、対応する装備を検索して通知を表示する
            if (newlyUnlockedStage > 1)
            {
                StartCoroutine(CheckAndShowUnlockedItemsRoutine(newlyUnlockedStage));
            }
        }

        // Addressablesからパターン・スキル・必殺技を照合し、今回解放された装備をすべてリストアップする
        private IEnumerator CheckAndShowUnlockedItemsRoutine(int targetUnlockStage)
        {
            List<string> unlockedNames = new List<string>();

            // 弾の種類（BulletType Enum）の照合
            foreach (BulletType bType in Enum.GetValues(typeof(BulletType)))
            {
                if (GetBulletUnlockStage(bType) == targetUnlockStage)
                {
                    unlockedNames.Add($"[Bullet]\n{bType}");
                }
            }

            // パターンアセットの照合
            var patternHandle = Addressables.LoadAssetsAsync<BulletPatternBase>("Patterns", null, Addressables.MergeMode.Intersection);
            yield return patternHandle;
            if (patternHandle.Status == AsyncOperationStatus.Succeeded)
            {
                foreach (var pattern in patternHandle.Result)
                {
                    if (pattern != null && pattern.UnlockStage == targetUnlockStage)
                    {
                        unlockedNames.Add($"[Pattern]\n{pattern.name}");
                    }
                }
            }

            // スキルアセットの照合
            var skillHandle = Addressables.LoadAssetsAsync<AbilityData>("Skill", null, Addressables.MergeMode.Intersection);
            yield return skillHandle;
            if (skillHandle.Status == AsyncOperationStatus.Succeeded)
            {
                foreach (var skill in skillHandle.Result)
                {
                    if (skill != null && skill.UnlockStage == targetUnlockStage)
                    {
                        unlockedNames.Add($"[Skill]\n{skill.abilityName}");
                    }
                }
            }

            // 必殺技アセットの照合
            var ultHandle = Addressables.LoadAssetsAsync<AbilityData>("Ultimate", null, Addressables.MergeMode.Intersection);
            yield return ultHandle;
            if (ultHandle.Status == AsyncOperationStatus.Succeeded)
            {
                foreach (var ult in ultHandle.Result)
                {
                    if (ult != null && ult.UnlockStage == targetUnlockStage)
                    {
                        unlockedNames.Add($"[Ultimate] {ult.abilityName}");
                    }
                }
            }

            // 1つでも新規解放アイテムが見つかった場合のみ、通知パネルを表示してSEを鳴らす
            if (unlockedNames.Count > 0 && unlockNotificationPanel != null)
            {
                unlockNotificationPanel.SetActive(true);

                if (unlockedItemsText != null)
                {
                    unlockedItemsText.text = string.Join("\n", unlockedNames);
                }

                if (SoundManager.Instance != null && !string.IsNullOrEmpty(unlockSeKey))
                {
                    SoundManager.Instance.PlaySE(unlockSeKey);
                }
            }
        }

        // CustomizeUIController と同じ弾種アンロック定義
        private int GetBulletUnlockStage(BulletType type)
        {
            return type switch
            {
                BulletType.NormalBullet => 1,     // 初期装備
                BulletType.HomingBullet => 6,     // Stage 5 ボス撃破後（6面到達）で解放
                BulletType.PiercingBullet => 11,  // Stage 10 ボス撃破後（11面到達）で解放
                BulletType.SplitBullet_Normal => 16,     // Stage 15 ボス撃破後（16面到達）で解放
                BulletType.SplitBullet_Homing => 17,
                BulletType.SplitBullet_Piercing => 18,
                _ => 1
            };
        }

        private IEnumerator CountUpScoreRoutine(int targetScore)
        {
            if (finalScoreText == null) yield break;

            float timer = 0f;
            while (timer < scoreCountDuration)
            {
                timer += Time.deltaTime;
                float progress = Mathf.Clamp01(timer / scoreCountDuration);
                float easedProgress = 1f - Mathf.Pow(1f - progress, 3f);

                int displayScore = Mathf.RoundToInt(targetScore * easedProgress);
                finalScoreText.text = $"SCORE: {displayScore:N0}";
                yield return null;
            }

            finalScoreText.text = $"SCORE: {targetScore:N0}";
        }

        public void OnClickNextStage()
        {
            if (SoundManager.Instance != null) SoundManager.Instance.PlaySE(buttonSeKey);

            int nextStageNum = 1;
            if (StageProgressManager.Instance != null)
            {
                StageProgressManager.Instance.CurrentPlayingStageNum++;
                nextStageNum = StageProgressManager.Instance.CurrentPlayingStageNum;
            }

            // 次のステージ番号に合わせたJSONファイル名（例: "Stage_2"）をセットして遷移
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StageJsonName = $"Stage_{nextStageNum}";
            }

            SceneManager.LoadScene(gameplaySceneName);
        }


        public void OnClickStageSelect()
        {
            if (SoundManager.Instance != null) SoundManager.Instance.PlaySE(buttonSeKey);

            SceneManager.LoadScene(stageSelectSceneName);
        }
    }
}
