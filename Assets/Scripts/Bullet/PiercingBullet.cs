using System.Collections.Generic;
using Common;
using UnityEngine;
using Player;
using Enemy;

namespace Bullet
{
    public class PiercingBullet : BulletBase
    {
        [Header("貫通（ピアシング）固有設定")]
        [Tooltip("最大何体の敵を貫通できるか（0なら通常弾と同じ、3なら3体貫通して4体目で消える）")]
        [SerializeField] private int maxPierceCount = 3;

        [Tooltip("貫通するたびにダメージを減衰させる倍率（1.0なら減衰なし、0.8なら20%ずつ減少）")]
        [Range(0.1f, 1.0f)]
        [SerializeField] private float damageDecayMultiplier = 1.0f;

        private int currentPierceCount;
        private int currentDamage;

        // 同じ敵に連続で多段ヒットするバグを防ぐための記録用セット
        private HashSet<Collider2D> hitTargets = new HashSet<Collider2D>();

        // プールから取り出された時の初期化
        protected override void OnEnable()
        {
            base.OnEnable();
            ResetPierceState();
        }

        public override void Setup(HitTarget target, int? overrideDamage = null)
        {
            base.Setup(target, overrideDamage);
            ResetPierceState();
        }

        private void ResetPierceState()
        {
            currentPierceCount = 0;
            currentDamage = damage;
            hitTargets.Clear(); // 前回の発射時のヒット履歴を必ずクリアする
        }

        // 親クラスの衝突判定を上書きして貫通ロジックを実装
        protected override void OnTriggerEnter2D(Collider2D collision)
        {
            if (isReturned) return;

            // すでにこの弾がヒット済みの相手なら無視する（すり抜け中の連続ヒット防止）
            if (hitTargets.Contains(collision)) return;

            Debug.Log(hitTarget.ToString() + " vs " + collision.gameObject.name);
            if (collision.TryGetComponent<IStatus>(out var hitStatus) && CheckHit(hitStatus, out string hitActorName))
            {
                // ヒット履歴に記録
                hitTargets.Add(collision);

                // ダメージを与える
                if (hitActorName == ActorType.Player.ToString() && collision.TryGetComponent<PlayerStatus>(out var playerStatus))
                {
                    playerStatus.ApplyDamage(currentDamage);
                }
                else if (hitActorName == ActorType.Enemy.ToString() && collision.TryGetComponent<EnemyStatus>(out var enemyStatus))
                {
                    enemyStatus.ApplyDamage(currentDamage);
                }

                // 貫通回数をカウントアップ
                currentPierceCount++;

                // 最大貫通回数を超えたらプールへ返却（超えていなければ消えずにそのまま飛び続ける）
                if (currentPierceCount > maxPierceCount)
                {
                    ReturnToPool();
                }
                else
                {
                    // 次の敵に与えるダメージを減衰計算（1.0ならそのまま）
                    currentDamage = Mathf.Max(1, Mathf.RoundToInt(currentDamage * damageDecayMultiplier));
                }
            }
        }
    }
}
