using Common;
using Systems;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OnClickLoadScene : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        SoundManager.Instance.PlaySE("SelectSE");
        SceneManager.LoadScene(sceneName);
    }

    public void ReLoadScene()
    {
        SoundManager.Instance.PlaySE("SelectSE");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OpenOption()
    {
        OptionSceneLoader.OpenOptionScene();
    }

    public void OpenHowToPlay()
    {
        HowToPlaySceneLoader.OpenHowToPlayScene();
    }
}
