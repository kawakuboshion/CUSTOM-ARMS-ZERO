using UnityEngine;

namespace UI.Minimap
{
    public class MinimapIcon : MonoBehaviour
    {
        [Header("マップ上でのアイコンの色")]
        [SerializeField] private Color iconColor = Color.red; // プレイヤーなら青、敵なら赤など
        [SerializeField] private SpriteRenderer iconSpriteRenderer;

        void Awake()
        {
            if (iconSpriteRenderer == null)
            {
                iconSpriteRenderer = GetComponent<SpriteRenderer>();
            }

            if (iconSpriteRenderer != null)
            {
                iconSpriteRenderer.color = iconColor;
            }

            // カメラの描画が始まる前に強制的にレイヤーを変更
            gameObject.layer = LayerMask.NameToLayer("MinimapIcon");
        }
    }
}
