using Common;
using UnityEngine;
using Player;
using Enemy;

namespace Bullet
{
    [RequireComponent(typeof(Collider2D))]
    public abstract class BulletBase : MonoBehaviour, IPooledObject
    {
        [SerializeField] protected PoolObjectType bulletType;
        [SerializeField] protected HitTarget hitTarget;

        [Header("基本ステータス")]
        public string bulletName = "Normal Bullet";
        public float speed = 15f;       // 弾の移動速度
        public int damage = 10;         // 与えるダメージ量
        public float lifeTime = 3f;     // 自動でプールへ戻るまでの秒数

        protected float lifeTimer;
        protected bool isReturned = false;

        public PoolObjectType BulletType => bulletType;

        // プールから取り出された瞬間に自動で呼ばれる初期化
        protected virtual void OnEnable()
        {
            lifeTimer = 0f;
            isReturned = false;
        }

        // パターン側から発射時に呼ばれるセットアップ
        public virtual void Setup(HitTarget target, int? overrideDamage = null)
        {
            hitTarget = target;
            if (overrideDamage.HasValue)
            {
                damage = overrideDamage.Value;
            }
            lifeTimer = 0f;
            isReturned = false;
        }

        public virtual void SetDamageAmount(int amount) => damage = amount;
        public virtual void SetHitTarget(HitTarget target) => hitTarget = target;

        // 毎フレームの基本ループ（子クラスもこの流れを共有）
        protected virtual void Update()
        {
            if (isReturned) return;

            // 1. 移動処理（子クラスで上書き可能）
            Move();

            // 2. 寿命カウントダウン
            lifeTimer += Time.deltaTime;
            if (lifeTimer >= lifeTime)
            {
                ReturnToPool();
            }
        }

        // デフォルトの移動（直進）
        protected virtual void Move()
        {
            transform.Translate(Vector3.up * speed * Time.deltaTime);
        }

        // 共通の衝突判定
        protected virtual void OnTriggerEnter2D(Collider2D collision)
        {
            if (isReturned) return;

            IStatus hitStatus = collision.GetComponent<IStatus>();
            if (CheckHit(hitStatus, out string hitActorName))
            {
                if (hitActorName == ActorType.Player.ToString() && collision.TryGetComponent<PlayerStatus>(out var playerStatus))
                {
                    playerStatus.ApplyDamage(damage);
                }
                else if (hitActorName == ActorType.Enemy.ToString() && collision.TryGetComponent<EnemyStatus>(out var enemyStatus))
                {
                    enemyStatus.ApplyDamage(damage);
                }

                ReturnToPool();
            }
        }

        public virtual void ReturnToPool()
        {
            if (isReturned) return;
            isReturned = true;

            if (ObjectPool.Instance != null)
            {
                ObjectPool.Instance.ReturnToPool(bulletType, gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        public virtual bool CheckHit(IStatus hitObject, out string hitActorName)
        {
            hitActorName = string.Empty;
            if (hitObject == null) return false;

            ActorType hitActor = hitObject.ActorType;
            if (hitTarget == HitTarget.Both && (hitActor == ActorType.Player || hitActor == ActorType.Enemy))
            {
                hitActorName = hitActor.ToString();
                return true;
            }
            if (hitTarget == HitTarget.Enemy && hitActor == ActorType.Enemy)
            {
                hitActorName = hitActor.ToString();
                return true;
            }
            if (hitTarget == HitTarget.Player && hitActor == ActorType.Player)
            {
                hitActorName = hitActor.ToString();
                return true;
            }
            return false;
        }
    }
}
