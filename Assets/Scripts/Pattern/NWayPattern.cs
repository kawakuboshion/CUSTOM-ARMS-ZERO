using Common;
using UnityEngine;

namespace Pattern
{
    [CreateAssetMenu(fileName = "NewNWayPattern", menuName = "ScriptableObject/Pattern/NWayPattern")]
    public class NWayPattern : BulletPatternBase
    {
        [SerializeField] private int bulletCount = 3; // 弾の数（3Wayなら3）
        [SerializeField] private float angleRange = 30f; // 広がる角度の範囲

        public override void Fire(BulletType bulletType, HitTarget hitTarget, Vector3 origin, Quaternion rotation)
        {
            if (bulletCount <= 0) return;

            // 弾と弾の間の角度を計算
            float startAngle = -angleRange / 2f;
            float angleStep = bulletCount > 1 ? angleRange / (bulletCount - 1) : 0;

            for (int i = 0; i < bulletCount; i++)
            {
                float currentAngle = startAngle + (angleStep * i);
                // 発射元（プレイヤーなど）の角度に、弾ごとの傾きを足す
                Quaternion bulletRotation = rotation * Quaternion.Euler(0, 0, currentAngle);

                // 指定された弾の種類をオブジェクトプールから発射！
                ObjectPool.Instance.Launch(bulletType, hitTarget, origin, bulletRotation);
            }
        }
    }
}
