using Common;
using UnityEngine;
using Player;
using Enemy;

namespace Bullet
{
    public class SplitBullet : BulletBase
    {
        [Header("拡散（分裂）固有設定")]
        [Tooltip("分裂して飛び散る子弾のプール種類")]
        [SerializeField] private PoolObjectType fragmentBulletType = PoolObjectType.NormalBullet;

        [Tooltip("周囲にばらまく子弾の数")]
        [SerializeField] private int fragmentCount = 8;

        [Tooltip("拡散する角度の範囲（360なら全周囲、90なら前方90度の扇状）")]
        [Range(10f, 360f)]
        [SerializeField] private float spreadAngle = 360f;

        [Tooltip("子弾1発あたりのダメージ")]
        [SerializeField] private int fragmentDamage = 5;

        [Tooltip("寿命（時間切れ）で消える時も分裂させるか")]
        [SerializeField] private bool splitOnExpire = false;

        protected override void Update()
        {
            if (isReturned) return;
            
            // プレイヤーの弾（敵がターゲット）ならスロー無視（unscaledDeltaTime）、敵弾ならスロー適用（deltaTime）
            float dt = (hitTarget == HitTarget.Enemy) ? Time.unscaledDeltaTime : Time.deltaTime;

            Move(dt);

            lifeTimer += dt;
            if (lifeTimer >= lifeTime)
            {
                if (splitOnExpire)
                {
                    SpawnFragments();
                }
                ReturnToPool();
            }
        }

        protected override void OnTriggerEnter2D(Collider2D collision)
        {
            if (isReturned) return;

            IStatus hitStatus = collision.GetComponent<IStatus>();
            if (!CheckHit(hitStatus, out string hitActorName)) return;

            // 1. 親弾自体の直撃ダメージを与える
            if (hitActorName == ActorType.Player.ToString() && collision.TryGetComponent<PlayerStatus>(out var playerStatus))
            {
                playerStatus.ApplyDamage(damage);
            }
            else if (hitActorName == ActorType.Enemy.ToString() && collision.TryGetComponent<EnemyStatus>(out var enemyStatus))
            {
                enemyStatus.ApplyDamage(damage);
            }

            // 2. 着弾地点から子弾を周囲へ拡散させる
            SpawnFragments();

            // 3. 親弾自身はプールへ戻る
            ReturnToPool();
        }

        // 子弾を放射状に生成する処理
        private void SpawnFragments()
        {
            if (ObjectPool.Instance == null || fragmentCount <= 0) return;

            // 360度全周囲か、前方への扇状かで角度の計算を分ける
            float angleStep;
            float startAngle;

            if (spreadAngle >= 360f)
            {
                angleStep = 360f / fragmentCount;
                startAngle = 0f;
            }
            else
            {
                angleStep = fragmentCount > 1 ? spreadAngle / (fragmentCount - 1) : 0f;
                startAngle = -spreadAngle / 2f;
            }

            for (int i = 0; i < fragmentCount; i++)
            {
                float currentOffset = startAngle + (angleStep * i);
                // 親弾の現在の進行方向を基準にして角度をずらす
                Quaternion fragmentRotation = transform.rotation * Quaternion.Euler(0, 0, currentOffset);

                GameObject fragObj = ObjectPool.Instance.Spawn(fragmentBulletType, transform.position, fragmentRotation);
                if (fragObj != null && fragObj.TryGetComponent<BulletBase>(out var fragBullet))
                {
                    // 親弾と同じ攻撃対象（Enemy または Player）と、子弾用ダメージを引き継ぐ
                    fragBullet.Setup(hitTarget, fragmentDamage);
                }
            }
        }
    }
}
