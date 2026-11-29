using UnityEngine;

public class OnClickQuitGame : MonoBehaviour
{
    public void OnClick()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
