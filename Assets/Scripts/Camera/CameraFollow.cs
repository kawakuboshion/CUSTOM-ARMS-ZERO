using UnityEngine;

namespace Camera
{
    public class CameraFollow : MonoBehaviour
    {
        [Header("追従ターゲット")]
        [SerializeField] private Transform target;

        [Header("追従のスムーズさ（値が小さいほど滑らかに遅れて付いてくる）")]
        [SerializeField] private float smoothSpeed = 5f;

        [Header("カメラのオフセット（Z軸のマイナス値を保持するため）")]
        [SerializeField] private Vector3 offset = new Vector3(0, 0, -10f);

        // 物理移動（Rigidbody2D）と同期を合わせるため、カメラ追従は LateUpdate で行う
        void LateUpdate()
        {
            if (target == null) return;

            // 目標となる座標を計算
            Vector3 targetPosition = target.position + offset;

            // 現在のカメラ位置から目標位置まで、滑らかに（Lerpを使って）移動させる
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);

            transform.position = smoothedPosition;
        }

        public void SetPosition(Vector3 position)
        {
            transform.position = position + offset;
        }
    }
}
