using UnityEngine;

namespace UI.Minimap
{
    public class MinimapCamera : MonoBehaviour
    {
        [Header("追従するプレイヤーのTransform")]
        [SerializeField] private Transform playerTarget;

        [Header("カメラの高さ（Z軸のオフセット）")]
        [SerializeField] private float cameraHeight = -15f;

        private void Start()
        {
            // もしインスペクターでプレイヤーが未設定なら自動検索する
            if (playerTarget == null)
            {
                var player = GameObject.FindWithTag("Player");
                if (player != null) playerTarget = player.transform;
            }
        }

        // ガタツキを防ぐため、プレイヤーの物理移動の後にカメラの位置を更新する
        void LateUpdate()
        {
            if (playerTarget == null) return;

            // プレイヤーの X, Y 座標をそのまま追従し、Z軸だけ上空に固定する
            Vector3 targetPosition = new Vector3(playerTarget.position.x, playerTarget.position.y, cameraHeight);
            transform.position = targetPosition;
        }
    }
}
