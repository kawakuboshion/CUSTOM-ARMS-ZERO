using UnityEngine;
using UnityEngine.SceneManagement;

namespace Systems
{
    public static class HowToPlaySceneLoader
    {
        public const string HowToPlaySceneName = "HowToPlay";

        // 現在オプションシーンがロード（表示）されているかどうか
        public static bool IsHowToPlayOpen
        {
            get
            {
                Scene scene = SceneManager.GetSceneByName(HowToPlaySceneName);
                return scene.IsValid() && scene.isLoaded;
            }
        }

        // オプション画面を重ねて開く（タイトル画面・ポーズ画面のどちらからでも呼べる）
        public static void OpenHowToPlayScene()
        {
            if (IsHowToPlayOpen) return; // 二重ロード防止

            SceneManager.LoadSceneAsync(HowToPlaySceneName, LoadSceneMode.Additive);
        }

        // オプション画面を閉じる（シーンをアンロードする）
        public static void CloseHowToPlayScene()
        {
            if (!IsHowToPlayOpen) return;

            SceneManager.UnloadSceneAsync(HowToPlaySceneName);
        }
    }
}
