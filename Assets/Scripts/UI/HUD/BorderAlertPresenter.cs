using Player;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
    public class BorderAlertPresenter : MonoBehaviour
    {
        [Header("画面のフチを赤く染めるUIのImage")]
        [SerializeField] private Image alertOverlayImage;

        [Header("WARNING! などの警告テキスト（あれば）")]
        [SerializeField] private GameObject warningTextObject;

        private void OnEnable()
        {
            // プレイヤーの境界接近イベントを購読
            PlayerController.OnBorderProximityChanged += UpdateAlertUI;
        }

        private void OnDisable()
        {
            PlayerController.OnBorderProximityChanged -= UpdateAlertUI;
        }

        private void Start()
        {
            // 初期状態は完全に透明に
            if (alertOverlayImage != null) alertOverlayImage.color = new Color(1f, 0f, 0f, 0f);
            if (warningTextObject != null) warningTextObject.SetActive(false);
        }

        private void UpdateAlertUI(float intensity)
        {
            if (alertOverlayImage == null) return;

            // 接近度（0.0〜1.0）に合わせて、赤色の不透明度（最大で0.4）をなめらかに調整
            Color color = alertOverlayImage.color;
            color.a = intensity * 0.4f;
            alertOverlayImage.color = color;

            // 限界値の半分を超えたら「WARNING」の文字を点滅表示させる
            if (warningTextObject != null)
            {
                warningTextObject.SetActive(intensity > 0.5f);
            }
        }
    }
}
