using UnityEngine;

namespace Enemy.AI
{
    public class AbilityState : EnemyStateBase
    {
        private int abilityIndex;      // 装備リストの何番目のアビリティを使うか（デフォルト0）
        private float chargeDuration;  // 発動前の予備動作（溜め時間）
        private float timer;
        private bool hasExecuted;

        public AbilityState(EnemyController enemy, int abilityIndex = 0, float chargeDuration = 0.5f) : base(enemy)
        {
            this.abilityIndex = abilityIndex;
            this.chargeDuration = chargeDuration;
        }

        public override void Enter()
        {
            base.Enter();
            timer = 0f;
            hasExecuted = false;
        }

        public override void Update()
        {
            base.Update(); // 親クラスの遷移条件チェック

            if (hasExecuted) return;

            timer += Time.deltaTime;
            if (timer >= chargeDuration)
            {
                hasExecuted = true;
                // 敵本体を通じて指定インデックスのアビリティを発動
                enemy.UseAbility(abilityIndex);
            }
        }

        public override void Exit() { }
    }
}
