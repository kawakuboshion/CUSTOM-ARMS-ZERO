using Bullet;
using Common;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

namespace Pattern
{
    [CreateAssetMenu(fileName = "NewCirclePattern", menuName = "ScriptableObject/Pattern/Circle")]
    [System.Serializable]
    public class CirclePatternData : BulletPatternBase
    {
        [Header("全方位 設定")]
        [SerializeField] private int bulletCount = 16;   // 1周に何発出すか
        [SerializeField] private float startAngleOffset = 0f; // 開始角度のズレ

        public override void Fire(BulletBase bullet, HitTarget hitTarget, Vector3 origin, Quaternion rotation)
        {
            if (bulletCount <= 0) return;

            // 360度を出発する弾の数で均等に割る
            float angleStep = 360f / bulletCount;

            for (int i = 0; i < bulletCount; i++)
            {
                // 各弾の回転角度を計算
                float currentAngle = startAngleOffset + (angleStep * i);

                // 発射元のベース角度（rotation）にZ軸の回転を掛け合わせる
                Quaternion bulletRotation = rotation * Quaternion.Euler(0, 0, currentAngle);

                // オブジェクトプールから弾を発射！
                GameObject bulletObj = ObjectPool.Instance.Spawn(bullet.BulletType, origin, bulletRotation);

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
