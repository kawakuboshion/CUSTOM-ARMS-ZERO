using UnityEngine;

namespace Enemy.AI
{
    public class MoveState : EnemyStateBase
    {

        public MoveState(EnemyController enemy) : base(enemy) { }

        public override void Enter()
        {
            base.Enter();
        }

        public override void Update()
        {
            // 下方向（画面内）に向かって直進移動
            enemy.transform.Translate(Vector3.down * enemy.Status.MoveSpeed * Time.deltaTime);

            base.Update();
        }

        public override void Exit() { }
    }
}
