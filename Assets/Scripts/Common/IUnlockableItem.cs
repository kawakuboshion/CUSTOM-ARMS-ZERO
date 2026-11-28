namespace Common
{
    public interface IUnlockableItem
    {
        // この装備が解放されるステージ番号（1なら最初から使用可能、5ならステージ4クリアで解放）
        int UnlockStage { get; }
    }
}
