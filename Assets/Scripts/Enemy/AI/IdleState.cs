using UnityEngine;

namespace Enemy.AI
{
    public class IdleState : EnemyStateBase
    {
        public IdleState(EnemyController enemy) : base(enemy) { }

        public override void Enter()
        {
            base.Enter();
        }

        public override void Update()
        {
            base.Update();
        }

        public override void Exit() { }
    }
}
