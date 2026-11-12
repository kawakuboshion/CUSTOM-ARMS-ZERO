using UnityEngine;
using Common;
using Player;
using Enemy; // ObjectPool, HitTarget を使用するため

namespace Bullet
{
    [RequireComponent(typeof(Collider2D))]
    public class PooledBulletController : MonoBehaviour
    {
        private BulletBase data;
        private float lifeTimer;

        private bool isReturned = false; // 二重返却防止フラグ

        // 発射時（パターン側）から呼び出される初期化処理
        public void Setup(BulletBase bulletData, HitTarget hitTarget)
        {
            data = bulletData;
            data.SetHitTarget(hitTarget);
            lifeTimer = 0f;
            isReturned = false;
        }

        private void Update()
        {
            if (data == null || isReturned) return;

            // 1. 正面方向（transform.up）へ前進
            transform.Translate(Vector3.up * data.speed * Time.deltaTime);

            // 2. 寿命（lifeTime）のカウントダウン
            lifeTimer += Time.deltaTime;
            if (lifeTimer >= data.lifeTime)
            {
                Debug.Log($"Bullet lifetime expired: {data.bulletName}, returning to pool.");
                ReturnToPool();
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (data == null || isReturned) return;

            IStatus hitStatus = collision.GetComponent<IStatus>();
            // 敵の弾がプレイヤーに当たった場合
            if (data.CheckHit(hitStatus, out string hitActorName))
            {
                if (hitStatus != null && hitActorName == ActorType.Player.ToString())
                {
                    Debug.Log($"Enemy Hit: {hitActorName}");
                    if (collision.TryGetComponent<PlayerStatus>(out var playerStatus))
                    {
                        playerStatus.ApplyDamage(data.damage);
                    }
                }
                else if (hitStatus != null && hitActorName == ActorType.Enemy.ToString())
                {
                    Debug.Log($"Player Hit: {hitActorName}");
                    if (collision.TryGetComponent<EnemyStatus>(out var enemyStatus))
                    {
                        enemyStatus.ApplyDamage(data.damage);
                    }
                }

                ReturnToPool();
            }
        }

        // オブジェクトプールへ自身を返却する
        public void ReturnToPool()
        {
            if (isReturned) return;
            isReturned = true;

            if (ObjectPool.Instance != null && data != null)
            {
                ObjectPool.Instance.ReturnToPool(data.BulletType, gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}
