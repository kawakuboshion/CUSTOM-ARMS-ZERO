using Systems;
using TMPro;
using UnityEngine;

namespace STG.UI
{
    public class TitleClearEmblemPresenter : MonoBehaviour
    {
        [Header("記念エンブレムUIの参照")]
        [SerializeField] private GameObject emblemContainer;      // 王冠アイコンや枠を含む親オブジェクト
        [SerializeField] private TMP_Text emblemText;             // 記念メッセージ表示テキスト
        [SerializeField] private CanvasGroup emblemCanvasGroup;   // 輝き（明滅）アニメーション用（任意）

        [Header("表示テキスト設定")]
        [TextArea(2, 3)]
        [SerializeField] private string clearTitleText = "ALL 20 SECTORS LIBERATED\n<size=75%><color=#FFD700>★ ACE PILOT ★</color></size>";

        private void Start()
        {
            // StageProgressManager から全ステージ制覇フラグを確認
            bool isAllCleared = (StageProgressManager.Instance != null) && StageProgressManager.Instance.IsAllStagesCleared;

            if (emblemContainer != null)
            {
                emblemContainer.SetActive(isAllCleared);
            }

            if (isAllCleared && emblemText != null)
            {
                emblemText.text = clearTitleText;
            }
        }
    }
}
