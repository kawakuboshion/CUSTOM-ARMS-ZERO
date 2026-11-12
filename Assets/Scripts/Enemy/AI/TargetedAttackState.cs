// Enemy/AI/TargetedAttackState.cs
using UnityEngine;

namespace Enemy.AI
{
    public class TargetedAttackState : EnemyStateBase
    {
        private float attackInterval = 0.8f; // 攻撃間隔（秒）
        private float timer;
        private Transform playerTransform;

        // 元の向きを記憶する変数
        private Quaternion initialRotation;

        public TargetedAttackState(EnemyController enemy) : base(enemy) { }

        public override void Enter()
        {
            base.Enter();
            timer = 0f;

            // 状態に入った瞬間の向き（進行方向）を記憶しておく
            initialRotation = enemy.transform.rotation;

            // 状態に入った瞬間にプレイヤーを探してキャッシュしておく（毎フレームFindする負荷を防止）
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        public override void Update()
        {
            base.Update(); // 親クラスの遷移条件チェック

            // 1. プレイヤーの方向へ敵自身を回転させる
            RotateTowardsPlayer();

            // 2. 一定間隔で攻撃を実行する
            timer += Time.deltaTime;
            if (timer >= attackInterval)
            {
                timer = 0f;
                enemy.FireWeapon(); // 敵が向いている方向（＝プレイヤーの方向）へ発射
            }
        }

        // プレイヤーの方向を計算して敵の向き（rotation）を更新する
        private void RotateTowardsPlayer()
        {
            if (playerTransform == null) return;

            // 敵からプレイヤーへの方向ベクトルを計算
            Vector2 direction = playerTransform.position - enemy.transform.position;

            if (direction.sqrMagnitude > 0.001f)
            {
                // 2D空間で「上方向（transform.up）」を正面とする場合の目標角度を計算
                float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
                Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);

                // マスターデータに設定された旋回速度（RotateSpeed）で滑らかにプレイヤーへ向きを合わせる
                float step = enemy.Status.RotateSpeed * Time.deltaTime;
                enemy.transform.rotation = Quaternion.Slerp(enemy.transform.rotation, targetRotation, step);
            }
        }

        public override void Exit()
        {
            // ステート終了時に記憶しておいた元の向きへ瞬時に戻す
            enemy.transform.rotation = initialRotation;
        }
    }
}
