using Bullet;
using Common;
using UnityEngine;

namespace Ability
{
    [CreateAssetMenu(fileName = "BulletClear", menuName = "ScriptableObject/Ability/Skill/BulletClear")]
    public class BulletClear : AbilityData
    {
        [Header("弾消し範囲設定")]
        [SerializeField] private float clearRadius = 8f;

        public override void Execute(GameObject user)
        {
            GameObject effectInstance = ObjectPool.Instance.Spawn(PoolObjectType.BulletClear, user.transform.position, user.transform.rotation);
            effectInstance.transform.SetParent(user.transform); // エフェクトをユーザーの子にする

            SoundManager.Instance.PlaySE("BulletClear");
            Collider2D[] hits = Physics2D.OverlapCircleAll(user.transform.position, clearRadius);
            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<BulletBase>(out var bullet))
                {
                    // プレイヤーをターゲットにしている弾（＝敵弾）だけを消去する
                    if (bullet.CheckHit(user.GetComponent<IStatus>(), out _))
                    {
                        bullet.ReturnToPool();
                    }
                }
            }
        }
    }
}
