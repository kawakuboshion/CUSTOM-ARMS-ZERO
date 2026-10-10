using UnityEngine;

namespace UI.Minimap
{
    public class MinimapOffScreen : MonoBehaviour
    {
        [Header("範囲外のときに見せる矢印などのアイコン（子要素）")]
        [SerializeField] private GameObject offScreenIndicator;

        [Header("通常のミニマップアイコン（子要素）")]
        [SerializeField] private GameObject regularIcon;
        [SerializeField] private float offScreenRadius = 0.95f; // ミニマップの縁に張り付く割合（0.0～1.0）

        private Transform playerTransform;
        private float minimapRange = 15f; // ミニマップの表示範囲（半径）

        void Start()
        {
            // プレイヤーを自動検索
            var player = GameObject.FindWithTag("Player");
            if (player != null) playerTransform = player.transform;

            // ミニマップカメラから設定されている範囲（サイズ）を自動取得
            var miniCam = GameObject.FindWithTag("MinimapCamera").GetComponent<UnityEngine.Camera>();
            if (miniCam != null)
            {
                minimapRange = miniCam.orthographicSize;
            }

            // 初期状態は通常のアイコンのみ表示
            if (offScreenIndicator != null) offScreenIndicator.SetActive(false);
        }

        void LateUpdate()
        {
            if (playerTransform == null) return;

            // 1. プレイヤーからこの敵への距離と方向（ベクトル）を計算
            Vector3 directionToEnemy = transform.position - playerTransform.position;
            directionToEnemy.z = 0; // 2DなのでZ軸は無視
            float distance = directionToEnemy.magnitude;

            // 2. 敵がミニマップの範囲外にいるか判定
            if (distance > minimapRange)
            {
                // 通常のアイコンを隠し、範囲外用の矢印を表示
                if (regularIcon != null) regularIcon.SetActive(false);
                if (offScreenIndicator != null) offScreenIndicator.SetActive(true);

                // 方向ベクトルを正規化（長さを1にする）
                Vector3 normalizedDirection = directionToEnemy.normalized;

                // アイコンの位置を「プレイヤーの位置 ＋（方向 × ミニマップの半径）」に固定（クランプ）
                // 縁にぴったり張り付くように、半径の95%（0.95f）の位置にするのが美しく見えるコツです
                Vector3 clampedPosition = playerTransform.position + (normalizedDirection * minimapRange * offScreenRadius);
                clampedPosition.z = transform.position.z; // 元のZ軸を維持
                offScreenIndicator.transform.position = clampedPosition;

                // 矢印の向きを、敵のいる方向へ回転させる
                float angle = Mathf.Atan2(normalizedDirection.y, normalizedDirection.x) * Mathf.Rad2Deg - 90f;
                offScreenIndicator.transform.rotation = Quaternion.Euler(0, 0, angle);
            }
            else
            {
                // 範囲内に戻ってきたら、通常アイコンに戻し、敵本来の位置に追従させる
                if (regularIcon != null) regularIcon.SetActive(true);
                if (offScreenIndicator != null) offScreenIndicator.SetActive(false);
            }
        }
    }
}
