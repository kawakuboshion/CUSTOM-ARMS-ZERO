using Ability;
using Common;
using Systems;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace UI
{
    public class PauseUIController : MonoBehaviour
    {
        [Header("UIパネルの参照")]
        [SerializeField] private GameObject pauseMenuPanel;

        [Header("遷移先シーン名")]
        [SerializeField] private string stageSelectSceneName = "StageSelect";

        private InputAction pauseAction;

        private void Awake()
        {
            pauseAction = InputSystem.actions.FindAction("Pause");
        }

        private void Start()
        {
            if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
            TimeSlowManager.SetPaused(false);
        }

        private void Update()
        {
            // オプション画面（別シーン）が開いている間は、オプション側のEsc入力を優先させるためポーズ側の入力を無視
            if (OptionSceneLoader.IsOptionOpen) return;

            if (pauseAction != null && pauseAction.WasPressedThisFrame())
            {
                TogglePause();
            }
        }

        public void TogglePause()
        {
            bool nextPauseState = !TimeSlowManager.IsPaused;
            TimeSlowManager.SetPaused(nextPauseState);

            if (pauseMenuPanel != null)
            {
                pauseMenuPanel.SetActive(nextPauseState);
            }

            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySE("PauseSE");
            }
        }

        public void OnClickResume()
        {
            SoundManager.Instance.PlaySE("CancelSE");
            if (TimeSlowManager.IsPaused) TogglePause();
        }

        //「オプション」ボタン用（別シーンを加算ロード）
        public void OnClickOpenOption()
        {
            SoundManager.Instance.PlaySE("SelectSE");
            OptionSceneLoader.OpenOptionScene();
        }

        public void OnClickReturnToSelect()
        {
            // 万が一オプションシーンが開いたまま戻る場合も確実に閉じる
            OptionSceneLoader.CloseOptionScene();
            TimeSlowManager.SetPaused(false);
            SceneManager.LoadScene(stageSelectSceneName);
        }
    }
}
