using Common;
using UnityEngine;

namespace Bullet
{
    public class HomingBullet : BulletBase
    {
        [Header("追跡（ホーミング）固有設定")]
        [Tooltip("1秒間に旋回できる最大角度（大きいほど急カーブで追う）")]
        public float turnSpeed = 240f;

        [Tooltip("ターゲットをロックオンできる索敵半径")]
        public float searchRadius = 25f;

        [Tooltip("発射直後に追尾を開始するまでの遅延時間（秒）")]
        public float homingDelay = 0.15f;

        // キャッシュ用の変数（一度ロックオンしたターゲットを保持する）
        private Transform cachedTarget;
        private float reSearchTimer = 0f;
        private const float ReSearchInterval = 0.2f; // ターゲット不在時の再検索間隔（毎フレーム検索を防ぐ）

        // プールから取り出された時の初期化
        protected override void OnEnable()
        {
            base.OnEnable();
            cachedTarget = null;
            reSearchTimer = 0f;
        }

        public override void Setup(HitTarget target, int? overrideDamage = null)
        {
            base.Setup(target, overrideDamage);
            cachedTarget = null;
            reSearchTimer = 0f;
        }

        // 親クラスの Update() から毎フレーム呼ばれる移動処理
        protected override void Move(float deltaTime)
        {
            if (lifeTimer >= homingDelay)
            {
                UpdateHoming();
            }

            // 現在の正面方向へ前進
            base.Move(deltaTime);
        }

        private void UpdateHoming()
        {
            // キャッシュされたターゲットが有効かチェック
            // (null、破壊済み、または非アクティブ化＝撃破済みの場合はロック解除)
            if (cachedTarget == null || !cachedTarget.gameObject.activeInHierarchy)
            {
                cachedTarget = null;

                // ターゲットがいない場合も、毎フレームではなく一定間隔（0.2秒おき）でのみ再検索して負荷を抑える
                reSearchTimer -= Time.deltaTime;
                if (reSearchTimer <= 0f)
                {
                    cachedTarget = FindNearestTarget();
                    reSearchTimer = ReSearchInterval;
                }

                // それでも見つからなければ旋回せずそのまま直進
                if (cachedTarget == null) return;
            }

            // キャッシュされたターゲットの座標へ滑らかに旋回
            Vector2 direction = (cachedTarget.position - transform.position).normalized;
            float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                turnSpeed * Time.deltaTime
            );
        }

        // 最も近いターゲットを1回だけ検索して返すメソッド
        private Transform FindNearestTarget()
        {
            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, searchRadius);
            Transform closestTarget = null;
            float closestDistanceSqr = Mathf.Infinity;

            foreach (var hitCollider in hitColliders)
            {
                if (hitCollider.gameObject.TryGetComponent<IStatus>(out var targetStatus)
                    && CheckHit(targetStatus, out _))
                {
                    float distanceSqr = (hitCollider.transform.position - transform.position).sqrMagnitude;
                    if (distanceSqr < closestDistanceSqr)
                    {
                        closestDistanceSqr = distanceSqr;
                        closestTarget = hitCollider.transform;
                    }
                }
            }

            return closestTarget;
        }
    }
}
