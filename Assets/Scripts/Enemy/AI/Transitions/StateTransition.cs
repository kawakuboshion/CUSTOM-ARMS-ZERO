namespace Enemy.AI
{
    public class StateTransition
    {
        public AICondition Condition { get; private set; }
        public EnemyStateBase NextState { get; private set; }

        public StateTransition(AICondition condition, EnemyStateBase nextState)
        {
            Condition = condition;
            NextState = nextState;
        }
    }
}
