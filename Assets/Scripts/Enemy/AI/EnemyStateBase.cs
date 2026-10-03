using System.Collections.Generic;

namespace Enemy.AI
{
    public abstract class EnemyStateBase
    {
        protected EnemyController enemy;

        // このステートが持つ、次のステートへの遷移ルールのリスト
        public List<StateTransition> Transitions { get; private set; } = new List<StateTransition>();

        public EnemyStateBase(EnemyController enemy)
        {
            this.enemy = enemy;
        }

        // 遷移条件を外から自由に追加するための関数
        public void AddTransition(AICondition condition, EnemyStateBase nextState)
        {
            Transitions.Add(new StateTransition(condition, nextState));
        }

        // 状態が始まったら条件をリセット
        public virtual void Enter()
        {
            foreach (var t in Transitions) t.Condition.OnEnterState();
        }

        // 毎フレーム、条件を満たしていないか自動チェック
        public virtual void Update()
        {
            foreach (var transition in Transitions)
            {
                if (transition.Condition.Check())
                {
                    enemy.TransitionTo(transition.NextState); // 条件を満たしたら自動遷移！
                    break;
                }
            }
        }

        public abstract void Exit();
    }
}