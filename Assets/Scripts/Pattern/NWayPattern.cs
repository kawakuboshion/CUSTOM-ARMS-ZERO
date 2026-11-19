using Bullet;
using Common;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

namespace Pattern
{
    [CreateAssetMenu(fileName = "NewNWayPattern", menuName = "ScriptableObject/Pattern/NWay")]
    public class NWayPattern : BulletPatternBase
    {
        [SerializeField] private int bulletCount = 3; // 弾の数（3Wayなら3）
        [SerializeField] private float angleRange = 30f; // 広がる角度の範囲

        public override void Fire(BulletBase bulletData, HitTarget hitTarget, Vector3 origin, Quaternion rotation)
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
                GameObject bulletObj = ObjectPool.Instance.Spawn(bulletData.BulletType, origin, bulletRotation);

                // 取り出した弾に「性能データ（BulletData）」と「攻撃対象（敵か味方か）」をセットする
                if (bulletObj != null && bulletObj.TryGetComponent<BulletBase>(out var bulletBase))
                {
                    bulletBase.Setup(hitTarget);
                }
                SoundManager.Instance.PlaySE("Shot");
            }
        }
    }
}
