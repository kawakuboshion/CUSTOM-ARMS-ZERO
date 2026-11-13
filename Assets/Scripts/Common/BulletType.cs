namespace Common
{
    /// <summary>
    /// 弾の種類
    /// </summary>
    public enum BulletType
    {
        NormalBullet,  // 通常弾
        HomingBullet,  // 追尾弾
        PiercingBullet, // 貫通弾
        SplitBullet_Normal, // 分裂弾（通常弾に分裂）
        SplitBullet_Homing, // 分裂弾（追尾弾に分裂）
        SplitBullet_Piercing, // 分裂弾（貫通弾に分裂）
        SplitBullet_Split, // 分裂弾（分裂弾に分裂）
    }
}
