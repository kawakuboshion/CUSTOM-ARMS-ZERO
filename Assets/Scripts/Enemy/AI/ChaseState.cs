using UnityEngine;

namespace Enemy.AI
{
    public class ChaseState : EnemyStateBase
    {
        private Transform playerTransform;
        private float stopDistance; // プレイヤーに近づきすぎないための停止距離

        public ChaseState(EnemyController enemy, float stopDistance = 2.0f) : base(enemy)
        {
            this.stopDistance = stopDistance;
        }

        public override void Enter()
        {
            base.Enter();

            // 状態に入った瞬間にプレイヤーを検索してキャッシュ
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        public override void Update()
        {
            base.Update(); // 親クラスの遷移条件チェック（時間経過で攻撃ステートへ移る等）

            if (playerTransform == null) return;

            Vector2 direction = (Vector2)playerTransform.position - (Vector2)enemy.transform.position;
            float distance = direction.magnitude;

            // プレイヤーの方向へ滑らかに旋回する（2Dで上方向 transform.up を正面とする場合）
            if (distance > 0.01f)
            {
                float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
                Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);
                float rotateStep = enemy.Status.RotateSpeed * Time.deltaTime;
                enemy.transform.rotation = Quaternion.Slerp(enemy.transform.rotation, targetRotation, rotateStep);
            }

            // 停止距離より離れている場合のみ、現在の正面方向（transform.up）へ前進する
            if (distance > stopDistance)
            {
                enemy.transform.Translate(Vector3.up * enemy.Status.MoveSpeed * Time.deltaTime, Space.Self);
            }
        }

        public override void Exit() { }
    }
}
