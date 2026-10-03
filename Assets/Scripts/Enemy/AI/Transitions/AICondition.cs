namespace Enemy.AI
{
    public abstract class AICondition
    {
        protected EnemyController enemy;

        public AICondition(EnemyController enemy)
        {
            this.enemy = enemy;
        }

        public abstract void OnEnterState(); // ステートが切り替わった瞬間にタイマーなどをリセットする用
        public abstract bool Check();        // 条件を満たしたかどうかを毎フレーム判定する関数
    }
}
