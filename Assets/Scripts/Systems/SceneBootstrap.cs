using UnityEngine;
using UnityEngine.SceneManagement;

namespace Systems
{
    public class SceneBootstrap : MonoBehaviour
    {
        [Header("重ねてロードするシーンの名前")]
        [SerializeField] private string SceneName = "Scene";

        void Awake()
        {
            // 既にUIシーンがロードされているかチェック（重複ロード防止）
            bool isLoaded = false;
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                if (SceneManager.GetSceneAt(i).name == SceneName)
                {
                    isLoaded = true;
                    break;
                }
            }

            // まだロードされていなければ、加算モード（LoadSceneMode.Additive）でロードする
            if (!isLoaded)
            {
                // 同期ロードだと一瞬止まることがあるため、本来は非同期（LoadSceneAsync）が理想ですが、
                // UIシーンは軽量なため、まずは確実につなぎ合わせられる同期モードで記述しています。
                SceneManager.LoadScene(SceneName, LoadSceneMode.Additive);
                Debug.Log($"UIシーン [{SceneName}] を加算ロードしました。");
            }
        }
    }
}
