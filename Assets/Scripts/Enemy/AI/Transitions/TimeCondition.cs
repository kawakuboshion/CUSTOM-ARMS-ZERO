using UnityEngine;

namespace Enemy.AI
{
    public class TimeCondition : AICondition
    {
        private float targetTime;
        private float timer;

        public TimeCondition(EnemyController enemy, float targetTime) : base(enemy)
        {
            this.targetTime = targetTime;
        }

        public override void OnEnterState() => timer = 0f;

        public override bool Check()
        {
            timer += Time.deltaTime;
            return timer >= targetTime; // 指定時間を過ぎたら true
        }
    }
}
