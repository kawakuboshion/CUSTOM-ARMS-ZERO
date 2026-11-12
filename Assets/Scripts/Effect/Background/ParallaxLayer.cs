using UnityEngine;

namespace Effect.Background
{
    public class ParallaxLayer : MonoBehaviour
    {
        [Header("スクロール速度の倍率 (0 = 全く動かない背景, 1 = カメラと完全に同期)")]
        [Range(0f, 1f)]
        [SerializeField] private float parallaxFactorX = 0.2f;
        [Range(0f, 1f)]
        [SerializeField] private float parallaxFactorY = 0.2f;

        private Transform cameraTransform;
        private Vector3 previousCameraPosition;

        public void Initialize(Transform camTransform)
        {
            cameraTransform = camTransform;
            previousCameraPosition = cameraTransform.position;
        }

        // 視差計算処理
        public void UpdateLayer()
        {
            if (cameraTransform == null) return;

            // カメラが前フレームからどれだけ動いたか（移動差分）を計算
            Vector3 cameraDelta = cameraTransform.position - previousCameraPosition;

            // カメラの移動量に対して「設定した視差倍率」を掛け算し、逆方向に背景を動かす
            Vector3 parallaxMovement = new Vector3(
                cameraDelta.x * parallaxFactorX,
                cameraDelta.y * parallaxFactorY,
                0f
            );

            // 背景の位置を更新
            transform.position += parallaxMovement;

            // 現在のカメラ位置を記録して次のフレームへ
            previousCameraPosition = cameraTransform.position;
        }
    }
}
