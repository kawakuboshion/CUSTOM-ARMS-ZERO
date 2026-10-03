namespace Enemy.AI
{
    public class HpCondition : AICondition
    {
        private float hpThresholdRatio; // 例：0.3 なら残りHP30%以下

        public HpCondition(EnemyController enemy, float ratio) : base(enemy)
        {
            this.hpThresholdRatio = ratio;
        }

        public override void OnEnterState() { }

        public override bool Check()
        {
            // 敵の現在のHP割合を計算して判定
            float currentHpRatio = (float)enemy.Status.CurrentHp / enemy.Status.MaxHp;
            return currentHpRatio <= hpThresholdRatio;
        }
    }
}
