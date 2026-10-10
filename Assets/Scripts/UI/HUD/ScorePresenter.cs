using Systems;
using TMPro;
using UnityEngine;

namespace UI.HUD
{
    public class ScorePresenter : MonoBehaviour
    {
        [SerializeField] private TMP_Text scoreText; // インスペクターでTMPのテキストをセット

        private void OnEnable()
        {
            // GameManagerのスコア変更イベントに登録
            GameManager.OnScoreChanged += UpdateScoreText;

            // 初期状態のスコアを反映
            UpdateScoreText(GameManager.Instance.CurrentScore);
        }

        private void OnDisable()
        {
            // メモリリーク防止のため登録を解除
            if (GameManager.Instance != null)
            {
                GameManager.OnScoreChanged -= UpdateScoreText;
            }
        }

        private void UpdateScoreText(int score)
        {
            if (scoreText != null)
            {
                scoreText.text = $"SCORE: {score:D7}"; // 7桁でゼロ埋め表示（例: SCORE: 0000120）
            }
        }
    }
}
