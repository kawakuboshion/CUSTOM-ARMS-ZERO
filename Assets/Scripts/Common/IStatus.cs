namespace Common
{
    public interface IStatus
    {
        public ActorType ActorType { get; set; }
        public float MaxHp { get; set; }
        public float CurrentHp { get; set; }
        public float AttackPower { get; set; }
        public float MoveSpeed { get; set; }
        public float RotateSpeed { get; set; }
        public bool GetIsDied() { return CurrentHp <= 0; }
        public void ApplyDamage(float damage) { CurrentHp -= damage; }
    }
}
