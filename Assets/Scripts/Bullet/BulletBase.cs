using Common;
using UnityEngine;

namespace Bullet
{
    public abstract class BulletBase : MonoBehaviour, IPooledObject
    {
        [SerializeField] protected PoolObjectType bulletType;
        [SerializeField] protected HitTarget hitTarget;

        [Header("基本ステータス")]
        public string bulletName = "Normal Bullet";
        public float speed = 15f;       // 弾の移動速度
        public int damage = 10;         // 与えるダメージ量
        public float lifeTime = 3f;     // 画面外に出なくても自動でプールへ戻るまでの秒数

        public PoolObjectType BulletType => bulletType;

        public virtual void SetDamageAmount(int amount)
        {
            damage = amount;
        }

        public virtual void SetHitTarget(HitTarget target)
        {
            hitTarget = target;
        }

        public virtual void ReturnToPool()
        {
            ObjectPool.Instance.ReturnToPool(bulletType, gameObject);
        }

        public virtual bool CheckHit(IStatus hitObject, out string hitActorName)
        {
            hitActorName = string.Empty;
            if(hitObject == null)
            {
                return false;
            }
            ActorType hitActor = hitObject.ActorType;
            if (hitTarget == HitTarget.Both && (hitActor == ActorType.Player || hitActor == ActorType.Enemy))
            {
                hitActorName = hitObject.ActorType.ToString();
                return true;
            }
            else if (hitTarget == HitTarget.Enemy && hitActor == ActorType.Enemy)
            {
                hitActorName = hitObject.ActorType.ToString();
                return true;
            }
            else if (hitTarget == HitTarget.Player && hitActor == ActorType.Player)
            {
                hitActorName = hitObject.ActorType.ToString();
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
