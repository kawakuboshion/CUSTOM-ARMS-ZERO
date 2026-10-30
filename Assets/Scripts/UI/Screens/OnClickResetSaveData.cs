using Save;
using UnityEngine;

public class OnClickResetSaveData : MonoBehaviour
{
    public void OnClick()
    {
        SaveManager.Reset();
    }
}
