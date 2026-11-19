using Bullet;
using Common;
using UnityEngine;

namespace Pattern
{
    [CreateAssetMenu(fileName = "NewScatterPattern", menuName = "ScriptableObject/Pattern/Scatter")]
    public class ScatterPattern : BulletPatternBase
    {
        [Header("ショットガン（拡散）設定")]
        [Tooltip("1回の発射で同時にバラまく弾数")]
        [SerializeField] private int bulletCount = 8;

        [Tooltip("弾が散らばる扇状の総角度（例：45なら左右22.5度ずつの範囲にランダム拡散）")]
        [Range(1f, 360f)]
        [SerializeField] private float spreadAngle = 45f;

        [Header("弾速のランダム幅")]
        [Tooltip("元の弾速に対する最小倍率（0.8なら80%の速度）")]
        [Range(0.1f, 2.0f)]
        [SerializeField] private float minSpeedMultiplier = 0.8f;

        [Tooltip("元の弾速に対する最大倍率（1.2なら120%の速度）")]
        [Range(0.1f, 2.0f)]
        [SerializeField] private float maxSpeedMultiplier = 1.2f;

        public override void Fire(BulletBase bullet, HitTarget target, Vector3 origin, Quaternion rotation)
        {
            if (bullet == null || bulletCount <= 0 || ObjectPool.Instance == null) return;

            float halfAngle = spreadAngle / 2f;
            SoundManager.Instance.PlaySE("BigShot");

            for (int i = 0; i < bulletCount; i++)
            {
                // 1. ランダムな拡散角度を計算して発射角度に適用
                float randomAngleOffset = Random.Range(-halfAngle, halfAngle);
                Quaternion bulletRotation = rotation * Quaternion.Euler(0, 0, randomAngleOffset);

                // 2. オブジェクトプールから弾を取り出す
                GameObject bulletObj = ObjectPool.Instance.Spawn(bullet.BulletType, origin, bulletRotation);
                if (bulletObj != null && bulletObj.TryGetComponent<BulletBase>(out var spawnedBullet))
                {
                    // 3. 攻撃対象などの基本セットアップ
                    spawnedBullet.Setup(target);

                    // 4. プレハブ元の基準速度（bullet.speed）にランダム倍率を掛けて代入
                    float randomSpeedMult = Random.Range(minSpeedMultiplier, maxSpeedMultiplier);
                    spawnedBullet.speed = bullet.speed * randomSpeedMult;
                }
            }
        }
    }
}
