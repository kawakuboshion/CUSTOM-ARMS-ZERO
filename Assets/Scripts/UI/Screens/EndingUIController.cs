using Common;
using System.Collections;
using Systems;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UI
{
    public class EndingUIController : MonoBehaviour
    {
        [Header("祝福メッセージ・スコアUI")]
        [SerializeField] private CanvasGroup celebrationGroup; // "ALL STAGES CLEAR!" 全体のフェード用
        [SerializeField] private TMP_Text finalScoreText;      // 最終スコア表示

        [Header("スタッフロール（スクロールテキスト）")]
        [SerializeField] private RectTransform creditsRollRect; // 上へスクロールさせるテキストのRectTransform
        [SerializeField] private float scrollSpeed = 50f;       // 通常スクロール速度
        [SerializeField] private float fastForwardMultiplier = 4f; // ボタン押下中の早送り倍率
        [SerializeField] private float endScrollY = 1200f;      // スクロール終了とみなすY座標

        [Header("遷移ボタン・シーン設定")]
        [SerializeField] private Button returnToTitleButton;    // タイトル画面へ戻るボタン
        [SerializeField] private string titleSceneName = "Title";

        [Header("サウンド設定")]
        [SerializeField] private string endingBgmKey = "Ending";
        [SerializeField] private string buttonSeKey = "SelectSE";

        private InputAction submitAction;

        private void Awake()
        {
            submitAction = InputSystem.actions.FindAction("Attack"); // 攻撃ボタンやクリックで早送り可能に
            if (returnToTitleButton != null)
            {
                returnToTitleButton.onClick.AddListener(OnClickReturnToTitle);
                returnToTitleButton.gameObject.SetActive(false); // 最初は隠しておき、演出後に表示
            }
        }

        private void Start()
        {
            // エンディング専用BGMの再生
            if (SoundManager.Instance != null && !string.IsNullOrEmpty(endingBgmKey))
            {
                SoundManager.Instance.PlayBGM(endingBgmKey, 0.7f, 1.0f);
            }

            // 最終スコアの反映
            int finalScore = (StageProgressManager.Instance != null)
                ? StageProgressManager.Instance.LastResultScore
                : 0;

            if (finalScoreText != null)
            {
                finalScoreText.text = $"FINAL SCORE: {finalScore:N0}";
            }

            if (celebrationGroup != null) celebrationGroup.alpha = 1f;

            // エンディング演出シーケンスを開始
            StartCoroutine(EndingSequenceRoutine());
        }

        private IEnumerator EndingSequenceRoutine()
        {
            // 祝福メッセージを10秒かけてゆっくりフェードアウト
            if (celebrationGroup != null)
            {
                float timer = 0f;
                while (timer < 10.0f)
                {
                    timer += Time.deltaTime;
                    celebrationGroup.alpha = 1 - Mathf.Clamp01(timer / 10.0f);
                    yield return null;
                }
                celebrationGroup.alpha = 0f;
                celebrationGroup.gameObject.SetActive(false);
            }

            yield return new WaitForSeconds(1.5f);

            // スタッフロール（クレジット）を下から上へスクロール
            if (creditsRollRect != null)
            {
                while (creditsRollRect.anchoredPosition.y < endScrollY)
                {
                    // 画面クリックまたは攻撃ボタン長押し中は4倍速で早送り
                    bool isFastForward = (submitAction != null && submitAction.IsPressed()) ||
                                         (Mouse.current != null && Mouse.current.leftButton.isPressed);

                    float currentSpeed = isFastForward ? (scrollSpeed * fastForwardMultiplier) : scrollSpeed;
                    creditsRollRect.anchoredPosition += Vector2.up * (currentSpeed * Time.deltaTime);
                    yield return null;
                }
            }

            // スクロール完了後、「タイトルへ戻る」ボタンを表示
            if (returnToTitleButton != null)
            {
                returnToTitleButton.gameObject.SetActive(true);
            }
        }

        public void OnClickReturnToTitle()
        {
            if (SoundManager.Instance != null) SoundManager.Instance.PlaySE(buttonSeKey);
            SceneManager.LoadScene(titleSceneName);
        }
    }
}
