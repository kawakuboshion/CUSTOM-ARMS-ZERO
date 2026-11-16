using Common;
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
}
