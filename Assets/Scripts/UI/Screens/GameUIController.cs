using Systems;
using UnityEngine;

namespace UI.HUD
{
    public class GameUIController : MonoBehaviour
    {
        [Header("各画面用UIオブジェクト")]
        [SerializeField] private GameObject hudCanvas;        // プレイ中のスコアやHPバーの親
        [SerializeField] private GameObject gameOverScreen;   // ゲームオーバー画面の親
        [SerializeField] private GameObject stageClearScreen;  // ステージクリア画面の親

        private void OnEnable()
        {
            GameManager.OnStateChanged += HandleStateChanged;
        }

        private void OnDisable()
        {
            GameManager.OnStateChanged -= HandleStateChanged;
        }

        // ゲームの状態に合わせてUIの表示を自動でカチカチ切り替える
        private void HandleStateChanged(GameState newState)
        {
            // 一旦すべての画面を非表示にする
            hudCanvas.SetActive(false);
            gameOverScreen.SetActive(false);
            stageClearScreen.SetActive(false);

            switch (newState)
            {
                case GameState.Playing:
                    hudCanvas.SetActive(true); // プレイ中はHUD（スコア等）だけ出す
                    break;

                case GameState.GameOver:
                    hudCanvas.SetActive(true); // スコアを残しつつ
                    gameOverScreen.SetActive(true); // ゲームオーバー画面を重ねて表示
                    break;

                case GameState.StageClear:
                    stageClearScreen.SetActive(true); // クリア画面を表示
                    break;
            }
        }
    }
}
