using Common;
using Systems;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UI
{
    public class GameOverUIController : MonoBehaviour
    {
        [Header("テキスト表示 (TextMeshPro)")]
        [SerializeField] private TMP_Text failedStageText;   // 例: "STAGE 2 FAILED..."
        [SerializeField] private TMP_Text finalScoreText;    // 到達スコア表示

        [Header("遷移ボタン")]
        [SerializeField] private Button retryButton;         // 同じステージをリトライ
        [SerializeField] private Button customizeButton;     // 装備を見直すためカスタマイズ画面へ
        [SerializeField] private Button stageSelectButton;   // ステージ選択へ戻る

        [Header("遷移先シーン名")]
        [SerializeField] private string gameplaySceneName = "GamePlay";
        [SerializeField] private string customizeSceneName = "Customize";
        [SerializeField] private string stageSelectSceneName = "StageSelect";

        [Header("サウンド設定")]
        [SerializeField] private string buttonSeKey = "SelectSE";

        private void Awake()
        {
            if (retryButton != null) retryButton.onClick.AddListener(OnClickRetry);
            if (customizeButton != null) customizeButton.onClick.AddListener(OnClickCustomize);
            if (stageSelectButton != null) stageSelectButton.onClick.AddListener(OnClickStageSelect);
        }

        private void Start()
        {
            // StageProgressManager から失敗したステージ番号とスコアを受け取る
            int failedStage = 1;
            int score = 0;

            if (StageProgressManager.Instance != null)
            {
                failedStage = StageProgressManager.Instance.CurrentPlayingStageNum;
                score = StageProgressManager.Instance.LastResultScore;
            }

            if (failedStageText != null)
            {
                failedStageText.text = $"STAGE {failedStage} \n MISSION FAILED";
            }

            if (finalScoreText != null)
            {
                finalScoreText.text = $"SCORE: {score:N0}";
            }
        }

        //「リトライ」ボタン押下時（CurrentPlayingStageNum はそのまま維持して再挑戦）
        public void OnClickRetry()
        {
            if (SoundManager.Instance != null) SoundManager.Instance.PlaySE(buttonSeKey);
            SceneManager.LoadScene(gameplaySceneName);
        }

        //「カスタマイズへ」ボタン押下時（負けたステージ番号を保持したまま装備変更へ）
        public void OnClickCustomize()
        {
            if (SoundManager.Instance != null) SoundManager.Instance.PlaySE(buttonSeKey);
            SceneManager.LoadScene(customizeSceneName);
        }

        //「ステージ選択へ戻る」ボタン押下時
        public void OnClickStageSelect()
        {
            if (SoundManager.Instance != null) SoundManager.Instance.PlaySE(buttonSeKey);
            SceneManager.LoadScene(stageSelectSceneName);
        }
    }
}
