using UnityEngine;

namespace Item
{
    // バフの種類を定義するEnum
    public enum BuffType
    {
        MoveSpeedMultiplier, // 移動速度の倍率強化（例：2倍）
        FireRateMultiplier   // 連射速度の倍率強化
    }

    [CreateAssetMenu(fileName = "NewItemData", menuName = "CustomSTG/Item Data")]
    public class ItemData : ScriptableObject
    {
        [Header("アイテムの基本設定")]
        public string itemName;
        public Sprite itemSprite;
        public float moveSpeed = 2f;

        [Header("--- 時間制限付きバフ効果 ---")]
        public bool isTemporaryBuff = false; // 時間制限をつける場合はチェックを入れる
        public BuffType buffType;            // どのステータスを強化するか
        public float buffMultiplier = 1.0f;  // 効果倍率（例：2.0 なら2倍）
        public float duration = 3.0f;        // 効果時間（秒）
    }
}
