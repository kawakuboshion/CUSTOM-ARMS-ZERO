using UnityEngine;
using UnityEngine.SceneManagement;
using Player;
using Common;

public class CustomizeScreenManager : MonoBehaviour
{
    [SerializeField] private PlayerCustomReceiver playerCustomReceiver;
    [SerializeField] private CustomizeUIController uiController;

    private CustomizeSaveManager saveManager;
    private CustomizePresenter presenter;

    private void Awake()
    {
        saveManager = new CustomizeSaveManager();
        presenter = new CustomizePresenter(uiController, saveManager, playerCustomReceiver, this);
    }

    private void Start()
    {
        StartCoroutine(presenter.Initialize());
    }

    public void Save()
    {
        SoundManager.Instance.PlaySE("SaveCustomize");
        StartCoroutine(presenter.SaveCoroutine());
    }

    public void TryQuit(string sceneName)
    {
        SoundManager.Instance.PlaySE("SelectSE");
        if (presenter.IsChanged && uiController.HasConfirmationCanvas)
        {
            uiController.ShowConfirmation();
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    private void OnDestroy()
    {
        saveManager?.ReleasePreviousAssets();
    }
}
