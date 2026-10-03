using Common;
using UnityEngine;

namespace Bullet
{
    public abstract class BulletBase : MonoBehaviour, IPooledObject
    {
        [SerializeField] protected BulletType bulletType;
        [SerializeField] protected HitTarget hitTarget;
        [SerializeField] protected float damageAmount;

        public virtual void SetDamageAmount(float amount)
        {
            damageAmount = amount;
        }

        public virtual void SetHitTarget(HitTarget target)
        {
            hitTarget = target;
        }

        public virtual void ReturnToPool()
        {
            ObjectPool.Instance.ReturnToPool(bulletType, gameObject);
        }

        public virtual bool CheckHit(IStatus hitObject)
        {
            if(hitObject == null)
            {
                return false;
            }
            ActorType hitActor = hitObject.ActorType;
            if (hitTarget == HitTarget.Both && (hitActor == ActorType.Player || hitActor == ActorType.Enemy))
            {
                return true;
            }
            else if (hitTarget == HitTarget.Enemy && hitActor == ActorType.Enemy)
            {
                return true;
            }
            else if (hitTarget == HitTarget.Player && hitActor == ActorType.Player)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
