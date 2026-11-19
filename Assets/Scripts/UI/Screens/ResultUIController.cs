using Common;
using System.Collections;
using Systems;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UI
{
    public class ResultUIController : MonoBehaviour
    {
        [Header("テキスト表示 (TextMeshPro)")]
        [SerializeField] private TMP_Text stageTitleText;    // 例: "STAGE 1 CLEAR!"
        [SerializeField] private TMP_Text finalScoreText;    // 最終スコア表示

        [Header("遷移ボタン")]
        [SerializeField] private Button nextStageButton;     // 次のステージへ進むボタン
        [SerializeField] private Button stageSelectButton;   // ステージ選択へ戻るボタン

        [Header("ステージ・シーン設定")]
        [SerializeField] private int totalStagesCount = 3;   // 全ステージ数
        [SerializeField] private string gameplaySceneName = "GamePlay";
        [SerializeField] private string stageSelectSceneName = "StageSelect";

        [Header("演出・サウンド設定")]
        [SerializeField] private float scoreCountDuration = 1.0f;
        [SerializeField] private string buttonSeKey = "SelectSE";

        private void Awake()
        {
            if (nextStageButton != null) nextStageButton.onClick.AddListener(OnClickNextStage);
            if (stageSelectButton != null) stageSelectButton.onClick.AddListener(OnClickStageSelect);
        }

        private void Start()
        {
            // StageProgressManager からクリアしたステージ番号とスコアを受け取る
            int clearedStage = 1;
            int targetScore = 0;

            if (StageProgressManager.Instance != null)
            {
                clearedStage = StageProgressManager.Instance.CurrentPlayingStageNum;
                targetScore = StageProgressManager.Instance.LastResultScore;
            }

            if (stageTitleText != null)
            {
                stageTitleText.text = $"STAGE {clearedStage} CLEAR!";
            }

            // 最終ステージをクリアした場合は「次のステージへ」ボタンを非表示にする
            if (nextStageButton != null)
            {
                bool hasNextStage = clearedStage < totalStagesCount;
                nextStageButton.gameObject.SetActive(hasNextStage);
            }

            // スコアのカウントアップ演出開始
            StartCoroutine(CountUpScoreRoutine(targetScore));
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

        //「次のステージへ」ボタン押下時
        public void OnClickNextStage()
        {
            if (SoundManager.Instance != null) SoundManager.Instance.PlaySE(buttonSeKey);

            if (StageProgressManager.Instance != null)
            {
                StageProgressManager.Instance.CurrentPlayingStageNum++;
            }

            SceneManager.LoadScene(gameplaySceneName);
        }

        //「ステージ選択へ戻る」ボタン押下時
        public void OnClickStageSelect()
        {
            if (SoundManager.Instance != null) SoundManager.Instance.PlaySE(buttonSeKey);

            SceneManager.LoadScene(stageSelectSceneName);
        }
    }
}
