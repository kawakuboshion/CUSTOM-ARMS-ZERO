using UnityEngine;
using Common;

namespace Ability.ScriptableObjects.Ultimate
{
    [CreateAssetMenu(fileName = "New Energy Burst", menuName = "ScriptableObject/Ability/Ultimate/Energy Burst")]
    public class EnergyBurstData : AbilityData
    {
        [Header("攻撃パラメータ")]
        public float damageAmount = 50f; // ダメージ量
        public float radius = 5f;         // 効果範囲の半径
        public override void Execute(GameObject user)
        {
            if (user.TryGetComponent(out IStatus status))
            {
                Debug.Log("Executing Energy Burst for user: " + user.name);
                GameObject effectInstance = ObjectPool.Instance.Spawn(PoolObjectType.EnergyBurst, user.transform.position, user.transform.rotation);
                effectInstance.transform.position = user.transform.position; // エフェクトの位置をユーザーの位置に設定

                var collider = user.GetComponent<Collider2D>();
                if (collider != null)
                {
                    collider.enabled = false; // ユーザーのコライダーを一時的に無効化して、自己ダメージを防ぐ
                }

                // ユーザーの位置を中心に、指定された半径内の敵にダメージを与え,弾を消す
                Collider2D[] hitColliders = Physics2D.OverlapCircleAll(user.transform.position, radius);
                foreach (var hitCollider in hitColliders)
                {
                    if(hitCollider.TryGetComponent(out IStatus hitStatus) && hitStatus != status)
                    {
                        hitStatus.ApplyDamage(damageAmount + status.AttackPower);
                        Debug.Log("Energy Burst hit: " + hitCollider.name + " for " + (damageAmount + status.AttackPower) + " damage.");
                    }
                    else if(hitCollider.TryGetComponent(out Bullet.BulletBase bullet))
                    {
                        bullet.ReturnToPool();
                    }
                }

                if (collider != null)
                {
                    collider.enabled = true; // ユーザーのコライダーを再度有効化
                }
            }
        }
    }
}
