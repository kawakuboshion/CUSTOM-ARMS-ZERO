using Pattern;
using Bullet;
using System.Collections.Generic;

namespace Common
{
    public interface IStatus
    {
        public ActorType ActorType { get; set; }
        public float MaxHp { get; set; }
        public float CurrentHp { get; set; }
        public float MaxEp { get; set; }
        public float CurrentEp { get; set; }
        public float AttackPower { get; set; }
        public float MoveSpeed { get; set; }
        public float RotateSpeed { get; set; }

        // 装備・所持している弾の一覧
        List<BulletBase> EquippedBullets { get; set; }
        // 装備・所持しているパターンの一覧
        public List<BulletPatternBase> CurrentPattern { get; set; }
        public bool GetIsDied() { return CurrentHp <= 0; }
        public void ApplyDamage(float damage) { CurrentHp -= damage; }
    }
}
