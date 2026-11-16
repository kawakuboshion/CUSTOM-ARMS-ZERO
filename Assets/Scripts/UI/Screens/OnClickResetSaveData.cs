using Common;
using Save;
using UnityEngine;

public class OnClickResetSaveData : MonoBehaviour
{
    public void OnClick()
    {
        SoundManager.Instance.PlaySE("Reset");
        SaveManager.Reset();
    }
}
