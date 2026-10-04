using UnityEngine;
using Common;

namespace Enemy.AI
{
    public class AttackState : EnemyStateBase
    {
        private float attackInterval = 0.5f; // 0.5秒おきに攻撃
        private float timer;

        public AttackState(EnemyController enemy) : base(enemy) { }

        public override void Enter()
        {
            timer = 0f;
            base.Enter();
        }

        public override void Update()
        {
            timer += Time.deltaTime;
            if (timer >= attackInterval)
            {
                var (bulletType, pattern) = enemy.Status.GetCurrentBulletAndPattern();
                pattern.Fire(bulletType, HitTarget.Player, enemy.transform.position, enemy.transform.rotation);

                timer = 0f;
            }
            base.Update();
        }

        public override void Exit() { }
    }
}
