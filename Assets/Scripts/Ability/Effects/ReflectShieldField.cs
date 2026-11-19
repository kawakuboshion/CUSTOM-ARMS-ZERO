using Bullet;
using Common;
using UnityEngine;
using UnityEngine.VFX;

namespace Ability
{
    [RequireComponent(typeof(Collider2D))]
    public class ReflectShieldField : MonoBehaviour
    {
        [Header("反射弾の強化設定")]
        [SerializeField] private int reflectDamage = 20;

        private IStatus ownerStatus;

        public void Initialize(GameObject owner, float duration)
        {
            ownerStatus = owner.GetComponent<IStatus>();
            Destroy(gameObject, duration);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (ownerStatus == null) return;

            // 接触したオブジェクトが弾であり、かつプレイヤーに当たる弾（敵弾）であるか判定
            if (collision.TryGetComponent<BulletBase>(out var bullet) && bullet.CheckHit(ownerStatus, out _))
            {
                if(TryGetComponent(out VisualEffect effect))
                {
                    effect.SendEvent("OnReflect");
                }

                SoundManager.Instance.PlaySE("Reflect");

                // 1. 攻撃対象を書き換える
                bullet.SetHitTarget(ownerStatus.ActorType == ActorType.Player ? HitTarget.Enemy : HitTarget.Player);
                bullet.SetDamageAmount(reflectDamage);

                // 2. 弾の進行方向を180度反転させる
                bullet.transform.Rotate(0f, 0f, 180f);
            }
        }
    }
}
