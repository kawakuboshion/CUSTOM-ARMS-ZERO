using UnityEngine;
using UnityEngine.SceneManagement;

namespace Systems
{
    public static class OptionSceneLoader
    {
        public const string OptionSceneName = "Option";

        // 現在シーンがロード（表示）されているかどうか
        public static bool IsOptionOpen
        {
            get
            {
                Scene scene = SceneManager.GetSceneByName(OptionSceneName);
                return scene.IsValid() && scene.isLoaded;
            }
        }

        // 画面を重ねて開く（タイトル画面・ポーズ画面のどちらからでも呼べる）
        public static void OpenOptionScene()
        {
            if (IsOptionOpen) return; // 二重ロード防止

            SceneManager.LoadSceneAsync(OptionSceneName, LoadSceneMode.Additive);
        }

        // 画面を閉じる（シーンをアンロードする）
        public static void CloseOptionScene()
        {
            if (!IsOptionOpen) return;

            SceneManager.UnloadSceneAsync(OptionSceneName);
        }
    }
}
