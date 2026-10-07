using UnityEngine;
using Common;

namespace Pattern
{
    [CreateAssetMenu(fileName = "NewSpiralPattern", menuName = "CustomSTG/Pattern/Spiral")]
    [System.Serializable]
    public class SpiralPatternData : BulletPatternBase
    {
        [Header("渦巻き 設定")]
        [SerializeField] private int armCount = 2;        // 渦の腕の数（2なら対角線上に2方向、4なら十字に4方向から噴き出す）
        [SerializeField] private float rotationSpeed = 10f; // 1回発射するごとに角度が何度ズレるか

        private float currentRotationAngle = 0f;

        public override void Fire(BulletType bulletType, HitTarget hitTarget, Vector3 origin, Quaternion rotation)
        {
            if (armCount <= 0) return;

            // 腕の数に合わせて角度のベースを分割（例：2本腕なら180度反対側にも出す）
            float armStepAngle = 360f / armCount;

            for (int i = 0; i < armCount; i++)
            {
                // 現在の回転蓄積角 ＋ 腕ごとの固定角度
                float finalAngle = currentRotationAngle + (armStepAngle * i);
                Quaternion bulletRotation = rotation * Quaternion.Euler(0, 0, finalAngle);

                // オブジェクトプールから発射
                ObjectPool.Instance.Launch(bulletType, hitTarget, origin, bulletRotation);
            }

            // 次回呼び出された時のために、角度を回転スピード分だけ進める（ぐるぐる回る核）
            currentRotationAngle += rotationSpeed;

            // 360度を超えたらリセットして数値をクリーンに保つ
            if (currentRotationAngle >= 360f) currentRotationAngle -= 360f;
        }
    }
}
