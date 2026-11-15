namespace Common
{
    public enum PoolObjectType
    {
        // --- 弾 ---
        NormalBullet,
        HomingBullet,
        PiercingBullet,
        SplitBullet_Normal,
        SplitBullet_Homing,
        SplitBullet_Piercing,
        SplitBullet_Split,

        // --- エフェクト ---
        SmallExplosion,
        BossExplosion,
        BodyAttack,
        EnergyBurst,
        BulletClear,
        Heal,

        // --- アイテム ---
        PowerUpItem
    }
}
